namespace TestApp1
{
    class Program
    {
        static void Main(string[] args)
        {
            var random = new Random();
            var usedIps = new List<string>();

            for (int i = 0; i < 10; i++)
            {
                int lastPart = random.Next(1, 10);
                usedIps.Add($"1.2.3.{lastPart}");
            }

            Console.WriteLine("Занятые ip:");
            foreach (var ip in usedIps.OrderBy(x => x))
                Console.WriteLine(ip);

            string freeIp = FindNextFreeIp(usedIps);
            Console.WriteLine("\nНаименьший свободный ip: " + freeIp);
        }

        static string FindNextFreeIp(List<string> usedIps)
        {
            var occupied = new HashSet<int>();

            foreach (var ip in usedIps)
            {
                int lastDot = ip.LastIndexOf('.');
                if (lastDot >= 0 && int.TryParse(ip.AsSpan(lastDot + 1), out int lastOctet))
                {
                    if (lastOctet > 0 && lastOctet < 255)
                    {
                        occupied.Add(lastOctet);
                    }
                }
            }

            for (int i = 1; i < 255; i++)
            {
                if (!occupied.Contains(i))
                    return $"1.2.3.{i}";
            }

            return "1.2.3.255";
        }
    }
}