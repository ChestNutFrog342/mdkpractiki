//using System;
using System.Diagnostics.CodeAnalysis;
using System.Reflection.Metadata;

    class trip
    {
        public string country;
        public string city;
        public int days;
        public trip(string country, string city, int days)
        {
            this.country = country;
            this.city = city;
            this.days = days;
        }
        public string formstring()
        {
            return city + " " + country;
        }
    }
    class Program
{

    static void Main()
    {
        trip newtrip1 = new trip("france", "paris", 8);
        trip newtrip2 = new trip("adigeya", "maykop", 5);
        trip newtrip3 = new trip("german", "berlin", 10);
        List<trip> trips = new List<trip>();
        trips.Add(newtrip1);
        trips.Add(newtrip2);
        trips.Add(newtrip3);
        foreach (trip trip in trips)
        {
            Console.WriteLine(trip.formstring());
        }
        searchcountry(trips);
    }
    public static void searchcountry(List<trip> trips)
    {
        int sum = 0;
        Console.WriteLine("Введите страну для поиска");
        string search = Console.ReadLine();
        foreach (trip t in trips) 
        if (t.country == search)
        {
            Console.WriteLine(t.formstring());
                sum = sum + t.days;
            }

        Console.WriteLine($"общее кол-во дней {sum}");

        
            
       
    }
}
