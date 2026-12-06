using R2API;
using RoR2;
using UnityEngine;

namespace BanditReloadedReloaded
{
    public static class BanditSurvivor
    {
        public static GameObject ClassicBanditBodyPrefab;
        public static GameObject ClassicBanditDisplayPrefab;
        public static SurvivorDef ClassicBanditSurvivorDef;
        public static Color ClassicBanditColor = new Color(0.8039216f, 0.482352942f, 0.843137264f);

        public static void Init()
        {
            GameObject sourceBodyPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/CharacterBodies/BanditBody");
            if (!sourceBodyPrefab)
            {
                Debug.LogError("failed to load banditbody!");
                return;
            }

            ClassicBanditBodyPrefab = PrefabAPI.InstantiateClone(sourceBodyPrefab, "ClassicBanditBody", true);
            ClassicBanditBodyPrefab.AddComponent<HidePistolMesh>();

            CharacterBody body = ClassicBanditBodyPrefab.GetComponent<CharacterBody>();
            if (body)
            {
                body.bodyColor = ClassicBanditColor;
                body.baseNameToken = "CLASSICBANDIT_BODY_NAME";
                body.subtitleNameToken = "CLASSICBANDIT_BODY_SUBTITLE";
                body.portraitIcon = Assets.mainAssetBundle.LoadAsset<Texture>("texClassicBanditIcon");
                body.preferredPodPrefab = LegacyResourcesAPI.Load<GameObject>("Prefabs/NetworkedObjects/SurvivorPod");
            }

            ContentAddition.AddBody(ClassicBanditBodyPrefab);

            ModelLocator modelLocator = ClassicBanditBodyPrefab.GetComponent<ModelLocator>();
            if (modelLocator && modelLocator.modelTransform)
            {
                ClassicBanditDisplayPrefab = PrefabAPI.InstantiateClone(modelLocator.modelTransform.gameObject, "ClassicBanditDisplay", false);
                UnityEngine.Object.DestroyImmediate(ClassicBanditDisplayPrefab.GetComponent<AimAnimator>());
                ClassicBanditDisplayPrefab.AddComponent<FixLobbyPose>();
                modelLocator.modelBaseTransform.localPosition += new Vector3(0f, 0.1f, 0f); //without this, his feet clip thru the floor ingame... but with it, they do on the lobby pose.
            }

            ClassicBanditSurvivorDef = ScriptableObject.CreateInstance<SurvivorDef>();
            ClassicBanditSurvivorDef.cachedName = "ClassicBandit";
            ClassicBanditSurvivorDef.bodyPrefab = ClassicBanditBodyPrefab;
            ClassicBanditSurvivorDef.displayPrefab = ClassicBanditDisplayPrefab;
            ClassicBanditSurvivorDef.displayNameToken = "CLASSICBANDIT_BODY_NAME";
            ClassicBanditSurvivorDef.descriptionToken = "CLASSICBANDIT_BODY_DESCRIPTION";
            ClassicBanditSurvivorDef.outroFlavorToken = "CLASSICBANDIT_OUTRO_FLAVOR";
            ClassicBanditSurvivorDef.mainEndingEscapeFailureFlavorToken = "CLASSICBANDIT_OUTRO_FAILURE";
            ClassicBanditSurvivorDef.primaryColor = ClassicBanditColor;
            ClassicBanditSurvivorDef.desiredSortPosition = 100f;

            ContentAddition.AddSurvivorDef(ClassicBanditSurvivorDef);
        }
    }
}