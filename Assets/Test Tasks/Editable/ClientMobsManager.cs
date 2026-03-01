using System.Collections.Generic;
using TestTask.NonEditable;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace TestTask.Editable
{
    public class ClientMobsManager : MonoBehaviour
    {
        [System.Serializable]
        public class MonsterSpriteEntry
        {
            public MonsterNames MonsterType;
            public Sprite sprite;
        }


        public static ClientMobsManager Instance { get; private set; }

        [Header("UI")]
        [SerializeField]
        private Image ImageMonsterContaier;
        [SerializeField]
        private Image healthFillImage;
        [SerializeField]
        private TMP_Text MonsterText;
        [SerializeField]
        private float Damage;

        private MonsterData Monster;
        private MonsterNames PrevMonsterType;

        [Header("Monster Sprites")]
        public List<MonsterSpriteEntry> MonsterImages; //list for monsters images

        // This function is called from ClientPacketsHandler
        // when the server sends monster data
        public void CreateOrUpdateMonster(int id, MonsterNames type, float maxHp, float currentHp)
        {
            //created local monster data 
            Monster = new MonsterData(id, type, maxHp, currentHp);

            //getting the name and image
            ShowMonsterNameAndImage();
        }

       //this function shows the name and image
        public void ShowMonsterNameAndImage()
        {
            //safety purposes 
            if (Monster == null)
            {
                if (healthFillImage != null) healthFillImage.fillAmount = 0;
                return;
            }
            //using image fill calculating the health percentage from 0 - 1
            float ratio = Monster.MonsterCurrentHealth / Monster.MonsterMaxHealth;

            // update monster name
            MonsterText.text = Monster.MonsterName;
            //health bar update
            if (healthFillImage != null)
                healthFillImage.fillAmount = ratio;
            //created enum for each monsters 
            foreach (var entry in MonsterImages)
            {
                if (entry.MonsterType == Monster.MonsterType)
                {
                    ImageMonsterContaier.sprite = entry.sprite;
                    break;
                }
            }

        }

        // Called by UI button
        public void DealDamage()
        {
            if (Monster == null) // safety check
                return;

            float damageAmount = Damage; 

            ClientPacketsHandler.SendMonsterDamage(Monster.MonsterId, damageAmount);
        }

        private void Awake()
        {
            Instance = this;
        }


    }
  
}
