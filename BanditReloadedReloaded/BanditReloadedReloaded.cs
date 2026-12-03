using BanditReloadedReloaded.Modules;
using BepInEx;
using R2API;
using R2API.Utils;
using RoR2;
using UnityEngine;
//BIG TODOS: replace sounds with ror1/bandit1 sounds, get lobby pose working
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
        public const string PluginVersion = "0.0.3";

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
