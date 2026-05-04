Design Principles Solid
=======================================

SRP
1. Single Responsibility Principle (SRP)**: Ensure that each module or class in the software has one, and only one, reason to change, promoting cleaner and more maintainable code.
1. Open/Closed Principle (OCP)**: Design software components to be open for extension but closed for modification, allowing new functionality to be added without altering existing code.
1. Liskov Substitution Principle (LSP)**: Ensure that derived classes can be substituted for their base classes without affecting the correctness of the program, promoting reliable polymorphism.
1. Interface Segregation Principle (ISP)**: Create specific and focused interfaces rather than large, general-purpose ones, enabling clients to depend only on the methods they use.
1. Dependency Inversion Principle (DIP)**: Depend on abstractions rather than concrete implementations, promoting flexibility and reducing coupling between components.

This solution demonstrates all five SOLID principles using a simple but realistic Student Management System domain.
Each principle is shown with:

A violating example (bad code)

A refactored example (good code)

Clear naming conventions

Real‑world reasoning

The goal is to help developers understand how to apply SOLID in real applications, not just theory.

The code examples are in C#, but the principles apply to any object‑oriented language. The project is structured to be easy to navigate, with each principle in its own folder.
The README provides an overview of the SOLID principles, explains the structure of the project, and guides developers on how to use the examples to improve their understanding of SOLID design.

🏁 Conclusion
This project demonstrates how SOLID principles:

Reduce coupling

Improve maintainability

Increase testability

Make systems easier to extend

Prevent common design mistakes

If you’re learning SOLID or teaching it, this repository is a complete, practical reference.