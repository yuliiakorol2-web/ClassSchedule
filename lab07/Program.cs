using System;
using System.Data;
using System.Text;

namespace lab07
{
    internal class Program
    {
        //триває одна пара
        const int HoursPerPair = 2;
        // Місткість масиву значень
        const int Capacity = 100;
        // Місткість довідника типів заняття
        const int CatCapacity = 20;
        // Найбільша довжина текстового поля
        const int MaxTextLength = 60;
        // Види текстових полів
        const int KindName = 1;     // букви, пробіли, дефіси, апострофи
        const int KindPerson = 2;   //крапка
        const int KindCode = 3;     // літери, цифри, дефіс
        // Користувачі
        const int UserCapacity = 20;
        const string RoleUser = "користувач";
        const string RoleAdmin = "адміністратор";
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.Unicode;
            bool running = true;

            int[] ids = new int[Capacity];
            string[] subjects = new string[Capacity];
            string[] teachers = new string[Capacity];
            string[] groups = new string[Capacity];
            string[] days = new string[Capacity];
            int[] pairNumbers = new int[Capacity];
            string[] rooms = new string[Capacity];
            int[] typeIds = new int[Capacity];   //код типу заняття
            int count = 0;                       //скільки записів зайнято
            int nextId = 1;                      //наступний номер запису
            int[] catIds = new int[CatCapacity];
            string[] catNames = new string[CatCapacity];
            bool[] catActive = new bool[CatCapacity];
            int catCount = 0;       // скільки позицій у довіднику
            int nextCatId = 1;      // наступний код позиції
            // Користувачі: паралельні масиви, як і для записів
            int[] userIds = new int[UserCapacity];
            string[] logins = new string[UserCapacity];
            int[] hashes = new int[UserCapacity];          // відбитки, самих паролів немає
            string[] fullNames = new string[UserCapacity];
            string[] roles = new string[UserCapacity];
            bool[] userActive = new bool[UserCapacity];
            int userCount = 0;
            int nextUserId = 1;

            // Якщо користувачів немає, програма сама створює першого адміністратора
            CreateAdmin(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);

            //жодна дія меню недоступна якщо не увійдено
            int currentUser = StartMenu(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
            if (currentUser == -1)
            {
                Console.WriteLine("До побачення.");
                return;
            }
            string currentLogin = logins[currentUser];
            string currentRole = roles[currentUser];
            while (running)
            {
                ShowMenu(currentLogin, currentRole);
                string choice = Console.ReadLine();
                Console.WriteLine();

                switch (choice)
                {
                    case "1":
                        PrintRecords(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, count);
                        PrintTeacherLoads(teachers, count);
                        Pause();
                        break;
                    case "2": AddRecord(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catActive, catCount, ref count, ref nextId, Capacity, currentRole); Pause(); break;
                    case "3": SearchRecords(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, count); Pause(); break;
                    case "4": EditRecord(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catActive, catCount, count, currentRole); Pause(); break;
                    case "5": DeleteRecord(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, ref count, currentRole); Pause(); break;
                    case "6": ShowPivot(days, typeIds, catIds, catNames, catCount, count); Pause(); break;
                    case "7":case "8":case "9":
                        if (!NotAdmin(currentRole))
                        {
                            Console.WriteLine("Поки не зроблено.");
                        }
                        Pause();
                        break;
                    case "10": FillTestData(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catActive, ref catCount, ref nextCatId, ref count, ref nextId, Capacity, currentRole); Pause(); break;
                    case "11": ShowSummary(ids, teachers, pairNumbers, count, currentRole); Pause(); break;
                    case "12": ManageCategories(catIds, catNames, catActive, ref catCount, ref nextCatId, currentRole); Pause(); break;
                    case "13": ShowCodes(currentRole); Pause(); break;
                    case "0":running = false;break;
                    default:
                        Console.WriteLine("Немає такого пункту. Спробуйте ще раз.");
                        Pause();
                        break;
                }
            }
            Console.WriteLine("До побачення.");
        }
        
        // Виводить головне меню
        static void ShowMenu(string login, string role)
        {
            bool admin = role == RoleAdmin;

            Console.WriteLine("=== Розклад занять ===");
            Console.WriteLine($"Користувач: {login} ({role})");
            Console.WriteLine("1 - показати всі записи");
            if (admin)
            {
                Console.WriteLine("2 - додати запис");
            }
            Console.WriteLine("3 - знайти за умовою");
            if (admin)
            {
                Console.WriteLine("4 - змінити запис");
                Console.WriteLine("5 - видалити запис");
            }
            Console.WriteLine("6 - зведена таблиця");
            if (admin)
            {
                Console.WriteLine("7 - зберегти у файл");
                Console.WriteLine("8 - завантажити з файлу");
                Console.WriteLine("9 - експорт у CSV");
                Console.WriteLine("10 - заповнити тестовими записами");
                Console.WriteLine("11 - підсумки");
                Console.WriteLine("12 - довідник типів заняття");
                Console.WriteLine("13 - дослід: коди символів");
            }
            Console.WriteLine("0 - вихід");
            Console.Write("Ваш вибір: ");
        }

