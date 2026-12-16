using BanditReloadedReloaded.Modules;
using BepInEx;
using R2API;
using R2API.Utils;
using RoR2;
using UnityEngine;
//big guppy todos: add cut mastery skin from reloaded
//medium guppy todos: forced's IDRS, scepter support when that gets recompiled
//little guppy todos: set up logbook lore(if i decide to?), add survariants compat
namespace BanditReloadedReloaded
{

    [BepInDependency(R2API.R2API.PluginGUID)]
    [BepInDependency(R2API.PrefabAPI.PluginGUID)]
    [BepInDependency(R2API.DamageAPI.PluginGUID)]
    [BepInDependency(R2API.RecalculateStatsAPI.PluginGUID)]
    [BepInDependency(R2API.LanguageAPI.PluginGUID)]
    //[BepInDependency("pseudopulse.Survariants", BepInDependency.DependencyFlags.SoftDependency)]
    [NetworkCompatibility(CompatibilityLevel.EveryoneMustHaveMod, VersionStrictness.EveryoneNeedSameModVersion)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]

    public class BanditReloadedReloaded : BaseUnityPlugin
    {

        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "seraseraphita";
        public const string PluginName = "BanditReloadedReloaded";
        public const string PluginVersion = "0.5.0";

        public void Awake()
        {
            Files.Init(Info);
            Modules.Assets.Initialize();
            LanguageTokens.RegisterLanguageTokens();
            BanditProjectiles.RegisterProjectiles();
            Buffs.RegisterBuffs();
            DamageTypes.Initialize();
            Hooks.AddHooks();
            BanditSurvivor.Init();
            SkillSetup.Init(BanditSurvivor.ClassicBanditBodyPrefab);

        }
    }
}
