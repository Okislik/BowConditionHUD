using System.Reflection;
using static BowConditionHUD.Bindings;

namespace BowConditionHUD;

internal sealed class HudRenderer
{
    private readonly PropertyInfo current;
    private readonly PropertyInfo eventType;
    private readonly object repaint;
    private readonly PropertyInfo width;
    private readonly PropertyInfo height;
    private readonly PropertyInfo white;
    private readonly PropertyInfo tint;
    private readonly PropertyInfo skin;
    private readonly PropertyInfo labelStyle;
    private readonly PropertyInfo fontSize;
    private readonly PropertyInfo alignment;
    private readonly MethodInfo label;
    private readonly MethodInfo texture;
    private readonly ConstructorInfo rect;
    private readonly ConstructorInfo color;
    private readonly ConstructorInfo copyStyle;

    public HudRenderer() : this(Bindings.Resolve) { }

    internal HudRenderer(Func<string, string, Type> resolve)
    {
        Type Core(string name) => resolve("UnityEngine." + name, "UnityEngine.CoreModule");
        Type Gui(string name) => resolve("UnityEngine." + name, "UnityEngine.IMGUIModule");

        current = Property(Gui("Event"), "current");
        eventType = Property(Gui("Event"), "type");
        repaint = Enum.Parse(Gui("EventType"), "Repaint");
        width = Property(Core("Screen"), "width");
        height = Property(Core("Screen"), "height");
        white = Property(Core("Texture2D"), "whiteTexture");
        tint = Property(Gui("GUI"), "color");
        skin = Property(Gui("GUI"), "skin");
        labelStyle = Property(Gui("GUISkin"), "label");
        fontSize = Property(Gui("GUIStyle"), "fontSize");
        alignment = Property(Gui("GUIStyle"), "alignment");
        label = Method(Gui("GUI"), "Label", Core("Rect"), typeof(string), Gui("GUIStyle"));
        texture = Method(Gui("GUI"), "DrawTexture", Core("Rect"), Core("Texture"));
        rect = FourFloats(Core("Rect"));
        color = FourFloats(Core("Color"));
        copyStyle = Gui("GUIStyle").GetConstructor(new[] { Gui("GUIStyle") })
            ?? throw new MissingMethodException("GUIStyle copy constructor");
    }

    private object? style, textBox, shadowBox, track, fill, foreground, background, shadow;
    private string? caption;
    private (int Width, int Height, Reading Value, Options Settings)? cached;

    private static ConstructorInfo FourFloats(Type type) =>
        type.GetConstructor(new[] { typeof(float), typeof(float), typeof(float), typeof(float) })
        ?? throw new MissingMethodException(type.FullName, ".ctor(float,float,float,float)");

    public void Reset()
    {
        cached = null;
        style = null;
    }

    public void Draw(Reading reading, Options settings)
    {
        var evt = current.GetValue(null);
        if (evt == null || !repaint.Equals(eventType.GetValue(evt))) return;
        int w = (int)width.GetValue(null)!, h = (int)height.GetValue(null)!;
        var pixel = white.GetValue(null);
        if (w <= 0 || h <= 0 || pixel == null) return;
        if (cached != (w, h, reading, settings))
        {
            Layout(w, h, reading, settings);
            cached = (w, h, reading, settings);
        }

        var previous = tint.GetValue(null);
        try
        {
            tint.SetValue(null, shadow);
            label.Invoke(null, new[] { shadowBox, caption, style });
            tint.SetValue(null, background);
            texture.Invoke(null, new[] { track, pixel });
            tint.SetValue(null, foreground);
            label.Invoke(null, new[] { textBox, caption, style });
            if (reading.Fraction > 0) texture.Invoke(null, new[] { fill, pixel });
        }
        finally { tint.SetValue(null, previous); }
    }

    private void Layout(int w, int h, Reading reading, Options settings)
    {
        float s = Math.Min(Math.Min(w / 150f, h / 38f),
            settings.Scale * Math.Max(.7f, Math.Min(w / 1920f, h / 1080f)));
        float x = MathF.Round((w - 150 * s) * settings.X);
        float y = MathF.Round((h - 38 * s) * settings.Y);
        object Box(float dx, float dy, float length, float size) =>
            rect.Invoke(new object[] { x + dx * s, y + dy * s, length * s, Math.Max(1f, size * s) });
        object Ink(float r, float g, float b, float alpha = 1) =>
            color.Invoke(new object[] { r, g, b, alpha * settings.Opacity });

        style ??= copyStyle.Invoke(new[] { labelStyle.GetValue(skin.GetValue(null)) });
        fontSize.SetValue(style, Math.Max(1, (int)MathF.Round(21 * s)));
        alignment.SetValue(style, Enum.Parse(alignment.PropertyType, "MiddleCenter"));
        caption = reading.Label(settings.Language);
        textBox = Box(0, 0, 150, 32);
        shadowBox = Box(1, 1, 150, 32);
        track = Box(9, 33, 132, 3);
        fill = Box(9, 33, 132 * reading.Fraction, 3);
        shadow = Ink(0, 0, 0, .85f);
        background = Ink(.04f, .05f, .06f, .7f);
        foreground = reading.Color switch
        {
            Band.Green => Ink(.53f, .88f, .53f),
            Band.Yellow => Ink(1f, .82f, .3f),
            _ => Ink(1f, .32f, .26f)
        };
    }
}
