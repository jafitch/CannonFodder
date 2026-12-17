using Azure.Identity;
using IMJF.CannonFodder.ConsoleUI;
using IMJF.Utility;
using Microsoft.AspNetCore.SignalR.Client;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json.Linq;
using System.Text;

internal class Program
{
    private static void Main(string[] args)
    {
        var builder = new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json");

        var configuration = builder.Build();
        string keyVaultName = configuration["DVDCentral:KeyVaultName"]!;

        //string args[0];
        string user = "Ian M.";
        string hubAddress = "https://fvtcdp.azurewebsites.net/CannonFodderHub";
        hubAddress = "https://localhost:7175/cannonfodderhub";
        

        string apiAddress = "https://localhost:7175/api/";
        


        ApiClient apiClient = new ApiClient(apiAddress);


        try
        {
            string operation = DrawMenu();

            var signalRClient = new SignalRClient(hubAddress);

            while (operation != "x")
            {
                switch (operation)
                {
                    case "a":
                        try
                        {
                            var result = apiClient.Authenticate("bfoote", "maple1");
                            Console.WriteLine($"Authenticate: {result}");
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "b":
                        try
                        {
                            var result = apiClient.Authenticate("bfoote", "maple");
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate: {result}");
                            Console.WriteLine($"Token: {apiClient.Token}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        catch (Exception ex)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine();
                            Console.WriteLine($"Authenticate failed: {ex.Message}");
                            Console.WriteLine();
                            Console.ForegroundColor = ConsoleColor.White;
                        }
                        break;
                    case "c":
                        signalRClient.ConnectToChannel(user);
                        break;
                    case "d":
                        // Runs the Battleship test and waits for you to press ESC before redrawing the menu
                        RunBattleshipTest(hubAddress).GetAwaiter().GetResult();
                        break;
                    case "g":
                        try
                        {
                            string secret = KeyVaultClient.GetSecret(keyVaultName, "DVDCentral-ConnectionString").Result;
                            Console.WriteLine($"Secret: {secret}");
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error: {ex.Message}");
                        }
                        break;
                    case "h":
                        string geminiKey = configuration["Gemini:ApiKey"]!;
                        InvokeGetNextMoveFromGeminiAsync(geminiKey, "E|X|O|X|E|E|O|E|E").GetAwaiter().GetResult();
                        break;
                    case "s":
                        Console.WriteLine("Message?");
                        string message = Console.ReadLine()!;
                        signalRClient.SendMessageToChannel(user, message);
                        break;
                    case "t":
                        Console.WriteLine(InvokeGetNextMoveFromCopilotAsync("E|X|O|X|E|E|O|E|E"));
                        break;
                    case "x":
                        break;

                }
                operation = DrawMenu();
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }

        //signalRClient.Stop();

    }

    private static string DrawMenu()
    {

        Console.WriteLine("Which operation do you wish to perform?");
        Console.WriteLine("Authenticate fail (a)");
        Console.WriteLine("Authenticate success (b)");
        Console.WriteLine("Connect to a channel (c)");
        Console.WriteLine("Battleship Test (d)");
        Console.WriteLine("Get the secret (g)");
        Console.WriteLine("Call Azure Function (h)");
        Console.WriteLine("Send a message to the channel (s)");
        Console.WriteLine("Get next move from copilot (t)");
        Console.WriteLine("Send a random number to Bingo Channel (n)");
        Console.WriteLine("Exit (x)");

        string operation = Console.ReadLine();
        return operation;
    }

    public async static Task<string> InvokeGetNextMoveFromGeminiAsync(string apiKey, string gamestate = "E|X|O|X|E|E|O|E|E")
    {
        string model = "gemini-3.5-flash-lite";
        string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-3.5-flash-lite:generateContent?key={apiKey}";

        var body = new
        {
            contents = new[]
            {
            new
            {
                parts = new[]
                {
                    new { text = "Write a one-sentence bedtime story about a unicorn." }
                }
            }
        }
        };

        using var http = new HttpClient();
        http.DefaultRequestHeaders.Add("x-goog-api-key", apiKey);

        var json = JObject.FromObject(body).ToString();
        using var content = new StringContent(json, Encoding.UTF8, "application/json");

        var response = await http.PostAsync(url, content);
        var responseText = await response.Content.ReadAsStringAsync();

        Console.WriteLine($"Status: {(int)response.StatusCode}");
        Console.WriteLine(responseText);
        return responseText;
    }

    public static string InvokeGetNextMoveFromCopilotAsync(
           string gamestate = "E|X|O|X|E|E|O|E|E")
    {
        string apiKey = "";
        string endpoint = "https://ai-300068437.openai.azure.com/openai/v1";


        var requestBody = new
        {
            messages = new[]
            {
                new { role = "system", content = "You are a helpful assistant returns the next move for a tic tac toe board." },
                new { role = "user", content = $"Return the next tic tac toe move and new board : {gamestate}" }
            }
        };

        using var httpClient = new HttpClient();
        httpClient.DefaultRequestHeaders.Add("api-key", apiKey);

        var jsonBody = JObject.FromObject(requestBody).ToString();
        var content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        var response = httpClient.PostAsync(endpoint, content);
        var responseString = response.Result.Content.ReadAsStringAsync();
        var jsonResponse = JObject.Parse(responseString.Result);

        string? summary = jsonResponse["choices"]?[0]?["message"]?["content"]?.ToString();
        Console.WriteLine("New: " + summary);

        requestBody = new
        {
            messages = new[]
            {
                new { role = "system", content = "You are a helpful assistant returns the next move for a tic tac toe board." },
                new { role = "user", content = $"draw this tic tac toe board in Ascii : {gamestate}" }
            }
        };
        httpClient.DefaultRequestHeaders.Add("api-key", apiKey);

        jsonBody = JObject.FromObject(requestBody).ToString();
        content = new StringContent(jsonBody, Encoding.UTF8, "application/json");

        response = httpClient.PostAsync(endpoint, content);
        responseString = response.Result.Content.ReadAsStringAsync();
        jsonResponse = JObject.Parse(responseString.Result);
        summary = jsonResponse["choices"]?[0]?["message"]?["content"]?.ToString();
        return summary + " for " + gamestate;
    }
    private static bool isMyTurn = false;
    private static async Task RunBattleshipTest(string hubAddress)
    {
        Console.WriteLine("\n--- Cannon Fodder: MAUI Mock Client ---");
        Console.WriteLine($"Connecting to {hubAddress}...");

        var hubConnection = new HubConnectionBuilder()
            .WithUrl(hubAddress)
            .WithAutomaticReconnect()
            .Build();

        // 1. Listen for Unity's attacks
        hubConnection.On<int, int>("ReceiveAttack", async (rowCoord, colCoord) =>
        {
            Console.WriteLine($"\n[INCOMING] Unity fired at Row {rowCoord}, Col {colCoord}!");

            // Create a 50/50 chance of a hit or miss for testing
            bool isHit = new Random().Next(0, 2) == 1;

            Console.WriteLine($">> Sending {(isHit ? "DIRECT HIT" : "MISS")} back to Unity...");
            await hubConnection.InvokeAsync("SendAttackResult", "TEMP_GAME_ID_123", rowCoord, colCoord, isHit);

            // Unlock the turn
            isMyTurn = true;
            Console.WriteLine("\nIt is now your turn! Press ENTER to fire.");
        });

        // 2. Listen for the result of your own attacks against Unity
        hubConnection.On<int, int, bool>("AttackResult", (rowCoord, colCoord, isHit) =>
        {
            Console.WriteLine($"\n[RESULT] Your shot at Row {rowCoord}, Col {colCoord} was a {(isHit ? "HIT" : "MISS")}!");
        });

        try
        {
            await hubConnection.StartAsync();
            Console.WriteLine("Connected to CannonFodderHub successfully.");

            // Join the same hardcoded game Unity is using
            await hubConnection.InvokeAsync("JoinGame", "TEMP_GAME_ID_123");
            Console.WriteLine("Joined game: TEMP_GAME_ID_123");

            Console.WriteLine("\nPress ENTER to fire a random shot at Unity. Press ESC to return to menu.");

            while (true)
            {
                var key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Escape)
                {
                    await hubConnection.StopAsync();
                    break;
                }

                if (key.Key == ConsoleKey.Enter)
                {
                    // ENFORCE THE LOCK: Reject the input if Unity hasn't fired yet
                    if (!isMyTurn)
                    {
                        Console.WriteLine("\nNot your turn! Waiting for Unity to fire...");
                        continue;
                    }

                    int randRow = new Random().Next(0, 10);
                    int randCol = new Random().Next(0, 10);
                    Console.WriteLine($"\nFiring at Unity (Row {randRow}, Col {randCol})...");

                    await hubConnection.InvokeAsync("FireAttack", "TEMP_GAME_ID_123", randRow, randCol);

                    // LOCK THE TURN: You fired, now wait for Unity
                    isMyTurn = false;
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Battleship Test Error: {ex.Message}");
        }
    }
}