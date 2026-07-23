using System.Collections;
using HarmonyLib;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Marioalexsan.ScavgameLocaleAdditions;

[HarmonyPatch(typeof(ConsoleScript), nameof(ConsoleScript.RegisterAllCommands))]
static class Commands
{
    public static void Postfix()
    {
        ConsoleScript.Commands.Add(new Command(
            "testlimbtext", 
            "Makes the character talk using the given text key about a random limb", 
            (args) =>
            {
                ConsoleScript.instance.CheckForWorld();
                ConsoleScript.instance.CheckArgumentCount(args, 1);

                ScavgameLocaleAdditions.TestLimb(args[1]);
            }, new Dictionary<int, List<string>>())
        );
    }
}

public class ScavgameLocaleAdditions : MonoBehaviour
{
    public const string GUID = "Marioalexsan.ScavgameLocaleAdditions";
    public const string NAME = "ScavgameLocaleAdditions";
    public const string VERSION = "0.0.1";

    private static readonly Harmony _harmony = new Harmony(GUID);

    private void Awake()
    {
        _harmony.PatchAll();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode loadMode)
    {
        StartCoroutine(ReplaceGameLogo(scene.name));
    }

    internal static void LoadLastStandReplacements(PlayerCamera camera)
    {
        foreach (var res in LastStandResources)
            Destroy(res);
        
        LastStandResources.Clear();
        
        var lastStandPanel = camera.lastStandPanel?.GetComponent<Image>();

        if (lastStandPanel == null)
        {
            BepInExPlugin.Logger.LogError("Couldn't find image component for last stand panel!");
            return;
        }

        for (int i = 0; i < camera.lastStandImages.Length; i++)
        {
            var replacement = Utils.LoadImageReplacement($"laststand{i + 1}", camera.lastStandImages[i]);

            if (replacement != null)
            {
                camera.lastStandImages[i] = replacement;
                LastStandResources.Add(replacement);
                LastStandResources.Add(replacement.texture);
            }
        }
    }

    internal static IEnumerator ReplaceGameLogo(string sceneName)
    {
        yield return null;
        
        var logo = GameObject.Find("Logo");

        if (logo == null)
        {
            if (sceneName == "PreGen")
                BepInExPlugin.Logger.LogWarning("Couldn't find Logo GameObject in main menu!");
            
            yield break;
        }

        var image = logo.GetComponentInChildren<Image>();

        if (OriginalLogo == null)
            OriginalLogo = image.sprite;
        
        foreach (var res in LogoResources)
            Destroy(res);
        
        LogoResources.Clear();
        
        var replacement = Utils.LoadImageReplacement($"logonew", OriginalLogo);

        if (replacement == null)
        {
            image.sprite = OriginalLogo;
        }
        else
        {
            image.sprite = replacement;
            LogoResources.Add(replacement);
            LogoResources.Add(replacement.texture);
        }
    }

    // ReSharper disable once UnusedMember.Local
    internal static void TestLimb(string key)
    {
        var body = UnityEngine.Object.FindObjectOfType<Body>();
        var talker = body.GetComponentInChildren<Talker>();

        if (talker)
        {
            var limbs = body.GetComponentsInChildren<Limb>();
            var limb = limbs[UnityEngine.Random.RandomRangeInt(0, limbs.Length)];
            Utils.SetLimb(limb);
            talker.Talk(Locale.GetCharacter(key), limb, true);
            Utils.SetLimb(null);
        }
    }
    
    private static Sprite? OriginalLogo;
    private static List<UnityEngine.Object> LastStandResources = [];
    private static List<UnityEngine.Object> LogoResources = [];
}