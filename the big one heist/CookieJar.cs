using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace HowManycoookies
{
    public class CookieJar
    {
        public  static   int cookies;
        private static  object lockObject = new object();
        public static void InitializeJar(int initialCookies)
        {
            cookies = initialCookies;
            Console.WriteLine($"Cookie jar initialized with {cookies} cookies.\n");
        }
        public bool IsEmpty()
        {
            lock (lockObject)
            {
                return cookies <= 0;
            }
        }
        async public static Task<bool> TryGrabCookie( string kidName)
        {
            await Task.Delay(new Random().Next(100, 500)); 
            lock (lockObject)
            {
                if (cookies > 0)
                {
                    cookies--;
                    Console.WriteLine($"{kidName} took a cookie. Cookies left: {cookies}\n");
                    return true;
                }
                else
                {
                    Console.OutputEncoding=Encoding.UTF8;
                    Console.WriteLine($"{kidName} tried to take a cookie, but the jar is empty and the kid is very sad 😢😢\n");
                    return false;
                }
            }
        }

    }
}
