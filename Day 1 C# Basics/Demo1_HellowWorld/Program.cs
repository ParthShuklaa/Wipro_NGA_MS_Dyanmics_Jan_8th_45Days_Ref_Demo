using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//All these using directives are added by default in a new console application project.
//Framework class library references.



namespace Demo1_HellowWorld 
    // Namespace declaration is used for organizing code and preventing name conflicts.
{
    internal class Program
    // Class declaration. 'internal' means it is accessible only within its own assembly.
    // in C# we have following visibility Scope: 
    // public, private, protected, internal, protected internal, private protected

    {
        static void Main(string[] args)
        {
            // Main method: Entry point of the application.
            Console.WriteLine("Hello, World!");
            // Console.WriteLine is used to print text to the console.
        }
    }
}

//CRL is  a core component of the .NET framework that is reisponsible for below tasks:
//1. Memory Management
//2. Exception Handling
//3. Security Management
//4. Thread Management
//5. Garbage Collection
//6. Type Safety
//7. Interoperability
//8. Code Verification
//9. Base Class Library
//10. Application Domain Management
