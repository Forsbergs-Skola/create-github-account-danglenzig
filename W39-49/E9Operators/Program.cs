using System.Globalization;
Thread.CurrentThread.CurrentCulture = CultureInfo.InvariantCulture;

const int SecondsPerDay = 86400;
const int SecondsPerHour = 3600;
const int SecondsPerMinute = 60;
Console.Write("Enter a number of seconds: ");
string inputString = Console.ReadLine();

int inputSeconds = int.Parse(inputString);

int numberOfDays = inputSeconds / SecondsPerDay;
int remainder = inputSeconds % SecondsPerDay;

int numberOfHours = remainder / SecondsPerHour;
remainder %= SecondsPerHour;

int numberOfMinutes = remainder / SecondsPerMinute;
remainder %= SecondsPerMinute;

int numberOfSeconds = remainder;

Console.WriteLine("Seconds: " + numberOfSeconds);
Console.WriteLine("Minutes: " + numberOfMinutes);
Console.WriteLine("Hours: " + numberOfHours);
Console.WriteLine("Days: " + numberOfDays);

double inputSecondsDouble = Convert.ToDouble(inputSeconds);
double secondsPerDayDouble = Convert.ToDouble(SecondsPerDay);
Console.WriteLine("In total, that's " + (inputSecondsDouble / secondsPerDayDouble) + " days.");


