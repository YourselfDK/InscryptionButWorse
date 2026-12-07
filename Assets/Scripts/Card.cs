using UnityEngine;
using System.Collections;
using System.Collections.Generic;

namespace Productions
{
    [CreateAssetMenu(fileName = "New Card", menuName = "Card")]
    public class Card : ScriptableObject
    {
        public string cardName;
        public List<CardType> cardType;
        public int health;
        public int damage;
        public Sprite cardSprite;
        public List<DamageType> damageType;
        public GameObject prefab;
        public AttackPattern attackPattern;

        public enum CardType
        {
            Beast,
            Undead,
            Magickal,
            Technology,
        }

        public enum DamageType
        {
            Beast,
            Undead,
            Magickal,
            Technology,
        }

        public enum AttackPattern
        {
            Single,
            Multitarget,
            Pronged, // Should function as the goat-thing from Inscryption, hits squares to the left and right of it
            Column,
            Row,
            TwoByTwo,
            FourByFour
        }
    }
}