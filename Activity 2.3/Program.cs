using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Activity_2._3
{
    internal class Program
    {
        static void Main(string[] args)
        {

            //DSA Activity 2.3 - Kenneth Kyle S. Pira

            Stack<int> stack = new Stack<int>();
            string again;

            do
            {
                Console.WriteLine("\nWelcome to my STACK PROGRAM");
                Console.WriteLine("1 - PUSH");
                Console.WriteLine("2 - POP");
                Console.WriteLine("3 - SEARCH");
                Console.WriteLine("4 - PEEK");
                Console.WriteLine("5 - DISPLAY");
                Console.WriteLine("6 - COUNT");
                Console.WriteLine("7 - EXIT");
                Console.Write("Enter code: ");
                int choice = int.Parse(Console.ReadLine());

                if (choice == 1)
                {
                    Console.Write("Enter new data to push: ");
                    int data = int.Parse(Console.ReadLine());
                    stack.Push(data);
                    Console.WriteLine("New data has been added!");
                }
                else if (choice == 2)
                {
                    if (stack.Count == 0)
                    {
                        Console.WriteLine("Stack is empty. Nothing to pop.");
                    }
                    else
                    {
                        Console.Write("Enter how many data you want to pop: ");
                        int num = int.Parse(Console.ReadLine());

                        if (num > stack.Count)
                        {
                            Console.WriteLine("Operation not accepted.");
                        }
                        else
                        {
                            for (int i = 0; i < num; i++)
                                stack.Pop();
                            Console.WriteLine(num + " data item(s) popped!");
                        }
                    }
                }
                else if (choice == 3)
                {
                    if (stack.Count == 0)
                        Console.WriteLine("Stack is empty.");
                    else
                    {
                        Console.Write("Enter data to search: ");
                        int search = int.Parse(Console.ReadLine());

                        if (stack.Contains(search))
                            Console.WriteLine("Data found in the stack!");
                        else
                            Console.WriteLine("Data not found!");
                    }
                }
                else if (choice == 4)
                {
                    if (stack.Count == 0)
                        Console.WriteLine("Stack is empty.");
                    else
                        Console.WriteLine("Top of the stack (peek): " + stack.Peek());
                }
                else if (choice == 5)
                {
                    if (stack.Count == 0)
                        Console.WriteLine("Stack is empty.");
                    else
                    {
                        Console.WriteLine("Stack elements:");
                        foreach (int item in stack)
                            Console.WriteLine(item);
                    }
                }
                else if (choice == 6)
                {
                    Console.WriteLine("Number of items in stack: " + stack.Count);
                }
                else if (choice == 7)
                {
                    Console.WriteLine("Exiting program...");
                    break;
                }
                else
                {
                    Console.WriteLine("Invalid input. Try again.");
                }

                Console.Write("\nDo you want to continue? (Y/N): ");
                again = Console.ReadLine();

            } while (again.ToUpper() == "Y");

            Console.WriteLine("Program ended. Goodbye!");
        }
    }
}
