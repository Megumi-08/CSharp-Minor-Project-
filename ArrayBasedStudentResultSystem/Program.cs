
using System;

class Program
{
    static void Main()
    {
        try
        {
            Console.WriteLine("========================================");
            Console.WriteLine("    ARRAY-BASED STUDENT RESULT SYSTEM");
            Console.WriteLine("========================================");

            Console.WriteLine();

            // Accept number of students

            int numberOfStudents;

            while (true)
            {
                Console.Write("Enter number of students: ");

                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out numberOfStudents)
                    && numberOfStudents >= 1
                    && numberOfStudents <= 100)
                {
                    break;
                }

                Console.WriteLine(
                    "Invalid input! Enter a number between 1 and 100.");
            }

            // Create arrays

            string[] studentNames = new string[numberOfStudents];
            int[] marks = new int[numberOfStudents];

            // Accept student details

            Console.WriteLine();
            Console.WriteLine("----- ENTER STUDENT DETAILS -----");

            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.WriteLine();
                Console.WriteLine("Student " + (i + 1));

                // Accept and validate student name

                while (true)
                {
                    Console.Write("Enter student name: ");

                    string name = Console.ReadLine() ?? "";

                    if (IsValidName(name))
                    {
                        studentNames[i] = name.Trim();
                        break;
                    }

                    Console.WriteLine(
                        "Invalid name! Use letters, spaces, hyphens or apostrophes.");
                }

                // Accept and validate marks

                while (true)
                {
                    Console.Write("Enter marks (0-100): ");

                    string input = Console.ReadLine() ?? "";

                    if (int.TryParse(input, out marks[i])
                        && marks[i] >= 0
                        && marks[i] <= 100)
                    {
                        break;
                    }

                    Console.WriteLine(
                        "Invalid marks! Enter marks between 0 and 100.");
                }
            }

            // Display student records

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             STUDENT RECORDS");
            Console.WriteLine("========================================");

            for (int i = 0; i < numberOfStudents; i++)
            {
                Console.WriteLine("Student Name: " + studentNames[i]);
                Console.WriteLine("Marks: " + marks[i]);
                Console.WriteLine("----------------------------------------");
            }

            // Calculate average, highest and lowest marks

            int highestMarks = marks[0];
            int lowestMarks = marks[0];

            int highestIndex = 0;
            int lowestIndex = 0;

            int totalMarks = 0;

            for (int i = 0; i < numberOfStudents; i++)
            {
                totalMarks += marks[i];

                if (marks[i] > highestMarks)
                {
                    highestMarks = marks[i];
                    highestIndex = i;
                }

                if (marks[i] < lowestMarks)
                {
                    lowestMarks = marks[i];
                    lowestIndex = i;
                }
            }

            double averageMarks =
                (double)totalMarks / numberOfStudents;

            // Display result summary

            Console.WriteLine();
            Console.WriteLine("========================================");
            Console.WriteLine("             RESULT SUMMARY");
            Console.WriteLine("========================================");

            Console.WriteLine("Total Students: " + numberOfStudents);
            Console.WriteLine("Average Marks: " + averageMarks.ToString("F2"));

            Console.WriteLine("Highest Marks: " + highestMarks);
            Console.WriteLine("Top Student: " + studentNames[highestIndex]);

            Console.WriteLine("Lowest Marks: " + lowestMarks);
            Console.WriteLine("Lowest Scoring Student: " + studentNames[lowestIndex]);

            Console.WriteLine("========================================");

            Console.WriteLine();
            Console.WriteLine("Thank you for using Student Result System!");
        }
        catch (Exception ex)
        {
            Console.WriteLine();
            Console.WriteLine("An unexpected error occurred.");
            Console.WriteLine("Error: " + ex.Message);
            Console.WriteLine("Please restart the application.");
        }
        finally
        {
            Console.WriteLine();
            Console.WriteLine("Application execution completed.");
        }
    }

    // Method to validate student names

    static bool IsValidName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }

        bool hasLetter = false;

        foreach (char character in name)
        {
            if (char.IsLetter(character))
            {
                hasLetter = true;
            }
            else if (!char.IsWhiteSpace(character)
                     && character != '-'
                     && character != '\'')
            {
                return false;
            }
        }

        return hasLetter;
    }
}
