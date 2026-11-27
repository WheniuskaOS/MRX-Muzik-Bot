using Discord;
using Discord.WebSocket;
using Discord.Commands;
using Microsoft.Extensions.DependencyInjection;
using Victoria; //Victoria'nın doğru namespace'i

public class Program
{
    private DiscordSocketClient _client = null!;
    private IServiceProvider _services = null!;

    public static Task Main(string[] args) => new Program().MainAsync();

    public async Task MainAsync()
    {
        // 1. Servisleri yapılandırıyoruz
        _services = ConfigureServices();

        _client = _services.GetRequiredService<DiscordSocketClient>();

        // Log mesajlarını konsola yazdır
        _client.Log += Log;
        _services.GetRequiredService<CommandService>().Log += Log;

        // 2. Token ile giriş yap (LÜTFEN TOKENI YENİLEYİP BURAYA YAZ)
        var token = "BURAYA_TOKEN_GELECEK";

        await _client.LoginAsync(TokenType.Bot, token);
        await _client.StartAsync();

        // 3. Bot hazır olduğunda komutları ve Lavalink'i başlat
        _client.Ready += async () =>
        {
            // Komut sistemini başlat
            await _services.GetRequiredService<CommandHandler>().InitializeAsync();

            // Lavalink (Victoria) bağlantısını kur
            var node = _services.GetRequiredService<LavaNode>();

            // Victoria v7'de ConnectAsync genellikle parametre istemez veya
            // uygulama hazır olduğunda çağrılır.
            if (!node.IsConnected)
            {
                await node.ConnectAsync();
            }

            Console.WriteLine("Bot ve Lavalink Motoru Bağlandı!");
        };

        await Task.Delay(-1);
    }

    private IServiceProvider ConfigureServices()
    {
        var services = new ServiceCollection();

        // 1. Discord İstemcisi
        services.AddSingleton(new DiscordSocketClient(new DiscordSocketConfig
        {
            GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent,
            LogLevel = LogSeverity.Info
        }));

        // 2. Komut Servisleri
        services.AddSingleton<CommandService>();
        services.AddSingleton<CommandHandler>();

        // 3. Victoria v7 için Gerekli yan servisler
        services.AddLavaNode(); // Victoria'nın kendi iç servislerini kaydeder
        services.AddHttpClient(); // Victoria v7 internete çıkmak için buna muhtaçtır

        // BURASI KRİTİK: Eğer yukarıdaki AddLavaNode, LavaNode'u otomatik kaydetmiyorsa manuel ekliyoruz
        services.AddSingleton<LavaNode>();

        return services.BuildServiceProvider();
    }

    private Task Log(LogMessage msg)
    {
        Console.WriteLine(msg.ToString());
        return Task.CompletedTask;
    }
}