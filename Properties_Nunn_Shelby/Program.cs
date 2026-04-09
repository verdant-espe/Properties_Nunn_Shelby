namespace Properties_Nunn_Shelby
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Initializes an object for Make and Model
            Car car = new Car();

            // Assigns a make name to Make
            car.Make = "Chevrolet";

            // Assigns a model name to Model
            car.Model = "El Camino";

            // Prints the make and model of the car
            Console.WriteLine($"Make: {car.Make}, Model: {car.Model}");


            // Initializes a new object for Make and Model
            Car car2 = new Car();

            // Assigns another make name to Make
            car2.Make = "Toyota";

            // Assigns another model name to Model
            car2.Model = "Prius";

            // Prints the make and model of the car
            Console.WriteLine($"Make: {car2.Make}, Model: {car2.Model}");
        }
    }
}
