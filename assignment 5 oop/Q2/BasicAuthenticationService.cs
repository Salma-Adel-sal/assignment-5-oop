using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.Q2
{
    internal class BasicAuthenticationService : IAuthenticationService
    {
        public void AuthenticateUser(string username, string password)
        {
            if (username == "salma" && password == "12345")
                Console.WriteLine("successfully");
            else
                Console.WriteLine("failed");
        }

        public void AuthorizeUser(string username, string role)
        {
            if (username == "salma" && role == "admin ")
                Console.WriteLine("authorized");
            else
                Console.WriteLine("not authorized");
        }
    }
}
