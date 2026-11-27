using Discord;
using Discord.Commands;
using Victoria;
using System.Linq;
using System.Threading.Tasks;

public class MusicModule : ModuleBase<SocketCommandContext>
{
    // Daha basit ve garantili LavaNode tanımı
    private readonly LavaNode _lavaNode;

    public MusicModule(LavaNode lavaNode)
    {
        _lavaNode = lavaNode;
    }

    [Command("play")]
    public async Task PlayAsync([Remainder] string searchQuery)
    {
        if (Context.User is not IVoiceState voiceState || voiceState.VoiceChannel == null)
        {
            await ReplyAsync("Önce bir ses kanalına girmelisin!");
            return;
        }

        // HasPlayer ve JoinAsync kullanımı (Eski ama kararlı sürüm formatı)
        if (!_lavaNode.HasPlayer(Context.Guild))
        {
            await _lavaNode.JoinAsync(voiceState.VoiceChannel, Context.Channel as ITextChannel);
        }

        var player = _lavaNode.GetPlayer(Context.Guild);
        
        // Arama işlemi
        var searchResponse = await _lavaNode.SearchAsync(searchQuery);

        if (searchResponse.LoadStatus == LoadStatus.NoMatches)
        {
            await ReplyAsync($"Sonuç bulunamadı: **{searchQuery}**");
            return;
        }

        var track = searchResponse.Tracks.FirstOrDefault();

        // Çalma veya Sıraya ekleme
        if (player.PlayerState == PlayerState.Playing || player.PlayerState == PlayerState.Paused)
        {
            player.Queue.Enqueue(track);
            await ReplyAsync($"Sıraya eklendi: **{track.Title}**");
        }
        else
        {
            await player.PlayAsync(track);
            await ReplyAsync($"Şimdi oynatılıyor: **{track.Title}**");
        }
    }

    [Command("skip")]
    public async Task SkipAsync()
    {
        var player = _lavaNode.GetPlayer(Context.Guild);
        if (player == null || player.Queue.Count == 0)
        {
            await ReplyAsync("Sırada atlanacak şarkı yok.");
            return;
        }

        await player.SkipAsync();
        await ReplyAsync("Şarkı atlandı.");
    }

    [Command("leave")]
    public async Task LeaveAsync()
    {
        if (!_lavaNode.HasPlayer(Context.Guild)) return;
        
        await _lavaNode.LeaveAsync(_lavaNode.GetPlayer(Context.Guild).VoiceChannel);
        await ReplyAsync("Görüşürüz!");
    }
}