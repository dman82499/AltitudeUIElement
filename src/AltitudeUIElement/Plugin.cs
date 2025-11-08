using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using System.Linq;
using System.Reflection;
using TMPro;
using UnityEngine;

namespace AltitudeUIElement;

// This BepInAutoPlugin attribute comes from the Hamunii.BepInEx.AutoPlugin
// NuGet package, and it will generate the BepInPlugin attribute for you!
// For more info, see https://github.com/Hamunii/BepInEx.AutoPlugin
[BepInAutoPlugin]
public partial class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log { get; private set; } = null!;
    private readonly Harmony _harmony = new(Id);

    private void Awake()
    {
        // BepInEx gives us a logger which we can use to log information.
        // See https://lethal.wiki/dev/fundamentals/logging
        Log = Logger;

        // BepInEx also gives us a config file for easy configuration.
        // See https://lethal.wiki/dev/intermediate/custom-configs

        // We can apply our hooks here.
        // See https://lethal.wiki/dev/fundamentals/patching-code

        // Log our awake here so we can see it in LogOutput.log file
        Log.LogInfo($"Plugin {Name} is loaded!");
        Log.LogInfo("patching with harmony, 2.1");
        _harmony.PatchAll(Assembly.GetExecutingAssembly());
    }

    
    
}


//namespace AltitudeUIElement.Patches;
//{

[HarmonyPatch]
internal class UIPatch
{

    public static GameObject AltitudeText;
    public static TextMeshProUGUI TextComponent;
    public static GUIManager InstanceRef;

    // We use Attributes to tell Harmony which class' method we are targeting
    [HarmonyPatch(typeof(GUIManager), nameof(GUIManager.Start))]
    // We also specify that our patch method will run after the original method
    [HarmonyPostfix]
    private static void InsertUI(GUIManager __instance)
    {
        Plugin.Log.LogInfo("executing text asset setup...");
        AltitudeText = new GameObject("DynamicAltitudeText");
        TextComponent = AltitudeText.AddComponent<TextMeshProUGUI>();

        Plugin.Log.LogInfo("Trying to Set Font for Altitude Text...");
        TextComponent.font = Resources.FindObjectsOfTypeAll<TMP_FontAsset>().FirstOrDefault(f => f.name == "DarumaDropOne-Regular SDF");

        // Parent to the HUD.
        AltitudeText.transform.SetParent(__instance.hudCanvas.transform, false);
        InstanceRef = __instance;
     
        // Set the position to the top corner.
        RectTransform TextPos = AltitudeText.GetComponent<RectTransform>();
        TextPos.anchoredPosition = new Vector2(-160, -90);
        TextPos.pivot = new Vector2(0.5f, 0.5f);
        TextPos.anchorMax = new Vector2(1, 1);
        TextPos.anchorMin = new Vector2(1, 1);
        Plugin.Log.LogInfo("done setting location!...");

    }



    [HarmonyPatch(typeof(CharacterStats), nameof(CharacterStats.Update))]
    [HarmonyPostfix]
    private static void GetHeight(CharacterStats __instance) 
    {
        float height = __instance.heightInMeters;
        if (TextComponent != null)
        {
            string heightStr = ""; //"Altitude: ";
            heightStr += height.ToString("N0");
            heightStr += "m";
            TextComponent.SetText(heightStr);
        }
    }
    



}



//}

