using BanditReloadedReloaded.Modules;
using BepInEx;
using R2API;
using R2API.Utils;
using RoR2;
using UnityEngine;
//BIG TODOS: replace sounds with ror1/bandit1 sounds, add language files, get lobby pose working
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
        public const string PluginVersion = "0.0.2";

        // The Awake() method is run at the very start when the game is initialized.
        public void Awake()
        {
            Files.Init(Info);                          
            LanguageTokens.RegisterLanguageTokens();
            BanditProjectiles.Init();
            BanditSurvivor.Init();
            SkillSetup.Init(BanditSurvivor.ClassicBanditBodyPrefab);

        }
    }
}
