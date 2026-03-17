using HowManycoookies;
using Kids; 
public class Program
{
    public static async Task Main(string[] args)
    {
        CookieJar.InitializeJar(20); 
        var kids = new List<TheKids>
        {
            new TheKids("Luis"),
            new TheKids("Kid Keo"),
            new TheKids("Sukuña")
        };
        List<Task> tasks = new List<Task>();
        foreach (var kid in kids)
        {
            tasks.Add(kid.StealCookies());
        }
        await Task.WhenAll(tasks);
       
     

        Console.WriteLine("------Final Results------");
        Console.WriteLine($"{kids[0].Name} stole {kids[0].CookiesStolen} cookies.");
        Console.WriteLine($"{kids[1].Name} stole {kids[1].CookiesStolen} cookies.");
        Console.WriteLine($"{kids[2].Name} stole {kids[2].CookiesStolen} cookies.");
        var topThief = kids.OrderByDescending(kid => kid.CookiesStolen).First();
        Console.WriteLine($"{topThief.Name} STOLE THE MOST COOKIES WITH {topThief.CookiesStolen} cookies 🥷 .");
        Console.WriteLine("-------------------------");
        ////var topThief = kids.OrderByDescending(kid => kid.CookiesStolen).First();
        //Console.WriteLine($"{topThief.Name} stole the most cookies with {topThief.CookiesStolen} cookies!");
        //var tasks = kids.Select(kid => kid.StealCookies()).ToArray();

        //await Task.WhenAll(tasks); 
        //var topThief = kids.OrderByDescending(kid => kid.CookiesStolen).First();
        ////var topThief = kids.OrderByDescending(kid => kid.CookiesStolen).First();
        //Console.WriteLine($"{topThief.Name} stole the most cookies with {topThief.CookiesStolen} cookies!");
    }
}




