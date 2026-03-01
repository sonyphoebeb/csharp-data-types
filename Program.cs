namespace DataTypes
{
    class Program
    {
        static void Main(string[] args)
        {
            // Integer data types
            int age = 23;
            long population = 7800000000;

            // Floating-point data types
            float height = 5.9f;
            double weight = 65.5;
            decimal salary = 25000.75m;

            // Character and string data types
            char grade = 'A';
            string name = "Sony";

            // Boolean data type
            bool isEmployed = true;

            // Displaying the values
            Console.WriteLine("Name: " + name);
            Console.WriteLine("Age: " + age);
            Console.WriteLine("Population: " + population);
            Console.WriteLine("Height: " + height);
            Console.WriteLine("Weight: " + weight);
            Console.WriteLine("Salary: " + salary);
            Console.WriteLine("Grade: " + grade);
            Console.WriteLine("Employed: " + isEmployed);

        }
    }
}