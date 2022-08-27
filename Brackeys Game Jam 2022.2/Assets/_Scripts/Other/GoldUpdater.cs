using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Padrox
{
    public class GoldUpdater : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        void Awake()
        {
            PlayerData.Instance.OnGoldUpdate += UpdateGoldValue;
            PlayerData.Instance.UpdateGold();
        }

        void UpdateGoldValue(int value)
        {
            _text.text = value.ToString();
        }
    }
}
