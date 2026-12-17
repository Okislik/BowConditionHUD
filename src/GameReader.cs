using static BowConditionHUD.Bindings;

namespace BowConditionHUD;

internal sealed class GameReader
{
    private readonly Func<object?, object?> mainMenu, loading, paused, options, radial, hudVisible,
        getHud, nonRadialOverlay, getPlayer, heldItem, bowComponent, condition;
    private readonly Func<object?, object?>? overlay;
    private readonly Func<object?, bool> alive;

    public GameReader() : this(name => Resolve("Il2Cpp." + name, "Assembly-CSharp"),
        Resolve("UnityEngine.Object", "UnityEngine.CoreModule")) { }

    internal GameReader(Func<string, Type> game, Type unityObject)
    {
        var manager = game("GameManager");
        var ui = game("InterfaceManager");
        var hud = game("Panel_HUD");
        var exists = Method(unityObject, "op_Implicit", unityObject);
        alive = obj => obj != null && (bool)exists.Invoke(null, new[] { obj })!;

        mainMenu = Call(manager, "IsMainMenuActive");
        loading = Call(ui, "IsPanelLoadingEnabledOrLoading");
        paused = Call(ui, "IsPanelEnabled", game("Panel_PauseMenu"));
        options = Call(ui, "IsPanelEnabled", game("Panel_OptionsMenu"));
        radial = Call(ui, "IsPanelEnabled", game("Panel_ActionsRadial"));
        hudVisible = Call(ui, "IsPanelEnabled", hud);
        getHud = Call(ui, "GetPanel", hud);
        nonRadialOverlay = Call(hud, "IsNonRadialOverlayActive");
        if (ui.GetMember("s_IsOverlayActive").Length != 0)
            overlay = Getter(ui, "s_IsOverlayActive", out _);

        getPlayer = Call(manager, "GetPlayerManagerComponent");
        heldItem = Getter(game("PlayerManager"), "m_ItemInHands", out var gear);
        bowComponent = Getter(gear, "m_BowItem", out _);
        condition = Call(gear, "GetNormalizedCondition");
    }

    public Reading? Read()
    {
        if (mainMenu(null) is not false || loading(null) is not false ||
            paused(null) is not false || options(null) is not false || radial(null) is not false ||
            overlay?.Invoke(null) is true || hudVisible(null) is not true) return null;

        var hud = getHud(null);
        if (!alive(hud) || nonRadialOverlay(hud) is not false) return null;
        var player = getPlayer(null);
        if (!alive(player)) return null;
        var item = heldItem(player);
        if (!alive(item) || !alive(bowComponent(item))) return null;

        return Reading.FromGame((float)condition(item)!);
    }
}
