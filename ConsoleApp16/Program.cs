using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;

namespace ConsoleApp16
{
     // for implementing encryption 
     // we need to import cryptography package
     // using computehash and return it
    internal class Program
    {
        static void Main(string[] args)
        {
            string Hashvalue = Hashpassword("Admin@123");
            Console.WriteLine(Hashvalue);
        }
        public static string Hashpassword(string password)
        {
            using(SHA256 sha1=SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha1.ComputeHash(bytes);    
                return Convert.ToBase64String(hash);
            }
        }
    }
}
