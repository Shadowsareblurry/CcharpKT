using System;

namespace KT3
{
    public enum Rarity
    {
        Common,
        Rare,
        Special,
        Legendary
    }

    public class GameItem
    {
        public string Name;
        public Rarity Rarity;
        public string Description;

        public GameItem(string name, Rarity rarity, string description)
        {
            Name = name;
            Rarity = rarity;
            Description = description;
        }
    }
}
