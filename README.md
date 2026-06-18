# Decorator Pattern
The Decorator Pattern is a structural design pattern that enables you to dynamically add new functionalities to objects without changing their structure. This pattern generates a decorator class that wraps the original class and adds functionality, separating the class behaviors and promoting flexible and reusable design.
The Decorator Pattern is a great example of the Open/Closed Principle
The idea of the Decorator Pattern is to wrap an existing class, add other functionality to it, then expose the same interface to the outside world. Because of this our decorator exactly looks like the original class to the people who are using it.

<img width="547" height="411" alt="image" src="https://github.com/user-attachments/assets/cc6a5109-04fe-488d-a978-1d1217479296" />


## Structure of Decorator Pattern
The main components of the Decorator Pattern include:

Component Interface: This is the foundational interface for all pattern objects, defining the default behavior that decorators can add to.
Concrete Component: A particular Component Interface implementation. This is the target to which additional responsibilities can be applied.
Decorator Interface: An abstract class or interface that 'wraps' a component to give it extra features. It usually implements the same interface and stores a reference to an object representing a Component Interface.
Concrete Decorator: These are the classes that give the decorated objects extra functions. They put the extra behaviors into practice and expanded the Decorator Interface.

## Pros	Cons
Enhanced Flexibility: It allows dynamic extension of functionality without disturbing the underlying object.	Complexity: Can introduce a significant amount of small classes, which can complicate the code and increase complexity.
Avoids Class Proliferation: Avoids creating too many classes for every new functionality.	Indirection: Adds layers of abstraction which can complicate debugging and understanding the code.
Extensibility: Complies with the Open/Closed Principle, making it easy to introduce new features without affecting existing code.	Overuse: Improper use can lead to systems with lots of tiny objects that could have been a simpler design.
Runtime Changes: Alterations can be done at runtime which increases the flexibility of objects used.	Performance Issues: Each decorator adds a level of indirection that can impact runtime performance.
Separation of Concerns: Provides better separation between the existing code and new functionalities.	Design Complexity: Proper design requires a deep understanding of the goal and careful planning, as misuse can lead to a confusing system architecture.

## Applications of Decorator Pattern
### Toolkits for Graphical User Interfaces (GUIs):

Adding borders, scroll bars, or color themes to individual widgets rather than creating a subclass for each combination.

### Data Streams:

Wrapping data streams to include features such as formatting, encryption, buffering, and compression.

### Web Design:

Adding or changing web page element behaviors dynamically on the server side before rendering, such as by adding styles or roles.

### Tools for Reporting:

Adding dynamic formatting options to reports, such as headers, footers, or side notes, which can be toggled on and off as needed.

### Game Development:

Adding skills, power-ups, or status changes to game characters—which can be changed or added as the game goes on.

## Advantages of Decorator Pattern

Adds functionality to existing objects dynamically
Alternative to sub classing
Flexible design
Supports Open Closed Principle

## When to use Decorator Pattern

Legacy System
Contorls
Sealed Classes
