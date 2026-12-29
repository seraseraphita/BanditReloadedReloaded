using RoR2;

using System.Collections.Generic;
using UnityEngine;

namespace BanditReloadedReloaded.Components
{
    public class HidePistolMesh : MonoBehaviour
    {
        private GameObject pistolChild;
        private GameObject pistolHipChild;

        private float timer;

        private void OnEnable()
        {
            ModelLocator ml = GetComponent<ModelLocator>();
            if (ml && ml.modelTransform)
            {
                ChildLocator cl = ml.modelTransform.gameObject.GetComponent<ChildLocator>();
                if (cl)
                {
                    var pistolTransform = cl.FindChild("PistolMeshHand");
                    if (pistolTransform)
                    {
                        pistolChild = pistolTransform.gameObject;
                    }

                    var pistolHipTransform = cl.FindChild("PistolMeshHip");
                    if (pistolHipTransform)
                    {
                        pistolHipChild = pistolHipTransform.gameObject;
                    }
                }
            }
        }

        private void FixedUpdate()
        {
            if (timer > 0f)
            {
                timer -= Time.fixedDeltaTime;
                if (timer <= 0f)
                {
                    HidePistolInternal();
                }
            }
        }

        public void CancelHide()
        {
            timer = 0f;
        }

        public void HidePistolAfterDelay(float delay)
        {
            timer = delay;

            if (timer <= 0f)
            {
                HidePistolInternal();
            }
        }

        private void HidePistolInternal()
        {
            if (pistolChild)
            {
                pistolChild.SetActive(false);
            }

            if (pistolHipChild)
            {
                pistolHipChild.SetActive(true);
            }
        }
    }
}