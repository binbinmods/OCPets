using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Linq;
// using Obeliskial_Content;
// using Obeliskial_Essentials;
using System.IO;
using static UnityEngine.Mathf;
using UnityEngine.TextCore.LowLevel;
using static OCPets.Plugin;
using System.Collections.ObjectModel;
using UnityEngine;

namespace OCPets
{
    public class OCPetsFunctions
    {

        public static List<LootItem> GetSimplePetLootTable()
        {
            Dictionary<Enums.CardRarity, float> petRarityChances = new()
            {
                { Enums.CardRarity.Common, 9f },
                { Enums.CardRarity.Uncommon, 3f },
                { Enums.CardRarity.Rare, 2f },
                { Enums.CardRarity.Epic, 1f },
                { Enums.CardRarity.Mythic, 0.5f }
            };
            List<LootItem> items = new();
            List<string> petIds = Globals.Instance.CardListByType[Enums.CardType.Pet];
            foreach (string pet in petIds)
            {
                CardData cardData = Globals.Instance.GetCardData(pet);
                if (cardData == null) continue;
                LootItem lootItem = new()
                {
                    LootPercent = petRarityChances[cardData.CardRarity],
                    LootCard = cardData,
                    LootType = Enums.CardType.Pet,
                    LootRarity = cardData.CardRarity
                };
                items.Add(lootItem);
            }
            return items;
        }

        public static List<LootItem> GetNewPetLootTable()
        {
            Dictionary<Enums.CardRarity, float> petRarityChances = new()
            {
                { Enums.CardRarity.Common, 100f },
                { Enums.CardRarity.Uncommon, 60f },
                { Enums.CardRarity.Rare, 40f },
                { Enums.CardRarity.Epic, 20f },
                { Enums.CardRarity.Mythic, 10f }
            };
            List<LootItem> items = new();
            List<string> petIds = Globals.Instance.CardListByType[Enums.CardType.Pet];
            foreach (string pet in petIds)
            {
                CardData cardData = Globals.Instance.GetCardData(pet);
                if (cardData == null) continue;
                LootItem lootItem = new()
                {
                    LootPercent = petRarityChances[cardData.CardRarity],
                    LootCard = cardData,
                    LootType = Enums.CardType.Pet,
                    LootRarity = cardData.CardRarity
                };
                items.Add(lootItem);
            }
            return items;
        }


    }
}

