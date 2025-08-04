using System;

namespace BroCodeFunFun
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Declare and initialize a string with a full name
            string fullName = "Bro Code";

            // Declare and initialize a string with a phone number
            string phoneNumber = "123-456-7890";

            // Convert fullName to uppercase and print it
            fullName = fullName.ToUpper(); // "BRO CODE"
            Console.WriteLine("Uppercase: " + fullName);

            // Convert fullName to lowercase and print it
            fullName = fullName.ToLower(); // "bro code"
            Console.WriteLine("Lowercase: " + fullName);

            // Remove dashes from the phone number by replacing "-" with ""
            phoneNumber = phoneNumber.Replace("-", "");
            Console.WriteLine("Phone number without dashes: " + phoneNumber); // "1234567890"

            // Insert a title at the beginning of fullName
            string userName = fullName.Insert(0, "Mr. ");
            Console.WriteLine("Username with title: " + userName); // "Mr. bro code"

            // Print the length of fullName (number of characters)
            Console.WriteLine("Length of fullName: " + fullName.Length); // Includes space

            // Extract the first name (first 3 characters)
            string firstName = fullName.Substring(0, 3); // "bro"
            Console.WriteLine("First name: " + firstName);

            // Extract the last name (from index 4, 4 characters)
            string lastName = fullName.Substring(4, 4); // "code"
            Console.WriteLine("Last name: " + lastName);

            // Keep console open until a key is pressed
            Console.ReadKey();
        }
    }
}

