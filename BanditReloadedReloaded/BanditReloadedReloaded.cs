using BanditReloadedReloaded.Modules;
using BepInEx;
using R2API;
using R2API.Utils;
using RoR2;
using UnityEngine;
//BIG TODOS: set up logbook lore(?), add attackspeed scaling to thermite, add survariants compat, add alt skills, scepter support
namespace BanditReloadedReloaded
{

    [BepInDependency(R2API.R2API.PluginGUID)]
    [BepInDependency(R2API.PrefabAPI.PluginGUID)]
    [BepInDependency(R2API.LanguageAPI.PluginGUID)]
    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]

    public class BanditReloadedReloaded : BaseUnityPlugin
    {

        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "seraseraphita";
        public const string PluginName = "BanditReloadedReloaded";
        public const string PluginVersion = "0.1.0";

        public void Awake()
        {
            Files.Init(Info);                          
            LanguageTokens.RegisterLanguageTokens();
            BanditProjectiles.Init();
            Assets.Initialize();
            BanditSurvivor.Init();
            SkillSetup.Init(BanditSurvivor.ClassicBanditBodyPrefab);

        }
    }
}
