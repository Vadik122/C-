using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

// Класс для хранения данных об экспонате
// Реализует интерфейс IComparable для возможности сортировки
class Exhibit : IComparable<Exhibit>
{
    // Свойства класса
    public string Name { get; set; }        // Название экспоната
    public string Author { get; set; }      // Автор экспоната
    public int ApplicationsCount { get; set; } // Количество заявок

    // Конструктор класса - инициализирует свойства объекта
    public Exhibit(string name, string author, int applicationsCount)
    {
        Name = name;
        Author = author;
        ApplicationsCount = applicationsCount;
    }

    // Реализация интерфейса IComparable - для сортировки по умолчанию
    // Сравниваем экспонаты по количеству заявок (от большего к меньшему)
    public int CompareTo(Exhibit other)
    {
        // Если сравниваемый объект null, то текущий объект считается большим
        if (other == null) return 1;

        // Сортируем по убыванию количества заявок
        // Используем CompareTo у int, но меняем местами this и other для сортировки по убыванию
        return other.ApplicationsCount.CompareTo(this.ApplicationsCount);
    }

    // Перегрузка метода ToString для красивого вывода информации об экспонате
    public override string ToString()
    {
        // Форматируем вывод с выравниванием столбцов
        return $"Название: {Name,-15} Автор: {Author,-10} Заявки: {ApplicationsCount}";
    }

    // Перегрузка операций отношения для сравнения объектов

    // Операция "больше" - сравниваем по количеству заявок
    public static bool operator >(Exhibit ex1, Exhibit ex2)
    {
        // Обработка null значений: null всегда меньше любого объекта
        if (ex1 is null) return false;
        if (ex2 is null) return true;
        return ex1.ApplicationsCount > ex2.ApplicationsCount;
    }

    // Операция "меньше" - сравниваем по количеству заявок
    public static bool operator <(Exhibit ex1, Exhibit ex2)
    {
        // Обработка null значений
        if (ex1 is null) return !(ex2 is null);
        if (ex2 is null) return false;
        return ex1.ApplicationsCount < ex2.ApplicationsCount;
    }

    // Операция "больше или равно"
    public static bool operator >=(Exhibit ex1, Exhibit ex2)
    {
        if (ex1 is null) return ex2 is null;
        if (ex2 is null) return true;
        return ex1.ApplicationsCount >= ex2.ApplicationsCount;
    }

    // Операция "меньше или равно"
    public static bool operator <=(Exhibit ex1, Exhibit ex2)
    {
        if (ex1 is null) return true;
        if (ex2 is null) return false;
        return ex1.ApplicationsCount <= ex2.ApplicationsCount;
    }

    // Операция "равно" - сравниваем по всем полям
    public static bool operator ==(Exhibit ex1, Exhibit ex2)
    {
        // Проверка ссылочной идентичности
        if (ReferenceEquals(ex1, ex2)) return true;
        // Если один из объектов null, а другой - нет, то они не равны
        if (ex1 is null || ex2 is null) return false;

        // Сравниваем по значению всех полей
        return ex1.Name == ex2.Name &&
               ex1.Author == ex2.Author &&
               ex1.ApplicationsCount == ex2.ApplicationsCount;
    }

    // Операция "не равно" - просто инвертирует результат операции ==
    public static bool operator !=(Exhibit ex1, Exhibit ex2)
    {
        return !(ex1 == ex2);
    }

    // Переопределяем Equals для корректной работы операций сравнения
    public override bool Equals(object obj)
    {
        // Проверка на null и соответствие типов
        if (obj == null || !(obj is Exhibit))
            return false;

        // Используем нашу операцию == для сравнения
        return this == (Exhibit)obj;
    }

    // ПРАВИЛЬНАЯ реализация GetHashCode
    // Важно переопределять GetHashCode при переопределении Equals
    public override int GetHashCode()
    {
        // Используем простую реализацию хэш-кода
        // unchecked отключает проверку переполнения для повышения производительности
        unchecked
        {
            int hash = 17; // Начальное простое число
            hash = hash * 23 + (Name?.GetHashCode() ?? 0); // Умножаем на другое простое число и добавляем хэш имени
            hash = hash * 23 + (Author?.GetHashCode() ?? 0); // Добавляем хэш автора
            hash = hash * 23 + ApplicationsCount.GetHashCode(); // Добавляем хэш количества заявок
            return hash;
        }
    }
}

// Класс для сравнения экспонатов по названию (реализация IComparer)
// Позволяет сортировать коллекции экспонатов по названию
class ExhibitNameComparer : IComparer<Exhibit>
{
    // Метод сравнения для сортировки по названию (по алфавиту)
    public int Compare(Exhibit x, Exhibit y)
    {
        // Обработка null значений: null всегда меньше любого объекта
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        // Используем встроенное сравнение строк
        return string.Compare(x.Name, y.Name, StringComparison.Ordinal);
    }
}

