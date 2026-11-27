using System.Reflection;
using Discord.Commands;
using Discord.WebSocket;
using Microsoft.Extensions.DependencyInjection;

public class CommandHandler
{
    private readonly DiscordSocketClient _client = null!;
    private readonly CommandService _commands = null!;
    private readonly IServiceProvider _services = null!;

    public CommandHandler(DiscordSocketClient client, CommandService commands, IServiceProvider services)
    {
        _client = client;
        _commands = commands;
        _services = services;
    }

    public async Task InitializeAsync()
    {
        // Mevcut projedeki tüm komut modüllerini (MusicModule gibi) otomatik yükler
        await _commands.AddModulesAsync(Assembly.GetEntryAssembly(), _services);

        // Mesaj geldiğinde tetiklenecek olay
        _client.MessageReceived += HandleCommandAsync;
    }

    private async Task HandleCommandAsync(SocketMessage arg)
    {
        if (arg is not SocketUserMessage message || message.Author.IsBot) return;

        int argPos = 0;
        // Komutların ! simgesiyle başladığını kontrol eder
        if (message.HasCharPrefix('!', ref argPos))
        {
            var context = new SocketCommandContext(_client, message);
            await _commands.ExecuteAsync(context, argPos, _services);
        }
    }
}