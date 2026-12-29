using EntityStates.BanditReloadedReloaded;
using EntityStates;
using R2API;
using R2API.Utils;
using RoR2;
using RoR2.Skills;
using System;
using UnityEngine;
using System.Runtime.CompilerServices;

namespace BanditReloadedReloaded
{
    public static class SkillSetup
    {
        public static void Init(GameObject bodyPrefab)
        {
            ContentAddition.AddEntityState<Blast>(out _);

            ContentAddition.AddEntityState<PrepLightsOut>(out _);
            ContentAddition.AddEntityState<FireLightsOut>(out _);
            ContentAddition.AddEntityState<PrepShotgunStandoff>(out _);
            ContentAddition.AddEntityState<ShotgunStandoff>(out _);

            ContentAddition.AddEntityState<Smokebomb>(out _);
            ContentAddition.AddEntityState<AssassinateCharge>(out _);
            ContentAddition.AddEntityState<AssassinateFire>(out _);

            ContentAddition.AddEntityState<Thermite>(out _);
            ContentAddition.AddEntityState<ThermiteScepter>(out _);
            ContentAddition.AddEntityState<DynamiteToss>(out _);
            ContentAddition.AddEntityState<DynamiteTossScepter>(out _);

            SkillLocator sk = bodyPrefab.GetComponent<SkillLocator>();
            if (sk)
            {
                AssignPrimary(sk);
                AssignSecondary(sk);
                AssignUtility(sk);
                AssignSpecial(sk);
            }
        }

        private static void AssignPrimary(SkillLocator sk)
        {
            SkillFamily primaryFamily = ScriptableObject.CreateInstance<SkillFamily>();
            ((ScriptableObject)primaryFamily).name = "ClassicBanditPrimaryFamily";
            primaryFamily.defaultVariantIndex = 0u;
            ContentAddition.AddSkillFamily(primaryFamily);

            SkillDef blastDef = SkillDef.CreateInstance<SkillDef>();
            blastDef.skillName = "ClassicBanditBlast";
            ((ScriptableObject)blastDef).name = blastDef.skillName;
            blastDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texBlastIcon");
            blastDef.skillNameToken = "CLASSICBANDIT_BLAST_NAME";
            blastDef.skillDescriptionToken = "CLASSICBANDIT_BLAST_DESC";
            blastDef.activationState = new SerializableEntityStateType(typeof(Blast));
            blastDef.activationStateMachineName = "Weapon";
            blastDef.interruptPriority = InterruptPriority.Any;
            blastDef.baseRechargeInterval = 1.7f;
            blastDef.baseMaxStock = 8;
            blastDef.rechargeStock = 8;
            blastDef.requiredStock = 1;
            blastDef.stockToConsume = 1;
            blastDef.isCombatSkill = true;
            blastDef.cancelSprintingOnActivation = true;
            blastDef.canceledFromSprinting = false;
            blastDef.forceSprintDuringState = false;
            blastDef.beginSkillCooldownOnSkillEnd = false;
            blastDef.fullRestockOnAssign = true;
            blastDef.resetCooldownTimerOnUse = true;
            blastDef.mustKeyPress = false;
            blastDef.attackSpeedBuffsRestockSpeed = true;
            blastDef.keywordTokens = new string[] { "KEYWORD_RAPID" };
            ContentAddition.AddSkillDef(blastDef);

            primaryFamily.variants = new SkillFamily.Variant[]
            {
                new SkillFamily.Variant { skillDef = blastDef }
            };

            sk.primary.SetFieldValue("_skillFamily", primaryFamily);
        }

