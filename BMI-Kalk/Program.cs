namespace BMI_Kalk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Vanligt anrop (metric, default)
            double bmi1 = CalculateBMI(70, 1.75);
            Console.WriteLine($"BMI (metric, default): {bmi1:F2}");

            // Namngivna argument i annan ordning
            double bmi2 = CalculateBMI(height: 1.80, weight: 85);
            Console.WriteLine($"BMI (metric, named args): {bmi2:F2}");

            // Namngivna argument + explicit enhet
            double bmi3 = CalculateBMI(unit: "imperial", weight: 180, height: 70);
            Console.WriteLine($"BMI (imperial): {bmi3:F2}");

        }
        static double CalculateBMI(double weight, double height, string unit = "metric")
        {
            if (unit == "metric")
            {
                // Formel för BMI när vikten är i kg och längden i meter
                return weight / (height * height);
            }
            else if (unit == "imperial")
            {
                // Formel för BMI när vikten är i pounds och längden i inches
                return 703 * (weight / (height * height));
            }
            else
            {
                // Om användaren anger en okänd enhet, skickar vi tillbaka 0 som "fel
                Console.WriteLine("Okänd enhet, returnerar 0");
                return 0;
            }
        }
    }
}
