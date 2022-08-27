using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

namespace Padrox
{
    public class GoldUpdater : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _text;

        void Start()
        {
            PlayerData.Instance.OnGoldUpdate += UpdateGoldValue;
        }

        void UpdateGoldValue(int value)
        {
            _text.text = value.ToString();
        }
    }
}
