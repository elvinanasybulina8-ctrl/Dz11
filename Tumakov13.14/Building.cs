using System;
using System.Threading;

namespace tumakov11.Building
{
    [AttributeUsage(AttributeTargets.Class)]
    public sealed class DeveloperInfoAttribute : System.Attribute
    {
        public string DeveloperName { get; }
        public string Organization { get; }

        public DeveloperInfoAttribute(string developerName, string organization)
        {
            DeveloperName = developerName;
            Organization = organization;
        }
    }

    [DeveloperInfo(developerName: "Иван Петров", organization: "Строительная компания")]
    public class Building
    {
        private static long _lastBuildingId = 100_000_000L;

        public long BuildingId { get; }
        public double Height { get; set; }
        public int Floors { get; set; }
        public int ApartmentsTotal { get; set; }
        public int Entrances { get; set; }

        public Building(double height, int floors, int apartmentsTotal, int entrances)
        {
            BuildingId = GenerateBuildingId();
            Height = height;
            Floors = floors;
            ApartmentsTotal = apartmentsTotal;
            Entrances = entrances;
        }

        private static long GenerateBuildingId()
        {
            return Interlocked.Increment(ref _lastBuildingId);
        }

        public double GetAverageFloorHeight()
        {
            if (Floors <= 0 || Height <= 0)
            {
                throw new InvalidOperationException("Нельзя рассчитать высоту этажа.");
            }

            return Height / Floors;
        }

        public int GetApartmentsPerEntrance()
        {
            if (Entrances <= 0 || ApartmentsTotal <= 0)
            {
                throw new InvalidOperationException("Недостаточно данных для расчета.");
            }

            return ApartmentsTotal / Entrances;
        }

        public int GetApartmentsPerFloor()
        {
            int entranceApartments = GetApartmentsPerEntrance();

            if (Floors <= 0 || entranceApartments <= 0)
            {
                throw new InvalidOperationException("Ошибка при расчете количества квартир на этаж.");
            }

            return entranceApartments / Floors;
        }

        public void PrintBuildingDetails()
        {
            Console.WriteLine($"Уникальный номер здания: {BuildingId}");
            Console.WriteLine($"Высота здания: {Height} м");
            Console.WriteLine($"Количество этажей: {Floors}");
            Console.WriteLine($"Всего квартир: {ApartmentsTotal}");
            Console.WriteLine($"Количество подъездов: {Entrances}");
            Console.WriteLine($"Средняя высота этажа: {GetAverageFloorHeight()} м");
            Console.WriteLine($"Квартир в подъезде: {GetApartmentsPerEntrance()}");
            Console.WriteLine($"Квартир на этаже: {GetApartmentsPerFloor()}");
        }
    }
}
