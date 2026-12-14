using R2API;
using RoR2;
using BanditReloadedReloaded;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace BanditReloadedReloaded
{
    internal class Buffs
    {

        public static BuffDef standoffBuff;

        internal static void RegisterBuffs()
        {
            standoffBuff = ScriptableObject.CreateInstance<BuffDef>();
            standoffBuff.canStack = true;
            standoffBuff.iconSprite = Addressables.LoadAssetAsync<BuffDef>("RoR2/Base/Bandit2/bdBanditSkull.asset").WaitForCompletion().iconSprite;
            standoffBuff.name = "ClassicBanditStandoff";
            standoffBuff.isDebuff = false;
            standoffBuff.buffColor = Color.white;
            ContentAddition.AddBuffDef(standoffBuff);
            RecalculateStatsAPI.GetStatCoefficients += RecalculateStatsAPI_GetStatCoefficients;
        }

        private static void RecalculateStatsAPI_GetStatCoefficients(CharacterBody sender, RecalculateStatsAPI.StatHookEventArgs args)
        {
            if (sender.HasBuff(Buffs.standoffBuff))
            {
                args.damageMultAdd += 0.2f * sender.GetBuffCount(standoffBuff);
            }
        }
    }
}

