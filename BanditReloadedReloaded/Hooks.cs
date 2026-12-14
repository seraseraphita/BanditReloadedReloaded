using BanditReloadedReloaded;
using BanditReloadedReloaded.Components.Dynamite;
using RoR2;
using RoR2.Projectile;
using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Networking;
using static R2API.DamageAPI;


namespace BanditReloadedReloaded
{
    internal static class Hooks
    {
        private static GameObject skullEffect = Addressables.LoadAssetAsync<GameObject>("RoR2/Base/Bandit2/Bandit2KillEffect.prefab").WaitForCompletion();
        internal static void AddHooks()
        {
            On.RoR2.HealthComponent.TakeDamage += HealthComponent_TakeDamage;
            RoR2.GlobalEventManager.onCharacterDeathGlobal += GlobalEventManager_onCharacterDeathGlobal;
        }

        private static void HealthComponent_TakeDamage(On.RoR2.HealthComponent.orig_TakeDamage orig, HealthComponent self, DamageInfo damageInfo)
        {
            bool isDynamite = false;
            bool banditAttacker = false;
            if (NetworkServer.active && self.body.bodyFlags.HasFlag(CharacterBody.BodyFlags.Masterless))
            {
                AssignDynamiteTeamFilter ad = self.gameObject.GetComponent<AssignDynamiteTeamFilter>();
                if (ad)
                {
                    isDynamite = ad;

                    CharacterBody attackerCB = null;
                    if (damageInfo.attacker)
                    {
                        attackerCB = damageInfo.attacker.GetComponent<CharacterBody>();
                        if (attackerCB)
                        {
                            banditAttacker = attackerCB.bodyIndex == BodyCatalog.FindBodyIndex("ClassicBanditBody");
                        }
                    }
                }

                if (isDynamite)
                {
                    if (banditAttacker && !ad.fired && !damageInfo.damageType.damageType.HasFlag(DamageType.AOE) && damageInfo.damageType.IsDamageSourceSkillBased && damageInfo.procCoefficient > 0f)
                    {
                        ad.fired = true;
                        damageInfo.procCoefficient = 0f;
                        damageInfo.crit = true;
                        ProjectileImpactExplosion pie = self.gameObject.GetComponent<ProjectileImpactExplosion>();
                        if (pie)
                        {
                            pie.blastRadius *= 2f;
                        }
                        if (damageInfo.damageType.damageSource == DamageSource.Secondary)
                        {
                            pie.blastRadius *= 1.5f;

                            ProjectileDamage pd = self.gameObject.GetComponent<ProjectileDamage>();
                            if (pd)
                            {
                                pd.damage *= 2f;


                                //Transfer damageType to explosion
                                pd.damageType = damageInfo.damageType;
                                pd.damageType.damageSource = DamageSource.Secondary;
                                pd.damageType.damageType |= DamageType.IgniteOnHit | DamageType.AOE;
                                pd.damageType.damageType &= ~DamageType.BonusToLowHealth;
                                damageInfo.damageType = DamageTypeCombo.GenericSpecial;

                                DynamiteNetworkCommands nc = damageInfo.attacker.GetComponent<DynamiteNetworkCommands>();
                                if (nc) nc.RpcResetSecondaryCooldown();
                            }
                        }
                    }
                    else
                    {
                        damageInfo.rejected = true;
                    }
                }
            }

            orig(self, damageInfo);
        }

        private static void GlobalEventManager_onCharacterDeathGlobal(DamageReport obj)
        {
            if (NetworkServer.active && obj != null && obj.attackerBody && obj.victim)
            {
                if (obj.damageInfo.HasModdedDamageType(DamageTypes.ClassicBanditBuffOnKill))

                {
                    EffectManager.SpawnEffect(skullEffect, new EffectData
                    {
                        origin = obj.damageInfo.position
                    }, true);
                    int currentBuffs = obj.attackerBody.GetBuffCount(Buffs.standoffBuff);
                    if (currentBuffs > 0) obj.attackerBody.ClearTimedBuffs(Buffs.standoffBuff);
                    for (int i = 0; i < Math.Min(currentBuffs + 1, 5); i++)
                    {
                        obj.attackerBody.AddTimedBuff(Buffs.standoffBuff, 20f);
                    }
                }
            }
        }
    }
}