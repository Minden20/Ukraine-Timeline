using System;
using System.IO;
using System.Reflection.Metadata;
using System.Runtime.InteropServices;

public struct Struct
{
    public string Year;
    public string Month;
    public string President;
    public string Events;
    public string Descriptions;
    public string Date;

    static int index = 0; // Рядок в файлі
    static int indx = 0;  // Стовпець в файлі

    public Struct(string year, string month, string president, string events, string descriptions, string date)
    {
        Year = year;
        Month = month;
        President = president;
        Events = events;
        Descriptions = descriptions;
        Date = date;
    }
    /// <summary>
    /// Виводить таймлайн
    /// </summary>
    public readonly void PrintInfo()
    {
        User.Intro();
        if (Information("data/Struct/Struct.txt", index, indx))
        {
            Console.WriteLine("Січень|------------|------------|------------|------------|------------|------------|------------|------------|------------|------------|------------|Грудень");
            Console.WriteLine("                 Лютий        Березень     Квітень     Травень       Червень      Липень       Серпень     Вересень      Жовтень     Листопад");
            Ev("data/Struct/Struct.txt", index, indx);
            Console.Write("Стрілка вниз - попередній рік\t");
            Console.WriteLine("Стрілка вліво - попередній місяць");
            Console.Write("Стрілка вверх - наступний рік\t");
            Console.WriteLine("Стрілка вправо - наступний місяць");
            Console.WriteLine("Esc - вихід у головне меню");
        }
    }
    /// <summary>
    /// Зчитує настикання клавіш користувачем
    /// </summary>
    public static void Timeline()
    {
        Struct timeline = new Struct();
        timeline.PrintInfo();

        while (true)
        {
            var key = Console.ReadKey(true);
            Console.Clear();

            switch (key.Key)
            {
                case ConsoleKey.UpArrow:
                    index = Math.Min(index + 1, 36);
                    break;
                case ConsoleKey.DownArrow:
                    index = Math.Max(0, index - 1);
                    break;
                case ConsoleKey.RightArrow:
                    indx = Math.Min(indx + 1, 11);
                    break;
                case ConsoleKey.LeftArrow:
                    indx = Math.Max(0, indx - 1);
                    break;
                case ConsoleKey.Escape:
                    return;
            }

            timeline.PrintInfo();
        }
    }
/// <summary>
/// Виводить рік, президента та місяць на таймлайн
/// </summary>
/// <param name="path"></param>
/// <param name="index"></param>
/// <param name="indx"></param>
/// <returns></returns>
    public static bool Information(string path, int index, int indx)
    {
        try
        {
            if (File.Exists(path))
            {
                var lines = File.ReadLines(path).ToList();
                if (index >= 0 && index < lines.Count)
                {
                    string line = lines[index];
                    string[] parts = line.Split(';');

                    if (parts.Length > 2)
                    {
                        string[] months = parts[1].Split('-');

                        if (indx >= 0 && indx < months.Length)
                        {
                            Struct info = new Struct
                            {
                                Year = parts[0],
                                Month = months[indx],
                                President = parts[2]
                            };
                            info.PrintYear();
                            return true;
                        }
                        else if (indx == 12 && indx == months.Length)
                        {
                            Console.WriteLine("Так місяців тільки 12...");
                        }
                        else
                        {
                            Console.WriteLine("Краще повернутися");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Натисніть стрілку вверх");
                    }
                }
                else
                {
                    Console.WriteLine($"Сьогодні в завтрашній день не всі можуть дивитися. Точніше, дивитися можуть не тільки лише всі, мало хто може це робити. - Віталій Кличко. Пасхалка в коді");
                }
            }
            else
            {
                Console.WriteLine($"Помилка: Файл '{path}' не знайдено.");
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при обробці файлу: {ex.Message}");
        }
        return false;
    }
/// <summary>
/// Виводить подію, опис та число на таймлайн
/// </summary>
/// <param name="path"></param>
/// <param name="index"></param>
/// <param name="indx"></param>
    public static void Ev(string path, int index, int indx)
    {
        try
        {
            if (File.Exists(path))
            {
                var lines = File.ReadLines(path).ToList();
                if (index >= 0 && index < lines.Count)
                {
                    string line = lines[index];
                    string[] events = line.Split('"');
                    string[] descriptions = line.Split('₴');
                    string[] dates = line.Split('`');



                    Struct ev = new Struct
                    {
                        Events = events[indx + 1],
                        Descriptions = descriptions[indx + 1],
                        Date = dates[indx + 1]
                    };
                    ev.PrintEvent();
                }
                else
                {
                    Console.WriteLine($"Сьогодні в завтрашній день не всі можуть дивитися. Точніше, дивитися можуть не тільки лише всі, мало хто може це робити. - Віталій Кличко");
                }
            }
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Помилка при обробці подій: {ex.Message}");
        }
    }
/// <summary>
/// Виводить рік, місяць та президента
/// </summary>
    public void PrintYear()
    {
        Console.WriteLine($"Рік: {Year}\tМісяць: {Month}\tПрезидент: {President}");
    }
/// <summary>
/// Виводить подію, опис та число
/// </summary>
    public void PrintEvent()
    {
        Console.WriteLine($"Подія: {Events}\nОпис: {Descriptions}\nЧисло: {Date}");
    }
}
