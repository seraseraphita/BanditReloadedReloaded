using RoR2;
using RoR2.Projectile;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;

namespace BanditReloadedReloaded.Components
{
    [RequireComponent(typeof(ProjectileDamage), typeof(ProjectileController))]
    public class ThermiteDamageComponent : MonoBehaviour
    {
        public float blastRadius = 3f;
        public float ticksPerSecond = 2f;
        public GameObject blastEffectPrefab = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Common/VFX/ExplosionVFX.prefab").WaitForCompletion();

        private bool stuckOnce;
        private float timer;

        private ProjectileDamage projectileDamage;
        private ProjectileController projectileController;
        private ProjectileStickOnImpact psi;
        private float stuckTimer;
        private float tickInterval;

        private void Start()
        {
            float attackSpeed = 1f;
            if (projectileController.owner)
            {
                CharacterBody ownerBody = projectileController.owner.GetComponent<CharacterBody>();
                if (ownerBody) attackSpeed = ownerBody.attackSpeed;
                ItemIndex scepter = ItemCatalog.FindItemIndex("ITEM_ANCIENT_SCEPTER");
                if (scepter != ItemIndex.None && ownerBody.inventory && ownerBody.inventory.GetItemCountEffective(scepter) > 0)
                {
                    blastRadius *= 2f;
                }
            }

            tickInterval = 1f / (ticksPerSecond * attackSpeed);
        }

        private void OnEnable()
        {
            if (!projectileDamage) projectileDamage = GetComponent<ProjectileDamage>();
            if (!projectileController) projectileController = GetComponent<ProjectileController>();

            psi = GetComponent<ProjectileStickOnImpact>();
            if (psi)
            {
                stuckOnce = psi.stuck;
            }
            else
            {
                stuckOnce = true;
            }
        }

        private void FixedUpdate()
        {
            if (!NetworkServer.active) return;

            if (!stuckOnce && psi.stuck) stuckOnce = true;

            if (stuckOnce)
            {
                stuckTimer += Time.fixedDeltaTime;
                if (stuckTimer >= 10f) Destroy(gameObject);
            }

            timer += Time.fixedDeltaTime;
            if (timer >= tickInterval)
            {
                timer = 0f;
                DoBlastAttackServer();
            }
        }

        public void DoBlastAttackServer()
        {
            if (!stuckOnce) return;
            DamageTypeCombo damageType = DamageType.IgniteOnHit;
            damageType.damageSource = DamageSource.Special;
            new BlastAttack()
            {
                attacker = projectileController.owner,
                baseDamage = projectileDamage.damage / ticksPerSecond,
                baseForce = 0f,
                bonusForce = Vector3.zero,
                crit = projectileDamage.crit,
                damageType = damageType,
                position = transform.position,
                falloffModel = BlastAttack.FalloffModel.None,
                inflictor = gameObject,
                procChainMask = default,
                procCoefficient = 1f,
                radius = blastRadius,
                damageColorIndex = DamageColorIndex.Default,
                teamIndex = projectileController.teamFilter ? projectileController.teamFilter.teamIndex : TeamIndex.None,
            }.Fire();

            if (blastEffectPrefab)
            {
                EffectManager.SpawnEffect(blastEffectPrefab, new EffectData()
                {
                    origin = transform.position,
                    scale = blastRadius
                }, true);
            }
        }
    }
}