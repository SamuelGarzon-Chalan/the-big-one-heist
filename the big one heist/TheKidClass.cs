using System;
using System.Collections.Generic;
using System.Text;

using HowManycoookies;
namespace Kids;

public class TheKids
{
    public string Name { get; set; }
    public int CookiesStolen { get; set; }

    public TheKids(string name)
    {
        Name = name;
        CookiesStolen = 0;
    }

    public async Task StealCookies()
    {
        while (await CookieJar.TryGrabCookie(Name))
            {
                CookiesStolen++;
                await Task.Delay(new Random().Next(100, 500));
        }
        //while (await CookieJar.TryGrabCookie(CookieJar.cookies))
        //{
        //    cookiesStolen++;
        //    await Task.Delay(new Random().Next(1000, 5000));
        //}
    }
}

