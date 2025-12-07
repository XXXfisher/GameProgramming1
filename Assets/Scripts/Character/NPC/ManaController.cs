using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Character.NPC
{
    public class ManaController : MonoBehaviour
    {
        public Image manaBar;
        private float mana = 100;
        public float maxMana = 100;

        private void Start()
        {
            Init();
        }

        public void Init()
        {
            SetMana(maxMana);
        }

        public void TakeDamage(float damage)
        {
            mana -= damage;
            if (mana < 0) mana = 0;
            SetMana(mana);
        }

        private void SetMana(float newMana)
        {
            mana = newMana;
            manaBar.fillAmount = mana / newMana;
            // manaText.text = "Mana: " + mana.ToString("0");
        }
    }
}