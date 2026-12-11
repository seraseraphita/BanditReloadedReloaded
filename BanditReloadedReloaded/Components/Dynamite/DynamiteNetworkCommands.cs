using RoR2;
using UnityEngine.Networking;

namespace BanditReloadedReloaded.Components.Dynamite
{
    public class DynamiteNetworkCommands : NetworkBehaviour
    {
        [ClientRpc]
        public void RpcResetSecondaryCooldown()
        {
            if (this.hasAuthority)
            {
                skillLocator.secondary.stock = skillLocator.secondary.maxStock;
                skillLocator.secondary.rechargeStopwatch = 0f;
            }
        }

        private void Awake()
        {
            characterBody = base.GetComponent<CharacterBody>();
            skillLocator = base.GetComponent<SkillLocator>();
        }

        private SkillLocator skillLocator;
        private CharacterBody characterBody;
    }
}