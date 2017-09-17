//Common.Logging .NET, https://github.com/net-commons/common-logging

using System;

namespace Common.Logging.Test
{
    class Program
    {
        public static ILog log = LogManager.GetLogger<Program>();

        static void Main(string[] args)
        {
            //DEBUG < INFO < WARN < ERROR < FATAL

            if (log.IsDebugEnabled)
            {
                log.Debug("Debug info");
            }

            log.Info("info info");
            log.Warn("Warn info");
            log.ErrorFormat("Error {0}", "info");
            log.Fatal("fatal info");
            Console.WriteLine("done");

            Console.ReadLine();
        }
    }
}
