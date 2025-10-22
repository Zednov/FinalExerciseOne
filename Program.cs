using System;

namespace E9Operators
{
    class Program
    {
        static void Main()
        {
            const int secondsPerMinute = 60;
            const int minutesPerHour = 60;
            const int hoursPerDay = 24;
            
            const int secondsPerHour = secondsPerMinute * minutesPerHour;
            const int secondsPerDay = secondsPerMinute * minutesPerHour * hoursPerDay;
            
            
            Console.WriteLine("Skriv in ett valfritt tal i sekunder");
            string userInput = Console.ReadLine();
            
            int totalSeconds = int.Parse(userInput);
            
            long days = totalSeconds / secondsPerDay;
            int secondsRemainingAfterDays = totalSeconds % secondsPerDay;
            
            long hours = secondsRemainingAfterDays / secondsPerHour;
            long secondsRemainingAfterHours = secondsRemainingAfterDays % secondsPerHour;
            
            long minutes = secondsRemainingAfterHours / secondsPerMinute;
            long seconds = secondsRemainingAfterHours % secondsPerMinute;
            
     
            Console.WriteLine($"D.{days} H.{hours} : M.{minutes} S.{seconds}");
            
            double fractionalDays = (double)totalSeconds / secondsPerDay;
            
            Console.WriteLine("Totalt sätt blir det " + fractionalDays);
            
            
        }
    }
}