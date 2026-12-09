# Lexical and Semantic Analyzer

## Overview

A C# Windows Forms desktop application developed to demonstrate fundamental compiler design concepts, including lexical analysis, token classification, and rule-based syntax and semantic error detection.

The application provides an interactive graphical interface for entering source code, analyzing tokens, and identifying selected programming errors.

## Key Features

- Interactive source code input.
- Lexical analysis and tokenization.
- Data type and variable recognition.
- Operator and symbol classification.
- Automatic token and error counting.
- Rule-based syntax and semantic validation.
- Type mismatch detection.
- Division-by-zero detection.
- Missing semicolon detection.
- Dark-themed graphical user interface.

## Technologies Used

- C#
- Windows Forms
- .NET Framework
- Microsoft Visual Studio

## Application Preview

### Main Interface

The application provides a source code input area, scanning controls, and an output panel for displaying tokens and detected errors.

![Application Interface](interface.png)

## Lexical Analysis

The analyzer processes source code and classifies recognized tokens into categories such as data types, variables, numbers, operators, and symbols.

### Sample Input

```c
int x = 10;
int y = 5;
float price = 25.5;
bool flag = true;
```

### Observed Results

| Metric | Result |
|---|---:|
| Total Tokens | 21 |
| Detected Errors | 0 |

![Lexical Analysis](lexical-analysis.png)

## Syntax and Semantic Error Detection

The application implements rule-based validation to identify selected programming errors.

### Sample Input

```c
int x = 10;
bool flag = 25;
int y = 10 / 0;
int z = 5
```

The sample contains the following intentional errors:

- Boolean type mismatch.
- Division by zero.
- Missing semicolon.

### Observed Results

| Metric | Result |
|---|---:|
| Total Tokens | 21 |
| Detected Errors | 3 |

![Error Detection](error-detection.png)

## Project Structure

```text
lexical-semantic-analyzer-csharp/
├── Properties/
├── App.config
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Program.cs
├── project_compiler.csproj
├── .gitignore
├── interface.png
├── lexical-analysis.png
├── error-detection.png
└── README.md
```

## How to Run

1. Download or clone this repository.
2. Open `project_compiler.csproj` using Microsoft Visual Studio.
3. Ensure that the .NET desktop development workload and the required .NET Framework targeting pack are installed.
4. Build and run the application.
5. Enter source code in the input area.
6. Click the scan button to analyze the code.
7. Review the generated tokens and detected errors.

## Skills Demonstrated

- Compiler design fundamentals
- Lexical analysis
- Tokenization and token classification
- Syntax and semantic validation
- Rule-based error detection
- Object-oriented programming
- C# desktop application development
- Graphical user interface development

## Limitations

This application is an educational compiler analysis prototype that focuses on lexical scanning and selected rule-based syntax and semantic checks.

It does not implement a complete compiler pipeline, including full grammar-based parsing, intermediate code generation, code optimization, or machine code generation.

The validation rules support a limited set of programming language constructs.

## Project Purpose

This project was developed as part of an academic Compiler Design course to demonstrate the practical implementation of source code analysis, token recognition, and programming language validation using C# and Windows Forms.
