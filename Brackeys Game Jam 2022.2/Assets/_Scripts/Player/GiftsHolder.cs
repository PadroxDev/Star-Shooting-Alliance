using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox.Gifts
{
    public enum GiftState
    {
        ready,
        active,
        cooldown,
    }

    public class GiftsHolder : MonoBehaviour
    {
        public ActiveGift[] Gifts = new ActiveGift[5];

        [Space]

        [SerializeField]
        private List<PassiveGift> passiveGifts = new List<PassiveGift>();

        public void TriggerPassiveGifts()
        {
            for (int i = 0; i < passiveGifts.Count; i++)
            {
                passiveGifts[i].Activate(gameObject);
            }
        }

        void Update()
        {
            for (int i = 0; i < 5; i++)
            {
                ActiveGift gift = Gifts[i];
                if (gift.Gift != null)
                {
                    switch(gift.State)
                    {
                        case GiftState.ready:
                            if (gift.InputInfo > 0.1f)
                            {
                                gift.Gift.Activate(gameObject);
                                gift.State = GiftState.active;
                                gift.ActiveTime = gift.Gift.activeTime;
                            }
                            break;
                        case GiftState.active:
                            if (gift.ActiveTime > 0)
                            {
                                gift.ActiveTime -= Time.deltaTime;
                            }
                            else
                            {
                                gift.Gift.BeginCooldown(gameObject);
                                gift.State = GiftState.cooldown;
                                gift.CooldownTime = gift.Gift.cooldownTime;
                            }
                            break;
                        case GiftState.cooldown:
                            if (gift.CooldownTime > 0)
                            {
                                gift.CooldownTime -= Time.deltaTime;
                            }
                            else
                            {
                                gift.State = GiftState.ready;
                            }
                            break;
                    }
                }
            }
        }

        public void OnGiftA(InputAction.CallbackContext ctx)
        {
            Gifts[0].InputInfo = ctx.ReadValue<float>();
        }

        public void OnGiftB(InputAction.CallbackContext ctx)
        {
            Gifts[1].InputInfo = ctx.ReadValue<float>();
        }

        public void OnGiftC(InputAction.CallbackContext ctx)
        {
            Gifts[2].InputInfo = ctx.ReadValue<float>();
        }

        public void OnGiftD(InputAction.CallbackContext ctx)
        {
            Gifts[3].InputInfo = ctx.ReadValue<float>();
        }

        public void OnGiftE(InputAction.CallbackContext ctx)
        {
            Gifts[4].InputInfo = ctx.ReadValue<float>();
        }

        [Serializable]
        public struct ActiveGift
        {
            public Gift Gift;
            public float CooldownTime;
            public float ActiveTime;
            public float InputInfo;
            public GiftState State;
        }
    }
}
