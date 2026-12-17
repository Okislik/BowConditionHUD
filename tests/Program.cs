using BowConditionHUD;
using Fixtures;
using static Fixtures.InterfaceManager;

if (args.Length != 0)
{
    if (args.Length != 1) throw new ArgumentException("Expected a single path to Il2CppAssemblies");
    Compatibility.Check(args[0]);
    return;
}

int count = 0;
void Check(bool ok, string description)
{
    if (!ok) throw new Exception(description);
    count++;
}

for (int p = 0; p <= 100; p++)
    Check(new Reading(p / 100f).Percent == p, $"whole percent {p}");

Check(Compatibility.Members(typeof(Gear).Assembly.Location, "Fixtures.Gear")
    .IsSupersetOf(new[] { "Value", "m_BowItem", "GetNormalizedCondition" }), "metadata reader");

foreach (var (value, band, percent) in new[] {
    (0f, Band.Red, 0), (.2999f, Band.Red, 29), (.30f, Band.Yellow, 30),
    (.53f, Band.Yellow, 53), (.6999f, Band.Yellow, 69), (.70f, Band.Green, 70), (1f, Band.Green, 100)
})
{
    var reading = Reading.FromGame(value);
    Check(reading?.Color == band && reading?.Percent == percent, $"boundary {value}");
}
foreach (var invalid in new[] { float.NaN, float.PositiveInfinity, -.01f, 1.01f })
    Check(Reading.FromGame(invalid) == null, $"reject {invalid}");

Check(new Options(float.NaN, -1, 5, 2, "xx").Validated() == new Options(1, 0, 1, 1, "en"), "limits");
var settings = new Options(1, 1, 1, .6f, "RU").Validated();
Check(new Reading(.5f).Label("en") == "BOW  50%", "English");

Type Fixture(string name) => typeof(Gear).Assembly.GetType("Fixtures." + name, true)!;
var game = new GameReader(Fixture, typeof(UnityObject));
Check(game.Read() == null, "no HUD");
Enabled.Add(typeof(Panel_HUD));
Hud = new();
Check(game.Read() == null, "no player");
var player = GameManager.Player = new();
Check(game.Read() == null, "empty hands");
var item = player.m_ItemInHands = new() { Value = .82f };
Check(game.Read() == null, "other item");
item.m_BowItem = new();
Check(game.Read()?.Fraction == .82f, "equip");
item.Value = .77f;
Check(game.Read()?.Fraction == .77f, "condition change");
foreach (var panel in new[] { typeof(Panel_PauseMenu), typeof(Panel_OptionsMenu), typeof(Panel_ActionsRadial) })
{
    Enabled.Add(panel);
    Check(game.Read() == null, panel.Name);
    Enabled.Remove(panel);
}
foreach (Action<bool> toggle in new Action<bool>[] {
    x => GameManager.Main = x, x => Loading = x, x => s_IsOverlayActive = x,
    x => Hud.Overlay = x, x => Hud.Destroyed = x, x => player.Destroyed = x,
    x => item.Destroyed = x, x => item.m_BowItem.Destroyed = x })
{
    toggle(true);
    Check(game.Read() == null, "hidden");
    toggle(false);
    Check(game.Read()?.Fraction == .77f, "recovery");
}
player.m_ItemInHands = new() { m_BowItem = new(), Value = .25f };
Check(game.Read()?.Fraction == .25f, "second bow");
player.m_ItemInHands = null;
Check(game.Read() == null, "put away");

var gui = new HudRenderer((name, _) => Fixture(name.Split('.')[1]));
var previous = GUI.color = new(1, 1, 1, .4f);
gui.Draw(new(.5f), settings);
Check(GUI.Text == null, "ignore layout");
Event.current.type = EventType.Repaint;
gui.Draw(new(.5f), settings);
Check(GUI.Text == "ЛУК  50%" && GUI.color == previous, "caption and GUI state");
Check(GUI.Bars.Count == 2 && GUI.Bars[1].Area.Width * 2 == GUI.Bars[0].Area.Width, "bar");
Check(GUI.Bars[1].Ink.Alpha == .6f && GUI.Bars[1].Ink.G > .8f, "tint");
Screen.width = 800;
gui.Draw(new(0), settings);
Check(GUI.Bars.Count == 3 && GUI.Bars.Last().Area.X < 800, "resize and zero");
GUI.Fail = true;
try { gui.Draw(new(.1f), settings); throw new Exception("expected draw error"); }
catch (System.Reflection.TargetInvocationException) { Check(GUI.color == previous, "restore after failure"); }
gui.Reset();
GUI.Fail = false;
gui.Draw(new(1), settings);
Check(GUI.Text == "ЛУК  100%", "new scene");
Console.WriteLine($"{count} checks passed");
