using System;
using System.Threading;

namespace LibraryManagementExtended.Utilities
{
    public static class Helper
    {
        public static void TypeWriter(string message)
        {
            foreach (char c in message)
            {
                Console.Write(c);
                Thread.Sleep(10);
            }
            Console.WriteLine();
        }
    }
}