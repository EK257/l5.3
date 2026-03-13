using System;
using System.Collections.Generic;
using System.Text;

namespace l5._3
{
    internal class Car
    {
        public string brand = "Unknown";
        public string model = "Unknown";
        public int year = 2000;

        public Car() { }

        public string PrintInfo()
        {
            return $"Автомобиль: {brand} {model}, {year} год";
        }

    }
}
