/*
* Name: Preston Offutt  
* Course: CSCI 1250, Section 001
* Assignment: Final Exam
* Date: December 2, 2026
* Description: 15 Methods to demonstrate the knowledge learned over the semester.
*/

// Question1();
// Question2();
// Question3();
// Question4();
// Question5();
// Question6();
// Question7();
// Question8();
// Question9();
// Question10();
// Question11();
Question12();

static void Question1()
{
    System.Console.WriteLine("Welcome to CSCI 1250!");
    System.Console.WriteLine("My Motto is \"Practice makes progress.\"");
    System.Console.WriteLine("Time to write some code.");
}

static void Question2()
{
    string itemName = "Notebook";
    int quantity = 3;
    double price = 2.49;
    bool inStock = true;
    System.Console.WriteLine($"Item: {itemName}\nQuantity: {quantity}\nPrice: {price}\nIn stock: {inStock}");
}

static void Question3()
{
    System.Console.Write("What is your name? ");
    string userName = Console.ReadLine();
    System.Console.Write("How old are you? ");
    int userAge = int.Parse(Console.ReadLine());
    System.Console.WriteLine($"Hello, {userName}! Next year you will be {userAge + 1}.");
}

static void Question4()
{
    System.Console.Write("Please input a whole number: ");
    int firstNumber = Convert.ToInt32(Console.ReadLine());
    System.Console.Write("Please input another whole number: ");
    int secondNumber = Convert.ToInt32(Console.ReadLine());
    System.Console.WriteLine($"{firstNumber} + {secondNumber} = {firstNumber + secondNumber}");
    System.Console.WriteLine($"{firstNumber} - {secondNumber} = {firstNumber - secondNumber}");
    System.Console.WriteLine($"{firstNumber} * {secondNumber} = {firstNumber * secondNumber}");
    System.Console.WriteLine($"{firstNumber} / {secondNumber} = {firstNumber / secondNumber}");
    System.Console.WriteLine($"{firstNumber} % {secondNumber} = {firstNumber % secondNumber}");
}

static void Question5()
{
    System.Console.Write("What is the radius of your circle? ");
    double radius = Convert.ToDouble(Console.ReadLine());
    double circleArea = Math.Pow(radius, 2) * Math.PI;
    System.Console.WriteLine($"Radius of circle: {Math.Round(radius, 0)}\nArea: {Math.Round(circleArea, 2)}");
}

static void Question6()
{
    System.Console.Write("Enter your score: ");
    int score = Convert.ToInt32(Console.ReadLine());
    if (score >= 90)
    {
        System.Console.WriteLine("Your grade is an A.");
    }
    else if (score >= 80)
    {
        System.Console.WriteLine("Your grade is a B.");
    }
    else if (score >= 70)
    {
        System.Console.WriteLine("Your grade is a C.");
    }
    else if (score >= 60)
    {
        System.Console.WriteLine("Your grade is a D.");
    }
    else
    {
        System.Console.WriteLine("Your grade is an F.");
    }
}

static void Question7()
{
    System.Console.Write("Enter your age: ");
    int userAge = Convert.ToInt32(Console.ReadLine());
    if (userAge >= 13 && userAge <= 19)
    {
        System.Console.WriteLine("You are a teenager.");
        System.Console.WriteLine("You pay the regular ticket price.");
    }
    else if (userAge <= 12 || userAge >= 65)
    {
        System.Console.WriteLine("You are not a teenager.");
        System.Console.WriteLine("You get the discount ticket price.");
    }
}

static void Question8()
{
    string magicWord = "please";
    int userAttempts = 0;
    string userGuess = " ";
    while (userGuess != magicWord)
    {
        System.Console.Write("Enter the magic word: ");
        userGuess = Console.ReadLine().ToLower();
        userAttempts += 1;
        while (userGuess != magicWord)
        {
            System.Console.Write("Try again: ");
            userGuess = Console.ReadLine().ToLower();
            userAttempts += 1;
        }
    }
    System.Console.WriteLine($"Correct! It tooke you {userAttempts} attempts.");
}

static void Question9()
{
    System.Console.Write("Enter a positive whole number: ");
    int wholeNumber = Convert.ToInt32(Console.ReadLine());
    int sumOfNumbers = 0;
     for (int i = 0; i <= wholeNumber; i++ )
    {
        sumOfNumbers += i;
    }
    System.Console.WriteLine($"The sum of the numbers from 1 to {wholeNumber} is {sumOfNumbers}.");
}

static void Question10()
{
    string again = "y";
    do
    {
        System.Console.Write("Enter a number: ");
        double userNumber = Convert.ToDouble(Console.ReadLine());
        System.Console.WriteLine($"{userNumber} doubled is {userNumber * 2}");
        System.Console.Write("Go again (y/n): ");
        again = Console.ReadLine().ToLower();    
    }while(again != "n");
    System.Console.WriteLine("Goodbye!");
}

static void Question11()
{
    System.Console.Write("How many rows? ");
    int rows = Convert.ToInt32(Console.ReadLine());
    string[] columns = new string[rows];
    for(int row = 1; row <= rows; row++)
    {
        for (int col = 1; col <= row; col++)
        {
            System.Console.Write("*");
        }
        System.Console.WriteLine();
    } 
}

static void Question12()
{
    
    System.Console.Write("Temperature in celsius: ");
    double celsius = Convert.ToDouble(Console.ReadLine());
    System.Console.WriteLine($" {celsius} Celsius is {CelsiusToFahrenheit(celsius)} Fahrenheit.");
    static double CelsiusToFahrenheit(double celsius)
    {
        double fahrenheit = celsius * 9/5 + 32;
        return fahrenheit;
    }
}