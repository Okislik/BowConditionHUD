// Synthetic contracts for testing the reader and renderer without an installation.
namespace Fixtures;

public class UnityObject
{
    public bool Destroyed;
    public static implicit operator bool(UnityObject? value) => value is { Destroyed: false };
}

public class Gear : UnityObject
{
    public UnityObject? m_BowItem { get; set; }
    public float Value;
    public float GetNormalizedCondition() => Value;
}

public class PlayerManager : UnityObject { public Gear? m_ItemInHands; }
public static class GameManager
{
    public static PlayerManager? Player;
    public static bool Main;
    public static bool IsMainMenuActive() => Main;
    public static PlayerManager? GetPlayerManagerComponent() => Player;
}

public class Panel_PauseMenu { }
public class Panel_ActionsRadial { }
public class Panel_OptionsMenu { }
public class Panel_HUD : UnityObject
{
    public bool Overlay;
    public bool IsNonRadialOverlayActive() => Overlay;
}

public static class InterfaceManager
{
    public static bool Loading, s_IsOverlayActive;
    public static Panel_HUD? Hud;
    public static HashSet<Type> Enabled = new();
    public static bool IsPanelLoadingEnabledOrLoading() => Loading;
    public static bool IsPanelEnabled<T>() => Enabled.Contains(typeof(T));
    public static T? GetPanel<T>(bool unused = false) where T : class => Hud as T;
}

public enum EventType { Layout, Repaint }
public class Event
{
    public static Event current { get; } = new();
    public EventType type { get; set; }
}
public static class Screen
{
    public static int width { get; set; } = 1920;
    public static int height => 1080;
}
public class Texture { }
public class Texture2D : Texture { public static Texture2D whiteTexture { get; } = new(); }
public readonly record struct Rect(float X, float Y, float Width, float Height);
public readonly record struct Color(float R, float G, float B, float Alpha);
public enum Anchor { MiddleCenter }
public class GUIStyle
{
    public GUIStyle(GUIStyle? other) { }
    public int fontSize { get; set; }
    public Anchor alignment { get; set; }
}
public class GUISkin { public GUIStyle label { get; } = new(null); }
public static class GUI
{
    public static Color color { get; set; }
    public static GUISkin skin { get; } = new();
    public static string? Text;
    public static bool Fail;
    public static List<(Rect Area, Color Ink)> Bars = new();
    public static void Label(Rect area, string value, GUIStyle style)
    {
        if (Fail) throw new InvalidOperationException();
        Text = value;
    }
    public static void DrawTexture(Rect area, Texture texture) => Bars.Add((area, color));
}
