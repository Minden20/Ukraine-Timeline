using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;

public enum UserRole
{
    Admin,
    User
}

public struct User
{
    private string Name;
    private string Password;
    private UserRole Role;


    public User(string name, string password, UserRole role)
    {
        Name = name;
        Password = password;
        Role = role;
    }
/// <summary>
/// Реєстрація користувача
/// </summary>
/// <param name="username"></param>
/// <param name="password"></param>
/// <param name="role"></param>
    public void RegisterUser(string username, string password, UserRole role)
    {
        Name = username;
        Password = password;
        Role = role;

        string filePath = $"data/Users/{username}.txt";
        string userRecord = $"{username};{password};{role}";
        File.AppendAllText(filePath, userRecord + Environment.NewLine);
    }
/// <summary>
/// Перевірка чи існує користувач
/// </summary>
/// <param name="username"></param>
/// <param name="role"></param>
/// <returns></returns>
    public bool UserExists(string username, out UserRole role)
    {
        Name = username;
        string filePath = $"data/Users/{username}.txt";
        role = UserRole.User;

        if (File.Exists(filePath))
        {
            var lines = File.ReadAllLines(filePath);
            foreach (var line in lines)
            {
                var parts = line.Split(';');
                if (parts[0] == username)
                {
                    role = (UserRole)Enum.Parse(typeof(UserRole), parts[2]);
                    return true;
                }
            }
        }
        return false;
    }
/// <summary>
/// Меню авторизації та реєстрації
/// </summary>
    public static void Menu()
    {
        Console.Clear();
        string username;
        string password;
        Console.WriteLine("Ім'я: ");
        username = Console.ReadLine();
        Console.WriteLine("Пароль: ");
        password = Console.ReadLine();

        UserRole role = UserRole.User;
        User user = new User(username, password, role);

        if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
        {
            Console.WriteLine("Ім'я або пароль не може бути пустим!");
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.Spacebar:
                    return;
            }
        }
        else if (username.Length < 3 || password.Length < 3)
        {
            Console.WriteLine("Ім'я або пароль занадто коротке!");
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.Escape:
                    break;
            }
        }
        else if (username.Length > 20 || password.Length > 20)
        {
            Console.WriteLine("Ім'я або пароль занадто довге!");
            var key = Console.ReadKey(true);
            switch (key.Key)
            {
                case ConsoleKey.Escape:
                    return;
            }
        }
        else
        {
            if (user.UserExists(username, out role))
            {
                if (role == UserRole.Admin)
                {
                    Console.WriteLine("Вітаємо, адміністратор!");
                    AdminAppMenu();
                }
                else
                {
                    Console.WriteLine($"Вітаємо, {username}!");
                    AppMenu();
                }
            }
            else
            {
                user.RegisterUser(username, password, UserRole.User);
                Console.WriteLine("Реєстрація пройшла успішно!");
                AppMenu();
            }
        }
    }
    /// <summary>
    /// Меню авторизації
    /// </summary>
    public static void LoginMenu()
    {
        do
        {
            Console.Clear();
            Intro();
            Console.WriteLine("1. Зареєструватися ");
            Console.WriteLine("2. Увійти ");
            Console.WriteLine("3. Увійти як гість ");
            Console.WriteLine("0. Вийти з програми ");
            switch (Console.ReadLine())
            {
                case "1":
                    Menu();
                    break;
                case "2":
                    Menu();
                    break;
                case "3":
                    AppMenu();
                    break;
                case "0":
                    return;
            }
        } while (true);
    }
    /// <summary>
    /// Головне меню
    /// </summary>
    public static void AppMenu()
    {
        do
        {
            Console.Clear();
            Intro();
            Console.WriteLine("1. Запустити програму ");
            Console.WriteLine("2. Про програму ");
            Console.WriteLine("0. Вийти з програми ");
            switch (Console.ReadLine())
            {
                case "1":
                    Struct.Timeline();
                    break;
                case "2":
                    Info();
                    break;
                case "0":
                    return;
            }
        } while (true);
    }
    /// <summary>
    /// Адмін меню
    /// </summary>
    public static void AdminAppMenu()
    {
        do
        {
            Intro();
            Console.WriteLine("1. Запустити програму ");
            Console.WriteLine("2. Про програму ");
            Console.WriteLine("3. Видалити користувача ");
            Console.WriteLine("0. Вийти з програми ");
            switch (Console.ReadLine())
            {
                case "1":
                    Struct.Timeline();
                    break;
                case "2":
                    Info();
                    break;
                case "3":
                    DeleteUser();
                    break;
                case "0":
                    return;
            }
        } while (true);
    }
    /// <summary>
    /// Вивід інтро
    /// </summary>
    public static void Intro()
    {
        using StreamReader sr = new StreamReader("data/Intro/Intro.txt");
        string text = sr.ReadToEnd();
        Console.WriteLine(text);
    }
    public static void Info()
    {
        Console.Clear();
        using StreamReader sr = new StreamReader("data/Info/Info.txt");
        string text = sr.ReadToEnd();
        Console.WriteLine(text);
        var key = Console.ReadKey();
        switch (key.Key)
        {
            case ConsoleKey.Escape:
                return;
        }
    }
    /// <summary>
    /// Видалення користувача
    /// </summary>
    public static void DeleteUser()
    {
        Console.Clear();
        Console.WriteLine("Уведіть ім'я користувача якого хочете видалити: ");
        string username = Console.ReadLine();
        string filePath = $"data/Users/{username}.txt";
        if (File.Exists(filePath))
        {
            File.Delete(filePath);
            Console.WriteLine($"Користувач '{username}' успішно видалено.");
        }
        else
        {
            Console.WriteLine($"Користувача '{username}' не знайдено.");
        }
    }
}