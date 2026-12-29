using RoR2.UI;
using UnityEngine.UI;
using UnityEngine;
using RoR2;
using BepInEx.Configuration;
using TMPro;
using UnityEngine.AddressableAssets;
using EntityStates.BanditReloadedReloaded;

namespace BanditReloadedReloaded.Components
{
    public class CrosshairChargeController : MonoBehaviour
    {
        public static Color chargeColor = Color.white;

        private EntityStateMachine weaponMachine;
        private HudElement hudElement;
        private Image chargeBar;
        private Image chargeBarBackground;
        private CharacterBody savedCharacterBody;


        private void Awake()
        {
            this.hudElement = base.GetComponent<HudElement>();
            this.chargeBar = base.GetComponent<Image>();

            ChildLocator cl = base.GetComponent<ChildLocator>();
            if (cl)
            {
                Transform chargeBackgroundTransform = cl.FindChild("BackgroundImage");
                if (chargeBackgroundTransform) chargeBarBackground = chargeBackgroundTransform.GetComponent<Image>();
            }
        }

        private void FixedUpdate()
        {
            if (!hudElement) return;

            bool changedBody = false;
            if (savedCharacterBody != hudElement.targetCharacterBody)
            {
                savedCharacterBody = hudElement.targetCharacterBody;
                changedBody = true;
            }

            if (changedBody)
            {
                this.weaponMachine = null;
            }

            if (!weaponMachine)
            {
                if (savedCharacterBody) weaponMachine = EntityStateMachine.FindByCustomName(savedCharacterBody.gameObject, "Weapon");
            }
            else
            {

                if (chargeBar)
                {
                    float targetFill = 0f;
                    if (weaponMachine.state is AssassinateCharge charging)
                    {
                        targetFill = charging.CalcCharge();
                    }
                    chargeBar.fillAmount = targetFill;
                    chargeBar.color = chargeColor;
                }
            }
        }
    }
}
