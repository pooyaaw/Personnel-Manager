using System;
using System.Collections.Generic;
using System.IO;

namespace SupermarktApp
{
    internal class Item
    {
        public string Id;
        public string Name;
        public string LName;
    }

    internal class ActionManager
    {
        private string filePath = "items.txt";
        public List<Item> items = new List<Item>();

        public ActionManager()
        {
            LoadItems();
        }

        public string Menu()
        {
            Console.Clear();
            Console.WriteLine("1\tInsert");
            Console.WriteLine("2\tDisplay all");
            Console.WriteLine("3\tSearch by ID");
            Console.WriteLine("4\tDelete by ID");
            Console.WriteLine("5\tEdit by ID");
            Console.WriteLine("6\tSave manually");
            Console.WriteLine("0\tExit");
            Console.WriteLine("Select an option:");
            return Console.ReadLine();
        }

        public void Insert()
        {
            Item item = new Item();

            Console.Write("Enter ID: ");
            item.Id = Console.ReadLine();

            Console.Write("Enter Name: ");
            item.Name = Console.ReadLine();

            Console.Write("Enter LName: ");
            item.LName = Console.ReadLine();

            items.Add(item);

            Console.WriteLine("Item added.");
            Console.ReadKey();
        }

        public void Display()
        {
            Console.Clear();

            if (items.Count == 0)
            {
                Console.WriteLine("No items found.");
            }
            else
            {
                Console.WriteLine("ID\tName\tLName");
                Console.WriteLine("----------------------------");

                foreach (Item item in items)
                {
                    Console.WriteLine(item.Id + "\t" + item.Name + "\t" + item.LName);
                }
            }

            Console.ReadKey();
        }

        public void Search()
        {
            Console.Write("Enter ID to search: ");
            string id = Console.ReadLine();

            foreach (Item item in items)
            {
                if (item.Id == id)
                {
                    Console.WriteLine("Found:");
                    Console.WriteLine(item.Id + " " + item.Name + " " + item.LName);
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("Item not found.");
            Console.ReadKey();
        }

        public void Delete()
        {
            Console.Write("Enter ID to delete: ");
            string id = Console.ReadLine();

            for (int i = 0; i < items.Count; i++)
            {
                if (items[i].Id == id)
                {
                    items.RemoveAt(i);
                    Console.WriteLine("Item deleted.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("Item not found.");
            Console.ReadKey();
        }

        public void Edit()
        {
            Console.Write("Enter ID to edit: ");
            string id = Console.ReadLine();

            foreach (Item item in items)
            {
                if (item.Id == id)
                {
                    Console.Write("New Name (leave empty to keep): ");
                    string newName = Console.ReadLine();
                    if (newName != "")
                        item.Name = newName;

                    Console.Write("New LName (leave empty to keep): ");
                    string newLName = Console.ReadLine();
                    if (newLName != "")
                        item.LName = newLName;

                    Console.WriteLine("Item updated.");
                    Console.ReadKey();
                    return;
                }
            }

            Console.WriteLine("Item not found.");
            Console.ReadKey();
        }

        public void SaveItems()
        {
            StreamWriter writer = new StreamWriter(filePath);

            foreach (Item item in items)
            {
                writer.WriteLine(item.Id + ";" + item.Name + ";" + item.LName);
            }

            writer.Close();

            Console.WriteLine("Data saved.");
            Console.ReadKey();
        }

        public void LoadItems()
        {
            if (!File.Exists(filePath))
                return;

            StreamReader reader = new StreamReader(filePath);

            string line;
            while ((line = reader.ReadLine()) != null)
            {
                string[] parts = line.Split(';');

                if (parts.Length == 3)
                {
                    Item item = new Item();
                    item.Id = parts[0];
                    item.Name = parts[1];
                    item.LName = parts[2];

                    items.Add(item);
                }
            }

            reader.Close();
        }
    }

    internal class Program
    {
        static void Main()
        {
            ActionManager manager = new ActionManager();
            bool exit = false;

            while (!exit)
            {
                string choice = manager.Menu();

                switch (choice)
                {
                    case "1":
                        manager.Insert();
                        break;
                    case "2":
                        manager.Display();
                        break;
                    case "3":
                        manager.Search();
                        break;
                    case "4":
                        manager.Delete();
                        break;
                    case "5":
                        manager.Edit();
                        break;
                    case "6":
                        manager.SaveItems();
                        break;
                    case "0":
                        exit = true;
                        break;
                }
            }
        }
    }
}
