////1
//public class Program1
//{
//    string userName = "Mandeep";
//    int luckyNumber = 7;
//    public static void Main()
//    {
//       //string interpolation
//        string message = $"Hello, {new Program1().userName}. Your lucky number is {new Program1().luckyNumber}.";
//         System.Console.WriteLine(message);
//    }
//}

////2
//public class Circle
//{
//    public const double Pi = 3.14159;
//    private double radius;

//    public Circle(double radius)
//    {
//        this.radius = radius;
//    }

//    public double CalculateArea()
//    {
//        return Pi * radius * radius;
//    }   

//    public double calculatePerimeter()
//    {
//        return 2 * Pi * radius;
//    }

//}

//public class Program2
//{
//    public static void Main()
//    {
//        Circle circle = new Circle(5);
//        System.Console.WriteLine($"Area: {circle.CalculateArea()}");
//        System.Console.WriteLine($"Perimeter: {circle.calculatePerimeter()}");

//        //// Try modifying the constant PI
//        //Circle.Pi = 3.14159;  //This will cause a compilation error
//    }
//}

//3
//public class Program3
//{
//    public byte i = 255;
//    public short j = 32767;
//    public int k = 42;
//    public long l = 9223372036854775807;
//    public float m = 3.40282347E+38F;
//    public double n = 3.2456;
//    public decimal o = 79228162514264337593543950335M;
//    public char p = 'A';
//    public bool q = true;

//    public static void Main()
//    {
//        Program3 program = new Program3();
//        //Convert int value 42 to a string and store it in a new variable
//        string stringValue = program.k.ToString();
//        System.Console.WriteLine($"String value: {stringValue}");

//        //Convert a string "3.14" to a double and store it in a new variable.
//        string piString = "3.14";
//        double doubleValue = double.Parse(piString);
//        System.Console.WriteLine($"Double value: {doubleValue}");

//        //Print all variables to the console with appropriate labels showing their types and values.
//        System.Console.WriteLine($"Byte (i): {program.i}");
//        System.Console.WriteLine($"Short (j): {program.j}");
//        System.Console.WriteLine($"Int (k): {program.k}");
//        System.Console.WriteLine($"Long (l): {program.l}");
//        System.Console.WriteLine($"Float (m): {program.m}");
//        System.Console.WriteLine($"Double (n): {program.n}");
//        System.Console.WriteLine($"Decimal (o): {program.o}");
//        System.Console.WriteLine($"Char (p): {program.p}");
//        System.Console.WriteLine($"Bool (q): {program.q}");

//    }
//}


//4
//Array and Array Methods
//public class Program4
//{
//    public static void Main()
//    {
//        //Createing a single-dimensional integer array containing 5 of my favorite numbers.
//        int[] numbers = { 5, 2, 9, 1, 7 };
//        //Use an array method to sort the array in ascending order.
//        System.Array.Sort(numbers);
//        System.Console.WriteLine("Favorite Numbers in Ascending Order:");
//        //Printing each element of the sorted array using a foreach loop.
//        foreach (int number in numbers)
//        {
//            System.Console.WriteLine(number);
//        }
//        //Using Array.Reverse() to reverse the sorted array.
//        System.Array.Reverse(numbers);
//        System.Console.WriteLine("Favorite Numbers in Descending Order:");
//        foreach (int number in numbers)
//        {
//            System.Console.WriteLine(number);
//        }
//        //Printing each element of the array using a for loop.
//        System.Console.WriteLine("Favorite Numbers printed by For loop:");
//        for (int i = 0; i < numbers.Length; i++)
//        {
//            System.Console.WriteLine(numbers[i]);
//        }
//        //Using Array.IndexOf() to find the position of a specific number in the array.
//        int specificNumber = 9;
//        int index = System.Array.IndexOf(numbers, specificNumber);


//    }
//}


//5
//Date time and TimeSpan
//public class Program5
//{
//    //Creating a DateTime variable representing your birthdate.
//    public static DateTime birthdate = new DateTime(2006, 1, 6);

//    //Creating another DateTime variable representing the current date and time.
//    public static DateTime currentDate = DateTime.Now;
//    public static void Main()
//    {
//        Program5 program = new Program5();

//        //Calculating my age using TimeSpan (I'll subtract the two DateTime values).
//        TimeSpan ageSpan = currentDate - birthdate;
//        int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Approximate age in years
//        System.Console.WriteLine($"Age in years: {ageInYears}");
//        System.Console.WriteLine($"Birthdate: {birthdate}");
//        System.Console.WriteLine($"Current Date: {currentDate}");


//        //Prints your birthdate, the current date, and your age in years.
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToShortDateString()}, Current Date: {currentDate.ToShortDateString()}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate}, Current Date: {currentDate}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToLongDateString()}, Current Date: {currentDate.ToLongDateString()}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("yyyy-MM-dd")}, Current Date: {currentDate.ToString("yyyy-MM-dd")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("MMMM dd, yyyy")}, Current Date: {currentDate.ToString("MMMM dd, yyyy")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("dd/MM/yyyy")}, Current Date: {currentDate.ToString("dd/MM/yyyy")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("MM-dd-yyyy")}, Current Date: {currentDate.ToString("MM-dd-yyyy")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("dddd, dd MMMM yyyy")}, Current Date: {currentDate.ToString("dddd, dd MMMM yyyy")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("yyyyMMdd")}, Current Date: {currentDate.ToString("yyyyMMdd")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("HH:mm:ss dd-MM-yyyy")}, Current Date: {currentDate.ToString("HH:mm:ss dd-MM-yyyy")}, Age in Years: {ageInYears}");
//        System.Console.WriteLine(
//            $"Birthdate: {birthdate.ToString("yyyy-MM-ddTHH:mm:ss")}, Current Date: {currentDate.ToString("yyyy-MM-ddTHH:mm:ss")}, Age in Years: {ageInYears}");


//        //Adding 10 days to your birthdate and prints the resulting date.
//               DateTime newDate = birthdate.AddDays(10);
//        System.Console.WriteLine($"Birthdate plus 10 days: {newDate.ToShortDateString()}");

//    }
//}

//6
//Generic Collections (List and Dictionary)
public class Program6
{
    public static void Main()
    {
        //Creating a List<string> containing the names of 3 of your favorite fruits.
        System.Collections.Generic.List<string> favoriteFruits = new System.Collections.Generic.List<string>
        {
            "Mango",
            "Apple",
            "Banana"
        };
        //Adding another fruit to the list using the Add() method.
        favoriteFruits.Add("Orange");
        //Removing one fruit from the list.
        favoriteFruits.Remove("Apple");
        //Printing each fruit in the list using a foreach loop.
        System.Console.WriteLine("Favorite Fruits:");
        foreach (string fruit in favoriteFruits)
        {
            System.Console.WriteLine(fruit);
        }
        //Creating a Dictionary<int, string> where keys are fruit IDs (1,2,3) and values are the fruit names.
        System.Collections.Generic.Dictionary<int, string> fruitDictionary = new System.Collections.Generic.Dictionary<int, string>
        {
            { 1, "Mango" },
            { 2, "Apple" },
            { 3, "Banana" }
        };
        //Adds a new entry to the dictionary and prints all key-value pairs.
        fruitDictionary.Add(4, "Orange");
        System.Console.WriteLine("Fruit Dictionary:");
        foreach (var kvp in fruitDictionary)
        {
            System.Console.WriteLine($"ID: {kvp.Key}, Fruit: {kvp.Value}");
        }

    }
}