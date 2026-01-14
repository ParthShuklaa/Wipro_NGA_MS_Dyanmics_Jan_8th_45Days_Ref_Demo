using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO; // for file handling

namespace Demo_FileHandling
{
    //File handling in C# is done using the System.IO namespace.
    //here we have all the classes and methods to work with files and directories.
    //Steps for implementing file handling 
    //Step 1: using System.IO;
    //Step 2: Create a file using File.Create() method.
    //Step 3: Write to the file using StreamWriter class.( we have sperate classes for reading different type pof data ie
    // reading char can be done with StreamReader class, reading binary data can be done with BinaryReader class)
    //Writing to a file can be done in two ways:
    //1. Using StreamWriter class : 
    //2. Using File.WriteAllText() method.
    //Step 4: Read from the file using StreamReader class.
    //Step 5: Delete the file using File.Delete() method.
    //Step 6: Check if the file exists using File.Exists() method.

    internal class Program
    {
        static void Main(string[] args)
        {

            //creating a file using File.Create() method in default directory
            string filePath = "newdemo.txt";
            using (FileStream fs = File.Create(filePath))
            {
                // File created successfully
                if (File.Exists(filePath))
                {
                    Console.WriteLine("File created successfully: " + filePath);
                }
            }

            //Writing to the file using StreamWriter class
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                sw.WriteLine("Hello, this is a demo file created today.");
                sw.WriteLine("This file is created to demonstrate file handling in C#." + DateTime.Now);
            }

            //Reading from the file using StreamReader class
            using (StreamReader sr = new StreamReader(filePath))
            {
                string content = sr.ReadToEnd();
                Console.WriteLine(" here are the File Content:");
                Console.WriteLine(content);
            }
            //Deleting the file using File.Delete() method
            File.Delete(filePath);//here filepath is passed as argument which is to be deleted ans is of type string
            if (!File.Exists(filePath))
            {
                Console.WriteLine("File deleted successfully: " + filePath);
            }
        }
    }


}


//in C# we have following types of file handling classes:
//1. StreamReader and StreamWriter: These classes are used for reading and writing text files.
//2. BinaryReader and BinaryWriter: These classes are used for reading and writing binary files.
//3. FileStream: This class is used for reading and writing files as a stream of bytes. example: FileStream fs = new FileStream("file.txt", FileMode.OpenOrCreate);
//4. File: This class provides static methods for creating, copying, deleting, moving, and opening files, and helps in the creation of FileStream objects.
//5. Directory: This class provides static methods for creating, moving, and enumerating through directories and subdirectories.
//6. Path: This class provides methods for working with file and directory path strings.
//These classes provide a comprehensive set of tools for file handling in C#.

//directories  are different from file in C# as they are used for organizing files in a hierarchical structure.
//ex .: C:\Users\Username\Documents is a directory that contains files and other directories.
//Creating a directory in C# can be done using the Directory.CreateDirectory() method.

//below are the types of modes while working with files in C#:
//read: Opens the file for reading only. An exception is thrown if the file does not exist.
//write: Opens the file for writing only. If the file exists, it is overwritten. If the file does not exist, a new file is created.
//append: Opens the file for writing only. If the file exists, the write operation appends data to the end of the file. If the file does not exist, a new file is created.
//open: Opens the file if it exists. An exception is thrown if the file does not exist.
//openorcreate: Opens the file if it exists; otherwise, a new file is created.
//truncate: Opens the file for writing only and truncates the file to zero bytes. An exception is thrown if the file does not exist.
//These modes are specified using the FileMode enumeration when creating a FileStream object.

