// See https://aka.ms/new-console-template for more information
using Demo1_ExceptionalHandling;

Console.WriteLine("Hello, World!");

//In C#.NET We use Exception Handling for handling errors and exceptions in a controlled manner.
//With E.H we can gracefully handle runtime errors, maintain program stability, and provide meaningful feedback to users.
//hence Below staeps are used to implement Exception Handling in C#.NET
//in .NET There is gloabl exceptino class called System.Exception from where all exception classes are derived.
//hence .NET follows herirachal exception handling mechanism. Where base class are used to catch general exceptions and derived classes are used to catch specific exceptions.
//ex : System.IO.IOException is derived from System.Exception class.
//ex: System.DivideByZeroException is derived from System.ArithmeticException which is derived from System.Exception class.


//Step 1: Use try block to enclose code that may throw an exception
//Step 2: Use catch block to handle specific exceptions, we can use global exception class to catch all exceptions.
//ex: catch(DivideByZeroException ex) { //handle divide by zero exception }
//generic exception handler that handles all the exception types
//catch(Exception ex) { //handle all exceptions }
//Step 3: Use finally block to execute code that must run regardless of whether an exception occurred or not.
//ex: finally { //cleanup code, closing resources etc. }


Console.WriteLine("Here is an example of Exception Handling in C#.NET");
try
{
    // Code that may throw an exception
    Console.WriteLine("Enter a number to divide 100 by:");
    int divisor = Convert.ToInt32(Console.ReadLine());
    int result = 100 / divisor;
    Console.WriteLine($"Result: {result}");
}
catch (DivideByZeroException ex)
{
    // Handle divide by zero exception
    Console.WriteLine("Error: Cannot divide by zero. Please enter a non-zero number.");
    Console.WriteLine(  "here are the exception details "+ex.Data);
}

//catch(DailyLimitExceededException ex)
//{
//    Console.WriteLine("..");
//}
/*catch (FormatException ex)
{
    // Handle format exception
    Console.WriteLine("Error: Invalid input format. Please enter a valid integer.");
}
catch (Exception ex)//generic exception handler capable of handling all exception types
{
    // Handle all other exceptions
    Console.WriteLine($"An unexpected error occurred: {ex.Message}");
}*/
finally
{
    // Code that runs regardless of whether an exception occurred or not
    Console.WriteLine("Execution completed. Thank you for using the program.");
}


//Common sceanrio where exception handling is used in C#.NET
//1. File I/O Operations: Handling exceptions when reading from or writing to files.
//2. Database Operations: Handling exceptions during database connections and queries.
//3. Network Communications: Handling exceptions during network requests and responses.
//4. User Input Validation: Handling exceptions when parsing and validating user inputs.
//5. Resource Management: Ensuring proper release of resources like file handles, database connections etc. using finally block or using statement.
//6. API Calls: Handling exceptions when calling external APIs or services.
//7. Multithreading: Handling exceptions in multi-threaded applications to prevent crashes and ensure thread safety.
//8. Configuration Management: Handling exceptions when reading configuration settings from files or environment variables.
//9. Data Serialization/Deserialization: Handling exceptions when converting data to/from formats like JSON, XML etc.
//10. Custom Exception Handling: Creating and handling custom exception classes for specific application scenarios.


//What are some unique features of C# .NET Exception Handling?
//1. Hierarchical Exception Handling: C#.NET supports a hierarchical exception handling mechanism,
//allowing developers to catch specific exceptions using derived classes while also providing a way to catch general exceptions using the base System.
//Exception class.
//2. Finally Block: C#.NET provides a finally block that ensures the execution of cleanup code
//regardless of whether an exception occurred or not.
//3. Using Statement: C#.NET introduces the using statement that automatically manages resource disposal,
//ensuring that resources are released properly even in the presence of exceptions.
//4. Custom Exception Classes: C#.NET allows developers to create custom exception classes by deriving from the System.Exception class,
//5. Exception Filters: C#.NET supports exception filters that allow developers to specify conditions for catching exceptions,
//enabling more granular control over exception handling.
//ex: catch(Exception ex) when (ex is IOException || ex is SocketException) 
//{ //handle IO and Socket exceptions only  }
//6. Async/Await Exception Handling: C#.NET provides built-in support for handling exceptions in asynchronous programming using async and await keywords,
//


//What are the best practices for Exception Handling in C#.NET?/or in general
//1. Use Specific Exception Types: Catch specific exceptions rather than using a generic catch-all approach to provide more meaningful error handling.
//2. Avoid Swallowing Exceptions: Do not catch exceptions without proper handling or logging, as it can lead to silent failures and make debugging difficult.
//ex : catch(Exception ex) { //do nothing }
//ex: catch(Exception ex) { return null; }
//ex: catch(Exception ex) { Console.WriteLine("Error occurred"); }
//in above cases we are not logging the exception details anywhere, hence it will be difficult to debug the issue.
//instead of this we should log the exception details to a file, database or monitoring system for further analysis.
//so that in future we can refer to the logs to identify and fix the issue. hnece overall objective of exception handling is defeated.
//3. Use Finally Block for Cleanup: Always use finally block to release resources like file handles, database connections etc. to prevent resource leaks.
//4. Log Exception Details: Always log exception details including stack trace, message, and inner exceptions for better debugging and analysis.
//5. Provide Meaningful Error Messages: When throwing exceptions, provide clear and meaningful error messages to help users understand the issue.
//6. Avoid Using Exceptions for Control Flow: Do not use exceptions for regular control flow in your application, as it can lead to performance issues and code complexity.
//ex: using exceptions to handle expected scenarios like validation failures is not recommended.
//ex: if(input is invalid) { throw new Exception("Invalid input"); } //not recommended 
//ex: if(input is invalid) { return false; } //recommended
//when we use exceptions for control flow, it can lead to performance overhead due to exception handling mechanisms.
//7. Create Custom Exception Classes: When necessary, create custom exception classes to represent specific error conditions in your application.
//8. Avoid Catching System.Exception: Avoid catching the base System.Exception class unless absolutely necessary, as it can hide critical exceptions that should be handled differently.
//9. Use Exception Filters: Utilize exception filters to catch exceptions based on specific conditions for more granular control over exception handling.
//10. Test Exception Handling Code: Thoroughly test your exception handling code to ensure it behaves as expected under various error conditions.