        private static void AssignSecondary(SkillLocator sk)
        {
            SkillFamily secondaryFamily = ScriptableObject.CreateInstance<SkillFamily>();
            ((ScriptableObject)secondaryFamily).name = "ClassicBanditSecondaryFamily";
            secondaryFamily.defaultVariantIndex = 0u;
            ContentAddition.AddSkillFamily(secondaryFamily);

            SkillDef lightsoutDef = SkillDef.CreateInstance<SkillDef>();
            lightsoutDef.skillName = "ClassicBanditLightsOut";
            ((ScriptableObject)lightsoutDef).name = lightsoutDef.skillName;
            lightsoutDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texLightsOutIcon");
            lightsoutDef.skillNameToken = "CLASSICBANDIT_LIGHTSOUT_NAME";
            lightsoutDef.skillDescriptionToken = "CLASSICBANDIT_LIGHTSOUT_DESC";
            lightsoutDef.activationState = new SerializableEntityStateType(typeof(PrepLightsOut));
            lightsoutDef.activationStateMachineName = "Weapon";
            lightsoutDef.interruptPriority = InterruptPriority.Skill;
            lightsoutDef.baseRechargeInterval = 7f;
            lightsoutDef.baseMaxStock = 1;
            lightsoutDef.rechargeStock = 1;
            lightsoutDef.requiredStock = 1;
            lightsoutDef.stockToConsume = 1;
            lightsoutDef.isCombatSkill = true;
            lightsoutDef.cancelSprintingOnActivation = true;
            lightsoutDef.canceledFromSprinting = false;
            lightsoutDef.forceSprintDuringState = false;
            lightsoutDef.beginSkillCooldownOnSkillEnd = true;
            lightsoutDef.fullRestockOnAssign = true;
            lightsoutDef.resetCooldownTimerOnUse = false;
            lightsoutDef.mustKeyPress = false;
            lightsoutDef.keywordTokens = new string[] { "KEYWORD_SLAYER" };
            ContentAddition.AddSkillDef(lightsoutDef);

            SkillDef standoffDef = SkillDef.CreateInstance<SkillDef>();
            standoffDef.skillName = "ClassicBanditStandoff";
            ((ScriptableObject)standoffDef).name = standoffDef.skillName;
            standoffDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texStandoffIcon");
            standoffDef.skillNameToken = "CLASSICBANDIT_STANDOFF_NAME";
            standoffDef.skillDescriptionToken = "CLASSICBANDIT_STANDOFF_DESC";
            standoffDef.activationState = new SerializableEntityStateType(typeof(PrepShotgunStandoff));
            standoffDef.activationStateMachineName = "Weapon";
            standoffDef.interruptPriority = InterruptPriority.Skill;
            standoffDef.baseRechargeInterval = 7f;
            standoffDef.baseMaxStock = 1;
            standoffDef.rechargeStock = 1;
            standoffDef.requiredStock = 1;
            standoffDef.stockToConsume = 1;
            standoffDef.isCombatSkill = true;
            standoffDef.cancelSprintingOnActivation = true;
            standoffDef.canceledFromSprinting = false;
            standoffDef.forceSprintDuringState = false;
            standoffDef.beginSkillCooldownOnSkillEnd = true;
            standoffDef.fullRestockOnAssign = true;
            standoffDef.resetCooldownTimerOnUse = false;
            standoffDef.mustKeyPress = true;
            standoffDef.keywordTokens = new string[] { "KEYWORD_SLAYER" };
            ContentAddition.AddSkillDef(standoffDef);

            secondaryFamily.variants = new SkillFamily.Variant[]
            {
                new SkillFamily.Variant { skillDef = lightsoutDef },
                new SkillFamily.Variant { skillDef = standoffDef }
            };

            sk.secondary.SetFieldValue("_skillFamily", secondaryFamily);
        }

        private static void AssignUtility(SkillLocator sk)
        {
            SkillFamily utilityFamily = ScriptableObject.CreateInstance<SkillFamily>();
            ((ScriptableObject)utilityFamily).name = "ClassicBanditUtilityFamily";
            utilityFamily.defaultVariantIndex = 0u;
            ContentAddition.AddSkillFamily(utilityFamily);

            SkillDef smokebombDef = SkillDef.CreateInstance<SkillDef>();
            smokebombDef.skillName = "ClassicBanditSmokebomb";
            ((ScriptableObject)smokebombDef).name = smokebombDef.skillName;
            smokebombDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texSmokebombIcon");
            smokebombDef.skillNameToken = "CLASSICBANDIT_SMOKEBOMB_NAME";
            smokebombDef.skillDescriptionToken = "CLASSICBANDIT_SMOKEBOMB_DESC";
            smokebombDef.activationState = new SerializableEntityStateType(typeof(Smokebomb));
            smokebombDef.activationStateMachineName = "Weapon";
            smokebombDef.interruptPriority = InterruptPriority.Skill;
            smokebombDef.baseRechargeInterval = 7f;
            smokebombDef.baseMaxStock = 1;
            smokebombDef.rechargeStock = 1;
            smokebombDef.requiredStock = 1;
            smokebombDef.stockToConsume = 1;
            smokebombDef.isCombatSkill = false;
            smokebombDef.cancelSprintingOnActivation = false;
            smokebombDef.canceledFromSprinting = false;
            smokebombDef.forceSprintDuringState = false;
            smokebombDef.beginSkillCooldownOnSkillEnd = false;
            smokebombDef.fullRestockOnAssign = true;
            smokebombDef.resetCooldownTimerOnUse = false;
            smokebombDef.mustKeyPress = false;
            smokebombDef.keywordTokens = Array.Empty<string>();
            ContentAddition.AddSkillDef(smokebombDef);

            SkillDef assassinateDef = SkillDef.CreateInstance<SkillDef>();
            assassinateDef.skillName = "ClassicBanditAssassinate";
            ((ScriptableObject)assassinateDef).name = assassinateDef.skillName;
            assassinateDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texAssassinateIcon");
            assassinateDef.skillNameToken = "CLASSICBANDIT_ASSASSINATE_NAME";
            assassinateDef.skillDescriptionToken = "CLASSICBANDIT_ASSASSINATE_DESC";
            assassinateDef.activationState = new SerializableEntityStateType(typeof(AssassinateCharge));
            assassinateDef.activationStateMachineName = "Weapon";
            assassinateDef.interruptPriority = InterruptPriority.Skill;
            assassinateDef.baseRechargeInterval = 7f;
            assassinateDef.baseMaxStock = 1;
            assassinateDef.rechargeStock = 1;
            assassinateDef.requiredStock = 1;
            assassinateDef.stockToConsume = 1;
            assassinateDef.isCombatSkill = false;
            assassinateDef.cancelSprintingOnActivation = true;
            assassinateDef.canceledFromSprinting = false;
            assassinateDef.forceSprintDuringState = false;
            assassinateDef.beginSkillCooldownOnSkillEnd = true;
            assassinateDef.fullRestockOnAssign = true;
            assassinateDef.resetCooldownTimerOnUse = false;
            assassinateDef.mustKeyPress = false;
            assassinateDef.keywordTokens = Array.Empty<string>();
            ContentAddition.AddSkillDef(assassinateDef);

            utilityFamily.variants = new SkillFamily.Variant[]
            {
                new SkillFamily.Variant { skillDef = smokebombDef },
                new SkillFamily.Variant { skillDef = assassinateDef }
            };

            sk.utility.SetFieldValue("_skillFamily", utilityFamily);
        }

