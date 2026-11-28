using System;
using System.IO;
using System.Reflection;
using System.Runtime.InteropServices;
using MonoMod.RuntimeDetour;
using UnityEngine;
using Newtonsoft.Json.Linq;

using BepInEx;
using BepInEx.Logging;
using HarmonyLib;

// Use the below namespaces if you want to use CUCoreLib features. You can remove them if you don't need them.
using CUCoreLib.ContentReload;
using CUCoreLib.Data;
using CUCoreLib.Helpers;
using CUCoreLib.Registries;
using CUCoreLib.Saving;


namespace ModNamespace
{
    [BepInPlugin(com.Cyberfur.Cyberfur's QOL, Cyberfur's QOL, 0.0.1)]
    [BepInDependency("net.cucorelib", BepInDependency.DependencyFlags.HardDependency)] 
    public class Plugin : BaseUnityPlugin
    {
        public const string ModGUID = "com.Cyberfur.Cyberfur's QOL";
        public const string ModName = "Cyberfur's QOL"; // To change .dll name, change the name in vars.targets
        public const string ModVersion = "1.0.0";

        internal static new ManualLogSource Logger;
        private readonly Harmony _harmony = new(ModGUID);
        public static Plugin Instance { get; private set; } = null!;

        public void Awake()
        {
            Logger = base.Logger;
            Instance = this;

            _harmony.PatchAll();
            Logger.LogInfo($"Plugin {ModName} is loaded!");

            DoStuff();
        }

        private void DoStuff()
        {
         
        RecipeRegistry.Register(new Recipe
{
    INT = 0,
    category = Recipes.RecipeCategory.Materials,
    result = new RecipeResult { id = "lumalgae", isLiquid = true, resultCondition = 10f },
    items = new List<RecipeItem>
    {
        new RecipeItem(10f) { specificId = "water", isLiquid = true },
        new RecipeItem(0.1f) { specificId = "lumalgae", isLiquid = true, destroyItem = false }
    }
});
        }
    }
}
