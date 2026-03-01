using System;
using TestTask.Editable;
using TestTask.NonEditable;
using UnityEngine;
using Random = UnityEngine.Random;

namespace TestTask.Editable
{
    public class ServerMobsManager
    {
        [field: SerializeField] public MonsterData MonsterData { get; private set; }
        private MonsterNames PrevMonsterType;
        public ServerMobsManager()
        {
            MonsterData = SpawnMonster();
        }

        public MonsterData SpawnMonster()
        {
            MonsterNames newType;

            // Keep generating until it is unique from the last monster
            do
            {
                var monsterId = Random.Range(1, 1000);
                newType = MonsterNameExtensions.MonsterTypeFromId(monsterId);
            }
            while (newType == PrevMonsterType);

            PrevMonsterType = newType; // to store the last monster so that it will not repeat 

            var monsterMaxHealth = Random.Range(50, 201);
            var monsterCurrentHealth = monsterMaxHealth;

            MonsterData = new MonsterData(
                Random.Range(1, 1000),
                newType,
                monsterMaxHealth,
                monsterCurrentHealth
            );

            MonsterData.MonsterDeath += OnMonsterDied;

            return MonsterData;
        }

        public void OnMonsterDied()
        {
            MonsterData.MonsterDeath -= OnMonsterDied;
            MonsterData = SpawnMonster();
        }
    }
}  
