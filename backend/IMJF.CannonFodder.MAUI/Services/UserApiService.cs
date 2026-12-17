

using System.Net.Http;
using System.Net.Http.Json;
using IMJF.CannonFodder.MAUI.Models;
using IMJF.CannonFodder.MAUI.Models.Dtos;

namespace IMJF.CannonFodder.MAUI.Services
{
    public class UserApiService
    {
        private readonly HttpClient client;

        private const string BaseUrl = "https://localhost:7175/api/User/";

        public UserApiService()
        {
            client = new HttpClient();
        }

        public async Task<HttpResponseMessage> RegisterAsync(AuthenticateRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                BaseUrl + "register", request);

            return response;
        }

        public async Task<UserDto?> LoginAsync(LoginRequest request)
        {
            HttpResponseMessage response = await client.PostAsJsonAsync(
                BaseUrl + "authenticate", request);

            response.EnsureSuccessStatusCode();

            return await response.Content.ReadFromJsonAsync<UserDto>();
        }
    }
}
