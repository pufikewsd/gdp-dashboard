using Exiled.API.Interfaces;

namespace ScpSl.PlayerInfoHint;

public sealed class Config : IConfig
{
    public bool IsEnabled { get; set; } = true;

    public bool Debug { get; set; } = false;

    public float UpdateIntervalSeconds { get; set; } = 1.0f;

    public float HintDurationSeconds { get; set; } = 1.2f;

    public string Template { get; set; } = "<size=24><b>{name}</b> | {role} | {elapsed}</size>";
}