        // Пауза перед поверненням у меню
        static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey(true);
            Console.Clear();
        }

        // Читає ціле число з перевіркою меж. питає знову, доки не введено прийнятне
        static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                Console.Write(prompt);
                string text = Console.ReadLine();

                if (!int.TryParse(text, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
        // Читає рядок не коротший за minLength символів (після Trim)
        static string ReadText(string prompt, int minLength)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = Normalize(Console.ReadLine());
                if (input.Length >= minLength)
                {
                    return input;
                }
                if (minLength <= 1)
                {
                    Console.WriteLine("Поле не може бути порожнім.");
                }
                else
                {
                    Console.WriteLine($"Потрібно щонайменше {minLength} символи.");
                }
            }
        }
        // Прибирає пробіли по краях і стискає подвійні пробіли всередині
        static string Normalize(string input)
        {
            if (input == null)
            {
                return "";
            }

            string result = input.Trim();
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result;
        }
        // Перевіряє вміст тексту залежно від виду поля
        static bool IsValidText(string value, int kind)
        {
            int letters = 0;
            int digits = 0;
            for (int i = 0; i < value.Length; i++)
            {
                char c = value[i];
                if (char.IsLetter(c))
                {
                    letters++;
                }
                else if (kind == KindCode && char.IsDigit(c))
                {
                    digits++;
                }
                else if (c == '-')
                {
                    continue;
                }
                else if (kind != KindCode && (c == ' ' || c == '\'' || c == '’'))
                {
                    continue;
                }
                else if (kind == KindPerson && c == '.')
                {
                    continue;
                }
                else
                {
                    return false;
                }
            }

            if (kind == KindCode)
            {
                return letters + digits >= 1;
            }
            return letters >= 2;
        }

        // Пояснює яке правило порушено
        static string RuleMessage(int kind)
        {
            if (kind == KindCode)
            {
                return "Допустимі лише літери, цифри й дефіс.";
            }
            if (kind == KindPerson)
            {
                return "Допустимі літери, пробіли, дефіси, апострофи й крапки; щонайменше дві літери.";
            }
            return "Допустимі літери, пробіли, дефіси й апострофи; щонайменше дві літери.";
        }

        // Читає текстове поле і перевіряє
        static string ReadField(string prompt, int minLength, int kind)
        {
            while (true)
            {
                string value = ReadText(prompt, minLength);
                if (value.Length > MaxTextLength)
                {
                    Console.WriteLine($"Не більше {MaxTextLength} символів.");
                    continue;
                }
                if (IsValidText(value, kind))
                {
                    return value;
                }
                Console.WriteLine(RuleMessage(kind));
            }
        }
        // Обрізає задовге значення і доповнює коротке
        static string Fit(string value, int width)
        {
            if (value.Length <= width)
            {
                return value.PadRight(width);
            }
            return value.Substring(0, width - 1) + "…";
        }
        // Читає день тижня зі списку допустимих значень
        static string ReadDay(string prompt)
        {
            
            while (true)
            {
                Console.Write(prompt);
                string day = NormalizeDay(Console.ReadLine());
                if (day != null)
                {
                    return day;
                }
                Console.WriteLine("Потрібен день тижня: Пн, Вт, Ср, Чт, Пт, Сб.");
            }
        }
        // Повертає день у правильному написанні або null, якщо такого дня немає
        static string NormalizeDay(string input)
        {
            if (input == null)
            {
                return null;
            }

            input = input.Trim();
            string[] allowed = DayNames();
            for (int i = 0; i < allowed.Length; i++)
            {
                if (string.Equals(input, allowed[i], StringComparison.OrdinalIgnoreCase))
                {
                    return allowed[i];
                }
            }
            return null;
        }
        // Показує поточний текст у дужках; порожній Enter лишає його без змін
        static string ReadTextOrKeep(string prompt, string current, int minLength, int kind)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string input = Normalize(Console.ReadLine());

