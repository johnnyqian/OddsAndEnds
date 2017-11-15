// https://docs.microsoft.com/en-us/dotnet/framework/app-domains/how-to-receive-first-chance-exception-notifications?view=netframework-4.7.1
// https://docs.microsoft.com/en-us/dotnet/api/system.appdomain.firstchanceexception?view=netframework-4.7.1

using System;
using System.Runtime.ExceptionServices;

namespace FirstChanceException
{
    class Program
    {
        static void Main(string[] args)
        {
            AppDomain.CurrentDomain.FirstChanceException +=
            (object source, FirstChanceExceptionEventArgs e) =>
            {
                Console.WriteLine("FirstChanceException event raised in {0}: {1}",
                    AppDomain.CurrentDomain.FriendlyName, e.Exception.Message);
            };

            for (int i = 0; i < 3; i++)
            {
                try
                {
                    throw new ArgumentException("Thrown in " + AppDomain.CurrentDomain.FriendlyName);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("ArgumentException caught in {0}: {1}",
                        AppDomain.CurrentDomain.FriendlyName, ex.Message);
                }
            }

            // below line will crash the application
            // throw new ArgumentException("Thrown in " + AppDomain.CurrentDomain.FriendlyName);

            Console.WriteLine();

            // ---------------------------------------------------------------------------------- //

            // To receive first chance notifications of exceptions in 
            // an application domain, handle the FirstChanceException
            // event in that application domain.
            AppDomain ad = AppDomain.CreateDomain("AD1");
            ad.FirstChanceException += FirstChanceHandler;

            // Create a worker object in the application domain.
            Worker w = (Worker)ad.CreateInstanceAndUnwrap(typeof(Worker).Assembly.FullName, "FirstChanceException.Worker");

            // The worker throws an exception and catches it.
            w.Thrower(true);

            try
            {
                // The worker throws an exception and doesn't catch it.
                w.Thrower(false);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine("ArgumentException caught in {0}: {1}",
                    AppDomain.CurrentDomain.FriendlyName, ex.Message);
            }
        }

        static void FirstChanceHandler(object source, FirstChanceExceptionEventArgs e)
        {
            Console.WriteLine("FirstChanceException event raised in {0}: {1}",
                AppDomain.CurrentDomain.FriendlyName, e.Exception.Message);
        }
    }

    public class Worker : MarshalByRefObject
    {
        public void Thrower(bool catchException)
        {
            if (catchException)
            {
                try
                {
                    throw new ArgumentException("Thrown in " + AppDomain.CurrentDomain.FriendlyName);
                }
                catch (ArgumentException ex)
                {
                    Console.WriteLine("ArgumentException caught in {0}: {1}",
                        AppDomain.CurrentDomain.FriendlyName, ex.Message);
                }
            }
            else
            {
                throw new ArgumentException("Thrown in " + AppDomain.CurrentDomain.FriendlyName);
            }
        }
    }
}
