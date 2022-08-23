using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Padrox.Gifts
{
    public class GiftsHolder : MonoBehaviour
    {
        [SerializeField]
        private List<PassiveGift> passiveGifts = new List<PassiveGift>();

        [Space]

        public Gift _gift;
        float _cooldownTime;
        float _activeTime;
        float _inputInfo;

        enum GiftState
        {
            ready,
            active,
            cooldown,
        }
        GiftState state = GiftState.ready;

        PlayerInput _playerInput;

        public void TriggerPassiveGifts()
        {
            for (int i = 0; i < passiveGifts.Count; i++)
            {
                passiveGifts[i].Activate(gameObject);
            }
        }

        void Update()
        {
            switch(state)
            {
                case GiftState.ready:
                    if (_inputInfo > 0.1f)
                    {
                        _gift.Activate(gameObject);
                        state = GiftState.active;
                        _activeTime = _gift.activeTime;
                    }
                    break;
                case GiftState.active:
                    if (_activeTime > 0)
                    {
                        _activeTime -= Time.deltaTime;
                    }
                    else
                    {

                        _gift.BeginCooldown(gameObject);
                        state = GiftState.cooldown;
                        _cooldownTime = _gift.cooldownTime;
                    }
                    break;
                case GiftState.cooldown:
                    if (_cooldownTime > 0)
                    {
                        _cooldownTime -= Time.deltaTime;
                    }
                    else
                    {
                        state = GiftState.ready;
                    }
                    break;
            }
        }

        public void OnGiftInputInfo(InputAction.CallbackContext ctx)
        {
            _inputInfo = ctx.ReadValue<float>();
        }
    }
}
