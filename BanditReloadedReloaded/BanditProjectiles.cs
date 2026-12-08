using R2API;
using EntityStates.BanditReloadedReloaded;
using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BanditReloadedReloaded
{
    internal static class BanditProjectiles
    {
        public static GameObject ClassicBanditThermite;

        public static void Init()
        {
            GameObject sourceThermite = Addressables.LoadAssetAsync<GameObject>("RoR2/Junk/Bandit/Thermite.prefab").WaitForCompletion();
            if (!sourceThermite) return;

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
    }
}