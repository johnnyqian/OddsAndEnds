// How to: Handle Exceptions Thrown by Tasks, https://msdn.microsoft.com/en-us/library/dd537614(v=vs.110).aspx
// Exception Handling (Task Parallel Library), https://docs.microsoft.com/en-us/dotnet/standard/parallel-programming/exception-handling-task-parallel-library

using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;

namespace TaskException
{
    class Program
    {
        static void Main(string[] args)
        {
            Basic();

            HandleExceptions();

            try
            {
                MultipleTasks();
            }
            catch (AggregateException ae)
            {
                foreach (var e in ae.InnerExceptions)
                    Console.WriteLine("{0}:\n   {1}", e.GetType().Name, e.Message);
            }

            NestedExceptions();
        }

        private static async Task Basic()
        {
            // No exception will be caught
            try
            {
                Task.Run(() =>
                {
                    int z = 0;
                    int x = 1 / z;
                });
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }

            // AggregateException will be caught
            try
            {
                Task.Run(() =>
                {
                    int z = 0;
                    int x = 1 / z;
                }).Wait();
            }
            catch (Exception e)
            {
                Console.WriteLine("{0}:\n   {1}", e.GetType().Name, e.Message);
            }

            // System.DivideByZeroException will be caught
            try
            {
                await Task.Run(() =>
                {
                    int z = 0;
                    int x = 1 / z;
                });
            }
            catch (Exception e)
            {
                Console.WriteLine("{0}:\n   {1}", e.GetType().Name, e.Message);
            }

            // UnauthorizedAccessException  will be caught
            try
            {
                // Start the task.
                var task = Task.Factory.StartNew(() => Directory.GetFiles(@"C:\", "*.txt", SearchOption.AllDirectories));

                // Await the task.
                await task;
            }
            catch (Exception e)
            {
                Console.WriteLine("{0}:\n   {1}", e.GetType().Name, e.Message);
            }
        }

        static void HandleExceptions()
        {
            // Use this line to throw UnauthorizedAccessException, which we handle.
            Task<string[]> task1 = Task<string[]>.Factory.StartNew(() => Directory.GetFiles(@"C:\", "*.txt", SearchOption.AllDirectories));

            // Use this line to throw an exception that is not handled. 
            //  Task task1 = Task.Factory.StartNew(() => { throw new IndexOutOfRangeException(); } ); 
            try
            {
                task1.Wait();
            }
            catch (AggregateException ae)
            {
                ae.Handle((x) =>
                {
                    if (x is UnauthorizedAccessException) // This we know how to handle.
                    {
                        Console.WriteLine("You do not have permission to access all folders in this path.");
                        Console.WriteLine("See your network administrator or try another path.");
                        return true;
                    }
                    return false; // Let anything else stop the application.
                });

            }

            Console.WriteLine("task1 has completed.");
        }

        static void MultipleTasks()
        {
            // Assume this is a user-entered String.
            string path = @"C:\";
            List<Task> tasks = new List<Task>();

            tasks.Add(Task.Run(() =>
            {
                // This should throw an UnauthorizedAccessEXception.
                return Directory.GetFiles(path, "*.txt",
                                          SearchOption.AllDirectories);
            }));

            tasks.Add(Task.Run(() =>
            {
                if (path == @"C:\")
                    throw new ArgumentException("The system root is not a valid path.");
                return new string[10];
            }));

            tasks.Add(Task.Run(() =>
            {
                throw new NotImplementedException("This operation has not been implemented.");
            }));

            try
            {
                Task.WaitAll(tasks.ToArray());
            }
            catch (AggregateException ae)
            {
                throw ae.Flatten();
            }
        }

        static void NestedExceptions()
        {
            var task1 = Task.Factory.StartNew(() =>
            {
                var child1 = Task.Factory.StartNew(() =>
                {
                    var child2 = Task.Factory.StartNew(() =>
                    {
                        // This exception is nested inside three AggregateExceptions.
                        throw new CustomException("Attached child2 faulted.");
                    }, TaskCreationOptions.AttachedToParent);

                    var child3 = Task<string[]>.Factory.StartNew(() =>
                    {
                        return Directory.GetFiles(@"C:\", "*.txt", System.IO.SearchOption.AllDirectories);
                    }, TaskCreationOptions.AttachedToParent);

                    // This exception is nested inside two AggregateExceptions.
                    throw new CustomException("Attached child1 faulted.");
                }, TaskCreationOptions.AttachedToParent);
            });

            try
            {
                task1.Wait();
            }
            catch (AggregateException ae)
            {
                foreach (var e in ae.Flatten().InnerExceptions)
                {
                    if (e is CustomException)
                    {
                        Console.WriteLine(e.Message);
                    }
                    else
                    {
                        throw e;
                    }
                }
            }
        }
    }

    class CustomException : Exception
    {
        public CustomException(string message) : base(message)
        { }
    }
}
