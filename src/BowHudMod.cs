using MelonLoader;

[assembly: MelonGame("Hinterland", "TheLongDark")]

namespace BowConditionHUD;

public sealed class BowHudMod : MelonMod
{
    private GameReader? game;
    private HudRenderer? renderer;
    private Options options;
    private Reading? current;
    private long nextPoll;
    private bool warned;
    private bool disabled;

    public override void OnInitializeMelon()
    {
        try
        {
            var prefs = MelonPreferences.CreateCategory("BowConditionHUD");
            options = new Options(
                prefs.CreateEntry("Scale", 1f).Value,
                prefs.CreateEntry("X", .9f).Value,
                prefs.CreateEntry("Y", .8f).Value,
                prefs.CreateEntry("Opacity", .9f).Value,
                prefs.CreateEntry("Language", "ru").Value).Validated();
        }
        catch (Exception ex) { Fail(ex, true); }
    }

    public override void OnSceneWasLoaded(int buildIndex, string sceneName) => Clear();
    public override void OnSceneWasUnloaded(int buildIndex, string sceneName) => Clear();

    private void Clear()
    {
        current = null;
        renderer?.Reset();
        nextPoll = Environment.TickCount64 + 250;
    }

    public override void OnLateUpdate()
    {
        long now = Environment.TickCount64;
        if (disabled || options.Opacity == 0 || now < nextPoll) return;
        try
        {
            game ??= new GameReader();
            current = game.Read();
            nextPoll = now + 50;
        }
        catch (Exception ex) { Fail(ex, game == null); }
    }

    public override void OnGUI()
    {
        if (current is not Reading reading || disabled) return;
        try
        {
            renderer ??= new HudRenderer();
            renderer.Draw(reading, options);
        }
        catch (Exception ex) { Fail(ex, renderer == null); }
    }

    private void Fail(Exception error, bool permanent)
    {
        Clear();
        disabled = permanent;
        nextPoll = Environment.TickCount64 + 2000;
        if (warned && !permanent) return;
        warned = true;
        string action = permanent ? "disabled until restart" : "hidden, retrying";
        LoggerInstance.Warning($"HUD {action}: {error.GetBaseException().Message}");
    }
}