                if (input == "")
                {
                    return current;
                }
                if (input.Length < minLength)
                {
                    Console.WriteLine($"Потрібно щонайменше {minLength} символи.");
                    continue;
                }
                if (input.Length > MaxTextLength)
                {
                    Console.WriteLine($"Не більше {MaxTextLength} символів.");
                    continue;
                }
                if (!IsValidText(input, kind))
                {
                    Console.WriteLine(RuleMessage(kind));
                    continue;
                }
                return input;
            }
        }

        // Те саме для дня тижня
        static string ReadDayOrKeep(string prompt, string current)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string input = Console.ReadLine();

                if (input == null || input.Trim() == "")
                {
                    return current;
                }

                string day = NormalizeDay(input);
                if (day != null)
                {
                    return day;
                }
                Console.WriteLine("Потрібен день тижня: Пн, Вт, Ср, Чт, Пт, Сб.");
            }
        }

        // Те саме для цілого числа з межами
        static int ReadIntOrKeep(string prompt, int current, int min, int max)
        {
            while (true)
            {
                Console.Write($"{prompt} [{current}]: ");
                string input = Console.ReadLine();
                input = input == null ? "" : input.Trim();

                if (input == "")
                {
                    return current;
                }
                if (!int.TryParse(input, out int value))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                if (value < min || value > max)
                {
                    Console.WriteLine($"Помилка: число має бути від {min} до {max}.");
                    continue;
                }
                return value;
            }
        }
        // Додає пару: збирає всі поля в локальні змінні, потім записує в масиви під індексом count
        static void AddRecord(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds,
            int[] catIds, string[] catNames, bool[] catActive, int catCount,
            ref int count, ref int nextId, int capacity, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            if (count == capacity)
            {
                Console.WriteLine("Сховище заповнене, видаліть щось зайве.");
                return;
            }
            if (CountActive(catActive, catCount) == 0)
            {
                Console.WriteLine("Довідник порожній або всі типи вимкнені. Спершу додайте тип заняття (пункт 12).");
                return;
            }

            string subject = ReadField("Дисципліна: ", 2, KindName);
            string teacher = ReadField("Викладач: ", 2, KindPerson);
            string group = ReadField("Група: ", 2, KindCode);
            string day = ReadDay("День тижня (Пн–Сб): ");
            int pairNumber = ReadInt("Номер пари (1–7): ", 1, 7);
            string room = ReadField("Аудиторія: ", 1, KindCode);
            int typeId = ReadCategoryId(catIds, catNames, catActive, catCount);

            ids[count] = nextId;
            subjects[count] = subject;
            teachers[count] = teacher;
            groups[count] = group;
            days[count] = day;
            pairNumbers[count] = pairNumber;
            rooms[count] = room;
            typeIds[count] = typeId;
            count++;
            nextId++;

            Console.WriteLine($"Додано пару №{ids[count - 1]}.");
        }
        // Виводить усі записи таблицею
        static void PrintRecords(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }
            PrintTableHeader();
            for (int i = 0; i < count; i++)
            {
                PrintRow(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, i);
            }
            Console.WriteLine($"\nЗаписів: {count}.");
        }
        // Виводить шапку таблиці записів
        static void PrintTableHeader()
        {
            Console.WriteLine($"{"№",4} {"Дисципліна",-22}{"Викладач",-18}{"Група",-9}{"День",-6}{"Пара",4} {"Ауд.",-8}{"Тип заняття",-14}");
        }
        // Виводить один запис і тип заняття показується назвою
        static void PrintRow(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds,
            int[] catIds, string[] catNames, int catCount, int i)
        {
            string typeName = CategoryName(catIds, catNames, catCount, typeIds[i]);
            Console.WriteLine($"{ids[i],4} {Fit(subjects[i], 21)} {Fit(teachers[i], 17)} {Fit(groups[i], 8)} {days[i],-6}{pairNumbers[i],4} {Fit(rooms[i], 7)} {Fit(typeName, 14)}");
        }
        // Лінійний пошук запису за номером
        static int FindIndexById(int[] ids, int count, int id)
        {
            for (int i = 0; i < count; i++)
            {
                if (ids[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }
        // Питає спосіб пошуку й викликає потрібний метод
        static void SearchRecords(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            Console.WriteLine("1 - за частиною прізвища викладача");
            Console.WriteLine("2 - за діапазоном номера пари");
            Console.WriteLine("3 - у всіх текстових полях");
            int mode = ReadInt("Спосіб пошуку (1–3): ", 1, 3);

            if (mode == 1)
            {
                SearchByTeacher(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, count);
            }
            else if (mode == 2)
            {
                SearchByPairRange(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, count);
            }
            else
            {
                SearchAnywhere(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, count);
            }
        }
        // Пошук викладача
        static void SearchByTeacher(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            string query = ReadText("Частина прізвища викладача: ", 1);

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (teachers[i].IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRow(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів: {found}.");
            }
        }
        // Пошук за діапазоном номера пари
        static void SearchByPairRange(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            int from = ReadInt("Номер пари від (1–7): ", 1, 7);
            int to = ReadInt("Номер пари до (1–7): ", 1, 7);

            if (from > to)
            {
                Console.WriteLine("Нижня межа більша за верхню, пошук не виконано.");
                return;
            }

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                if (pairNumbers[i] >= from && pairNumbers[i] <= to)
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRow(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, i);
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine("Нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів: {found}.");
            }
        }
        // Порівняння без урахування регістру: будь-де у значенні або тільки з початку
        static bool Matches(string value, string query, bool startsOnly)
        {
            if (startsOnly)
            {
                return value.StartsWith(query, StringComparison.OrdinalIgnoreCase);
            }
            return value.IndexOf(query, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        // Шукає один запит в усіх текстових полях і показує у якому нашлося
        static void SearchAnywhere(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            string query = ReadText("Що шукати: ", 1);
            int position = ReadInt("Де шукати: 1 - будь-де у значенні, 2 - тільки з початку (1–2): ", 1, 2);
            bool startsOnly = position == 2;

            int found = 0;
            for (int i = 0; i < count; i++)
            {
                string typeName = CategoryName(catIds, catNames, catCount, typeIds[i]);
                string fields = "";
                if (Matches(subjects[i], query, startsOnly)) { fields += "дисципліна, "; }
                if (Matches(teachers[i], query, startsOnly)) { fields += "викладач, "; }
                if (Matches(groups[i], query, startsOnly)) { fields += "група, "; }
                if (Matches(days[i], query, startsOnly)) { fields += "день, "; }
                if (Matches(rooms[i], query, startsOnly)) { fields += "аудиторія, "; }
                if (Matches(typeName, query, startsOnly)) { fields += "тип заняття, "; }

                if (fields != "")
                {
                    if (found == 0)
                    {
                        PrintTableHeader();
                    }
                    PrintRow(ids, subjects, teachers, groups, days, pairNumbers, rooms, typeIds, catIds, catNames, catCount, i);
                    Console.WriteLine($"     збіг у полі: {fields.Substring(0, fields.Length - 2)}");
                    found++;
                }
            }

            if (found == 0)
            {
                Console.WriteLine($"За запитом «{query}» нічого не знайдено.");
            }
            else
            {
                Console.WriteLine($"\nЗнайдено записів: {found}.");
            }
        }
        // Змінює запис за номером
        static void EditRecord(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, int[] catIds, string[] catNames, bool[] catActive, int catCount, int count, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.WriteLine("Порожній Enter лишає поле без змін.");
            subjects[index] = ReadTextOrKeep("Дисципліна", subjects[index], 2, KindName);
            teachers[index] = ReadTextOrKeep("Викладач", teachers[index], 2, KindPerson);
            groups[index] = ReadTextOrKeep("Група", groups[index], 2, KindCode);
            days[index] = ReadDayOrKeep("День тижня (Пн–Сб)", days[index]);
            pairNumbers[index] = ReadIntOrKeep("Номер пари (1–7)", pairNumbers[index], 1, 7);
            rooms[index] = ReadTextOrKeep("Аудиторія", rooms[index], 1, KindCode);
            typeIds[index] = ReadCategoryIdOrKeep(catIds, catNames, catActive, catCount, typeIds[index]);

            Console.WriteLine($"Запис №{id} змінено.");
        }
        // Видаляє запис за номером
        static void DeleteRecord(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds, ref int count, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє.");
                return;
            }

            int id = ReadInt("Номер запису: ", 1, int.MaxValue);
            int index = FindIndexById(ids, count, id);
            if (index == -1)
            {
                Console.WriteLine($"Запису №{id} немає.");
                return;
            }

            Console.Write($"Видалити запис №{id} ({subjects[index]}, {teachers[index]})? (так/ні): ");
            string answer = Console.ReadLine();
            answer = answer == null ? "" : answer.Trim().ToLower();
            if (answer != "так")
            {
                Console.WriteLine("Скасовано.");
                return;
            }

            // Усе після видаленого зсуваємо на одну позицію вліво 
            for (int i = index; i < count - 1; i++)
            {
                ids[i] = ids[i + 1];
                subjects[i] = subjects[i + 1];
                teachers[i] = teachers[i + 1];
                groups[i] = groups[i + 1];
                days[i] = days[i + 1];
                pairNumbers[i] = pairNumbers[i + 1];
                rooms[i] = rooms[i + 1];
                typeIds[i] = typeIds[i + 1];
            }
            count--;

            Console.WriteLine($"Запис №{id} видалено. Лишилося записів: {count}.");
        }
        // Заповнює сховище готовими записами без запитань
        static void FillTestData(int[] ids, string[] subjects, string[] teachers, string[] groups,
            string[] days, int[] pairNumbers, string[] rooms, int[] typeIds,
            int[] catIds, string[] catNames, bool[] catActive, ref int catCount, ref int nextCatId,
            ref int count, ref int nextId, int capacity, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            if (catCount == 0)
            {
                string[] defaults = { "Лекція", "Практична", "Лабораторна" };
                for (int i = 0; i < defaults.Length; i++)
                {
                    catIds[catCount] = nextCatId;
                    catNames[catCount] = defaults[i];
                    catActive[catCount] = true;
                    catCount++;
                    nextCatId++;
                }
                Console.WriteLine("Довідник типів заняття заповнено.");
            }
            string[] testSubjects = {"ОПАМ", "Математика", "Українська мова", "Інформатика", "Фізика", "Біологія", "Англійська мова" };
            string[] testTeachers = {"Біла С.В.", "Мавроматі М.Д.", "Якубишин М.В.", "Лукавська А.В.", "Мишко І.Ф.", "Чечур П.Ю.", "Дорогих Л.М." };
            string[] testGroups = {"КН-23", "КН-23", "КН-21", "СП-21", "КН-23", "КН-11", "КН-21" };
            string[] testDays = {"Пн", "Вт", "Вт", "Ср", "Чт", "Чт", "Пт" };
            int[] testPairs = {1, 2, 3, 4, 2, 3, 4};
            string[] testRooms = {"312", "327", "316", "308", "303", "301", "346" };
            int[] testTypes = {1, 2, 3, 3, 2, 1, 2 };

            int added = 0;
            for (int i = 0; i < testSubjects.Length; i++)
            {
                if (count == capacity)
                {
                    Console.WriteLine("Місця більше немає.");
                    break;
                }

                ids[count] = nextId;
                subjects[count] = testSubjects[i];
                teachers[count] = testTeachers[i];
                groups[count] = testGroups[i];
                days[count] = testDays[i];
                pairNumbers[count] = testPairs[i];
                rooms[count] = testRooms[i];
                typeIds[count] = catIds[(testTypes[i] - 1) % catCount];
                count++;
                nextId++;
                added++;
            }

            Console.WriteLine($"Додано тестових записів: {added}.");
        }
        // Навантаження викладача за тиждень, год: кількість його пар × годин на пару
        static int CalculateTeacherHours(string[] teachers, int count, string teacher)
        {
            int pairs = 0;
            for (int i = 0; i < count; i++)
            {
                if (string.Equals(teachers[i], teacher, StringComparison.OrdinalIgnoreCase))
                {
                    pairs++;
                }
            }
            return pairs * HoursPerPair;
        }
        // true, якщо значення з номером index зустрілося вперше
        static bool IsFirstOccurrence(string[] items, int index)
        {
            for (int i = 0; i < index; i++)
            {
                if (string.Equals(items[i], items[index], StringComparison.OrdinalIgnoreCase))
                {
                    return false;
                }
            }
            return true;
        }
        // Виводить навантаження кожного викладача за тиждень
        static void PrintTeacherLoads(string[] teachers, int count)
        {
            if (count == 0)
            {
                return;
            }

            Console.WriteLine("\nНавантаження викладачів за тиждень:");
            for (int i = 0; i < count; i++)
            {
                if (IsFirstOccurrence(teachers, i))
                {
                    int hours = CalculateTeacherHours(teachers, count, teachers[i]);
                    Console.WriteLine($"{Fit(teachers[i], 21)} {hours,4} год");
                }
            }
        }
        //рахує підсумки
        static void CalculateSummary(int[] ids, int[] pairNumbers, int count,
            out int records, out int totalHours,
            out int minValue, out int minId, out int maxValue, out int maxId,
            out double average)
        {
            records = 0;
            totalHours = 0;
            minValue = 0;
            minId = 0;
            maxValue = 0;
            maxId = 0;
            average = 0;

            if (count == 0)
            {
                return;
            }

            minValue = pairNumbers[0];
            minId = ids[0];
            maxValue = pairNumbers[0];
            maxId = ids[0];
            int sum = 0;

            for (int i = 0; i < count; i++)
            {
                records++;
                totalHours += HoursPerPair;
                sum += pairNumbers[i];

                if (pairNumbers[i] < minValue)
                {
                    minValue = pairNumbers[i];
                    minId = ids[i];
                }
                if (pairNumbers[i] > maxValue)
                {
                    maxValue = pairNumbers[i];
                    maxId = ids[i];
                }
            }

            average = (double)sum / records;
        }
        // Виводить підсумки за розкладом
        static void ShowSummary(int[] ids, string[] teachers, int[] pairNumbers, int count, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Сховище порожнє, підсумків немає.");
                return;
            }

            CalculateSummary(ids, pairNumbers, count,
                out int records, out int totalHours,
                out int minValue, out int minId, out int maxValue, out int maxId,
                out double average);

            Console.WriteLine($"Кількість записів: {records}");
            Console.WriteLine($"Загальне навантаження за тиждень: {totalHours} год");
            Console.WriteLine($"Найменший номер пари: {minValue} (запис №{minId})");
            Console.WriteLine($"Найбільший номер пари: {maxValue} (запис №{maxId})");
            Console.WriteLine($"Середній номер пари: {average:F2}");
            PrintTeacherLoads(teachers, count);
        }
        // Шукає позицію довідника за кодом
        static int CategoryIndex(int[] catIds, int catCount, int id)
        {
            for (int i = 0; i < catCount; i++)
            {
                if (catIds[i] == id)
                {
                    return i;
                }
            }
            return -1;
        }

        // Виводить усі позиції довідника з позначкою активності
        static void PrintCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            Console.WriteLine($"{"Код",4} {"Назва",-20}{"Активна",8}");
            for (int i = 0; i < catCount; i++)
            {
                Console.WriteLine($"{catIds[i],4} {Fit(catNames[i], 19)} {(catActive[i] ? "так" : "ні"),8}");
            }
        }

        // Додає позицію
        static void AddCategory(int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId)
        {
            if (catCount == CatCapacity)
            {
                Console.WriteLine("Довідник заповнений.");
                return;
            }

            string name = ReadField("Назва типу заняття: ", 2, KindName);

            for (int i = 0; i < catCount; i++)
            {
                if (string.Equals(catNames[i], name, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Така позиція вже є.");
                    return;
                }
            }

            catIds[catCount] = nextCatId;
            catNames[catCount] = name;
            catActive[catCount] = true;
            catCount++;
            nextCatId++;

            Console.WriteLine($"Додано позицію №{catIds[catCount - 1]}.");
        }
        // Вимикає позицію
        static void DisableCategory(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній.");
                return;
            }

            PrintCategories(catIds, catNames, catActive, catCount);
            int id = ReadInt("Код позиції для вимкнення: ", 1, int.MaxValue);
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                Console.WriteLine($"Позиції №{id} немає.");
                return;
            }
            if (!catActive[index])
            {
                Console.WriteLine("Позиція вже вимкнена.");
                return;
            }

            catActive[index] = false;
            Console.WriteLine($"Позицію «{catNames[index]}» вимкнено. У старих записах її назва лишається.");
        }
        // Підменю довідника
        static void ManageCategories(int[] catIds, string[] catNames, bool[] catActive,
            ref int catCount, ref int nextCatId, string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            Console.WriteLine("Довідник типів заняття");
            Console.WriteLine("1 - переглянути позиції");
            Console.WriteLine("2 - додати позицію");
            Console.WriteLine("3 - вимкнути позицію");
            int choice = ReadInt("Ваш вибір (1–3): ", 1, 3);
            Console.WriteLine();

            if (choice == 1)
            {
                PrintCategories(catIds, catNames, catActive, catCount);
            }
            else if (choice == 2)
            {
                AddCategory(catIds, catNames, catActive, ref catCount, ref nextCatId);
            }
            else
            {
                DisableCategory(catIds, catNames, catActive, catCount);
            }
        }

        // Скільки в довіднику активних позицій
        static int CountActive(bool[] catActive, int catCount)
        {
            int active = 0;
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    active++;
                }
            }
            return active;
        }

        // Назва позиції за кодом; для неіснуючого коду повертає "(невідома)"
        static string CategoryName(int[] catIds, string[] catNames, int catCount, int id)
        {
            int index = CategoryIndex(catIds, catCount, id);
            if (index == -1)
            {
                return "(невідома)";
            }
            return catNames[index];
        }

        // Виводить перелік активних позицій
        static void PrintActiveCategories(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            Console.WriteLine("Типи заняття:");
            for (int i = 0; i < catCount; i++)
            {
                if (catActive[i])
                {
                    Console.WriteLine($"  {catIds[i]} - {catNames[i]}");
                }
            }
        }

        // Показує перелік і читає код активної позиції
        static int ReadCategoryId(int[] catIds, string[] catNames, bool[] catActive, int catCount)
        {
            PrintActiveCategories(catIds, catNames, catActive, catCount);
            while (true)
            {
                int id = ReadInt("Код типу заняття: ", 1, int.MaxValue);
                int index = CategoryIndex(catIds, catCount, id);
                if (index != -1 && catActive[index])
                {
                    return id;
                }
                Console.WriteLine("Такого активного типу немає, оберіть код зі списку.");
            }
        }
        //порожній Enter лишає поточний код
        static int ReadCategoryIdOrKeep(int[] catIds, string[] catNames, bool[] catActive,
            int catCount, int current)
        {
            PrintActiveCategories(catIds, catNames, catActive, catCount);
            while (true)
            {
                Console.Write($"Тип заняття [{CategoryName(catIds, catNames, catCount, current)}]: ");
                string input = Console.ReadLine();
                input = input == null ? "" : input.Trim();

                if (input == "")
                {
                    return current;
                }
                if (!int.TryParse(input, out int id))
                {
                    Console.WriteLine("Помилка: потрібно ввести ціле число.");
                    continue;
                }
                int index = CategoryIndex(catIds, catCount, id);
                if (index != -1 && catActive[index])
                {
                    return id;
                }
                Console.WriteLine("Такого активного типу немає, оберіть код зі списку.");
            }
        }
        // Список днів тижня
        static string[] DayNames()
        {
            return new string[] { "Пн", "Вт", "Ср", "Чт", "Пт", "Сб" };
        }

        // Номер дня тижня (0..5) або -1
        static int DayIndex(string day)
        {
            string[] names = DayNames();
            for (int i = 0; i < names.Length; i++)
            {
                if (names[i] == day)
                {
                    return i;
                }
            }
            return -1;
        }
        //Зведена таблицю
        static int[,] BuildGrid(string[] days, int[] typeIds, int[] catIds, int catCount, int count, int mode)
        {
            int[,] grid = new int[catCount, DayNames().Length];
            int weight = mode == 1 ? 1 : HoursPerPair;

            for (int k = 0; k < count; k++)
            {
                int row = CategoryIndex(catIds, catCount, typeIds[k]);
                int col = DayIndex(days[k]);
                if (row >= 0 && col >= 0)
                {
                    grid[row, col] += weight;
                }
            }
            return grid;
        }
        // Виводить зведену таблицю з підсумком рядка,стовпців і загальний
        static void PrintGrid(int[,] grid, string[] catNames)
        {
            int rows = grid.GetLength(0);
            int cols = grid.GetLength(1);
            string[] dayNames = DayNames();

            Console.Write($"{"Тип заняття",-16}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{dayNames[j],6}");
            }
            Console.WriteLine($"{"Разом",8}");

            int[] colTotals = new int[cols];   // підсумки стовпців
            int grandTotal = 0;                // загальний підсумок

            for (int i = 0; i < rows; i++)
            {
                int rowTotal = 0;              // свій для кожного рядка
                Console.Write($"{Fit(catNames[i], 15)} ");
                for (int j = 0; j < cols; j++)
                {
                    Console.Write($"{grid[i, j],6}");
                    rowTotal += grid[i, j];
                    colTotals[j] += grid[i, j];
                }
                Console.WriteLine($"{rowTotal,8}");
                grandTotal += rowTotal;
            }

            Console.WriteLine(new string('-', 16 + 6 * cols + 8));
            Console.Write($"{"Разом",-16}");
            for (int j = 0; j < cols; j++)
            {
                Console.Write($"{colTotals[j],6}");
            }
            Console.WriteLine($"{grandTotal,8}");

            int sumCols = 0;
            for (int j = 0; j < cols; j++)
            {
                sumCols += colTotals[j];
            }
            Console.WriteLine($"\nПеревірка: сума по рядках {grandTotal}, сума по стовпцях {sumCols} — {(grandTotal == sumCols ? "збігається" : "НЕ збігається")}.");
        }
        // Питає режим,показує таблицю
        static void ShowPivot(string[] days, int[] typeIds, int[] catIds, string[] catNames, int catCount, int count)
        {
            if (catCount == 0)
            {
                Console.WriteLine("Довідник порожній, таблицю не побудувати.");
                return;
            }
            if (count == 0)
            {
                Console.WriteLine("Записів поки немає.");
                return;
            }

            Console.WriteLine("1 - кількість пар");
            Console.WriteLine("2 - навантаження, год");
            int mode = ReadInt("Що показувати (1–2): ", 1, 2);
            Console.WriteLine();

            int[,] grid = BuildGrid(days, typeIds, catIds, catCount, count, mode);
            if (mode == 1)
            {
                Console.WriteLine("Зведена таблиця: кількість пар за типом заняття і днем тижня");
            }
            else
            {
                Console.WriteLine("Зведена таблиця: навантаження (год) за типом заняття і днем тижня");
            }
            Console.WriteLine();
            PrintGrid(grid, catNames);
        }
        // Таблиця: символ, його код Unicode і скільки байтів він займає в UTF-8
        static void PrintCodes(string text)
        {
            Console.WriteLine($"{"Символ",8}{"Код",10}{"Байти",8}");

            int symbols = 0;
            int bytes = 0;

            for (int i = 0; i < text.Length; i++)
            {
                string symbol = text[i].ToString();
                int code = (int)text[i];

                // Емодзі в рядку займає дві позиції, тому беремо обидві разом
                if (i + 1 < text.Length && char.IsSurrogatePair(text[i], text[i + 1]))
                {
                    symbol = text.Substring(i, 2);
                    code = char.ConvertToUtf32(text[i], text[i + 1]);
                    i++;
                }

                int size = Encoding.UTF8.GetByteCount(symbol);
                Console.WriteLine($"{symbol,8}{code,10}{size,8}");

                symbols++;
                bytes += size;
            }

            Console.WriteLine();
            Console.WriteLine($"Символів: {symbols}");
            Console.WriteLine($"Байтів у UTF-8: {bytes}");
        }

        // Питає рядок і виводить для нього таблицю
        static void ShowCodes(string role)
        {
            if (NotAdmin(role))
            {
                return;
            }
            Console.Write("Введіть рядок: ");
            string text = Console.ReadLine();
            if (text == null || text == "")
            {
                Console.WriteLine("Порожній рядок.");
                return;
            }

            Console.WriteLine();
            PrintCodes(text);
        }
        // Відбиток пароля: зберігаємо число, а не сам пароль
        static int PasswordHash(string password)
        {
            int hash = 7;
            for (int i = 0; i < password.Length; i++)
            {
                hash = hash * 31 + (int)password[i];
            }
            return hash;
        }

        // Читає пароль без показу символів: на екрані зірочки, Backspace працює
        static string ReadPassword(string prompt)
        {
            Console.Write(prompt);
            string password = "";
            while (true)
            {
                ConsoleKeyInfo key = Console.ReadKey(true);
                if (key.Key == ConsoleKey.Enter)
                {
                    Console.WriteLine();
                    return password;
                }
                if (key.Key == ConsoleKey.Backspace)
                {
                    if (password.Length > 0)
                    {
                        password = password.Substring(0, password.Length - 1);
                        Console.Write("\b \b");
                    }
                    continue;
                }
                password += key.KeyChar;
                Console.Write("*");
            }
        }
        // Створює першого адміністратора, якщо в сховищі немає жодного користувача
        static void CreateAdmin(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount != 0)
            {
                return;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = "admin";
            hashes[userCount] = PasswordHash("12345");
            fullNames[userCount] = "Адміністратор";
            roles[userCount] = RoleAdmin;
            userActive[userCount] = true;
            userCount++;
            nextUserId++;
        }

        // Вхід
        static int Login(string[] logins, int[] hashes, bool[] userActive, int userCount)
        {
            string login = ReadText("Логін: ", 1);
            string password = ReadPassword("Пароль: ");
            int hash = PasswordHash(password);

            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase)
                    && hashes[i] == hash
                    && userActive[i])
                {
                    return i;
                }
            }
            Console.WriteLine("Неправильний логін або пароль.");
            return -1;
        }

        // Меню на старті
        static int StartMenu(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            while (true)
            {
                Console.WriteLine("=== Розклад занять: вхід ===");
                Console.WriteLine("1 - увійти");
                Console.WriteLine("2 - зареєструватися");
                Console.WriteLine("0 - вихід");
                int choice = ReadInt("Ваш вибір (0–1): ", 0, 2);
                Console.WriteLine();

                if (choice == 0)
                {
                    return -1;
                }

                if (choice == 1)
                {
                    int index = Login(logins, hashes, userActive, userCount);
                    if (index != -1)
                    {
                        Console.Clear();
                        return index;
                    }
                }
                else
                {
                    Register(userIds, logins, hashes, fullNames, roles, userActive, ref userCount, ref nextUserId);
                }

                Pause();
            }
        }
        // Реєстрація нового користувача; роль завжди "користувач", її не питаємо
        static void Register(int[] userIds, string[] logins, int[] hashes, string[] fullNames,
            string[] roles, bool[] userActive, ref int userCount, ref int nextUserId)
        {
            if (userCount == UserCapacity)
            {
                Console.WriteLine("Більше користувачів додати не можна.");
                return;
            }

            string login = ReadText("Логін: ", 3);
            if (login.Length > 20)
            {
                Console.WriteLine("Логін не може бути довшим за 20 символів.");
                return;
            }
            for (int i = 0; i < userCount; i++)
            {
                if (string.Equals(logins[i], login, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine("Такий логін уже зайнятий.");
                    return;
                }
            }

            string password = ReadPassword("Пароль: ");
            if (password.Length < 4)
            {
                Console.WriteLine("Пароль закороткий, потрібно щонайменше 4 символи.");
                return;
            }

            string fullName = ReadField("Прізвище та ім'я: ", 2, KindName);
            if (fullName.Length > 40)
            {
                Console.WriteLine("Не більше 40 символів.");
                return;
            }

            userIds[userCount] = nextUserId;
            logins[userCount] = login;
            hashes[userCount] = PasswordHash(password);
            fullNames[userCount] = fullName;
            roles[userCount] = RoleUser;
            userActive[userCount] = true;
            userCount++;
            nextUserId++;

            Console.WriteLine($"Користувача {login} створено.");
        }
        // true, якщо роль не адміністратор: тоді дію виконувати не можна
        static bool NotAdmin(string role)
        {
            if (role == RoleAdmin)
            {
                return false;
            }
            Console.WriteLine("Немає доступу: це може зробити лише адміністратор.");
            return true;
        }
    }
}