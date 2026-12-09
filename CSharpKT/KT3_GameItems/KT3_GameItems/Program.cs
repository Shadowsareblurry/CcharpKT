using System;
using System.Collections.Generic;

namespace KT3
{
    class Program
    {
        static void Main()
        {
            Inventory inventory = new Inventory();

            inventory.AddItem(new GameItem("Меч", Rarity.Common, "Простой стальной меч"));
            inventory.AddItem(new GameItem("Зелье", Rarity.Rare, "Зелье лечения"));
            inventory.AddItem(new GameItem("Меч", Rarity.Common, "Простой стальной меч"));
            inventory.AddItem(new GameItem("Кольцо", Rarity.Special, "Кольцо невидимости"));
            inventory.AddItem(new GameItem("Амулет", Rarity.Legendary, "Амулет дракона"));

            Console.WriteLine("Мечей в инвентаре: " + inventory.GetItemsCount("Меч"));

            try
            {
                inventory.AddItem(new GameItem("Амулет", Rarity.Legendary, "Амулет дракона"));
            }
            catch (DoubleLegendaryException e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
            }

            GameItem taken = inventory.GetItem("Меч");
            Console.WriteLine("Получен: " + taken.Name + " (" + taken.Rarity + ") — " + taken.Description);
            Console.WriteLine("Мечей осталось: " + inventory.GetItemsCount("Меч"));

            try
            {
                inventory.GetItem("Щит");
            }
            catch (InvalidArgumentException e)
            {
                Console.WriteLine("Ошибка: " + e.Message);
            }

            List<GameItem> swords = inventory.GetAllItems("Меч");
            Console.WriteLine("GetAllItems(\"Меч\"): забрали " + swords.Count + " шт.");
            for (int i = 0; i < swords.Count; i++)
            {
                Console.WriteLine("  - " + swords[i].Name + " (" + swords[i].Rarity + ")");
            }

            Console.WriteLine("Осталось: зелий " + inventory.GetItemsCount("Зелье")
                + ", колец " + inventory.GetItemsCount("Кольцо")
                + ", амулетов " + inventory.GetItemsCount("Амулет"));
        }
    }
}
