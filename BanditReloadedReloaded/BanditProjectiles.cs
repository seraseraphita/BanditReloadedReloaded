using BanditReloadedReloaded.Components.Dynamite;
using BanditReloadedReloaded.Components;
using EntityStates.BanditReloadedReloaded;
using R2API;
using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BanditReloadedReloaded
{
    internal static class BanditProjectiles
    {
        internal static void RegisterProjectiles()
        {
            CreateThermite();
            CreateDynamite();
            CreateDynamiteSticks();
            CreateScepterDynamite();
        }

        public static GameObject ClassicBanditThermite;
        public static GameObject ClassicBanditDynamite;
        public static GameObject ClassicBanditDynamiteSticks;
        public static GameObject ClassicBanditScepterDynamite;

        private static void CreateThermite()
        {
            GameObject sourceThermite = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/Thermite.prefab").WaitForCompletion();

            ClassicBanditThermite = PrefabAPI.InstantiateClone(sourceThermite, "ClassicBanditThermite", true);

            UnityEngine.Object.DestroyImmediate(ClassicBanditThermite.GetComponent<ProjectileOverlapAttack>());
            UnityEngine.Object.DestroyImmediate(ClassicBanditThermite.GetComponent<ProjectileImpactExplosion>());
            ClassicBanditThermite.AddComponent<ThermiteDamageComponent>();

            ClassicBanditThermite.GetComponent<SphereCollider>().radius = 0.5f;
            ClassicBanditThermite.GetComponent<Rigidbody>().useGravity = true;

            var ps = ClassicBanditThermite.GetComponent<ProjectileSimple>();
            ps.lifetime = 30f;
            ps.desiredForwardSpeed = 90f;
            ps.updateAfterFiring = false;

            Thermite.projectilePrefab = ClassicBanditThermite;
            ContentAddition.AddProjectile(ClassicBanditThermite);
        }

        private static void CreateDynamite()
        {
            GameObject sourceDynamite = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Mage/MageLightningboltBasic.prefab").WaitForCompletion();

            ClassicBanditDynamite = PrefabAPI.InstantiateClone(sourceDynamite, "ClassicBanditDynamite", true);

            GameObject dynamiteExplosionEffect = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/OmniExplosionVFX.prefab").WaitForCompletion();

            GameObject dynamiteGhost = Modules.Assets.mainAssetBundle.LoadAsset<GameObject>("DynamiteBundle");
            dynamiteGhost.layer = LayerIndex.noCollision.mask;
            dynamiteGhost.AddComponent<ProjectileGhostController>();

            ProjectileController pc = ClassicBanditDynamite.GetComponent<ProjectileController>();
            pc.allowPrediction = false;
            pc.ghostPrefabAddress = default;
            pc.ghostPrefab = dynamiteGhost;

            UnityEngine.Object.DestroyImmediate(ClassicBanditDynamite.GetComponent<MineProximityDetonator>());

            ClassicBanditDynamite.AddComponent<DynamiteRotation>();

            ProjectileSimple ps = ClassicBanditDynamite.GetComponent<ProjectileSimple>();
            ps.desiredForwardSpeed = 60f;
            ps.lifetime = 10f;

            Rigidbody rb = ClassicBanditDynamite.GetComponent<Rigidbody>();
            rb.useGravity = true;

            ProjectileImpactExplosion pie = ClassicBanditDynamite.GetComponent<ProjectileImpactExplosion>();
            pie.blastRadius = 10f;
            pie.destroyOnEnemy = true;
            pie.destroyOnWorld = false;
            pie.falloffModel = RoR2.BlastAttack.FalloffModel.None;
            pie.impactEffect = dynamiteExplosionEffect;
            pie.blastProcCoefficient = 1f;
            pie.timerAfterImpact = true;
            pie.lifetimeAfterImpact = 1f;

            TeamComponent tc = ClassicBanditDynamite.AddComponent<TeamComponent>();
            tc.hideAllyCardDisplay = true;

            ClassicBanditDynamite.AddComponent<SkillLocator>();
            CharacterBody cb = ClassicBanditDynamite.AddComponent<CharacterBody>();
            cb.rootMotionInMainState = false;
            cb.bodyFlags = CharacterBody.BodyFlags.Masterless;
            cb.baseMaxHealth = 1f;
            cb.baseCrit = 0f;
            cb.baseAcceleration = 0f;
            cb.baseArmor = 0f;
            cb.baseAttackSpeed = 0f;
            cb.baseDamage = 0f;
            cb.baseJumpCount = 0;
            cb.baseJumpPower = 0f;
            cb.baseMoveSpeed = 0f;
            cb.baseMaxShield = 0f;
            cb.baseRegen = 0f;
            cb.autoCalculateLevelStats = true;
            cb.levelArmor = 0f;
            cb.levelAttackSpeed = 0f;
            cb.levelCrit = 0f;
            cb.levelDamage = 0f;
            cb.levelJumpPower = 0f;
            cb.levelMaxHealth = 0f;
            cb.levelMaxShield = 0f;
            cb.levelMoveSpeed = 0f;
            cb.levelRegen = 0f;
            cb.hullClassification = HullClassification.Human;
            cb.doNotReassignToTeamBasedCollisionLayer = true;

            HealthComponent hc = ClassicBanditDynamite.AddComponent<HealthComponent>();
            hc.globalDeathEventChanceCoefficient = 0f;
            hc.body = cb;
            pie.projectileHealthComponent = hc;

            //Order of operations when adding this component is important, or else the whole thing just breaks.
            ClassicBanditDynamite.AddComponent<AssignDynamiteTeamFilter>();
            AddDynamiteHurtbox(ClassicBanditDynamite);
            DynamiteToss.projectilePrefab = ClassicBanditDynamite;
            R2API.ContentAddition.AddBody(ClassicBanditDynamite);
            R2API.ContentAddition.AddProjectile(ClassicBanditDynamite);
        }

        private static void AddDynamiteHurtbox(GameObject go)
        {
            GameObject hbObject = new GameObject();
            hbObject.transform.parent = go.transform;
            //GameObject hbObject = go;

            hbObject.layer = LayerIndex.entityPrecise.intVal;
            SphereCollider goCollider = hbObject.AddComponent<SphereCollider>();
            goCollider.radius = 1f;

            HurtBoxGroup goHurtBoxGroup = hbObject.AddComponent<HurtBoxGroup>();
            HurtBox goHurtBox = hbObject.AddComponent<HurtBox>();
            goHurtBox.isBullseye = false;
            goHurtBox.healthComponent = go.GetComponent<HealthComponent>();
            goHurtBox.damageModifier = HurtBox.DamageModifier.Normal;
            goHurtBox.hurtBoxGroup = goHurtBoxGroup;
            goHurtBox.indexInGroup = 0;

            HurtBox[] goHurtBoxArray = new HurtBox[]
            {
                goHurtBox
            };

            goHurtBoxGroup.bullseyeCount = 0;
            goHurtBoxGroup.hurtBoxes = goHurtBoxArray;
            goHurtBoxGroup.mainHurtBox = goHurtBox;

            DisableCollisionsBetweenColliders dc = go.AddComponent<DisableCollisionsBetweenColliders>();
            dc.collidersA = go.GetComponentsInChildren<Collider>();
            dc.collidersB = hbObject.GetComponents<Collider>();
        }

        private static void CreateDynamiteSticks()
        {
            GameObject sourceDynamiteSticks = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Commando/CommandoGrenadeProjectile.prefab").WaitForCompletion();
            ClassicBanditDynamiteSticks = PrefabAPI.InstantiateClone(sourceDynamiteSticks, "ClassicBanditDynamiteSticks", true);

            GameObject dynamitesticksGhost = Modules.Assets.mainAssetBundle.LoadAsset<GameObject>("DynamiteStick");
            dynamitesticksGhost.layer = LayerIndex.noCollision.mask;
            dynamitesticksGhost.AddComponent<ProjectileGhostController>();

            ProjectileController pc = ClassicBanditDynamiteSticks.GetComponent<ProjectileController>();
            pc.allowPrediction = false;
            pc.ghostPrefabAddress = default;
            pc.ghostPrefab = dynamitesticksGhost;

            ProjectileImpactExplosion pie = ClassicBanditDynamiteSticks.GetComponent<ProjectileImpactExplosion>();
            pie.destroyOnEnemy = true;
            pie.destroyOnWorld = false;
            pie.falloffModel = RoR2.BlastAttack.FalloffModel.None;
            pie.blastProcCoefficient = 1f;
            pie.timerAfterImpact = false;
            pie.lifetime = 1.5f;

            ProjectileSimple ps = ClassicBanditDynamiteSticks.GetComponent<ProjectileSimple>();
            ps.desiredForwardSpeed = 12f;
            R2API.ContentAddition.AddProjectile(ClassicBanditDynamiteSticks);
        }
        private static void CreateScepterDynamite()
        {
            ClassicBanditScepterDynamite = PrefabAPI.InstantiateClone(ClassicBanditDynamite, "ClassicBanditScepterDynamite", true);

            GameObject dynamitescepterGhost = Modules.Assets.mainAssetBundle.LoadAsset<GameObject>("DynamiteScepterBundle");
            dynamitescepterGhost.layer = LayerIndex.noCollision.mask;
            dynamitescepterGhost.AddComponent<ProjectileGhostController>();

            ProjectileController pc = ClassicBanditScepterDynamite.GetComponent<ProjectileController>();
            pc.allowPrediction = false;
            pc.ghostPrefabAddress = default;
            pc.ghostPrefab = dynamitescepterGhost;

            ProjectileImpactExplosion pie = ClassicBanditScepterDynamite.GetComponent<ProjectileImpactExplosion>();
            pie.fireChildren = true;
            pie.childrenProjectilePrefab = ClassicBanditDynamiteSticks;
            pie.rangeYawDegrees = 360f;
            pie.minPitchDegrees = 30f;
            pie.transformSpace = ProjectileImpactExplosion.TransformSpace.World;
            pie.childrenCount = 6;
            pie.childrenDamageCoefficient = 1.2f / 10.5f;

            R2API.ContentAddition.AddBody(ClassicBanditScepterDynamite);
            R2API.ContentAddition.AddProjectile(ClassicBanditScepterDynamite);
        }
    }
}