using System;

namespace MyListProject
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== ТЕСТИРОВАНИЕ КЛАССА MyList ===");
            
            TestBasicOperations();
            TestOverloadedOperators();
            TestIndexer();
            TestExtensionMethods();
            
            Console.WriteLine("\n=== ВСЕ ТЕСТЫ ЗАВЕРШЕНЫ ===");
        }

        static void TestBasicOperations()
        {
            Console.WriteLine("\n--- ТЕСТИРОВАНИЕ ОСНОВНЫХ ОПЕРАЦИЙ ---");
            
            // Создание списков
            MyList list1 = new MyList(new object[] { 1, 2, 3 });
            MyList list2 = new MyList(new object[] { "a", "b", "c" });
            
            Console.WriteLine("Исходные списки:");
            Console.Write("list1: "); list1.Print();
            Console.Write("list2: "); list2.Print();
            Console.WriteLine($"Количество элементов в list1: {list1.Count}");
            Console.WriteLine($"Емкость list1: {list1.Capacity}");

            // Добавление элементов
            list1.Add(4);
            list2.Add("d");
            Console.WriteLine("\nПосле добавления элементов:");
            Console.Write("list1: "); list1.Print();
            Console.Write("list2: "); list2.Print();

            // Добавление в начало
            list1.AddToFront(0);
            Console.WriteLine("\nПосле добавления 0 в начало list1:");
            Console.Write("list1: "); list1.Print();

            // Удаление первого элемента
            list2.RemoveFirst();
            Console.WriteLine("После удаления первого элемента из list2:");
            Console.Write("list2: "); list2.Print();

            // Проверка содержания элемента
            Console.WriteLine($"\nlist1 содержит 2: {list1.Contains(2)}");
            Console.WriteLine($"list1 содержит 10: {list1.Contains(10)}");
        }

        static void TestOverloadedOperators()
        {
            Console.WriteLine("\n--- ТЕСТИРОВАНИЕ ПЕРЕГРУЖЕННЫХ ОПЕРАТОРОВ ---");
            
            MyList list1 = new MyList(new object[] { 1, 2, 3 });
            MyList list2 = new MyList(new object[] { "x", "y", "z" });
            MyList list3 = new MyList(new object[] { 1, 2, 3 });

            // Оператор + (item + list)
            Console.WriteLine("1. Оператор + (item + list):");
            MyList result1 = 0 + list1;
            Console.Write("0 + list1 = "); result1.Print();
            Console.Write("Исходный list1: "); list1.Print();

            // Оператор -- (--list)
            Console.WriteLine("\n2. Оператор -- (--list):");
            MyList result2 = --list2;
            Console.Write("--list2 = "); result2.Print();
            Console.Write("Исходный list2: "); list2.Print();

            // Операторы == и !=
            Console.WriteLine("\n3. Операторы == и !=:");
            Console.WriteLine($"list1 == list2: {list1 == list2}");
            Console.WriteLine($"list1 != list2: {list1 != list2}");
            Console.WriteLine($"list1 == list3: {list1 == list3}");
            Console.WriteLine($"list1 != list3: {list1 != list3}");

            // Оператор * (объединение списков)
            Console.WriteLine("\n4. Оператор * (объединение списков):");
            MyList numbers = new MyList(new object[] { 1, 2, 3 });
            MyList letters = new MyList(new object[] { "A", "B", "C" });
            MyList combined = numbers * letters;
            Console.Write("numbers * letters = "); combined.Print();
            Console.Write("Исходный numbers: "); numbers.Print();
            Console.Write("Исходный letters: "); letters.Print();
        }

        static void TestIndexer()
        {
            Console.WriteLine("\n--- ТЕСТИРОВАНИЕ ИНДЕКСАТОРА ---");
            
            MyList list = new MyList(new object[] { 10, 20, 30, 40, 50 });
            Console.Write("Исходный список: "); list.Print();

            // Чтение через индексатор
            Console.WriteLine($"list[0] = {list[0]}");
            Console.WriteLine($"list[2] = {list[2]}");
            Console.WriteLine($"list[4] = {list[4]}");

            // Запись через индексатор
            list[1] = 999;
            list[3] = "hello";
            Console.WriteLine("\nПосле изменений через индексатор:");
            Console.Write("list: "); list.Print();

            // Обработка исключений
            try
            {
                Console.WriteLine($"list[10] = {list[10]}");
            }
            catch (IndexOutOfRangeException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static void TestExtensionMethods()
        {
            Console.WriteLine("\n--- ТЕСТИРОВАНИЕ МЕТОДОВ РАСШИРЕНИЯ ---");
            
            // Метод расширения для string
            Console.WriteLine("1. Метод расширения для string (CountCapitalizedWords):");
            
            string[] testStrings = {
                "Hello World! This Is A Test String.",
                "multiple words with Capital letters",
                "all lowercase words here",
                "",
                "SingleWord"
            };

            foreach (string testString in testStrings)
            {
                int count = testString.CountCapitalizedWords();
                Console.WriteLine($"Строка: \"{testString}\"");
                Console.WriteLine($"Слов с заглавной буквы: {count}\n");
            }

            // Метод расширения для MyList
            Console.WriteLine("2. Метод расширения для MyList (HasDuplicates):");
            
            MyList noDuplicates = new MyList(new object[] { 1, 2, 3, 4, 5 });
            MyList withDuplicates = new MyList(new object[] { 1, 2, 2, 3, 4 });
            MyList stringDuplicates = new MyList(new object[] { "a", "b", "a", "c" });

            Console.Write("noDuplicates: "); noDuplicates.Print();
            Console.WriteLine($"Есть дубликаты: {noDuplicates.HasDuplicates()}");

            Console.Write("withDuplicates: "); withDuplicates.Print();
            Console.WriteLine($"Есть дубликаты: {withDuplicates.HasDuplicates()}");

            Console.Write("stringDuplicates: "); stringDuplicates.Print();
            Console.WriteLine($"Есть дубликаты: {stringDuplicates.HasDuplicates()}");

            // Дополнительный тест метода GetUniqueElements
            Console.WriteLine("\n3. Дополнительный метод расширения (GetUniqueElements):");
            Console.Write("Исходный список с дубликатами: "); withDuplicates.Print();
            MyList unique = withDuplicates.GetUniqueElements();
            Console.Write("Уникальные элементы: "); unique.Print();
        }
    }
}