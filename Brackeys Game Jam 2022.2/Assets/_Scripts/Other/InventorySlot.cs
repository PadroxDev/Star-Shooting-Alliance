using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Padrox.Allies;

namespace Padrox
{
    public class InventorySlot : MonoBehaviour
    {
        public Image icon;
        public TextMeshProUGUI nameText;
        public Image backgroundImage;
        public Button button;
        public Image equippedTick;

        public bool Equipped = false;

        public Ally ally { get; private set; }

        public void Init(InventoryUI sender, Ally newAlly)
        {
            ally = newAlly;

            icon.sprite = ally.sprite;
            icon.enabled = true;
            nameText.text = ally.name;
            backgroundImage.color = sender.GetRarityColor(ally.rarity);
            button.interactable = true;
            equippedTick.enabled = Equipped;
        }

        public void ClearSlot()
        {
            ally = null;

            icon.sprite = null;
            icon.enabled = false;
            nameText.text = "";
            backgroundImage.color = Color.white;
            button.interactable = false;
            equippedTick.enabled = false;
        }

        public void UpdateTick()
        {
            equippedTick.enabled = Equipped;
        }
    }
}
