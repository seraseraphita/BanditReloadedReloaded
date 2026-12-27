using BanditReloadedReloaded.Components.Dynamite;
using AncientScepter;
using R2API;
using RoR2;
using RoR2.Skills;
using RoR2.UI;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BanditReloadedReloaded
{
    public static class BanditSurvivor
    {
        public static GameObject ClassicBanditBodyPrefab;
        public static GameObject ClassicBanditDisplayPrefab;
        public static SurvivorDef ClassicBanditSurvivorDef;
        public static GameObject AssassinateCrosshairPrefab;
        public static Color ClassicBanditColor = new Color(0.8039216f, 0.482352942f, 0.843137264f);

        public static void Init()
        {
            BodySetup();

            //this is so fucking lazy even down to this just randomly being pasted in here i should do better. i will not however
            GameObject master = PrefabAPI.InstantiateClone(
            Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Commando/CommandoMonsterMaster.prefab").WaitForCompletion(),
            "ClassicBanditMonsterMaster", true);
            master.GetComponent<CharacterMaster>().bodyPrefab = ClassicBanditBodyPrefab;
            ContentAddition.AddMaster(master);

            AssassinateCrosshairPrefab = BuildChargeRifleCrosshair();
            InitializeSkins();
            InitializeSurvivorDef();
        }
        private static void BodySetup()
        {
            GameObject sourceBodyPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/BanditBody.prefab").WaitForCompletion();

            ClassicBanditBodyPrefab = PrefabAPI.InstantiateClone(sourceBodyPrefab, "ClassicBanditBody", true);
            ClassicBanditBodyPrefab.AddComponent<HidePistolMesh>();
            ClassicBanditBodyPrefab.AddComponent<KeyItemSlot>();
            ClassicBanditBodyPrefab.AddComponent<DynamiteNetworkCommands>();


            CharacterBody body = ClassicBanditBodyPrefab.GetComponent<CharacterBody>();
            {
                body.bodyColor = ClassicBanditColor;
                body.baseNameToken = "CLASSICBANDIT_BODY_NAME";
                body.subtitleNameToken = "CLASSICBANDIT_BODY_SUBTITLE";
                body.portraitIcon = Modules.Assets.mainAssetBundle.LoadAsset<Texture>("texClassicBanditIcon");
                body.defaultCrosshairPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/BanditCrosshair.prefab").WaitForCompletion();
                body.baseMaxHealth = 110f;
                body.levelMaxHealth = 33f;
                body.baseRegen = 1f;
                body.levelRegen = 0.2f;
                body.preferredPodPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/SurvivorPod/SurvivorPod.prefab").WaitForCompletion();
            }
            ContentAddition.AddBody(ClassicBanditBodyPrefab);

            ModelLocator modelLocator = ClassicBanditBodyPrefab.GetComponent<ModelLocator>();
            {
                ClassicBanditDisplayPrefab = PrefabAPI.InstantiateClone(modelLocator.modelTransform.gameObject, "ClassicBanditDisplay", false);
                UnityEngine.Object.DestroyImmediate(ClassicBanditDisplayPrefab.GetComponent<AimAnimator>());
                UnityEngine.Object.DestroyImmediate(ClassicBanditDisplayPrefab.GetComponent<HurtBoxGroup>());
                ClassicBanditDisplayPrefab.AddComponent<FixLobbyPose>();
                modelLocator.modelBaseTransform.localPosition += new Vector3(0f, 0.1f, 0f); //without this, his feet clip thru the floor ingame... but with it, they do on the lobby pose.
            }

            //fix infinite freeze 
            EntityStateMachine weaponMachine = EntityStateMachine.FindByCustomName(ClassicBanditBodyPrefab, "Weapon");
            SetStateOnHurt hurt = ClassicBanditBodyPrefab.GetComponent<SetStateOnHurt>();
            hurt.idleStateMachine[0] = weaponMachine;
        }
        private static GameObject BuildChargeRifleCrosshair()
        {
            GameObject crosshairPrefab = Modules.Assets.mainAssetBundle.LoadAsset<UnityEngine.GameObject>("crosshairChargeRifle.prefab").InstantiateClone("AssassinateCrosshair", false);
            crosshairPrefab.AddComponent<HudElement>();

            CrosshairController cc = crosshairPrefab.AddComponent<CrosshairController>();
            cc.maxSpreadAngle = 0f;

            crosshairPrefab.AddComponent<CrosshairChargeController>();

            return crosshairPrefab;
        }
        private static void InitializeSkins()
        {
            GameObject model = ClassicBanditBodyPrefab.GetComponentInChildren<ModelLocator>().modelTransform.gameObject;
            CharacterModel characterModel = model.GetComponent<CharacterModel>();

            ModelSkinController skinController = model.GetComponent<ModelSkinController>();
            ChildLocator childLocator = model.GetComponent<ChildLocator>();

            CharacterModel.RendererInfo[] defaultRendererinfos = characterModel.baseRendererInfos;
            // we wanna keep in the skindef that already exists, but just change the icon
            //adding in new skins isn't really realistic
            List<SkinDef> skins = new List<SkinDef>(skinController.skins);
            skins[0].icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texClassicBanditSkinDefault");
            skins[0].nameToken = "CLASSICBANDIT_SKIN_DEFAULT";
            skinController.skins = skins.ToArray();
        }
        private static void InitializeSurvivorDef()
        {

            ClassicBanditSurvivorDef = ScriptableObject.CreateInstance<SurvivorDef>();
            ClassicBanditSurvivorDef.cachedName = "ClassicBandit";
            ClassicBanditSurvivorDef.bodyPrefab = ClassicBanditBodyPrefab;
            ClassicBanditSurvivorDef.displayPrefab = ClassicBanditDisplayPrefab;
            ClassicBanditSurvivorDef.displayNameToken = "CLASSICBANDIT_BODY_NAME";
            ClassicBanditSurvivorDef.descriptionToken = "CLASSICBANDIT_BODY_DESCRIPTION";
            ClassicBanditSurvivorDef.outroFlavorToken = "CLASSICBANDIT_OUTRO_FLAVOR";
            ClassicBanditSurvivorDef.mainEndingEscapeFailureFlavorToken = "CLASSICBANDIT_OUTRO_FAILURE";
            ClassicBanditSurvivorDef.primaryColor = ClassicBanditColor;
            ClassicBanditSurvivorDef.desiredSortPosition = 3.001f; //riiiiiiight after bandit2

            ContentAddition.AddSurvivorDef(ClassicBanditSurvivorDef);
        }
    }
}