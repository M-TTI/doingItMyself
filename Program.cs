using Microsoft.Extensions.Configuration;
using RestSharp;
using RestSharp.Authenticators;
using RestSharp.Authenticators.OAuth2;

namespace doingItMyself;

public class Program
{
    public static async Task Main()
    {
        var config = new ConfigurationBuilder()
            .AddUserSecrets<Program>()
            .AddEnvironmentVariables()
            .Build();

        var token = config["Bot:DiscordApiKey"]
            ?? throw new InvalidOperationException("API Key missing");
        
        var client = new RestClient(new RestClientOptions("https://discord.com/api/v10/")
        {
            Authenticator = new OAuth2AuthorizationRequestHeaderAuthenticator(token, "Bot"),
            UserAgent = "testbot (test, 1.0)"
        });

        var request = new RestRequest("guilds");

        try
        {
            var response = await client.PostAsync(request);
            Console.WriteLine($"{client.Options.BaseUrl}{request.Resource}: {response.Content}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error for {client.Options.BaseUrl}{request.Resource}: {ex.Message}");
        }
    }
}