using System;
using System.Collections.Generic; // Необхідно для роботи з List<T>
using System.Text;

namespace ShopSystemLab4
{
    // Опис класу товару (згідно п. 6 звіту)
    class Product
    {
        public string Name { get; set; }
        public string Category { get; set; }
        public double Price { get; set; }

        public Product(string name, string category, double price)
        {
            Name = name;
            Category = category;
            Price = price;
        }
    }

    class Program
    {
        // Головна колекція для зберігання товарів (змінна products зі звіту)
        static List<Product> products = new List<Product>();

        static void Main(string[] args)
        {
            // Налаштування консолі
            Console.OutputEncoding = Encoding.UTF8;
            Console.Title = "Лабораторна робота №4 | Фурик К.В. КН-21 | ShopSystem";

            // 2. Ініціалізація початковими даними (SeedData)
            SeedData();

            // Головний цикл меню
            bool exit = false;
            while (!exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("=== МАГАЗИН ЕЛЕКТРОНІКИ: СИСТЕМА ОБЛІКУ ===");
                Console.ResetColor();
                Console.WriteLine("1. Показати всі товари (Таблиця)");
                Console.WriteLine("2. Додати новий товар");
                Console.WriteLine("3. Видалити товар (за індексом)");
                Console.WriteLine("4. Пошук товару (за назвою)");
                Console.WriteLine("5. Сортування (Bubble Sort / Native)");
                Console.WriteLine("6. Статистика (Сума, Min, Max, Avg)");
                Console.WriteLine("0. Вихід");
                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1": ShowTable(); break;
                    case "2": AddProduct(); break;
                    case "3": RemoveProduct(); break;
                    case "4": SearchProduct(); break;
                    case "5": SortMenu(); break;
                    case "6": ShowStatistics(); break;
                    case "0": exit = true; break;
                    default:
                        Console.WriteLine("Невірний вибір!");
                        break;
                }

                if (!exit)
                {
                    Console.WriteLine("\nНатисніть Enter для продовження...");
                    Console.ReadLine();
                }
            }
        }

        // Заповнення списку початковими даними (згідно прикладу у звіті)
        static void SeedData()
        {
            products.Add(new Product("Ноутбук Gaming", "Electronics", 45000));
            products.Add(new Product("Мишка", "Accessories", 800));
            products.Add(new Product("Клавіатура", "Accessories", 2500));
            products.Add(new Product("Монітор", "Electronics", 9000));
            products.Add(new Product("USB-хаб", "Accessories", 450));
        }

        // 3. Вивід даних у вигляді таблиці
        static void ShowTable()
        {
            Console.Clear();
            Console.WriteLine("--- СПИСОК ТОВАРІВ ---");
            // Форматування: {індекс, ширина}
            Console.WriteLine("| {0,-3} | {1,-20} | {2,-15} | {3,10} |", "ID", "Назва", "Категорія", "Ціна");
            Console.WriteLine(new string('-', 60));

            if (products.Count == 0)
            {
                Console.WriteLine("Список порожній.");
            }
            else
            {
                for (int i = 0; i < products.Count; i++)
                {
                    Console.WriteLine("| {0,-3} | {1,-20} | {2,-15} | {3,10} грн |",
                        i, products[i].Name, products[i].Category, products[i].Price);
                }
            }
        }

        // Додавання товару
        static void AddProduct()
        {
            Console.WriteLine("\n--- ДОДАВАННЯ ТОВАРУ ---");
            Console.Write("Назва: ");
            string name = Console.ReadLine();

            Console.Write("Категорія: ");
            string cat = Console.ReadLine();

            double price;
            while (true)
            {
                Console.Write("Ціна: ");
                if (double.TryParse(Console.ReadLine(), out price) && price > 0) break;
                Console.WriteLine("Помилка! Введіть коректну ціну.");
            }

            products.Add(new Product(name, cat, price));
            Console.WriteLine("Товар успішно додано!");
        }

        // 5. Видалення товару за індексом
        static void RemoveProduct()
        {
            ShowTable();
            Console.Write("\nВведіть ID (індекс) товару для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int indexToRemove))
            {
                if (indexToRemove >= 0 && indexToRemove < products.Count)
                {
                    Console.WriteLine($"Видалено: {products[indexToRemove].Name}");
                    products.RemoveAt(indexToRemove);
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("Помилка: Невірний індекс!");
                    Console.ResetColor();
                }
            }
            else
            {
                Console.WriteLine("Помилка вводу!");
            }
        }

        // 4. Пошук товару
        static void SearchProduct()
        {
            Console.Write("\nВведіть назву для пошуку: ");
            string searchQuery = Console.ReadLine().ToLower(); // змінна searchQuery зі звіту
            bool found = false;

            Console.WriteLine("\nРезультати пошуку:");
            foreach (var p in products)
            {
                if (p.Name.ToLower().Contains(searchQuery))
                {
                    Console.WriteLine($"- {p.Name} ({p.Category}) - {p.Price} грн");
                    found = true;
                }
            }

            if (!found) Console.WriteLine("Нічого не знайдено.");
        }

        // 6. Меню сортування
        static void SortMenu()
        {
            Console.WriteLine("\nОберіть метод сортування:");
            Console.WriteLine("1. Вбудоване List.Sort (Швидке)");
            Console.WriteLine("2. Власне Bubble Sort (Бульбашка)");
            Console.Write("Вибір: ");
            string sortChoice = Console.ReadLine();

            if (sortChoice == "1")
            {
                // Вбудоване сортування через лямбда-вираз
                products.Sort((x, y) => x.Price.CompareTo(y.Price));
                Console.WriteLine("Відсортовано методом List.Sort!");
                ShowTable();
            }
            else if (sortChoice == "2")
            {
                BubbleSortProducts();
                ShowTable();
            }
            else
            {
                Console.WriteLine("Невірний вибір.");
            }
        }

        // Реалізація Bubble Sort (згідно фрагменту коду зі звіту)
        static void BubbleSortProducts()
        {
            int n = products.Count;
            // Прапорець swapped можна додати для оптимізації, 
            // але у звіті використано класичний подвійний цикл
            for (int i = 0; i < n - 1; i++)
            {
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (products[j].Price > products[j + 1].Price)
                    {
                        // Обмін місцями (використання temp змінної зі звіту)
                        Product temp = products[j];
                        products[j] = products[j + 1];
                        products[j + 1] = temp;
                    }
                }
            }
            Console.WriteLine("Сортування бульбашкою завершено!");
        }

        // 7. Статистика (без LINQ, згідно блок-схеми та коду зі звіту)
        static void ShowStatistics()
        {
            Console.WriteLine("\n--- СТАТИСТИКА СКЛАДУ ---");
            if (products.Count == 0)
            {
                Console.WriteLine("Список порожній.");
                return;
            }

            // Ініціалізація змінних (Variables from report)
            double minPrice = products[0].Price;
            double maxPrice = products[0].Price;
            double totalSum = 0;

            // Цикл foreach для обчислення
            foreach (var p in products)
            {
                totalSum += p.Price;

                if (p.Price < minPrice) minPrice = p.Price;
                if (p.Price > maxPrice) maxPrice = p.Price;
            }

            double avg = totalSum / products.Count;

            Console.WriteLine($"Кількість товарів: {products.Count}");
            Console.WriteLine($"Загальна вартість: {totalSum} грн");
            Console.WriteLine($"Середня ціна: {avg:F2} грн");
            Console.WriteLine($"Найдешевший: {minPrice} грн");
            Console.WriteLine($"Найдорожчий: {maxPrice} грн");
        }
    }
}