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
        public ActiveGift[] Gifts { get; private set; }

        public List<PassiveGift> PassiveGifts { get; private set; }

        public void TriggerPassiveGifts()
        {
            for (int i = 0; i < PassiveGifts.Count; i++)
            {

                if (PassiveGifts[i] != null)
                    PassiveGifts[i].Activate(gameObject);
            }
        }

        public void DeactivatePassiveGifts()
        {
            for (int i = 0; i < PassiveGifts.Count; i++)
            {
                if (PassiveGifts[i] != null)
                    PassiveGifts[i].Deactivate(gameObject);
            }
        }

        void Awake()
        {
            Gifts = new ActiveGift[5];
            PassiveGifts = new List<PassiveGift>();
        }

        void Update()
        {
            for (int i = 0; i < 5; i++)
            {
                if (Gifts[i].Gift != null)
                {
                    switch(Gifts[i].State)
                    {
                        case GiftState.ready:
                            if (Gifts[i].InputInfo > 0.1f)
                            {
                                Gifts[i].Gift.Activate(gameObject);
                                Gifts[i].State = GiftState.active;
                                Gifts[i].ActiveTime = Gifts[i].Gift.activeTime;
                            }
                            break;
                        case GiftState.active:
                            if (Gifts[i].ActiveTime > 0)
                            {
                                Gifts[i].ActiveTime -= Time.deltaTime;
                            }
                            else
                            {
                                Gifts[i].Gift.BeginCooldown(gameObject);
                                Gifts[i].State = GiftState.cooldown;
                                Gifts[i].CooldownTime = Gifts[i].Gift.cooldownTime;
                            }
                            break;
                        case GiftState.cooldown:
                            if (Gifts[i].CooldownTime > 0)
                            {
                                Gifts[i].CooldownTime -= Time.deltaTime;
                            }
                            else
                            {
                                Gifts[i].State = GiftState.ready;
                            }
                            break;
                    }
                }
            }
        }

        public void AddActiveGift(Gift gift, int index)
        {
            Gifts[index].Gift = gift;
        }

        public void AddPassiveGift(PassiveGift gift)
        {
            PassiveGifts.Add(gift);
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
