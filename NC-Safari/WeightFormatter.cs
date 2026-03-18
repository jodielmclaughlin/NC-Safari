using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NC_Safari
{
    internal class WeightFormatter : IFormattable
    {
        private Animal animal;

        public WeightFormatter(Animal animal)
        {
            this.animal = animal;
        }

        public string ToString(string format, IFormatProvider formatProvider)
        {
            if (string.IsNullOrEmpty(format))
            {
                format = "kg";
            }

            float weight = animal.Weight;
            string unit = "";

            switch (format.ToLower())
            {
                case "g":
                    weight = weight * 1000;
                    unit = "grams";
                    break;

                case "oz":
                    weight = weight * 35.274f;
                    unit = "ounces";
                    break;

                default:
                    unit = "kilograms";
                    break;
            }

            return $"This {animal.GetType().Name}'s weight is {weight.ToString("N2", formatProvider)} {unit}.";
        }
    }
}

