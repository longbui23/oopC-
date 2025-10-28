1. What are the six combinations of access modifier keywords and what do they do? 
- public: accessible anywhere
- private: accessible within the class
- protected: accessible within class and subclasses
- internal: accesible within the same assembly
- protected internal: accesible within the same assembly or subclasses
- private protected: accesible only in assembly's subclasses


2. What is the difference between the static, const, and readonly keywords when applied to
a type member?
- static: type
- const: compile-constant
- readonly: set only at declaration or constructor

3. What does a constructor do?
- create an instance of a class

4. Why is the partial keyword useful?
- allows the class, struct, or method to split across multiple files

5. What is a tuple?
- a data structure that groups multiple value together

6. What does the C# record keyword do?
- A record defines an immutable reference type optimized for storing dataith built-in value equality.

7. What does overloading and overriding mean?
- Overloading: multiple methods with the same name but different parameters within the same class
- Overriding: means redefining a base class method in a derived class

8. What is the difference between a field and a property?
- A field: stores data directly; 
- A property: provides controlled access to that data through get and set (params)

9. How do you make a method parameter optional?
- make it optional by giving it a default value

10. What is an interface and how is it different from abstract class?
- An interface defines contract of methods and properties without implementation. 
- An class can inherits multiple interface but only 1 abstract class.

11. What accessibility level are members of an interface?
- Always public

12. True/False. Polymorphism allows derived classes to provide different implementations
of the same method.
- True

13. True/False. The override keyword is used to indicate that a method in a derived class is
providing its own implementation of a method.
- True

14. True/False. The new keyword is used to indicate that a method in a derived class is
providing its own implementation of a method.
- True

15. True/False. Abstract methods can be used in a normal (non-abstract) class.
- False

16. True/False. Normal (non-abstract) methods can be used in an abstract class. 
- True

17. True/False. Derived classes can override methods that were virtual in the base class. 
- True

18. True/False. Derived classes can override methods that were abstract in the base class. 
- True

19. True/False. In a derived class, you can override a method that was neither virtual non abstract in the base class.
- False

20. True/False. A class that implements an interface does not have to provide an
implementation for all of the members of the interface.
- False

21. True/False. A class that implements an interface is allowed to have other members that
aren’t defined in the interface.
- True

22. True/False. A class can have more than one base class.
- False

23. True/False. A class can implement more than one interface.
- True