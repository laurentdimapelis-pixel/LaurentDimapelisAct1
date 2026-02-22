using System;
public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("=== Account Login System ===");

        string correctUsername = "laurent123";
        string correctPassword = "securepass";

        int attempts = 3;

        while (attempts > 0)
        {
            Console.Write("Enter Username: ");
            string usernameInput = Console.ReadLine();

            Console.Write("Enter Password: ");
            string passwordInput = Console.ReadLine();

            if (usernameInput == correctUsername && passwordInput == correctPassword)
            {
                Console.WriteLine("Login Successful!");
                Console.WriteLine("Welcome, " + correctUsername + "!");
                break;
            }
            else
            {
                attempts--;
                Console.WriteLine("Incorrect username or password.");
                Console.WriteLine("Attempts remaining: " + attempts);
            }

            if (attempts == 0)
            {
                Console.WriteLine("Account locked. Too many failed attempts.");
            }
        }

        Console.WriteLine("Press any key to exit...");
        Console.ReadKey();
    }
}   