// Класс для сравнения экспонатов по автору (реализация IComparer)
// Позволяет сортировать коллекции экспонатов по автору
class ExhibitAuthorComparer : IComparer<Exhibit>
{
    // Метод сравнения для сортировки по автору (по алфавиту)
    public int Compare(Exhibit x, Exhibit y)
    {
        // Обработка null значений
        if (x == null && y == null) return 0;
        if (x == null) return -1;
        if (y == null) return 1;

        // Сравниваем авторов в алфавитном порядке
        return string.Compare(x.Author, y.Author, StringComparison.Ordinal);
    }
}

class Program
{
    static void Main()
    {
        // 1. Создаем коллекцию для хранения всех экспонатов
        // List<T> - универсальная коллекция для хранения объектов типа Exhibit
        List<Exhibit> allExhibits = new List<Exhibit>();

        // 2. Запрашиваем количество экспонатов для ввода
        // Выводим приглашение для пользователя
        Console.Write("Введите количество экспонатов выставки: ");
        int exhibitCount; // Переменная для хранения введенного количества

        // Проверяем корректность ввода с помощью цикла while
        // int.TryParse пытается преобразовать строку в число, возвращает true если успешно
        // Если ввод некорректен (не число или число <= 0), повторяем запрос
        while (!int.TryParse(Console.ReadLine(), out exhibitCount) || exhibitCount <= 0)
        {
            Console.Write("Пожалуйста, введите положительное целое число: ");
        }

        // Выводим заголовок для раздела ввода данных
        Console.WriteLine("\nВведите данные об экспонатах:");
        Console.WriteLine("==============================");

        // 3. Вводим данные об экспонатах с клавиатуры
        // Цикл for для ввода каждого экспоната
        for (int i = 0; i < exhibitCount; i++)
        {
            // Выводим номер текущего экспоната
            Console.WriteLine($"\nЭкспонат {i + 1}:");

            // Ввод названия экспоната
            Console.Write("Название: ");
            string name = Console.ReadLine(); // Считываем строку с консоли

            // Ввод автора экспоната
            Console.Write("Автор: ");
            string author = Console.ReadLine();

            // Ввод количества заявок с проверкой корректности
            Console.Write("Количество заявок: ");
            int applicationsCount;
            // Цикл while для проверки корректности ввода числа заявок
            // Проверяем что введено неотрицательное целое число
            while (!int.TryParse(Console.ReadLine(), out applicationsCount) || applicationsCount < 0)
            {
                Console.Write("Пожалуйста, введите неотрицательное целое число: ");
            }

            // Создаем новый объект Exhibit и добавляем его в коллекцию
            allExhibits.Add(new Exhibit(name, author, applicationsCount));
        }

        // 4. Выводим все экспонаты в исходном порядке
        Console.WriteLine("\nВсе экспонаты выставки:");
        Console.WriteLine("=======================");
        // Используем цикл foreach для перебора всех экспонатов в коллекции
        foreach (var exhibit in allExhibits)
        {
            // Для каждого экспоната вызываем переопределенный метод ToString()
            Console.WriteLine(exhibit);
        }

        // 5. Создаем новый список с экспонатами, у которых больше 3 заявок
        // Используем метод FindAll с лямбда-выражением для фильтрации
        // Лямбда-выражение exhibit => exhibit.ApplicationsCount > 3 проверяет условие для каждого элемента
        List<Exhibit> popularExhibits = allExhibits.FindAll(exhibit => exhibit.ApplicationsCount > 3);

        // Выводим отфильтрованный список популярных экспонатов
        Console.WriteLine("\nЭкспонаты с более чем 3 заявками (до сортировки):");
        Console.WriteLine("=================================================");

        // Проверяем, есть ли популярные экспонаты в списке
        if (popularExhibits.Count > 0)
        {
            // Если есть, выводим каждый экспонат
            foreach (var exhibit in popularExhibits)
            {
                Console.WriteLine(exhibit);
            }
        }
        else
        {
            // Если популярных экспонатов нет, выводим сообщение
            Console.WriteLine("Нет экспонатов с более чем 3 заявками.");
        }

        // 6. Сортируем популярные экспонаты по количеству заявок (используя IComparable)
        // Метод Sort() использует реализацию IComparable.CompareTo из класса Exhibit
        // Сортировка выполняется по убыванию количества заявок
        popularExhibits.Sort();

        Console.WriteLine("\nПопулярные экспонаты (отсортированы по убыванию заявок):");
        Console.WriteLine("========================================================");

        // Выводим отсортированный список
        if (popularExhibits.Count > 0)
        {
            foreach (var exhibit in popularExhibits)
            {
                Console.WriteLine(exhibit);
            }
        }
        else
        {
            Console.WriteLine("Нет экспонатов для сортировки.");
        }

        // 7. Демонстрация других способов сортировки с помощью IComparer
        Console.WriteLine("\nДополнительные варианты сортировки:");
        Console.WriteLine("===================================");

        // Проверяем, есть ли элементы для сортировки
        if (popularExhibits.Count > 0)
        {
            // Сортировка по названию с помощью кастомного компаратора
            // Создаем экземпляр ExhibitNameComparer и передаем в метод Sort()
            popularExhibits.Sort(new ExhibitNameComparer());
            Console.WriteLine("\nСортировка по названию (по алфавиту):");
            foreach (var exhibit in popularExhibits)
            {
                Console.WriteLine(exhibit);
            }

            // Сортировка по автору с помощью кастомного компаратора
            // Создаем экземпляр ExhibitAuthorComparer и передаем в метод Sort()
            popularExhibits.Sort(new ExhibitAuthorComparer());
            Console.WriteLine("\nСортировка по автору (по алфавиту):");
            foreach (var exhibit in popularExhibits)
            {
                Console.WriteLine(exhibit);
            }
        }
        else
        {
            Console.WriteLine("Нет экспонатов для дополнительной сортировки.");
        }

        // 8. Демонстрация работы перегруженных операций отношения
        Console.WriteLine("\nДемонстрация операций сравнения:");
        Console.WriteLine("================================");

        // Проверяем, что в коллекции есть как минимум 2 экспоната для сравнения
        if (allExhibits.Count >= 2)
        {
            // Используем первые два экспоната из коллекции для демонстрации
            Exhibit exhibit1 = allExhibits[0];
            Exhibit exhibit2 = allExhibits[1];
            // Создаем копию первого экспоната для демонстрации равенства
            Exhibit exhibit3 = new Exhibit(exhibit1.Name, exhibit1.Author, exhibit1.ApplicationsCount);

            // Выводим информацию об экспонатах для наглядности
            Console.WriteLine($"Экспонат 1: {exhibit1.Name} ({exhibit1.ApplicationsCount} заявок)");
            Console.WriteLine($"Экспонат 2: {exhibit2.Name} ({exhibit2.ApplicationsCount} заявок)");
            Console.WriteLine($"Экспонат 3: {exhibit3.Name} ({exhibit3.ApplicationsCount} заявок) - копия экспоната 1");
            Console.WriteLine();

            // Демонстрируем работу всех перегруженных операторов сравнения
            Console.WriteLine($"exhibit1 > exhibit2: {exhibit1 > exhibit2}"); // Сравнение по количеству заявок
            Console.WriteLine($"exhibit1 < exhibit2: {exhibit1 < exhibit2}");
            Console.WriteLine($"exhibit1 >= exhibit2: {exhibit1 >= exhibit2}");
            Console.WriteLine($"exhibit1 <= exhibit2: {exhibit1 <= exhibit2}");
            Console.WriteLine($"exhibit1 == exhibit2: {exhibit1 == exhibit2}"); // Сравнение по всем полям
            Console.WriteLine($"exhibit1 != exhibit2: {exhibit1 != exhibit2}");
            Console.WriteLine($"exhibit1 == exhibit3: {exhibit1 == exhibit3}"); // Должно быть true (одинаковые поля)

            // Демонстрация работы GetHashCode
            // Хэш-коды должны совпадать для одинаковых объектов
            Console.WriteLine($"\nХэш-код exhibit1: {exhibit1.GetHashCode()}");
            Console.WriteLine($"Хэш-код exhibit3: {exhibit3.GetHashCode()}");
            Console.WriteLine($"Хэш-коды совпадают: {exhibit1.GetHashCode() == exhibit3.GetHashCode()}");
        }
        else
        {
            Console.WriteLine("Недостаточно экспонатов для демонстрации операций сравнения.");
        }

        // 9. Вывод статистики по выставке
        Console.WriteLine("\nСтатистика выставки:");
        Console.WriteLine("====================");
        // Выводим общее количество экспонатов
        Console.WriteLine($"Всего экспонатов: {allExhibits.Count}");
        // Выводим количество популярных экспонатов
        Console.WriteLine($"Популярных экспонатов (>3 заявок): {popularExhibits.Count}");

        // Находим самый популярный экспонат (с максимальным количеством заявок)
        if (allExhibits.Count > 0)
        {
            // Предполагаем, что первый экспонат самый популярный
            Exhibit mostPopular = allExhibits[0];
            // Перебираем все экспонаты для поиска самого популярного
            foreach (var exhibit in allExhibits)
            {
                // Если нашли экспонат с большим количеством заявок, обновляем mostPopular
                if (exhibit.ApplicationsCount > mostPopular.ApplicationsCount)
                {
                    mostPopular = exhibit;
                }
            }
            // Выводим информацию о самом популярном экспонате
            Console.WriteLine($"Самый популярный: {mostPopular.Name} ({mostPopular.ApplicationsCount} заявок)");
        }

        // Ожидаем нажатия любой клавиши перед закрытием консоли
        // Это позволяет пользователю увидеть результаты работы программы
        Console.WriteLine("\nНажмите любую клавишу для выхода...");
        Console.ReadKey();
    }
}