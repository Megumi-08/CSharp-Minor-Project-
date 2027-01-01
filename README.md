# Array-Based Student Result System

A console-based student result management application developed using **C# and .NET**. This project demonstrates how arrays and basic C# programming concepts can be used to store student information, validate marks, and calculate academic results.

## Project Overview

The Array-Based Student Result System allows users to enter student names and their marks. It stores the information in arrays and generates a result summary containing the average, highest, and lowest marks.

The application is designed as a beginner-friendly C# minor project to demonstrate the practical use of arrays, loops, conditional statements, methods, and input validation.

## Features

- Accepts details of up to 100 students.
- Stores student names and marks using arrays.
- Validates student names and prevents invalid entries.
- Accepts marks within the range of 0 to 100.
- Displays all entered student records.
- Calculates the average marks of the students.
- Identifies the student with the highest marks.
- Identifies the student with the lowest marks.
- Uses exception handling to manage unexpected errors.

## Technologies Used

- **Programming Language:** C#
- **Framework:** .NET
- **Development Environment:** Visual Studio Code
- **Platform:** GitHub Codespaces
- **Version Control:** Git and GitHub

## How to Run the Project

### Prerequisites

- .NET SDK installed
- Visual Studio Code or another compatible code editor

### Steps

1. Clone this repository:

   ```bash
   git clone https://github.com/Megumi-08/CSharp-Minor-Project-.git
   ```

2. Open the project directory:

   ```bash
   cd CSharp-Minor-Project-/ArrayBasedStudentResultSystem
   ```

3. Run the application:

   ```bash
   dotnet run
   ```

4. Follow the instructions displayed in the terminal and enter the student details.

## Sample Input

| Student Name | Marks |
|---|---:|
| Abhishek Verma | 99 |
| Shubham Joshi | 88 |
| Himanshu Kanyal | 60 |
| Ajay Singh Chauhan | 36 |

## Sample Result

| Result | Output |
|---|---:|
| Total Students | 4 |
| Average Marks | 70.75 |
| Highest Marks | 99 |
| Lowest Marks | 36 |

**Highest Scorer:** Abhishek Verma

**Lowest Scorer:** Ajay Singh Chauhan

## Concepts Implemented

The project demonstrates the following C# concepts:

- Arrays
- Variables and data types
- Loops (`for` and `while`)
- Conditional statements (`if-else`)
- Methods
- Input validation using `int.TryParse()`
- String handling
- Exception handling (`try-catch-finally`)

## Project Structure

```text
CSharp-Minor-Project-/
│
├── ArrayBasedStudentResultSystem/
│   ├── ArrayBasedStudentResultSystem.csproj
│   └── Program.cs
│
├── .gitignore
└── README.md
```

## Project Limitations

- The application currently supports one marks entry per student.
- Student information is stored temporarily in arrays and is not saved permanently.
- The application does not use a database.
- It is a console-based application and does not include a graphical user interface.

## Author

**Abhishek Verma**

BCA (Artificial Intelligence & Machine Learning)

Amrapali University, Haldwani, Uttarakhand

---

*Developed as a C# Minor Project for academic purposes.*
