using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

// Inspect metadata only. Never load or execute files supplied for this check.
internal static class Compatibility
{
    internal static HashSet<string> Members(string file, string fullName)
    {
        using var stream = File.OpenRead(file);
        using var pe = new PEReader(stream);
        var metadata = pe.GetMetadataReader();
        foreach (var handle in metadata.TypeDefinitions)
        {
            var type = metadata.GetTypeDefinition(handle);
            if (metadata.GetString(type.Namespace) + "." + metadata.GetString(type.Name) != fullName)
                continue;
            var names = new HashSet<string>();
            foreach (var h in type.GetMethods()) names.Add(metadata.GetString(metadata.GetMethodDefinition(h).Name));
            foreach (var h in type.GetFields()) names.Add(metadata.GetString(metadata.GetFieldDefinition(h).Name));
            foreach (var h in type.GetProperties()) names.Add(metadata.GetString(metadata.GetPropertyDefinition(h).Name));
            return names;
        }
        throw new TypeLoadException(fullName);
    }

    internal static void Check(string directory)
    {
        int errors = 0;
        void Require(string assembly, string type, params string[] expected)
        {
            try
            {
                var names = Members(Path.Combine(directory, assembly + ".dll"), type);
                foreach (string member in expected.Where(name => !names.Contains(name)))
                {
                    Console.Error.WriteLine($"Missing {type}.{member}");
                    errors++;
                }
            }
            catch (Exception ex) when (ex is IOException or BadImageFormatException or TypeLoadException)
            {
                Console.Error.WriteLine($"{assembly} / {type}: {ex.Message}");
                errors++;
            }
        }

        const string game = "Assembly-CSharp", core = "UnityEngine.CoreModule", gui = "UnityEngine.IMGUIModule";
        Require(game, "Il2Cpp.GameManager", "GetPlayerManagerComponent", "IsMainMenuActive");
        Require(game, "Il2Cpp.InterfaceManager", "IsPanelLoadingEnabledOrLoading", "IsPanelEnabled", "GetPanel");
        Require(game, "Il2Cpp.Panel_HUD", "IsNonRadialOverlayActive");
        Require(game, "Il2Cpp.Panel_PauseMenu");
        Require(game, "Il2Cpp.Panel_OptionsMenu");
        Require(game, "Il2Cpp.Panel_ActionsRadial");
        Require(game, "Il2Cpp.PlayerManager", "m_ItemInHands");
        Require(game, "Il2Cpp.GearItem", "m_BowItem", "GetNormalizedCondition");
        Require(core, "UnityEngine.Object", "op_Implicit");
        Require(core, "UnityEngine.Screen", "width", "height");
        Require(core, "UnityEngine.Texture");
        Require(core, "UnityEngine.Texture2D", "whiteTexture");
        Require(core, "UnityEngine.Rect", ".ctor");
        Require(core, "UnityEngine.Color", ".ctor");
        Require(gui, "UnityEngine.GUI", "Label", "DrawTexture", "skin", "color");
        Require(gui, "UnityEngine.GUIStyle", ".ctor", "fontSize", "alignment");
        Require(gui, "UnityEngine.GUISkin", "label");
        Require(gui, "UnityEngine.Event", "current", "type");
        Require(gui, "UnityEngine.EventType", "Repaint");
        Console.WriteLine($"Metadata errors: {errors}. Signatures and runtime behavior require in-game testing.");
        Environment.ExitCode = errors == 0 ? 0 : 1;
    }
}
