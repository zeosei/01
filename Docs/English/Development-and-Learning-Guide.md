# C# Learning Path – Personal Finance Management System

Recorded on 13 December 2026

## Purpose and scope

This chat guides Martin through learning C#. The practical project is to build a personal finance management system in C# and .NET. For now, this is a private, non-commercial project. The earlier continuity register is on hold. Professional business accounting is outside the current scope.

## Application goals

The application will run locally and use a database and a browser interface. Users will record their salary, other income and expenses, check balances and view financial reports. At first, users will enter transactions manually. Later, they will be able to import bank statements, eventually even from photos. Users must review and approve each recognised transaction before the application saves it.

## Technical principles

The application must run locally without a cloud connection. Users retain control of their financial data. Security, backups and recovery will be part of the design from the start of persistent storage. The choice of database and image recognition technology will come later. Use fictional financial data throughout the course.

## Stages

1. **C# fundamentals**: Build a console application using variables, conditions and calculations. Enter income and expenses manually. Use `decimal` for monetary amounts.
2. **Object-oriented programming**: Model transactions, accounts and categories.
3. **Database**: Store data permanently and learn to retrieve, update and delete it.
4. **Web interface**: ASP.NET Core and Blazor are the provisional choices for the web interface.
5. **Financial dashboard**: Create monthly reports, budgets and charts, and track recurring expenses.
6. **Bank statements**: Start with CSV imports, then add photo recognition and user review. Prevent duplicate transactions and recognition errors.

## Guidelines

Martin writes his own code. ChatGPT teaches the lessons, explains concepts, sets exercises, gives feedback and assesses progress. Exercises come without ready-made solutions. ChatGPT checks homework before each new lesson. Milestone tests include debugging deliberately faulty code. Lessons draw on documentation and official sources. Codex only changes files when explicitly asked to do so.

## Next step

Start with a simple console application for entering income and expenses manually and calculating the balance. Tailor it to Martin’s current programming skills. Leave the database, web interface and photo recognition for later. Each stage is a milestone with no set deadline.
