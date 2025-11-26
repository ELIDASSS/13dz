using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _13dz
{
   
    public class Student
    {
        public string Name { get; set; }

        private int grade;
        public int Grade
        {
            get { return grade; }
            set
            {
                if (value < 0 || value > 100)
                {
                    Console.WriteLine("Оценка должна быть от 0 до 100!");
                    grade = 0;
                }
                else
                {
                    grade = value;
                }
            }
        }

        public Student(string name, int grade)
        {
            Name = name;
            Grade = grade;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Студент: {Name}, оценка: {Grade}");
        }
    }

   






    public class BankAccount
    {
        private decimal balance;
        public decimal Balance
        {
            get { return balance; }
            private set { balance = value; }
        }

        public BankAccount(decimal initialBalance)
        {
            if (initialBalance < 0)
            {
                Console.WriteLine("Начальный баланс не может быть отрицательным!");
                Balance = 0;
            }
            else
            {
                Balance = initialBalance;
            }
            Console.WriteLine($"Баланс: {Balance}");
        }

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Баланс: {Balance}");
            }
            else
            {
                Console.WriteLine("Сумма депозита должна быть положительной!");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0)
            {
                if (amount <= Balance)
                {
                    Balance -= amount;
                    Console.WriteLine($"Баланс: {Balance}");
                }
                else
                {
                    Console.WriteLine("Недостаточно средств!");
                }
            }
            else
            {
                Console.WriteLine("Сумма снятия должна быть положительной!");
            }
        }
    }






    public class Temperature
    {
        private double celsius;
        public double Celsius
        {
            get { return celsius; }
            set
            {
                if (value < -273.15 || value > 1000)
                {
                    Console.WriteLine("Температура ниже абсолютного нуля!");
                    celsius = 0;
                }
                else
                {
                    celsius = value;
                }
            }
        }

        public double Fahrenheit
        {
            get { return celsius * 9 / 5 + 32; }
        }

        public Temperature(double celsius)
        {
            Celsius = celsius;
        }

        public void Display()
        {
            Console.WriteLine($"Температура: {Celsius}°C / {Fahrenheit}°F");
        }
    }

 
    
    
    
    
    
    e
    public class Rectangle
    {
        private double width = 1;
        public double Width
        {
            get { return width; }
            set
            {
                if (value > 0)
                    width = value;
                else
                    Console.WriteLine("Ширина должна быть больше 0!");
            }
        }

        private double height = 1;
        public double Height
        {
            get { return height; }
            set
            {
                if (value > 0)
                    height = value;
                else
                    Console.WriteLine("Высота должна быть больше 0!");
            }
        }

        public double Area
        {
            get { return Width * Height; }
        }

        public bool IsSquare
        {
            get { return Math.Abs(Width - Height) < 0.001; }
        }

        public Rectangle(double width, double height)
        {
            Width = width;
            Height = height;
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"Площадь: {Area}, Это квадрат: {IsSquare}");
        }
    }

    






    public class User
    {
        public string Login { get; init; }

        private string password;
        public string Password
        {
            get { return password; }
            set
            {
                if (value.Length < 6 || value.Length > 20)
                {
                    Console.WriteLine("Длина пароля должна быть от 6 до 20 символов!");
                }
                else if (!System.Text.RegularExpressions.Regex.IsMatch(value, @"^[a-zA-Z0-9]+$"))
                {
                    Console.WriteLine("Пароль должен содержать только буквы и цифры!");
                }
                else
                {
                    password = value;
                }
            }
        }

        public User(string login, string password)
        {
            Login = login;
            Password = password;
        }

        public void Show()
        {
            Console.WriteLine($"Пользователь: {Login}");
        }
    }

    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== ЗАДАНИЕ 1: Student ===");
            Student student = new Student("Анна", 85);
            student.ShowInfo();

            student.Grade = 150;
            student.ShowInfo();
            Console.WriteLine();

            Console.WriteLine("=== ЗАДАНИЕ 2: BankAccount ===");
            BankAccount account = new BankAccount(1000);
            account.Deposit(500);
            account.Withdraw(2000);
            Console.WriteLine();

            Console.WriteLine("=== ЗАДАНИЕ 3: Temperature ===");
            Temperature temp = new Temperature(25);
            temp.Display();

            Temperature temp2 = new Temperature(-300);
            temp2.Display();
            Console.WriteLine();

            Console.WriteLine("=== ЗАДАНИЕ 4: Rectangle ===");
            Rectangle rect1 = new Rectangle(5, 4);
            rect1.DisplayInfo();

            Rectangle rect2 = new Rectangle(5, 5);
            rect2.DisplayInfo();
            Console.WriteLine();

            Console.WriteLine("=== ЗАДАНИЕ 5: User ===");
            User user = new User("admin123", "password123");
            user.Show();

            User user2 = new User("admin123", "pass@");
            user2.Show();
        }
    }
}
