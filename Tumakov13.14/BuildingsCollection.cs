using System;

namespace tumakov11.Building
{
    public class BuildingsCollection
    {
        private readonly Building[] _buildings = new Building[10];

        public Building this[int index]
        {
            get
            {
                ValidateIndex(index);
                return _buildings[index];
            }
            set
            {
                ValidateIndex(index);
                _buildings[index] = value;
            }
        }

        public void PrintAllBuildings()
        {
            for (int i = 0; i < _buildings.Length; i++)
            {
                if (_buildings[i] != null)
                {
                    Console.WriteLine($"Здание #{i + 1}:");
                    _buildings[i].PrintBuildingDetails();
                    Console.WriteLine();
                }
            }
        }

        private void ValidateIndex(int index)
        {
            if (index < 0 || index >= _buildings.Length)
            {
                throw new IndexOutOfRangeException("Неверный индекс здания.");
            }
        }
    }
}
