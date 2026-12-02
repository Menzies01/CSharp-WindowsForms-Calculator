# C# Simple Calculator

A Windows Forms desktop calculator developed using C# and .NET 10. The application performs basic arithmetic operations on two numerical inputs through a graphical user interface.

This project is part of my ongoing journey in learning C# and exploring Windows desktop application development. It provided practical experience with Windows Forms, event-driven programming, user input handling, data conversion, arithmetic operations, and connecting interface controls to application logic.

## Overview

The Simple Calculator allows users to enter two numerical values and perform one of four basic arithmetic operations: addition, subtraction, multiplication, or division.

Rather than interacting with the application through a command-line interface, users work with a graphical interface containing input fields, operation buttons, and a dedicated results field.

Each operation is triggered by clicking its corresponding button. The application retrieves the values entered into the input fields, converts them into numeric data, performs the selected calculation, and displays the result.

The project was built using the Windows Forms framework in Visual Studio Community, with the interface designed using the Windows Forms Designer and the calculation logic implemented in C#.

## Application Features

### 1. Numerical Input

The application provides two text fields where users enter the values they want to calculate.

- First Value: Accepts the first numerical input.
- Second Value: Accepts the second numerical input.
- Both fields are initialized with a default value of `0.00`.
- KeyPress event handlers are used to restrict certain invalid keyboard characters and allow numerical input.

### 2. Arithmetic Operations

The calculator supports four fundamental arithmetic operations:

| Operation | Description | Example |
|---|---|---|
| Addition | Adds the two input values. | 10 + 5 = 15 |
| Subtraction | Subtracts the second value from the first. | 10 - 5 = 5 |
| Multiplication | Multiplies the two input values. | 10 × 5 = 50 |
| Division | Divides the first value by the second. | 10 ÷ 5 = 2 |

Each operation has its own button and associated click event handler.

### 3. Results Display

After an operation is performed, the calculated value is converted into a string and displayed in a dedicated results text field.

This separates the input values from the output, making it easier to interact with the calculator and read the result.

### 4. Basic Division-by-Zero Check

The division operation includes a conditional check to determine whether the second input is zero before performing the calculation.

This prevents the application from attempting a division operation with zero as the divisor. The current implementation does not yet display a warning or error message when this condition occurs.

## Technologies and Tools

| Technology / Tool | Purpose |
|---|---|
| C# | Main programming language used to implement the application logic. |
| .NET 10 | Target framework used to build and run the application. |
| Windows Forms | Framework used to create the graphical desktop interface. |
| Visual Studio Community | Development environment used to write, design, build, and debug the application. |
| Windows Forms Designer | Used to arrange interface controls and configure their properties and event handlers. |

## How the Application Works

The application follows a simple event-driven programming approach.

1. **Application Initialization:** The application starts through the `Main()` method in `Program.cs`. Windows Forms configuration is initialized, and the main calculator form is launched.

2. **User Input:** The user enters two values into the respective text boxes.

3. **Button Interaction:** When an operation button is clicked, its associated event handler is executed.

4. **Data Conversion:** The text entered by the user is converted into `double` values using `Convert.ToDouble()`.

5. **Calculation:** The selected arithmetic operation is performed using the converted values.

6. **Output:** The calculated result is converted back into a string and assigned to the results text box for display.

This approach demonstrates how user interface events can trigger application logic and update controls based on the outcome of an operation.

## Project Structure

The project is organized into the following files:

```text
CS_Calculator/
│
├── CS_Calculator.slnx
├── CS_Calculator.csproj
│
├── Program.cs
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
│
├── README.md
└── .gitignore
```

### Key Files

- **Program.cs:** Contains the application's entry point. It initializes the Windows Forms environment and launches the main calculator form.

- **Form1.cs:** Contains the calculator's application logic, including arithmetic operations, input conversion, button-click event handlers, and keyboard input handling.

- **Form1.Designer.cs:** Contains the designer-generated code responsible for creating and configuring the graphical interface, including text boxes, labels, buttons, and their associated event connections.

- **Form1.resx:** Stores the form's resource information used by Windows Forms.

- **CS_Calculator.csproj:** Defines the project configuration, target framework, application type, and Windows Forms settings.

- **CS_Calculator.slnx:** The Visual Studio solution file used to organize and open the project.

## Getting Started

### Prerequisites

Before running the application, ensure you have:

- A Windows operating system.
- Visual Studio Community or another compatible .NET development environment.
- The .NET 10 SDK.
- The .NET desktop development workload installed in Visual Studio.

### Installation and Setup

**1. Clone the repository**

Open a terminal and run:

```bash
git clone https://github.com/Menzies01/CS_Calculator.git
```

**2. Open the project**

Navigate to the cloned repository and open:

```text
CS_Calculator.slnx
```

Alternatively, open the solution directly through Visual Studio.

**3. Restore dependencies**

Allow Visual Studio to restore the required .NET project dependencies.

**4. Build the application**

Select Build Solution from the Build menu or use:

```text
Ctrl + Shift + B
```

**5. Run the application**

Press `F5` to run the application with debugging enabled, or `Ctrl + F5` to run it without debugging.

## Learning Outcomes

Building this application provided practical exposure to several C# and Windows Forms concepts:

- **C# Fundamentals:** Working with variables, data types, methods, arithmetic operators, and conditional statements.

- **Data Type Conversion:** Converting user input from strings into numerical values using `Convert.ToDouble()` and converting calculation results back into strings for display.

- **Event-Driven Programming:** Understanding how Windows Forms applications respond to user interactions through events such as button clicks and keyboard input.

- **Windows Forms Controls:** Working with text boxes, labels, and buttons to construct a graphical user interface.

- **Event Handlers:** Creating methods that execute specific application logic when users interact with interface controls.

- **Conditional Logic:** Applying `if` and `else` statements to control application behaviour, including checking for division by zero.

- **Separation of Responsibilities:** Understanding the distinction between the form's designer-generated interface code and the application logic maintained in `Form1.cs`.

## Current Limitations and Possible Improvements

This is a beginner-level practice project, and there are several areas that could be improved in future iterations:

- **Input Validation:** Implement more comprehensive validation to handle empty fields and invalid numerical input without causing conversion exceptions.

- **Division-by-Zero Feedback:** Display an appropriate message when a user attempts to divide by zero.

- **Decimal Input Handling:** Improve keyboard validation to correctly handle decimal points independently in both input fields.

- **User Interface Improvements:** Improve the visual presentation and usability of the calculator.

- **Code Refactoring:** Reduce repeated code across the arithmetic event handlers by introducing reusable methods for input processing and result calculation.

These improvements would make the application more robust while providing opportunities to explore additional C# programming concepts.

## Acknowledgements

This project was developed as a practical C# learning exercise while following a Windows Forms calculator tutorial.

**Tutorial:** [C# Windows Forms Calculator Tutorial – YouTube](https://youtu.be/FWzzYgTvANM?si=tQsVLig9o8XX-_Gu)

The project was implemented in Visual Studio Community as part of my continued practice with C# and desktop application development.