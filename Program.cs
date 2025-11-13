using System;
using System.Collections.Generic;
using System.Linq;
using System.Diagnostics;
using System.IO;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace ConsoleApp26
{
    // ========== РАЗДЕЛ 1: ДЕЛЕГАТЫ (1-25) ==========

    class Task1_SimpleMathDelegate
    {
        public delegate int MathOperation(int a, int b);

        static int Add(int x, int y) => x + y;
        static int Subtract(int x, int y) => x - y;
        static int Multiply(int x, int y) => x * y;
        static int Divide(int x, int y) => y != 0 ? x / y : 0;

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 1: Простой делегат для операций с числами ===\n");

            MathOperation operation = Add;
            Console.WriteLine($"5 + 3 = {operation(5, 3)}");

            operation = Subtract;
            Console.WriteLine($"5 - 3 = {operation(5, 3)}");

            operation = Multiply;
            Console.WriteLine($"5 * 3 = {operation(5, 3)}");

            operation = Divide;
            Console.WriteLine($"15 / 3 = {operation(15, 3)}");

            Console.WriteLine("\n--- Массив операций ---\n");
            MathOperation[] operations = { Add, Subtract, Multiply, Divide };
            string[] names = { "Сложение", "Вычитание", "Умножение", "Деление" };

            for (int i = 0; i < operations.Length; i++)
            {
                Console.WriteLine($"{names[i]}: 10 и 2 = {operations[i](10, 2)}");
            }
        }
    }

    class Task2_ArithmeticDelegate
    {
        public delegate void ArithmeticOp(int a, int b);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 2: Делегат для арифметических операций ===\n");

            ArithmeticOp operation = (x, y) => Console.WriteLine($"Сумма: {x + y}");
            operation(10, 5);

            operation = (x, y) => Console.WriteLine($"Разница: {x - y}");
            operation(10, 5);

            operation = (x, y) => Console.WriteLine($"Произведение: {x * y}");
            operation(10, 5);

            operation = (x, y) =>
            {
                if (y != 0)
                    Console.WriteLine($"Частное: {x / y}");
                else
                    Console.WriteLine("Ошибка: деление на ноль");
            };
            operation(10, 5);
        }
    }

    class Task3_MessageDelegate
    {
        public delegate void MessageOutput(string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 3: Делегат для вывода сообщений ===\n");

            MessageOutput output = (msg) => Console.WriteLine($"[INFO] {msg}");
            output("Приложение запущено");

            output = (msg) => Console.WriteLine($"[WARNING] {msg}");
            output("Обнаружено предупреждение");

            output = (msg) => Console.WriteLine($"[ERROR] {msg}");
            output("Произошла ошибка");

            output = (msg) => Console.WriteLine($"[DEBUG] {msg}");
            output("Информация для отладки");
        }
    }

    class Task4_PredicateDelegate
    {
        public delegate bool PredicateFunc<T>(T value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 4: Делегат для проверки условия (Predicate) ===\n");

            PredicateFunc<int> isEven = (n) => n % 2 == 0;
            PredicateFunc<int> isPositive = (n) => n > 0;
            PredicateFunc<string> isEmpty = (s) => string.IsNullOrEmpty(s);

            Console.WriteLine($"5 четное? {isEven(5)}");
            Console.WriteLine($"8 четное? {isEven(8)}");
            Console.WriteLine($"-3 положительное? {isPositive(-3)}");
            Console.WriteLine($"10 положительное? {isPositive(10)}");
            Console.WriteLine($"'hello' пусто? {isEmpty("hello")}");
            Console.WriteLine($"'' пусто? {isEmpty("")}");
        }
    }

    class Task5_ActionDelegate
    {
        public delegate void MessagePrinter(string message);
        public delegate void NumberProcessor(int number);

        static void PrintMessage(string msg) => Console.WriteLine($"[INFO] {msg}");
        static void LogMessage(string msg) => Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss}: {msg}");
        static void ProcessNumber(int num) => Console.WriteLine($"Число: {num}, Квадрат: {num * num}, Куб: {num * num * num}");
        static void PrintToFile(int value) => Console.WriteLine($"Запись в файл: {value}");

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 5: Action делегат ===\n");

            Console.WriteLine("--- Встроенный Action<string> ---\n");
            Action<string> printAction = Console.WriteLine;
            printAction("Hello от Action делегата");

            Console.WriteLine("\n--- Action с двумя параметрами ---\n");
            Action<string, int> displayInfo = (name, age) =>
            {
                Console.WriteLine($"Имя: {name}, Возраст: {age}");
            };
            displayInfo("Иван", 25);
            displayInfo("Мария", 30);

            Console.WriteLine("\n--- Пользовательский делегат MessagePrinter ---\n");
            MessagePrinter printer = PrintMessage;
            printer("Задача выполнена успешно");

            Console.WriteLine("\n--- Многоадресный Action ---\n");
            Action<string> multiAction = PrintMessage;
            multiAction += LogMessage;
            multiAction("Работа с файлами");

            Console.WriteLine("\n--- NumberProcessor для разных операций ---\n");
            NumberProcessor processor = ProcessNumber;
            processor(5);
            processor += PrintToFile;
            processor(10);

            Console.WriteLine("\n--- ForEach с Action ---\n");
            List<string> namesList = new List<string> { "Alice", "Bob", "Charlie" };
            namesList.ForEach(nm => Console.WriteLine($"  - {nm}"));

            Console.WriteLine("\n--- Action с условиями ---\n");
            Action<int> conditionalAction = (num) =>
            {
                if (num % 2 == 0)
                    Console.WriteLine($"{num} - четное число");
                else
                    Console.WriteLine($"{num} - нечетное число");
            };
            conditionalAction(7);
            conditionalAction(12);

            Console.WriteLine("\n--- Система уведомлений ---\n");
            Action<string> notificationSystem = null;
            notificationSystem += msg => Console.WriteLine($"[EMAIL] Отправка письма: {msg}");
            notificationSystem += msg => Console.WriteLine($"[SMS] Отправка SMS: {msg}");
            notificationSystem += msg => Console.WriteLine($"[PUSH] Отправка пушнотификации: {msg}");

            notificationSystem("Важное сообщение");
        }
    }

    class Task6_FuncDelegate
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 6: Func делегат для преобразования ===\n");

            Func<int, int> square = x => x * x;
            Func<string, string> toUpper = s => s.ToUpper();
            Func<int, int, int> add = (a, b) => a + b;

            Console.WriteLine($"Квадрат 5: {square(5)}");
            Console.WriteLine($"Квадрат 8: {square(8)}");
            Console.WriteLine($"'hello' в верхний регистр: {toUpper("hello")}");
            Console.WriteLine($"10 + 20 = {add(10, 20)}");

            Console.WriteLine("\n--- Func с условиями ---\n");
            Func<int, bool> isValid = n => n > 0 && n < 100;
            Console.WriteLine($"50 валидно? {isValid(50)}");
            Console.WriteLine($"150 валидно? {isValid(150)}");
        }
    }

    class Task7_FilterDelegate
    {
        public delegate bool Filter<T>(T item);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 7: Делегат для фильтрации коллекции ===\n");

            List<int> numbers = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            Filter<int> isEven = x => x % 2 == 0;
            Filter<int> isGreaterThanFive = x => x > 5;

            var evenNumbers = numbers.FindAll(new System.Predicate<int>(isEven));
            Console.WriteLine("Четные числа: " + string.Join(", ", evenNumbers));

            var greaterThanFive = numbers.FindAll(new System.Predicate<int>(isGreaterThanFive));
            Console.WriteLine("Числа > 5: " + string.Join(", ", greaterThanFive));
        }
    }

    class Task8_CallbackDelegate
    {
        public delegate void AsyncCallback(bool success, string result);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 8: Делегат callback для асинхронной операции ===\n");

            AsyncCallback callback = (success, result) =>
            {
                if (success)
                    Console.WriteLine($"Успех: {result}");
                else
                    Console.WriteLine($"Ошибка: {result}");
            };

            SimulateAsync(callback);
            System.Threading.Thread.Sleep(1500);
        }

        static void SimulateAsync(AsyncCallback callback)
        {
            Task.Run(() =>
            {
                System.Threading.Thread.Sleep(1000);
                callback(true, "Операция завершена успешно");
            });
        }
    }

    class Task9_SortingDelegate
    {
        public class Student
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public double GPA { get; set; }

            public override string ToString() => $"{Name,-15} Age: {Age,2}  GPA: {GPA:F2}";
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 9: Делегат для сортировки объектов ===\n");

            List<Student> students = new List<Student>
            {
                new Student { Name = "Alice", Age = 22, GPA = 3.8 },
                new Student { Name = "Bob", Age = 20, GPA = 3.5 },
                new Student { Name = "Charlie", Age = 23, GPA = 3.9 },
                new Student { Name = "Diana", Age = 21, GPA = 3.6 }
            };

            Console.WriteLine("Исходный список:\n");
            foreach (var s in students) Console.WriteLine(s);

            Console.WriteLine("\n--- Сортировка по имени (A-Z) ---\n");
            List<Student> sortedByName = new List<Student>(students);
            Comparison<Student> byName = (a, b) => a.Name.CompareTo(b.Name);
            sortedByName.Sort(byName);
            foreach (var s in sortedByName) Console.WriteLine(s);

            Console.WriteLine("\n--- Сортировка по возрасту (возрастание) ---\n");
            List<Student> sortedByAge = new List<Student>(students);
            Comparison<Student> byAge = (a, b) => a.Age.CompareTo(b.Age);
            sortedByAge.Sort(byAge);
            foreach (var s in sortedByAge) Console.WriteLine(s);

            Console.WriteLine("\n--- Сортировка по GPA (убывание) ---\n");
            List<Student> sortedByGPA = new List<Student>(students);
            Comparison<Student> byGPADesc = (a, b) => b.GPA.CompareTo(a.GPA);
            sortedByGPA.Sort(byGPADesc);
            foreach (var s in sortedByGPA) Console.WriteLine(s);

            Console.WriteLine("\n--- LINQ сортировка (GPA DESC, Name ASC) ---\n");
            var linqSorted = students
                .OrderByDescending(s => s.GPA)
                .ThenBy(s => s.Name)
                .ToList();
            foreach (var s in linqSorted) Console.WriteLine(s);
        }
    }

    class Task10_ErrorHandler
    {
        public delegate void ErrorHandler(Exception ex);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 10: Делегат для обработки ошибок ===\n");

            ErrorHandler errorHandler = (ex) =>
            {
                Console.WriteLine($"[ERROR] Тип: {ex.GetType().Name}");
                Console.WriteLine($"[ERROR] Сообщение: {ex.Message}");
            };

            try
            {
                int result = 10 / int.Parse("0");
            }
            catch (Exception ex)
            {
                errorHandler(ex);
            }

            try
            {
                int[] arr = new int[5];
                int val = arr[10];
            }
            catch (Exception ex)
            {
                errorHandler(ex);
            }
        }
    }

    class Task11_StringTransform
    {
        public delegate string StringTransformer(string input);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 11: Делегат для преобразования строк ===\n");

            StringTransformer toUpper = s => s.ToUpper();
            StringTransformer toLower = s => s.ToLower();
            StringTransformer reverse = s => new string(s.Reverse().ToArray());
            StringTransformer capitalize = s => char.ToUpper(s[0]) + s.Substring(1).ToLower();

            Console.WriteLine($"'hello' -> {toUpper("hello")}");
            Console.WriteLine($"'WORLD' -> {toLower("WORLD")}");
            Console.WriteLine($"'reverse' -> {reverse("reverse")}");
            Console.WriteLine($"'hello world' -> {capitalize("hello world")}");
        }
    }

    class Task12_SearchDelegate
    {
        public delegate bool SearchPredicate<T>(T item);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 12: Делегат для поиска элемента ===\n");

            List<int> numbers = new List<int> { 1, 5, 10, 15, 20, 25, 30 };

            SearchPredicate<int> findGreaterThanTen = x => x > 10;
            SearchPredicate<int> findDivisibleByFive = x => x % 5 == 0;

            var foundGreater = numbers.Find(new System.Predicate<int>(findGreaterThanTen));
            Console.WriteLine($"Первое число > 10: {foundGreater}");

            var foundDivisible = numbers.FindLast(new System.Predicate<int>(findDivisibleByFive));
            Console.WriteLine($"Последнее число, кратное 5: {foundDivisible}");

            var allDivisible = numbers.FindAll(new System.Predicate<int>(findDivisibleByFive));
            Console.WriteLine($"Все числа, кратные 5: {string.Join(", ", allDivisible)}");
        }
    }

    class Task13_ValidationDelegate
    {
        public delegate bool Validator<T>(T value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 13: Делегат для валидации данных ===\n");

            Validator<string> isValidEmail = s => s.Contains("@") && s.Contains(".");
            Validator<int> isValidAge = age => age >= 0 && age <= 150;
            Validator<string> isValidPassword = pwd => pwd.Length >= 8;

            Console.WriteLine($"'user@mail.com' валидный email? {isValidEmail("user@mail.com")}");
            Console.WriteLine($"'invalid' валидный email? {isValidEmail("invalid")}");
            Console.WriteLine($"25 валидный возраст? {isValidAge(25)}");
            Console.WriteLine($"200 валидный возраст? {isValidAge(200)}");
            Console.WriteLine($"'pass123' валидный пароль? {isValidPassword("pass123")}");
            Console.WriteLine($"'short' валидный пароль? {isValidPassword("short")}");
        }
    }

    class Task14_FormattingDelegate
    {
        public delegate string Formatter<T>(T obj);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 14: Делегат для форматирования объекта ===\n");

            Formatter<int> formatInteger = n => $"Число: {n}";
            Formatter<double> formatDouble = d => $"Двойное: {d:F2}";
            Formatter<DateTime> formatDate = dt => $"Дата: {dt:dd.MM.yyyy}";

            Console.WriteLine(formatInteger(42));
            Console.WriteLine(formatDouble(3.14159));
            Console.WriteLine(formatDate(DateTime.Now));
        }
    }

    class Task15_ComparisonDelegate
    {
        public delegate int Comparer<T>(T a, T b);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 15: Делегат типа Comparison ===\n");

            Comparer<string> compareByLength = (a, b) => a.Length.CompareTo(b.Length);
            Comparer<int> compareAbsoluteValue = (a, b) => Math.Abs(a).CompareTo(Math.Abs(b));

            List<string> words = new List<string> { "hello", "hi", "world", "a" };
            words.Sort((a, b) => compareByLength(a, b));
            Console.WriteLine("Слова отсортированы по длине: " + string.Join(", ", words));

            List<int> nums = new List<int> { -5, 3, -2, 8, -10 };
            nums.Sort((a, b) => compareAbsoluteValue(a, b));
            Console.WriteLine("Числа отсортированы по модулю: " + string.Join(", ", nums));
        }
    }

    class Task16_ConversionDelegate
    {
        public delegate T Converter<T>(object obj);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 16: Делегат для конвертации типов ===\n");

            Converter<int> toInt = obj => Convert.ToInt32(obj);
            Converter<string> toString = obj => obj.ToString();
            Converter<bool> toBool = obj => Convert.ToBoolean(obj);

            try
            {
                Console.WriteLine($"'123' -> int: {toInt("123")}");
                Console.WriteLine($"456 -> string: {toString(456)}");
                Console.WriteLine($"1 -> bool: {toBool(1)}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    class Task17_CollectionProcessor
    {
        public delegate void ItemProcessor<T>(T item, int index);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 17: Делегат для обработки элементов коллекции ===\n");

            List<string> items = new List<string> { "Apple", "Banana", "Cherry" };

            ItemProcessor<string> printWithIndex = (item, index) =>
            {
                Console.WriteLine($"[{index}] {item}");
            };

            for (int i = 0; i < items.Count; i++)
            {
                printWithIndex(items[i], i);
            }
        }
    }

    class Task18_MathFunction
    {
        public delegate double MathFunc(double x);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 18: Делегат для математической функции ===\n");

            MathFunc square = x => x * x;
            MathFunc sqrt = x => Math.Sqrt(x);
            MathFunc cube = x => x * x * x;

            double[] values = { 2, 4, 9, 16 };

            Console.WriteLine("--- Квадрат ---");
            foreach (var v in values)
                Console.WriteLine($"  {v}² = {square(v)}");

            Console.WriteLine("\n--- Квадратный корень ---");
            foreach (var v in values)
                Console.WriteLine($"  √{v} = {sqrt(v):F2}");

            Console.WriteLine("\n--- Куб ---");
            foreach (var v in values)
                Console.WriteLine($"  {v}³ = {cube(v)}");
        }
    }

    class Task19_TreeTraversal
    {
        public delegate void TreeVisitor<T>(T value, int level);

        public class TreeNode
        {
            public int Value { get; set; }
            public List<TreeNode> Children { get; set; } = new List<TreeNode>();
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 19: Делегат для обхода дерева ===\n");

            var root = new TreeNode { Value = 1 };
            root.Children.Add(new TreeNode { Value = 2 });
            root.Children.Add(new TreeNode { Value = 3 });
            root.Children[0].Children.Add(new TreeNode { Value = 4 });

            TreeVisitor<int> printNode = (value, level) =>
            {
                Console.WriteLine(new string(' ', level * 2) + $"└─ {value}");
            };

            TraverseTree(root, printNode, 0);
        }

        static void TraverseTree(TreeNode node, TreeVisitor<int> visitor, int level)
        {
            visitor(node.Value, level);
            foreach (var child in node.Children)
                TraverseTree(child, visitor, level + 1);
        }
    }

    class Task20_FactoryDelegate
    {
        public delegate T Factory<T>() where T : new();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 20: Делегат для создания объектов (Factory) ===\n");

            Factory<List<int>> createIntList = () => new List<int>();
            Factory<Dictionary<string, int>> createDict = () => new Dictionary<string, int>();

            var list = createIntList();
            list.AddRange(new[] { 1, 2, 3 });
            Console.WriteLine("Список: " + string.Join(", ", list));

            var dict = createDict();
            dict["key1"] = 10;
            dict["key2"] = 20;
            Console.WriteLine("Словарь: " + string.Join(", ", dict.Select(kvp => $"{kvp.Key}={kvp.Value}")));
        }
    }

    class Task21_CachingDelegate
    {
        public delegate int CachedFunc(int x);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 21: Делегат для кеширования результатов ===\n");

            Dictionary<int, int> cache = new Dictionary<int, int>();

            CachedFunc fibonacci = null;
            fibonacci = (n) =>
            {
                if (cache.ContainsKey(n))
                {
                    Console.WriteLine($"  (из кеша) fib({n})");
                    return cache[n];
                }

                int result;
                if (n <= 1)
                    result = n;
                else
                    result = fibonacci(n - 1) + fibonacci(n - 2);

                cache[n] = result;
                return result;
            };

            for (int i = 0; i < 6; i++)
            {
                Console.WriteLine($"fib({i}) = {fibonacci(i)}");
            }
        }
    }

    class Task22_LoggingDelegate
    {
        public delegate void Logger(string level, string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 22: Делегат для логирования операций ===\n");

            Logger logger = (level, message) =>
            {
                string timestamp = DateTime.Now.ToString("HH:mm:ss");
                Console.WriteLine($"[{timestamp}] [{level}] {message}");
            };

            logger("INFO", "Приложение запущено");
            logger("DEBUG", "Загрузка конфигурации");
            logger("WARNING", "Обнаружено предупреждение");
            logger("ERROR", "Произошла ошибка");
        }
    }

    class Task23_TimerDelegate
    {
        public delegate void TimedAction();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 23: Делегат для таймера и отложенного выполнения ===\n");

            TimedAction action = () => Console.WriteLine("Отложенное действие выполнено!");

            Console.WriteLine("Ожидание 2 секунды...");
            System.Threading.Thread.Sleep(2000);
            action();

            Console.WriteLine("\nПовторяющееся действие:");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"Итерация {i + 1}");
                System.Threading.Thread.Sleep(500);
            }
        }
    }

    class Task24_InputHandler
    {
        public delegate void InputProcessor(string input);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 24: Делегат для обработки пользовательского ввода ===\n");

            InputProcessor processor = (input) =>
            {
                if (string.IsNullOrEmpty(input))
                    Console.WriteLine("Ввод пуст");
                else if (int.TryParse(input, out int num))
                    Console.WriteLine($"Число: {num}");
                else if (input.Length > 5)
                    Console.WriteLine($"Длинная строка: {input}");
                else
                    Console.WriteLine($"Строка: {input}");
            };

            processor("123");
            processor("hello");
            processor("This is a long string");
            processor("");
        }
    }

    class Task25_Observer
    {
        public delegate void Observer(string eventData);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 25: Делегат для паттерна Observer ===\n");

            Observer observers = null;

            observers += (data) => Console.WriteLine($"[Observer 1] Получено: {data}");
            observers += (data) => Console.WriteLine($"[Observer 2] Получено: {data}");
            observers += (data) => Console.WriteLine($"[Observer 3] Получено: {data}");

            Console.WriteLine("Событие 1:");
            observers("Важное событие");

            Console.WriteLine("\nОтписка Observer 2");
            observers -= (data) => Console.WriteLine($"[Observer 2] Получено: {data}");

            Console.WriteLine("\nОбщее количество подписчиков: " + observers.GetInvocationList().Length);
        }
    }

    // ========== РАЗДЕЛ 2: КОМБИНИРОВАННЫЕ ДЕЛЕГАТЫ (26-50) ==========

    class Task26_AddOperator
    {
        public delegate void LogDelegate(string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 26: Оператор + для добавления методов ===\n");

            LogDelegate logger = null;
            logger += (msg) => Console.WriteLine($"[LOG] {msg}");
            logger += (msg) => Console.WriteLine($"[CONSOLE] {msg}");
            logger += (msg) => Console.WriteLine($"[FILE] {msg}");

            Console.WriteLine("Вызов комбинированного делегата:\n");
            logger("Событие произошло");

            Console.WriteLine($"\nКоличество обработчиков: {logger.GetInvocationList().Length}");
        }
    }

    class Task27_MethodChain
    {
        public delegate void Operation(ref int value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 27: Цепочка вызовов методов ===\n");

            Operation chain = null;
            chain += (ref int x) => { Console.WriteLine($"Шаг 1: x = {x}"); x += 10; };
            chain += (ref int x) => { Console.WriteLine($"Шаг 2: x = {x}"); x *= 2; };
            chain += (ref int x) => { Console.WriteLine($"Шаг 3: x = {x}"); x = x - 5; };

            int value = 5;
            Console.WriteLine($"Начальное значение: {value}\n");
            chain(ref value);
            Console.WriteLine($"\nИтоговое значение: {value}");
        }
    }

    class Task28_Multicast
    {
        public delegate void MulticastDelegate(string msg);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 28: Многоадресные делегаты (multicast) ===\n");

            MulticastDelegate handler = null;
            handler += (msg) => { Console.WriteLine($"✓ Действие 1: {msg}"); };
            handler += (msg) => { Console.WriteLine($"✓ Действие 2: {msg}"); };
            handler += (msg) => { Console.WriteLine($"✓ Действие 3: {msg}"); };

            Console.WriteLine("Количество обработчиков: " + handler.GetInvocationList().Length + "\n");
            handler("Выполнено");
        }
    }

    class Task29_Subscription
    {
        public delegate void SubscriptionDelegate(string inputData);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 29: Метод подписки для нескольких обработчиков ===\n");

            SubscriptionDelegate subscribers = null;

            void Subscribe(SubscriptionDelegate @new)
            {
                subscribers += @new;
                Console.WriteLine("✓ Подписчик добавлен");
            }

            Subscribe((inputData) => Console.WriteLine($"[Подписчик 1] {inputData}"));
            Subscribe((inputData) => Console.WriteLine($"[Подписчик 2] {inputData}"));
            Subscribe((inputData) => Console.WriteLine($"[Подписчик 3] {inputData}"));

            Console.WriteLine($"\nОбщее количество: {subscribers.GetInvocationList().Length}");
            Console.WriteLine("\nОтправка данных:");
            subscribers("Новое сообщение");
        }
    }

    class Task30_LogEmailDelegate
    {
        public delegate void NotificationDelegate(string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 30: Логирование и отправка email одновременно ===\n");

            NotificationDelegate notifier = null;

            notifier += (msg) => Console.WriteLine($"[LOG] {DateTime.Now:HH:mm:ss} - {msg}");
            notifier += (msg) => Console.WriteLine($"[EMAIL] Отправка письма: {msg}");
            notifier += (msg) => Console.WriteLine($"[SMS] Отправка SMS: {msg}");

            notifier("Критическое уведомление");
        }
    }

    class Task31_UnsubscribeOperator
    {
        public delegate void EventDelegate(string message);

        static void LogEvent(string msg) => Console.WriteLine($"[LOG] {msg}");
        static void SendEmail(string msg) => Console.WriteLine($"[EMAIL] {msg}");
        static void SaveToFile(string msg) => Console.WriteLine($"[FILE] {msg}");

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 31: Отписка от делегата (оператор -) ===\n");

            EventDelegate notification = null;
            notification += LogEvent;
            notification += SendEmail;
            notification += SaveToFile;

            Console.WriteLine($"Подписчиков: {notification.GetInvocationList().Length}\n");
            notification("Сообщение 1");

            Console.WriteLine("\n--- Отписка от SendEmail ---\n");
            notification -= SendEmail;
            Console.WriteLine($"Подписчиков: {notification.GetInvocationList().Length}\n");
            notification("Сообщение 2");

            Console.WriteLine("\n--- Отписка от SaveToFile ---\n");
            notification -= SaveToFile;
            notification("Сообщение 3");
        }
    }

    class Task32_NotificationSystem
    {
        public delegate void NotificationDelegate(string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 32: Система уведомлений ===\n");

            NotificationDelegate notifier = null;

            notifier += (msg) => Console.WriteLine($"Email: {msg}");
            notifier += (msg) => Console.WriteLine($"SMS: {msg}");
            notifier += (msg) => Console.WriteLine($"Push: {msg}");
            notifier += (msg) => Console.WriteLine($"Log: {msg}");

            notifier("Произошло важное событие");
            Console.WriteLine($"\nВсего каналов уведомлений: {notifier.GetInvocationList().Length}");
        }
    }

    class Task33_EventChain
    {
        public delegate void EventChainDelegate(string eventName);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 33: Цепочка обработчиков событий ===\n");

            EventChainDelegate chain = null;

            chain += (eventName) =>
            {
                Console.WriteLine($"[1] Запись события: {eventName}");
            };

            chain += (eventName) =>
            {
                Console.WriteLine($"[2] Проверка приоритета: {eventName}");
            };

            chain += (eventName) =>
            {
                Console.WriteLine($"[3] Отправка уведомления: {eventName}");
            };

            chain += (eventName) =>
            {
                Console.WriteLine($"[4] Сохранение в БД: {eventName}");
            };

            chain("UserLogin");
        }
    }

    class Task34_SequentialOps
    {
        public delegate void SequentialDelegate();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 34: Выполнение нескольких операций последовательно ===\n");

            SequentialDelegate operations = null;

            operations += () => Console.WriteLine("Шаг 1: Инициализация");
            operations += () => Console.WriteLine("Шаг 2: Загрузка данных");
            operations += () => Console.WriteLine("Шаг 3: Обработка");
            operations += () => Console.WriteLine("Шаг 4: Сохранение результата");
            operations += () => Console.WriteLine("Шаг 5: Завершение");

            operations();
        }
    }

    class Task35_MultipleClasses
    {
        public delegate void ProcessDelegate(string data);

        class Logger
        {
            public void Log(string data) => Console.WriteLine($"[Logger] {data}");
        }

        class Validator
        {
            public void Validate(string data) => Console.WriteLine($"[Validator] Проверка: {data}");
        }

        class Processor
        {
            public void Process(string data) => Console.WriteLine($"[Processor] Обработка: {data}");
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 35: Вызов методов разных классов ===\n");

            var logger = new Logger();
            var validator = new Validator();
            var processor = new Processor();

            ProcessDelegate handler = null;
            handler += logger.Log;
            handler += validator.Validate;
            handler += processor.Process;

            handler("Data123");
        }
    }

    class Task36_MultiLogging
    {
        public delegate void LogDelegate(string msg);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 36: Логирование, сохранение и вывод ===\n");

            LogDelegate logger = null;

            logger += (msg) =>
            {
                Console.WriteLine($"[CONSOLE] {msg}");
            };

            logger += (msg) =>
            {
                Console.WriteLine($"[FILE] Saved: {msg}");
            };

            logger += (msg) =>
            {
                Console.WriteLine($"[DATABASE] Inserted: {msg}");
            };

            logger("Important event");
        }
    }

    class Task37_MultiSubscribers
    {
        public delegate void EventDelegate(string eventData);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 37: Система подписки с множественными слушателями ===\n");

            EventDelegate eventSystem = null;

            eventSystem += (data) => Console.WriteLine($"Listener 1: {data}");
            eventSystem += (data) => Console.WriteLine($"Listener 2: {data}");
            eventSystem += (data) => Console.WriteLine($"Listener 3: {data}");
            eventSystem += (data) => Console.WriteLine($"Listener 4: {data}");

            Console.WriteLine($"Слушателей: {eventSystem.GetInvocationList().Length}\n");
            eventSystem("Важное событие");
        }
    }

    class Task38_ExceptionHandling
    {
        public delegate void SafeDelegate(int value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 38: Обработка исключений в цепочке вызовов ===\n");

            SafeDelegate handler = null;

            handler += (val) =>
            {
                try
                {
                    Console.WriteLine($"Операция 1: {100 / val}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в Операции 1: {ex.Message}");
                }
            };

            handler += (val) =>
            {
                try
                {
                    Console.WriteLine($"Операция 2: Результат {val * 2}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка в Операции 2: {ex.Message}");
                }
            };

            handler(0);
        }
    }

    class Task39_ResultCheck
    {
        public delegate int CheckDelegate(int value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 39: Проверка результата каждого метода ===\n");

            CheckDelegate checker = null;

            checker += (val) =>
            {
                int result = val + 10;
                Console.WriteLine($"Check 1: {result} (Success: {result > 0})");
                return result;
            };

            int finalResult = checker(5);
            Console.WriteLine($"Финальный результат: {finalResult}");
        }
    }

    class Task40_Synchronization
    {
        public delegate void SyncDelegate();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 40: Синхронизация нескольких операций ===\n");

            object lockObj = new object();
            SyncDelegate syncOps = null;

            syncOps += () =>
            {
                lock (lockObj)
                {
                    Console.WriteLine("Операция 1 начата");
                    System.Threading.Thread.Sleep(100);
                    Console.WriteLine("Операция 1 завершена");
                }
            };

            syncOps += () =>
            {
                lock (lockObj)
                {
                    Console.WriteLine("Операция 2 начата");
                    System.Threading.Thread.Sleep(100);
                    Console.WriteLine("Операция 2 завершена");
                }
            };

            syncOps();
        }
    }

    class Task41_AsyncQueue
    {
        public delegate void AsyncDelegate();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 41: Асинхронные операции по очереди ===\n");

            Queue<AsyncDelegate> queue = new Queue<AsyncDelegate>();

            queue.Enqueue(() => { Console.WriteLine("Задача 1"); System.Threading.Thread.Sleep(500); });
            queue.Enqueue(() => { Console.WriteLine("Задача 2"); System.Threading.Thread.Sleep(500); });
            queue.Enqueue(() => { Console.WriteLine("Задача 3"); System.Threading.Thread.Sleep(500); });

            while (queue.Count > 0)
            {
                var task = queue.Dequeue();
                task();
            }

            Console.WriteLine("Все задачи выполнены");
        }
    }

    class Task42_ConditionalExecution
    {
        public delegate void ConditionalDelegate(int value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 42: Вызов методов с условием ===\n");

            ConditionalDelegate handler = null;

            handler += (val) =>
            {
                if (val > 0)
                    Console.WriteLine($"Положительное число: {val}");
            };

            handler += (val) =>
            {
                if (val < 0)
                    Console.WriteLine($"Отрицательное число: {val}");
            };

            handler += (val) =>
            {
                if (val == 0)
                    Console.WriteLine("Ноль");
            };

            handler(-5);
            handler(10);
            handler(0);
        }
    }

    class Task43_Accumulation
    {
        public delegate void AccumulateDelegate(ref int accumulator);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 43: Накопление результатов (reduce/fold) ===\n");

            AccumulateDelegate accumulator = null;

            accumulator += (ref int acc) => { acc += 10; Console.WriteLine($"Добавляем 10: {acc}"); };
            accumulator += (ref int acc) => { acc *= 2; Console.WriteLine($"Умножаем на 2: {acc}"); };
            accumulator += (ref int acc) => { acc -= 5; Console.WriteLine($"Вычитаем 5: {acc}"); };

            int result = 0;
            accumulator(ref result);
            Console.WriteLine($"\nИтоговый результат: {result}");
        }
    }

    class Task44_ComputationLogging
    {
        public delegate int ComputeDelegate(int a, int b);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 44: Логирование каждого шага вычисления ===\n");

            ComputeDelegate compute = (a, b) =>
            {
                int step1 = a + b;
                Console.WriteLine($"Шаг 1 (a + b): {a} + {b} = {step1}");

                int step2 = step1 * 2;
                Console.WriteLine($"Шаг 2 (результат * 2): {step1} * 2 = {step2}");

                int step3 = step2 - 10;
                Console.WriteLine($"Шаг 3 (результат - 10): {step2} - 10 = {step3}");

                return step3;
            };

            int final = compute(5, 3);
            Console.WriteLine($"\nИтоговый результат: {final}");
        }
    }

    class Task45_PluginSystem
    {
        public delegate void PluginDelegate(string data);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 45: Система плагинов ===\n");

            PluginDelegate plugins = null;

            plugins += (data) => Console.WriteLine($"[Plugin 1] Обработка: {data}");
            plugins += (data) => Console.WriteLine($"[Plugin 2] Анализ: {data}");
            plugins += (data) => Console.WriteLine($"[Plugin 3] Сохранение: {data}");

            Console.WriteLine($"Активных плагинов: {plugins.GetInvocationList().Length}\n");
            plugins("Data123");
        }
    }

    class Task46_ValidationRules
    {
        public delegate bool RuleDelegate(string value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 46: Выполнение валидации несколькими правилами ===\n");

            RuleDelegate rules = null;

            rules += (val) => { bool result = !string.IsNullOrEmpty(val); Console.WriteLine($"Правило 1 (не пусто): {result}"); return result; };
            rules += (val) => { bool result = val.Length > 3; Console.WriteLine($"Правило 2 (длина > 3): {result}"); return result; };
            rules += (val) => { bool result = val.Contains("@"); Console.WriteLine($"Правило 3 (содержит @): {result}"); return result; };

            string testValue = "user@mail";
            Console.WriteLine($"Проверка значения: '{testValue}'\n");

            foreach (RuleDelegate rule in rules.GetInvocationList())
            {
                rule(testValue);
            }
        }
    }

    class Task47_MultiChannelNotification
    {
        public delegate void NotifyDelegate(string message);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 47: Отправка уведомлений различными каналами ===\n");

            NotifyDelegate notifier = null;

            notifier += (msg) => Console.WriteLine($"📧 Email канал: {msg}");
            notifier += (msg) => Console.WriteLine($"📱 SMS канал: {msg}");
            notifier += (msg) => Console.WriteLine($"🔔 Push канал: {msg}");
            notifier += (msg) => Console.WriteLine($"💻 Веб-интерфейс: {msg}");

            notifier("Критическое предупреждение системы");
        }
    }

    class Task48_PerformanceMonitoring
    {
        public delegate void MonitorDelegate();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 48: Мониторинг производительности методов ===\n");

            Stopwatch timer = new Stopwatch();

            MonitorDelegate monitored = null;

            monitored += () =>
            {
                timer.Start();
                System.Threading.Thread.Sleep(100);
                timer.Stop();
                Console.WriteLine($"Операция 1: {timer.ElapsedMilliseconds}ms");
                timer.Reset();
            };

            monitored += () =>
            {
                timer.Start();
                System.Threading.Thread.Sleep(200);
                timer.Stop();
                Console.WriteLine($"Операция 2: {timer.ElapsedMilliseconds}ms");
                timer.Reset();
            };

            monitored();
        }
    }

    class Task49_CachingWithLogging
    {
        public delegate void CacheDelegate(string key, object value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 49: Кеширование с логированием ===\n");

            Dictionary<string, object> cache = new Dictionary<string, object>();

            CacheDelegate cacher = null;

            cacher += (key, value) =>
            {
                cache[key] = value;
                Console.WriteLine($"[CACHE] Добавлено: {key} = {value}");
            };

            cacher += (key, value) =>
            {
                Console.WriteLine($"[LOG] Операция кеширования: {key}");
            };

            cacher("user1", "John");
            cacher("user2", "Jane");

            Console.WriteLine($"\nВсего элементов в кеше: {cache.Count}");
        }
    }

    class Task50_TaskQueue
    {
        public delegate void QueueDelegate();

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 50: Обработка очереди задач ===\n");

            Queue<QueueDelegate> taskQueue = new Queue<QueueDelegate>();

            int taskNum = 1;
            taskQueue.Enqueue(() => Console.WriteLine($"Задача {taskNum++} выполнена"));
            taskQueue.Enqueue(() => Console.WriteLine($"Задача {taskNum++} выполнена"));
            taskQueue.Enqueue(() => Console.WriteLine($"Задача {taskNum++} выполнена"));
            taskQueue.Enqueue(() => Console.WriteLine($"Задача {taskNum++} выполнена"));

            Console.WriteLine($"Задач в очереди: {taskQueue.Count}\n");

            while (taskQueue.Count > 0)
            {
                taskQueue.Dequeue()();
            }

            Console.WriteLine($"\nОчередь пуста: {taskQueue.Count == 0}");
        }
    }

    // ========== РАЗДЕЛ 3: АНОНИМНЫЕ МЕТОДЫ (51-75) ==========

    class Task51_AnonymousSimple
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 51: Анонимный метод для простой операции ===\n");

            Func<int, int, int> add = delegate (int a, int b)
            {
                return a + b;
            };

            Func<int, int, int> multiply = delegate (int x, int y)
            {
                return x * y;
            };

            Console.WriteLine($"5 + 3 = {add(5, 3)}");
            Console.WriteLine($"5 * 3 = {multiply(5, 3)}");
        }
    }

    class Task52_AnonymousFilter
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 52: Анонимный метод для фильтрации ===\n");

            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var evenNumbers = nums.FindAll(delegate (int n)
            {
                return n % 2 == 0;
            });

            Console.WriteLine("Четные числа: " + string.Join(", ", evenNumbers));
        }
    }

    class Task53_AnonymousSearch
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 53: Анонимный метод для поиска ===\n");

            List<string> names = new List<string> { "Alice", "Bob", "Charlie", "David", "Eve" };

            var found = names.Find(delegate (string name)
            {
                return name.Length > 3;
            });

            Console.WriteLine($"Первое имя длиной > 3: {found}");

            var allLong = names.FindAll(delegate (string name)
            {
                return name.Length > 3;
            });

            Console.WriteLine("Все имена длиной > 3: " + string.Join(", ", allLong));
        }
    }

    class Task54_AnonymousClosure
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 54: Анонимный метод с closure ===\n");

            int multiplier = 5;
            int offset = 10;

            Func<int, int> calculate = delegate (int x)
            {
                return x * multiplier + offset;
            };

            Console.WriteLine($"multiplier = {multiplier}, offset = {offset}");
            Console.WriteLine($"calculate(2) = {calculate(2)}");
            Console.WriteLine($"calculate(5) = {calculate(5)}");

            multiplier = 10;
            Console.WriteLine($"\nПосле изменения multiplier = {multiplier}");
            Console.WriteLine($"calculate(2) = {calculate(2)}");
        }
    }

    class Task55_AnonymousEvent
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 55: Анонимный метод для обработки события ===\n");

            Action<string> eventHandler = null;

            eventHandler += delegate (string eventData)
            {
                Console.WriteLine($"[Handler 1] Событие: {eventData}");
            };

            eventHandler += delegate (string eventData)
            {
                Console.WriteLine($"[Handler 2] Событие обработано: {eventData}");
            };

            eventHandler("Button Click");
        }
    }

    class Task56_AnonymousTransform
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 56: Анонимный метод для преобразования ===\n");

            Func<string, string> transform = delegate (string input)
            {
                return input.ToUpper() + " [PROCESSED]";
            };

            List<string> items = new List<string> { "hello", "world", "csharp" };

            Console.WriteLine("Преобразованные строки:");
            foreach (var item in items)
            {
                Console.WriteLine(transform(item));
            }
        }
    }

    class Task57_AnonymousValidation
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 57: Анонимный метод для валидации ===\n");

            Func<string, bool> validateEmail = delegate (string email)
            {
                return email.Contains("@") && email.Contains(".");
            };

            Func<int, bool> validateAge = delegate (int age)
            {
                return age >= 18 && age <= 120;
            };

            Console.WriteLine($"'user@mail.com' валидно? {validateEmail("user@mail.com")}");
            Console.WriteLine($"'invalid' валидно? {validateEmail("invalid")}");
            Console.WriteLine($"25 лет валидно? {validateAge(25)}");
            Console.WriteLine($"15 лет валидно? {validateAge(15)}");
        }
    }

    class Task58_AnonymousSort
    {
        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public override string ToString() => $"{Name} ({Age})";
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 58: Анонимный метод для сортировки ===\n");

            List<Person> people = new List<Person>
            {
                new Person { Name = "Alice", Age = 25 },
                new Person { Name = "Bob", Age = 20 },
                new Person { Name = "Charlie", Age = 30 }
            };

            Console.WriteLine("Оригинальный порядок:");
            people.ForEach(p => Console.WriteLine(p));

            people.Sort(delegate (Person a, Person b)
            {
                return a.Age.CompareTo(b.Age);
            });

            Console.WriteLine("\nОтсортировано по возрасту:");
            people.ForEach(p => Console.WriteLine(p));
        }
    }

    class Task59_AnonymousLogging
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 59: Анонимный метод для логирования ===\n");

            Action<string> logger = delegate (string message)
            {
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
            };

            logger("Приложение запущено");
            logger("Загрузка данных");
            logger("Обработка завершена");
        }
    }

    class Task60_AnonymousRef
    {
        public delegate void RefDelegate(ref int value);

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 60: Анонимный метод с параметром ref ===\n");

            RefDelegate processor = delegate (ref int x)
            {
                x += 10;
                Console.WriteLine($"После +10: {x}");
                x *= 2;
                Console.WriteLine($"После *2: {x}");
            };

            int value = 5;
            Console.WriteLine($"Исходное значение: {value}\n");
            processor(ref value);
            Console.WriteLine($"\nИтоговое значение: {value}");
        }
    }

    class Task61_AnonymousFactorial
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 61: Анонимный метод для факториала ===\n");

            Func<int, int> factorial = null;
            factorial = delegate (int n)
            {
                if (n <= 1)
                    return 1;
                return n * factorial(n - 1);
            };

            for (int i = 1; i <= 6; i++)
            {
                Console.WriteLine($"{i}! = {factorial(i)}");
            }
        }
    }

    class Task62_AnonymousString
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 62: Анонимный метод для работы со строками ===\n");

            Func<string, int> countVowels = delegate (string text)
            {
                int count = 0;
                foreach (char c in text.ToLower())
                {
                    if ("aeiouaeiouы".Contains(c))
                        count++;
                }
                return count;
            };

            Func<string, string> reverseString = delegate (string text)
            {
                char[] chars = text.ToCharArray();
                System.Array.Reverse(chars);
                return new string(chars);
            };

            Console.WriteLine($"Гласных в 'hello': {countVowels("hello")}");
            Console.WriteLine($"Обратная строка 'world': {reverseString("world")}");
        }
    }

    class Task63_AnonymousException
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 63: Анонимный метод для обработки исключений ===\n");

            Action<string> safeParse = delegate (string value)
            {
                try
                {
                    int num = int.Parse(value);
                    Console.WriteLine($"✓ Успешно распарсено: {num}");
                }
                catch (FormatException)
                {
                    Console.WriteLine($"✗ Ошибка: '{value}' не является числом");
                }
            };

            safeParse("123");
            safeParse("abc");
            safeParse("456");
        }
    }

    class Task64_AnonymousCache
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 64: Анонимный метод для кеширования ===\n");

            Dictionary<int, string> cache = new Dictionary<int, string>();

            Func<int, string> getCached = delegate (int key)
            {
                if (cache.ContainsKey(key))
                {
                    Console.WriteLine($"  [Из кеша] {key}");
                    return cache[key];
                }

                string value = $"Value_{key}";
                cache[key] = value;
                Console.WriteLine($"  [Новое значение] {key}");
                return value;
            };

            getCached(1);
            getCached(1);
            getCached(2);
            getCached(1);
        }
    }

    class Task65_AnonymousFile
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 65: Анонимный метод для работы с файлами ===\n");

            Action<string> processFile = delegate (string filename)
            {
                Console.WriteLine($"✓ Открыт файл: {filename}");
                Console.WriteLine($"✓ Прочитано {Path.GetFileNameWithoutExtension(filename).Length} символов");
                Console.WriteLine($"✓ Расширение: {Path.GetExtension(filename)}");
                Console.WriteLine($"✓ Закрыт файл: {filename}");
            };

            processFile("document.txt");
            processFile("image.jpg");
        }
    }

    class Task66_AnonymousParsing
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 66: Анонимный метод для парсинга ===\n");

            Func<string, Dictionary<string, string>> parseKeyValue = delegate (string input)
            {
                var result = new Dictionary<string, string>();
                var pairs = input.Split(',');
                foreach (var pair in pairs)
                {
                    var kv = pair.Split('=');
                    if (kv.Length == 2)
                        result[kv[0].Trim()] = kv[1].Trim();
                }
                return result;
            };

            var parsed = parseKeyValue("name=John, age=25, city=NYC");
            foreach (var kvp in parsed)
                Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }

    class Task67_AnonymousDatabase
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 67: Анонимный метод для работы с БД ===\n");

            List<Dictionary<string, string>> database = new List<Dictionary<string, string>>();

            Action<Dictionary<string, string>> insertRecord = delegate (Dictionary<string, string> record)
            {
                database.Add(record);
                Console.WriteLine($"✓ Вставлена запись");
            };

            Func<string, List<Dictionary<string, string>>> queryDatabase = delegate (string searchField)
            {
                return database.FindAll(d => d.ContainsKey(searchField));
            };

            insertRecord(new Dictionary<string, string> { { "id", "1" }, { "name", "John" } });
            insertRecord(new Dictionary<string, string> { { "id", "2" }, { "name", "Jane" } });

            var results = queryDatabase("name");
            Console.WriteLine($"\nНайдено записей с полем 'name': {results.Count}");
        }
    }

    class Task68_AnonymousAsync
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 68: Анонимный метод для асинхронных операций ===\n");

            Action asyncOperation = delegate ()
            {
                Console.WriteLine("Асинхронная операция начата...");
                System.Threading.Thread.Sleep(1000);
                Console.WriteLine("Асинхронная операция завершена!");
            };

            asyncOperation();
        }
    }

    class Task69_AnonymousTraversal
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 69: Анонимный метод для обхода коллекции ===\n");

            List<int> nums = new List<int> { 1, 2, 3, 4, 5 };
            List<string> items = new List<string> { "Alice", "Bob", "Charlie" };

            Action<int, int> printIndexValue = delegate (int index, int value)
            {
                Console.WriteLine($"[{index}] = {value}");
            };

            for (int i = 0; i < nums.Count; i++)
            {
                printIndexValue(i, nums[i]);
            }

            Console.WriteLine("\nСтроки:");
            for (int i = 0; i < items.Count; i++)
            {
                printIndexValue(i, i);
                Console.WriteLine($"    = {items[i]}");
            }
        }
    }

    class Task70_AnonymousGrouping
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 70: Анонимный метод для группировки ===\n");

            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var grouped = new Dictionary<string, List<int>>();

            Action<int> groupNumber = delegate (int num)
            {
                string key = num % 2 == 0 ? "четные" : "нечетные";
                if (!grouped.ContainsKey(key))
                    grouped[key] = new List<int>();
                grouped[key].Add(num);
            };

            foreach (var num in nums)
                groupNumber(num);

            foreach (var group in grouped)
                Console.WriteLine($"{group.Key}: {string.Join(", ", group.Value)}");
        }
    }

    class Task71_AnonymousSum
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 71: Анонимный метод для вычисления суммы ===\n");

            Func<List<int>, int> calculateSum = delegate (List<int> inputNumbers)
            {
                int sum = 0;
                foreach (int num in inputNumbers)
                    sum += num;
                return sum;
            };

            var numbers = new List<int> { 1, 2, 3, 4, 5, 10, 20 };
            int total = calculateSum(numbers);

            Console.WriteLine($"Числа: {string.Join(", ", numbers)}");
            Console.WriteLine($"Сумма: {total}");
        }
    }

    class Task72_AnonymousDate
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 72: Анонимный метод для работы с датами ===\n");

            Func<DateTime, string> formatDate = delegate (DateTime date)
            {
                return date.ToString("dd.MM.yyyy HH:mm:ss");
            };

            Func<DateTime, DateTime, int> daysDifference = delegate (DateTime d1, DateTime d2)
            {
                return Math.Abs((int)(d2 - d1).TotalDays);
            };

            DateTime now = DateTime.Now;
            DateTime past = now.AddDays(-10);

            Console.WriteLine($"Сейчас: {formatDate(now)}");
            Console.WriteLine($"10 дней назад: {formatDate(past)}");
            Console.WriteLine($"Разница: {daysDifference(now, past)} дней");
        }
    }

    class Task73_AnonymousEncryption
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 73: Анонимный метод для шифрования ===\n");

            Func<string, int, string> simpleEncrypt = delegate (string text, int shift)
            {
                string result = "";
                foreach (char c in text)
                    result += (char)(c + shift);
                return result;
            };

            Func<string, int, string> simpleDecrypt = delegate (string text, int shift)
            {
                string result = "";
                foreach (char c in text)
                    result += (char)(c - shift);
                return result;
            };

            string original = "hello";
            string encrypted = simpleEncrypt(original, 3);
            string decrypted = simpleDecrypt(encrypted, 3);

            Console.WriteLine($"Оригинал: {original}");
            Console.WriteLine($"Зашифровано: {encrypted}");
            Console.WriteLine($"Расшифровано: {decrypted}");
        }
    }

    class Task74_AnonymousReport
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 74: Анонимный метод для вывода отчетов ===\n");

            Action<List<int>> printReport = delegate (List<int> reportData)
            {
                Console.WriteLine("=== ОТЧЕТ ===");
                Console.WriteLine($"Количество элементов: {reportData.Count}");
                Console.WriteLine($"Сумма: {reportData.Sum()}");
                Console.WriteLine($"Среднее: {reportData.Average():F2}");
                Console.WriteLine($"Минимум: {reportData.Min()}");
                Console.WriteLine($"Максимум: {reportData.Max()}");
            };

            var data = new List<int> { 10, 20, 30, 40, 50 };
            printReport(data);
        }
    }

    class Task75_AnonymousLoggingSystem
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 75: Система логирования ===\n");

            List<Action<string>> loggers = new List<Action<string>>();

            loggers.Add(delegate (string msg)
            {
                Console.WriteLine($"[CONSOLE] {msg}");
            });

            loggers.Add(delegate (string msg)
            {
                Console.WriteLine($"[FILE] Saved: {msg}");
            });

            loggers.Add(delegate (string msg)
            {
                Console.WriteLine($"[DATABASE] Inserted: {msg}");
            });

            string logMessage = "System started";

            foreach (var logger in loggers)
                logger(logMessage);
        }
    }

    // ========== РАЗДЕЛ 4: ЛЯМБДА ВЫРАЖЕНИЯ (76-100) ==========

    class Task76_SimpleLambda
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 76: Простая лямбда операция ===\n");

            Func<int, int> square = x => x * x;
            Func<int, int> cube = x => x * x * x;
            Func<double, double> sqrt = x => Math.Sqrt(x);

            Console.WriteLine($"5² = {square(5)}");
            Console.WriteLine($"5³ = {cube(5)}");
            Console.WriteLine($"√25 = {sqrt(25)}");
        }
    }

    class Task77_LambdaFilter
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 77: Лямбда для фильтрации списка ===\n");

            List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var greaterThanFive = nums.Where(x => x > 5).ToList();
            var evenNumbers = nums.Where(x => x % 2 == 0).ToList();

            Console.WriteLine($"Числа > 5: {string.Join(", ", greaterThanFive)}");
            Console.WriteLine($"Четные числа: {string.Join(", ", evenNumbers)}");
        }
    }

    class Task78_LambdaStringTransform
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 78: Лямбда для преобразования строк ===\n");

            List<string> words = new List<string> { "hello", "world", "csharp" };

            var upperWords = words.Select(s => s.ToUpper()).ToList();
            var wordLengths = words.Select(s => $"{s}({s.Length})").ToList();

            Console.WriteLine("Верхний регистр: " + string.Join(", ", upperWords));
            Console.WriteLine("С длинами: " + string.Join(", ", wordLengths));
        }
    }

    class Task79_LambdaLinq
    {
        public class Student
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public double GPA { get; set; }
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 79: LINQ с лямбда выражениями ===\n");

            var studentList = new List<Student>
            {
                new Student { Name = "Alice", Age = 22, GPA = 3.8 },
                new Student { Name = "Bob", Age = 20, GPA = 3.5 },
                new Student { Name = "Charlie", Age = 23, GPA = 3.9 }
            };

            Console.WriteLine("--- Where (возраст > 21) ---");
            foreach (var s in studentList.Where(s => s.Age > 21))
                Console.WriteLine($"  {s.Name}");

            Console.WriteLine("\n--- Select (имена) ---");
            var names = studentList.Select(s => s.Name).ToList();
            Console.WriteLine("  " + string.Join(", ", names));

            Console.WriteLine("\n--- OrderBy (по GPA) ---");
            foreach (var s in studentList.OrderBy(s => s.GPA))
                Console.WriteLine($"  {s.Name}: {s.GPA}");
        }
    }

    class Task80_LambdaMultipleParams
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 80: Лямбда с несколькими параметрами ===\n");

            Func<int, int, int> add = (x, y) => x + y;
            Func<int, int, int> multiply = (x, y) => x * y;
            Func<string, string, string> combine = (a, b) => $"{a} {b}";

            Console.WriteLine($"10 + 20 = {add(10, 20)}");
            Console.WriteLine($"5 * 6 = {multiply(5, 6)}");
            Console.WriteLine($"Комбинация: {combine("Hello", "World")}");
        }
    }

    class Task81_LambdaComplexFilter
    {
        public class Product
        {
            public string Name { get; set; }
            public decimal Price { get; set; }
            public string Category { get; set; }
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 81: Лямбда для фильтрации сложных объектов ===\n");

            var productList = new List<Product>
            {
                new Product { Name = "Laptop", Price = 1200, Category = "Electronics" },
                new Product { Name = "Mouse", Price = 25, Category = "Electronics" },
                new Product { Name = "Book", Price = 15, Category = "Books" },
                new Product { Name = "Monitor", Price = 400, Category = "Electronics" }
            };

            var filtered = productList
                .Where(p => p.Price > 50 && p.Category == "Electronics")
                .ToList();

            Console.WriteLine("Электроника дороже $50:");
            foreach (var p in filtered)
                Console.WriteLine($"  {p.Name}: ${p.Price}");
        }
    }

    class Task82_LambdaGrouping
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 82: Лямбда для группировки данных ===\n");

            var nums = new List<int> { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10 };

            var grouped = nums
                .GroupBy(n => n % 2 == 0 ? "Четные" : "Нечетные")
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var group in grouped)
            {
                Console.WriteLine($"{group.Key}: {string.Join(", ", group.Value)}");
            }
        }
    }

    class Task83_LambdaCondition
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 83: Лямбда для проверки условий ===\n");

            var nums = new List<int> { 1, 5, 10, 15, 20, 25, 30 };

            Console.WriteLine($"Все > 0? {nums.All(x => x > 0)}");
            Console.WriteLine($"Есть > 20? {nums.Any(x => x > 20)}");
            Console.WriteLine($"Количество > 10: {nums.Count(x => x > 10)}");
        }
    }

    class Task84_LambdaMinMax
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 84: Лямбда для поиска минимума и максимума ===\n");

            var nums = new List<int> { 45, 23, 89, 12, 56, 34, 78 };

            var min = nums.Min();
            var max = nums.Max();
            var avg = nums.Average();

            Console.WriteLine($"Числа: {string.Join(", ", nums)}");
            Console.WriteLine($"Минимум: {min}");
            Console.WriteLine($"Максимум: {max}");
            Console.WriteLine($"Среднее: {avg:F2}");
        }
    }

    class Task85_LambdaMultiSort
    {
        public class Person
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string City { get; set; }
            public override string ToString() => $"{Name}, {Age} лет, {City}";
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 85: Лямбда для сортировки по нескольким критериям ===\n");

            var peopleList = new List<Person>
            {
                new Person { Name = "Alice", Age = 25, City = "NYC" },
                new Person { Name = "Bob", Age = 20, City = "LA" },
                new Person { Name = "Charlie", Age = 25, City = "Chicago" }
            };

            var sorted = peopleList
                .OrderBy(p => p.Age)
                .ThenBy(p => p.Name)
                .ToList();

            Console.WriteLine("Отсортировано по возрасту, потом по имени:");
            foreach (var p in sorted)
                Console.WriteLine($"  {p}");
        }
    }

    class Task86_LambdaDateTime
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 86: Лямбда для работы с датами ===\n");

            var dates = new List<DateTime>
            {
                DateTime.Now,
                DateTime.Now.AddDays(-5),
                DateTime.Now.AddDays(10),
                DateTime.Now.AddDays(-1)
            };

            var sorted = dates.OrderBy(d => d).ToList();
            Console.WriteLine("Даты отсортированы:");
            foreach (var d in sorted)
                Console.WriteLine($"  {d:dd.MM.yyyy}");

            var futureOnly = dates.Where(d => d > DateTime.Now).ToList();
            Console.WriteLine($"\nБудущие даты: {futureOnly.Count}");
        }
    }

    class Task87_LambdaNested
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 87: Лямбда для вложенных коллекций ===\n");

            var matrix = new List<List<int>>
            {
                new List<int> { 1, 2, 3 },
                new List<int> { 4, 5, 6 },
                new List<int> { 7, 8, 9 }
            };

            var flattened = matrix.SelectMany(row => row).ToList();
            Console.WriteLine("Развернутые элементы: " + string.Join(", ", flattened));

            var sum = matrix.SelectMany(row => row).Sum();
            Console.WriteLine($"Сумма всех элементов: {sum}");
        }
    }

    class Task88_LambdaTypeConversion
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 88: Лямбда для преобразования типов ===\n");

            var strings = new List<string> { "1", "2", "3", "4", "5" };

            var integers = strings.Select(s => int.Parse(s)).ToList();
            Console.WriteLine("Целые числа: " + string.Join(", ", integers));

            var doubled = integers.Select(i => i * 2).ToList();
            Console.WriteLine("Удвоенные: " + string.Join(", ", doubled));
        }
    }

    class Task89_LambdaCount
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 89: Лямбда для подсчета элементов ===\n");

            var items = new List<string> { "apple", "banana", "apricot", "berry", "avocado" };

            var aCount = items.Count(s => s.StartsWith("a"));
            var longCount = items.Count(s => s.Length > 5);

            Console.WriteLine($"Слов на 'a': {aCount}");
            Console.WriteLine($"Слов длиной > 5: {longCount}");
            Console.WriteLine($"Всего слов: {items.Count}");
        }
    }

    class Task90_LambdaEnum
    {
        public enum Status { Active, Inactive, Pending }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 90: Лямбда для работы с enum ===\n");

            var statusList = new List<Status> { Status.Active, Status.Inactive, Status.Active, Status.Pending };

            var activeCount = statusList.Count(s => s == Status.Active);
            var nonPending = statusList.Where(s => s != Status.Pending).ToList();

            Console.WriteLine($"Активных: {activeCount}");
            Console.WriteLine($"Не в ожидании: {string.Join(", ", nonPending)}");
        }
    }

    class Task91_LambdaDictionary
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 91: Лямбда для создания словаря ===\n");

            var nums = new List<int> { 1, 2, 3, 4, 5 };

            var dict = nums.ToDictionary(n => n, n => n * n);

            Console.WriteLine("Словарь (число -> квадрат):");
            foreach (var kvp in dict)
                Console.WriteLine($"  {kvp.Key} -> {kvp.Value}");
        }
    }

    class Task92_LambdaMultiCondition
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 92: Лямбда с несколькими условиями ===\n");

            var nums = new List<int> { 1, 10, 15, 20, 25, 30, 35, 40 };

            var filtered = nums.Where(n => n > 10 && n < 40 && n % 5 == 0).ToList();
            Console.WriteLine("Числа: 10 < x < 40 и кратны 5:");
            Console.WriteLine("  " + string.Join(", ", filtered));
        }
    }

    class Task93_LambdaRecursive
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 93: Лямбда для рекурсивных операций ===\n");

            Func<int, int> fibonacci = null;
            fibonacci = n => n <= 1 ? n : fibonacci(n - 1) + fibonacci(n - 2);

            Console.WriteLine("Последовательность Фибоначчи:");
            for (int i = 0; i < 8; i++)
                Console.WriteLine($"  fib({i}) = {fibonacci(i)}");
        }
    }

    class Task94_LambdaException
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 94: Лямбда для работы с исключениями ===\n");

            Func<int, int, int> safeDivide = (a, b) =>
            {
                try
                {
                    return a / b;
                }
                catch
                {
                    return 0;
                }
            };

            Console.WriteLine($"10 / 2 = {safeDivide(10, 2)}");
            Console.WriteLine($"10 / 0 = {safeDivide(10, 0)}");
        }
    }

    class Task95_LambdaPLinq
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 95: Лямбда для параллельной обработки (PLINQ) ===\n");

            var nums = Enumerable.Range(1, 10).ToList();

            var squared = nums.AsParallel().Select(n => n * n).ToList();

            Console.WriteLine("Параллельно обработанные квадраты:");
            Console.WriteLine("  " + string.Join(", ", squared));
        }
    }

    class Task96_LambdaDictOps
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 96: Лямбда для работы с Dictionary ===\n");

            var dict = new Dictionary<string, int>
            {
                { "apple", 10 },
                { "banana", 20 },
                { "cherry", 15 }
            };

            var filtered = dict.Where(kvp => kvp.Value > 12).ToDictionary(kvp => kvp.Key, kvp => kvp.Value);

            Console.WriteLine("Значения > 12:");
            foreach (var kvp in filtered)
                Console.WriteLine($"  {kvp.Key}: {kvp.Value}");
        }
    }

    class Task97_LambdaAnonymousType
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 97: Лямбда для Anonymous types ===\n");

            var studentList = new List<dynamic>
            {
                new { Name = "Alice", Grade = 90 },
                new { Name = "Bob", Grade = 85 },
                new { Name = "Charlie", Grade = 95 }
            };

            var result = studentList.Where(s => s.Grade > 85).Select(s => $"{s.Name}: {s.Grade}").ToList();

            Console.WriteLine("Студенты с оценкой > 85:");
            foreach (var s in result)
                Console.WriteLine($"  {s}");
        }
    }

    class Task98_LambdaFile
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 98: Лямбда для работы с файлами ===\n");

            var filenames = new List<string>
            {
                "document.txt",
                "image.jpg",
                "data.csv",
                "readme.md"
            };

            var txtFiles = filenames.Where(f => f.EndsWith(".txt")).ToList();
            var extensions = filenames.Select(f => Path.GetExtension(f)).Distinct().ToList();

            Console.WriteLine("Текстовые файлы: " + string.Join(", ", txtFiles));
            Console.WriteLine("Все расширения: " + string.Join(", ", extensions));
        }
    }

    class Task99_ExpressionTree
    {
        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 99: Expression trees ===\n");

            ParameterExpression param = Expression.Parameter(typeof(int), "x");
            BinaryExpression body = Expression.Multiply(param, Expression.Constant(2));
            Expression<Func<int, int>> lambda = Expression.Lambda<Func<int, int>>(body, param);

            Func<int, int> compiled = lambda.Compile();

            Console.WriteLine($"Expression: x * 2");
            for (int i = 1; i <= 5; i++)
                Console.WriteLine($"  {i} * 2 = {compiled(i)}");
        }
    }

    class Task100_AdvancedLinq
    {
        public class Order
        {
            public int Id { get; set; }
            public string Customer { get; set; }
            public decimal Amount { get; set; }
        }

        public static void Run()
        {
            Console.WriteLine("=== ЗАДАНИЕ 100: Продвинутые операции LINQ ===\n");

            var orderList = new List<Order>
            {
                new Order { Id = 1, Customer = "Alice", Amount = 100 },
                new Order { Id = 2, Customer = "Bob", Amount = 250 },
                new Order { Id = 3, Customer = "Alice", Amount = 150 },
                new Order { Id = 4, Customer = "Charlie", Amount = 300 }
            };

            var summary = orderList
                .GroupBy(o => o.Customer)
                .Select(g => new
                {
                    Customer = g.Key,
                    Total = g.Sum(o => o.Amount),
                    Count = g.Count()
                })
                .OrderByDescending(s => s.Total)
                .ToList();

            Console.WriteLine("Сводка по клиентам:");
            foreach (var item in summary)
            {
                Console.WriteLine($"  {item.Customer}: {item.Count} заказов, сумма ${item.Total}");
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n========== ВЫБЕРИТЕ ЗАДАНИЕ ==========");
                Console.WriteLine("\n--- РАЗДЕЛ 1: ДЕЛЕГАТЫ (1-25) ---");
                Console.WriteLine("1-5 | 6-10 | 11-15 | 16-20 | 21-25");

                Console.WriteLine("\n--- РАЗДЕЛ 2: КОМБИНИРОВАННЫЕ (26-50) ---");
                Console.WriteLine("26-30 | 31-35 | 36-40 | 41-45 | 46-50");

                Console.WriteLine("\n--- РАЗДЕЛ 3: АНОНИМНЫЕ МЕТОДЫ (51-75) ---");
                Console.WriteLine("51-55 | 56-60 | 61-65 | 66-70 | 71-75");

                Console.WriteLine("\n--- РАЗДЕЛ 4: ЛЯМБДА ВЫРАЖЕНИЯ (76-100) ---");
                Console.WriteLine("76-80 | 81-85 | 86-90 | 91-95 | 96-100");

                Console.WriteLine("\n0  - Выход");
                Console.WriteLine("\nВведите номер задания (1-100): ");

                if (!int.TryParse(Console.ReadLine(), out int taskNum))
                {
                    Console.WriteLine("Неверный ввод");
                    continue;
                }

                Console.Clear();

                switch (taskNum)
                {
                    case 0: return;
                    case 1: Task1_SimpleMathDelegate.Run(); break;
                    case 2: Task2_ArithmeticDelegate.Run(); break;
                    case 3: Task3_MessageDelegate.Run(); break;
                    case 4: Task4_PredicateDelegate.Run(); break;
                    case 5: Task5_ActionDelegate.Run(); break;
                    case 6: Task6_FuncDelegate.Run(); break;
                    case 7: Task7_FilterDelegate.Run(); break;
                    case 8: Task8_CallbackDelegate.Run(); break;
                    case 9: Task9_SortingDelegate.Run(); break;
                    case 10: Task10_ErrorHandler.Run(); break;
                    case 11: Task11_StringTransform.Run(); break;
                    case 12: Task12_SearchDelegate.Run(); break;
                    case 13: Task13_ValidationDelegate.Run(); break;
                    case 14: Task14_FormattingDelegate.Run(); break;
                    case 15: Task15_ComparisonDelegate.Run(); break;
                    case 16: Task16_ConversionDelegate.Run(); break;
                    case 17: Task17_CollectionProcessor.Run(); break;
                    case 18: Task18_MathFunction.Run(); break;
                    case 19: Task19_TreeTraversal.Run(); break;
                    case 20: Task20_FactoryDelegate.Run(); break;
                    case 21: Task21_CachingDelegate.Run(); break;
                    case 22: Task22_LoggingDelegate.Run(); break;
                    case 23: Task23_TimerDelegate.Run(); break;
                    case 24: Task24_InputHandler.Run(); break;
                    case 25: Task25_Observer.Run(); break;
                    case 26: Task26_AddOperator.Run(); break;
                    case 27: Task27_MethodChain.Run(); break;
                    case 28: Task28_Multicast.Run(); break;
                    case 29: Task29_Subscription.Run(); break;
                    case 30: Task30_LogEmailDelegate.Run(); break;
                    case 31: Task31_UnsubscribeOperator.Run(); break;
                    case 32: Task32_NotificationSystem.Run(); break;
                    case 33: Task33_EventChain.Run(); break;
                    case 34: Task34_SequentialOps.Run(); break;
                    case 35: Task35_MultipleClasses.Run(); break;
                    case 36: Task36_MultiLogging.Run(); break;
                    case 37: Task37_MultiSubscribers.Run(); break;
                    case 38: Task38_ExceptionHandling.Run(); break;
                    case 39: Task39_ResultCheck.Run(); break;
                    case 40: Task40_Synchronization.Run(); break;
                    case 41: Task41_AsyncQueue.Run(); break;
                    case 42: Task42_ConditionalExecution.Run(); break;
                    case 43: Task43_Accumulation.Run(); break;
                    case 44: Task44_ComputationLogging.Run(); break;
                    case 45: Task45_PluginSystem.Run(); break;
                    case 46: Task46_ValidationRules.Run(); break;
                    case 47: Task47_MultiChannelNotification.Run(); break;
                    case 48: Task48_PerformanceMonitoring.Run(); break;
                    case 49: Task49_CachingWithLogging.Run(); break;
                    case 50: Task50_TaskQueue.Run(); break;
                    case 51: Task51_AnonymousSimple.Run(); break;
                    case 52: Task52_AnonymousFilter.Run(); break;
                    case 53: Task53_AnonymousSearch.Run(); break;
                    case 54: Task54_AnonymousClosure.Run(); break;
                    case 55: Task55_AnonymousEvent.Run(); break;
                    case 56: Task56_AnonymousTransform.Run(); break;
                    case 57: Task57_AnonymousValidation.Run(); break;
                    case 58: Task58_AnonymousSort.Run(); break;
                    case 59: Task59_AnonymousLogging.Run(); break;
                    case 60: Task60_AnonymousRef.Run(); break;
                    case 61: Task61_AnonymousFactorial.Run(); break;
                    case 62: Task62_AnonymousString.Run(); break;
                    case 63: Task63_AnonymousException.Run(); break;
                    case 64: Task64_AnonymousCache.Run(); break;
                    case 65: Task65_AnonymousFile.Run(); break;
                    case 66: Task66_AnonymousParsing.Run(); break;
                    case 67: Task67_AnonymousDatabase.Run(); break;
                    case 68: Task68_AnonymousAsync.Run(); break;
                    case 69: Task69_AnonymousTraversal.Run(); break;
                    case 70: Task70_AnonymousGrouping.Run(); break;
                    case 71: Task71_AnonymousSum.Run(); break;
                    case 72: Task72_AnonymousDate.Run(); break;
                    case 73: Task73_AnonymousEncryption.Run(); break;
                    case 74: Task74_AnonymousReport.Run(); break;
                    case 75: Task75_AnonymousLoggingSystem.Run(); break;
                    case 76: Task76_SimpleLambda.Run(); break;
                    case 77: Task77_LambdaFilter.Run(); break;
                    case 78: Task78_LambdaStringTransform.Run(); break;
                    case 79: Task79_LambdaLinq.Run(); break;
                    case 80: Task80_LambdaMultipleParams.Run(); break;
                    case 81: Task81_LambdaComplexFilter.Run(); break;
                    case 82: Task82_LambdaGrouping.Run(); break;
                    case 83: Task83_LambdaCondition.Run(); break;
                    case 84: Task84_LambdaMinMax.Run(); break;
                    case 85: Task85_LambdaMultiSort.Run(); break;
                    case 86: Task86_LambdaDateTime.Run(); break;
                    case 87: Task87_LambdaNested.Run(); break;
                    case 88: Task88_LambdaTypeConversion.Run(); break;
                    case 89: Task89_LambdaCount.Run(); break;
                    case 90: Task90_LambdaEnum.Run(); break;
                    case 91: Task91_LambdaDictionary.Run(); break;
                    case 92: Task92_LambdaMultiCondition.Run(); break;
                    case 93: Task93_LambdaRecursive.Run(); break;
                    case 94: Task94_LambdaException.Run(); break;
                    case 95: Task95_LambdaPLinq.Run(); break;
                    case 96: Task96_LambdaDictOps.Run(); break;
                    case 97: Task97_LambdaAnonymousType.Run(); break;
                    case 98: Task98_LambdaFile.Run(); break;
                    case 99: Task99_ExpressionTree.Run(); break;
                    case 100: Task100_AdvancedLinq.Run(); break;
                    default:
                        Console.WriteLine("Задание не найдено");
                        break;
                }

                Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }
}