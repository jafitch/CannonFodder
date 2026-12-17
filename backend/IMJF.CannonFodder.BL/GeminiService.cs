using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Configuration;

namespace IMJF.CannonFodder.BL
{ 
    public class GeminiService
    {
        private readonly HttpClient _http;
        private readonly string _apiKey;

        public GeminiService(HttpClient http, IConfiguration config)
        {
            _http = http;
            _apiKey = config["Gemini:ApiKey"] ?? string.Empty;
        }

        public async Task<(int Row, int Col)> GetNextShotAsync(
           IEnumerable<(int Row, int Col, bool IsHit)> pastShots)
        {
            var shotList = pastShots.ToList();
            var taken = new HashSet<(int, int)>(shotList.Select(s => (s.Row, s.Col)));

            if (string.IsNullOrWhiteSpace(_apiKey))
                return GetFallbackShot(taken);

            var hits = shotList.Where(s => s.IsHit).Select(s => $"({s.Row},{s.Col})");
            var misses = shotList.Where(s => !s.IsHit).Select(s => $"({s.Row},{s.Col})");
            string boardVisual = BuildBoardVisual(shotList);

            string prompt = $@"
                You are Captain Gemini, a ruthless Battleship AI playing on a 10x10 grid (row: 0-9, col: 0-9).

                Current Board ('.' = unknown, 'X' = hit, 'O' = miss):
                {boardVisual}

                Hits: {(hits.Any() ? string.Join(", ", hits) : "None")}
                Misses: {(misses.Any() ? string.Join(", ", misses) : "None")}

                STRATEGY RULES:
                1. NEVER pick a coordinate already in Hits or Misses.
                2. TARGET MODE: If any 'X' has an untouched '.' neighbor (up, down, left, or right), ALWAYS shoot adjacent to it. If two or more 'X's form a line, keep firing along that line.
                3. HUNT MODE: If there are no active hits to finish off, DO NOT scan row-by-row or start at row 0. Spread your shots across the center (rows 2-7, cols 2-7) and all four quadrants using a checkerboard pattern where (row + col) is even.

                Return ONLY valid JSON: {{ ""row"": int, ""col"": int }}";

            try
            {
                string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={_apiKey}";
                var body = new
                {
                    contents = new[] { new { parts = new[] { new { text = prompt } } } },
                    generationConfig = new
                    {
                        responseMimeType = "application/json",
                        temperature = 0.9
                    }
                };

                var response = await _http.PostAsJsonAsync(url, body);
                if (!response.IsSuccessStatusCode)
                    return GetFallbackShot(taken);

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                string rawJson = doc.RootElement
                    .GetProperty("candidates")[0]
                    .GetProperty("content")
                    .GetProperty("parts")[0]
                    .GetProperty("text")
                    .GetString();

                var choice = JsonSerializer.Deserialize<ShotChoice>(rawJson,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (choice != null &&
                    choice.Row >= 0 && choice.Row <= 9 &&
                    choice.Col >= 0 && choice.Col <= 9 &&
                    !taken.Contains((choice.Row, choice.Col)))
                {
                    return (choice.Row, choice.Col);
                }
            }
            catch
            {
                // Fall through to guaranteed valid fallback
            }

            return GetFallbackShot(taken);
        }

        private string BuildBoardVisual(List<(int Row, int Col, bool IsHit)> shotList)
        {
            var grid = new char[10, 10];
            for (int r = 0; r < 10; r++)
                for (int c = 0; c < 10; c++)
                    grid[r, c] = '.';

            foreach (var s in shotList)
                grid[s.Row, s.Col] = s.IsHit ? 'X' : 'O';

            var sb = new System.Text.StringBuilder();
            sb.AppendLine("  0 1 2 3 4 5 6 7 8 9");
            for (int r = 0; r < 10; r++)
            {
                sb.Append($"{r} ");
                for (int c = 0; c < 10; c++)
                    sb.Append($"{grid[r, c]} ");
                sb.AppendLine();
            }
            return sb.ToString();
        }

        private (int Row, int Col) GetFallbackShot(HashSet<(int, int)> taken)
        {
            var available = new List<(int, int)>();
            for (int r = 0; r < 10; r++)
                for (int c = 0; c < 10; c++)
                    if (!taken.Contains((r, c)))
                        available.Add((r, c));

            return available[Random.Shared.Next(available.Count)];
        }

        private class ShotChoice
        {
            public int Row { get; set; }
            public int Col { get; set; }
        }
    }   
}