        private static void AssignSpecial(SkillLocator sk)
        {
            SkillFamily specialFamily = ScriptableObject.CreateInstance<SkillFamily>();
            ((ScriptableObject)specialFamily).name = "ClassicBanditSpecialFamily";
            specialFamily.defaultVariantIndex = 0u;
            ContentAddition.AddSkillFamily(specialFamily);

            SkillDef thermiteDef = SkillDef.CreateInstance<SkillDef>();
            thermiteDef.skillName = "ClassicBanditThermite";
            ((ScriptableObject)thermiteDef).name = thermiteDef.skillName;
            thermiteDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texThermiteIcon");
            thermiteDef.skillNameToken = "CLASSICBANDIT_THERMITE_NAME";
            thermiteDef.skillDescriptionToken = "CLASSICBANDIT_THERMITE_DESC";
            thermiteDef.activationState = new SerializableEntityStateType(typeof(Thermite));
            thermiteDef.activationStateMachineName = "Weapon";
            thermiteDef.interruptPriority = InterruptPriority.Skill;
            thermiteDef.baseRechargeInterval = 10f;
            thermiteDef.baseMaxStock = 1;
            thermiteDef.rechargeStock = 1;
            thermiteDef.requiredStock = 1;
            thermiteDef.stockToConsume = 1;
            thermiteDef.isCombatSkill = true;
            thermiteDef.cancelSprintingOnActivation = true;
            thermiteDef.canceledFromSprinting = false;
            thermiteDef.forceSprintDuringState = false;
            thermiteDef.beginSkillCooldownOnSkillEnd = false;
            thermiteDef.fullRestockOnAssign = true;
            thermiteDef.resetCooldownTimerOnUse = false;
            thermiteDef.mustKeyPress = false;
            thermiteDef.keywordTokens = new string[] { "KEYWORD_IGNITE" };
            ContentAddition.AddSkillDef(thermiteDef);

            SkillDef thermiteScepterDef = SkillDef.CreateInstance<SkillDef>();
            thermiteScepterDef.skillName = "ClassicBanditThermiteScepter";
            ((ScriptableObject)thermiteScepterDef).name = thermiteScepterDef.skillName;
            thermiteScepterDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texThermiteScepterIcon");
            thermiteScepterDef.skillNameToken = "CLASSICBANDIT_THERMITESCEPTER_NAME";
            thermiteScepterDef.skillDescriptionToken = "CLASSICBANDIT_THERMITESCEPTER_DESC";
            thermiteScepterDef.activationState = new SerializableEntityStateType(typeof(ThermiteScepter));
            thermiteScepterDef.activationStateMachineName = "Weapon";
            thermiteScepterDef.interruptPriority = InterruptPriority.Skill;
            thermiteScepterDef.baseRechargeInterval = 10f;
            thermiteScepterDef.baseMaxStock = 1;
            thermiteScepterDef.rechargeStock = 1;
            thermiteScepterDef.requiredStock = 1;
            thermiteScepterDef.stockToConsume = 1;
            thermiteScepterDef.isCombatSkill = true;
            thermiteScepterDef.cancelSprintingOnActivation = true;
            thermiteScepterDef.canceledFromSprinting = false;
            thermiteScepterDef.forceSprintDuringState = false;
            thermiteScepterDef.beginSkillCooldownOnSkillEnd = false;
            thermiteScepterDef.fullRestockOnAssign = true;
            thermiteScepterDef.resetCooldownTimerOnUse = false;
            thermiteScepterDef.mustKeyPress = false;
            thermiteScepterDef.keywordTokens = new string[] { "KEYWORD_IGNITE" };
            ContentAddition.AddSkillDef(thermiteScepterDef);

            SkillDef dynamiteDef = SkillDef.CreateInstance<SkillDef>();
            dynamiteDef.skillName = "ClassicBanditDynamite";
            ((ScriptableObject)dynamiteDef).name = dynamiteDef.skillName;
            dynamiteDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texDynamiteIcon");
            dynamiteDef.skillNameToken = "CLASSICBANDIT_DYNAMITE_NAME";
            dynamiteDef.skillDescriptionToken = "CLASSICBANDIT_DYNAMITE_DESC";
            dynamiteDef.activationState = new SerializableEntityStateType(typeof(DynamiteToss));
            dynamiteDef.activationStateMachineName = "Weapon";
            dynamiteDef.interruptPriority = InterruptPriority.Skill;
            dynamiteDef.baseRechargeInterval = 10f;
            dynamiteDef.baseMaxStock = 1;
            dynamiteDef.rechargeStock = 1;
            dynamiteDef.requiredStock = 1;
            dynamiteDef.stockToConsume = 1;
            dynamiteDef.isCombatSkill = true;
            dynamiteDef.cancelSprintingOnActivation = true;
            dynamiteDef.canceledFromSprinting = false;
            dynamiteDef.forceSprintDuringState = false;
            dynamiteDef.beginSkillCooldownOnSkillEnd = false;
            dynamiteDef.fullRestockOnAssign = true;
            dynamiteDef.resetCooldownTimerOnUse = false;
            dynamiteDef.mustKeyPress = false;
            dynamiteDef.keywordTokens = new string[] { "KEYWORD_IGNITE" };
            ContentAddition.AddSkillDef(dynamiteDef);

            SkillDef dynamiteScepterDef = SkillDef.CreateInstance<SkillDef>();
            dynamiteScepterDef.skillName = "ClassicBanditDynamiteScepter";
            ((ScriptableObject)dynamiteScepterDef).name = dynamiteScepterDef.skillName;
            dynamiteScepterDef.icon = Modules.Assets.mainAssetBundle.LoadAsset<Sprite>("texDynamiteScepterIcon");
            dynamiteScepterDef.skillNameToken = "CLASSICBANDIT_DYNAMITESCEPTER_NAME";
            dynamiteScepterDef.skillDescriptionToken = "CLASSICBANDIT_DYNAMITESCEPTER_DESC";
            dynamiteScepterDef.activationState = new SerializableEntityStateType(typeof(DynamiteTossScepter));
            dynamiteScepterDef.activationStateMachineName = "Weapon";
            dynamiteScepterDef.interruptPriority = InterruptPriority.Skill;
            dynamiteScepterDef.baseRechargeInterval = 10f;
            dynamiteScepterDef.baseMaxStock = 1;
            dynamiteScepterDef.rechargeStock = 1;
            dynamiteScepterDef.requiredStock = 1;
            dynamiteScepterDef.stockToConsume = 1;
            dynamiteScepterDef.isCombatSkill = true;
            dynamiteScepterDef.cancelSprintingOnActivation = true;
            dynamiteScepterDef.canceledFromSprinting = false;
            dynamiteScepterDef.forceSprintDuringState = false;
            dynamiteScepterDef.beginSkillCooldownOnSkillEnd = false;
            dynamiteScepterDef.fullRestockOnAssign = true;
            dynamiteScepterDef.resetCooldownTimerOnUse = false;
            dynamiteScepterDef.mustKeyPress = false;
            dynamiteScepterDef.keywordTokens = new string[] { "KEYWORD_IGNITE" };
            ContentAddition.AddSkillDef(dynamiteScepterDef);

            specialFamily.variants = new SkillFamily.Variant[]
            {
                new SkillFamily.Variant { skillDef = thermiteDef },
                new SkillFamily.Variant { skillDef = dynamiteDef }
            };

            sk.special.SetFieldValue("_skillFamily", specialFamily);
            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.DestroyedClone.AncientScepter"))
            {
                RegisterScepter(thermiteScepterDef, dynamiteScepterDef);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RegisterScepter(SkillDef thermiteScepterDef, SkillDef dynamiteScepterDef)
        {
            AncientScepter.AncientScepterItem.instance.RegisterScepterSkill(
                thermiteScepterDef, "ClassicBanditBody", SkillSlot.Special, 0);
            AncientScepter.AncientScepterItem.instance.RegisterScepterSkill(
                dynamiteScepterDef, "ClassicBanditBody", SkillSlot.Special, 1);
        }
    }
}