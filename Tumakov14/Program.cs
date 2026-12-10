using System;
using tumakov11.Attribute;
using tumakov11.BankTransaction;
using tumakov11.Building;

namespace Tumakov14
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Упражнение 14.1");
            BankAccount account = new BankAccount("RU123456789", "Current", "Иван Петров", 1000m);
            account.DumpToScreen();

            BankAccount otherAccount = new BankAccount("RU987654321", "Savings", "Анна Иванова", 500m);
            account.Transfer(otherAccount, 200m);
            Console.WriteLine();

            Console.WriteLine("Упражнение 14.2");
            Type rationalType = typeof(Rational);
            object[] rationalAttributes = rationalType.GetCustomAttributes(typeof(tumakov11.Attribute.DeveloperInfoAttribute), false);

            foreach (object attribute in rationalAttributes)
            {
                if (attribute is tumakov11.Attribute.DeveloperInfoAttribute devInfo)
                {
                    Console.WriteLine($"Разработчик: {devInfo.DeveloperName}, Дата: {devInfo.DevelopmentDate.ToShortDateString()}");
                }
            }
            Console.WriteLine();

            Console.WriteLine("Домашнее задание 14.1");
            Type buildingType = typeof(Building);
            object[] buildingAttributes = buildingType.GetCustomAttributes(typeof(tumakov11.Building.DeveloperInfoAttribute), false);

            if (buildingAttributes.Length > 0 && buildingAttributes[0] is tumakov11.Building.DeveloperInfoAttribute info)
            {
                Console.WriteLine($"Разработчик: {info.DeveloperName}");
                Console.WriteLine($"Организация: {info.Organization}");
            }
            else
            {
                Console.WriteLine("Атрибут не найден");
            }
        }
    }
}
