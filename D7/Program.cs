Console.Write("Input distance(metres): ");
double distance = double.Parse(Console.ReadLine());

Console.Write("Input timeSec(hour): ");
double hour = double.Parse(Console.ReadLine());

Console.Write("Input timeSec(minutes): ");
double minutes = double.Parse(Console.ReadLine());

Console.Write("Input timeSec(seconds): ");
double seconds = double.Parse(Console.ReadLine());

double totalSeconds = (hour * 3600) + (minutes * 60) + seconds;

double speedMps = distance / totalSeconds;
double speedKmh = speedMps * 3.6;
double speedMph = speedKmh * 0.621371;

Console.WriteLine("Your speed in metres/sec is " + speedMps);
Console.WriteLine("Your speed in km/h is " + speedKmh);
Console.WriteLine("Your speed in miles/h is " + speedMph);