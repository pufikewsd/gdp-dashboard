using System;
using System.Collections.Generic;
using Exiled.API.Features;
using MEC;
using Player = Exiled.API.Features.Player;

namespace ScpSl.PlayerInfoHint;

public sealed class PlayerInfoHintPlugin : Plugin<Config>
{
    private CoroutineHandle _hintCoroutine;
    private DateTimeOffset? _roundStartUtc;

    public override string Name => "PlayerInfoHint";
    public override string Prefix => "player_info_hint";
    public override string Author => "Cursor-AI";
    public override Version Version => new(1, 0, 0);
    public override Version RequiredExiledVersion => new(8, 0, 0);

    public override void OnEnabled()
    {
        Exiled.Events.Handlers.Server.RoundStarted += OnRoundStarted;
        Exiled.Events.Handlers.Server.WaitingForPlayers += OnWaitingForPlayers;

        // Start (or restart) the hint loop
        if (_hintCoroutine.IsRunning)
            Timing.KillCoroutines(_hintCoroutine);
        _hintCoroutine = Timing.RunCoroutine(HintLoop(), Segment.Update);

        base.OnEnabled();
    }

    public override void OnDisabled()
    {
        Exiled.Events.Handlers.Server.RoundStarted -= OnRoundStarted;
        Exiled.Events.Handlers.Server.WaitingForPlayers -= OnWaitingForPlayers;

        if (_hintCoroutine.IsRunning)
            Timing.KillCoroutines(_hintCoroutine);

        base.OnDisabled();
    }

    private void OnWaitingForPlayers()
    {
        _roundStartUtc = null;
    }

    private void OnRoundStarted()
    {
        _roundStartUtc = DateTimeOffset.UtcNow;
    }

    private IEnumerator<float> HintLoop()
    {
        while (true)
        {
            try
            {
                foreach (Player player in Player.List)
                {
                    if (player == null || !player.IsConnected) continue;

                    string hintText = RenderTemplate(player);
                    if (!string.IsNullOrEmpty(hintText))
                    {
                        player.ShowHint(hintText, Config.HintDurationSeconds);
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Debug($"PlayerInfoHint loop error: {ex}", Config.Debug);
            }

            yield return Timing.WaitForSeconds(Math.Max(0.1f, Config.UpdateIntervalSeconds));
        }
    }

    private string RenderTemplate(Player player)
    {
        string name = player.Nickname;
        string role = player.Role.Type.ToString();
        string elapsed = FormatElapsed();

        return Config.Template
            .Replace("{name}", name)
            .Replace("{role}", role)
            .Replace("{elapsed}", elapsed);
    }

    private string FormatElapsed()
    {
        if (_roundStartUtc is null)
            return "00:00";

        TimeSpan ts = DateTimeOffset.UtcNow - _roundStartUtc.Value;
        if (ts.TotalHours >= 1)
            return $"{(int)ts.TotalHours:00}:{ts.Minutes:00}:{ts.Seconds:00}";
        return $"{ts.Minutes:00}:{ts.Seconds:00}";
    }
}
