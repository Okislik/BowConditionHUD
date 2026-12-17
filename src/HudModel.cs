namespace BowConditionHUD;

internal enum Band { Red, Yellow, Green }

internal readonly record struct Options(float Scale, float X, float Y, float Opacity, string Language)
{
    public Options Validated() => new(
        Limit(Scale, .5f, 3, 1), Limit(X, 0, 1, .9f), Limit(Y, 0, 1, .8f),
        Limit(Opacity, 0, 1, .9f), string.Equals(Language, "ru", StringComparison.OrdinalIgnoreCase) ? "ru" : "en");

    private static float Limit(float value, float min, float max, float fallback) =>
        float.IsFinite(value) ? Math.Clamp(value, min, max) : fallback;
}

internal readonly record struct Reading(float Fraction)
{
    public Band Color => Fraction >= .7f ? Band.Green : Fraction >= .3f ? Band.Yellow : Band.Red;

    // Truncate for display so 69.9% never appears as a yellow 70%.
    public int Percent
    {
        get
        {
            float scaled = Fraction * 100f;
            int nearest = (int)MathF.Round(scaled);
            return Fraction == nearest / 100f ? nearest : (int)scaled;
        }
    }

    public string Label(string language) => $"{(language == "ru" ? "ЛУК" : "BOW")}  {Percent}%";

    public static Reading? FromGame(float value) =>
        value is >= 0 and <= 1 ? new Reading(value) : null;
}
