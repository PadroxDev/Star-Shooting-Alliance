using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Padrox.Gifts
{

    [CreateAssetMenu(fileName = "DashGift", menuName = "Gifts/Actives/Dash")]
    public class DashGift : Gift
    {
        public float dashVelocity;

        public override void Activate(GameObject parent)
        {
            ControllerComponent controller = parent.GetComponent<ControllerComponent>();
            BrainComponent brain = parent.GetComponent<BrainComponent>();

            controller.Dash(brain.Direction, dashVelocity);
        }
    }
}
