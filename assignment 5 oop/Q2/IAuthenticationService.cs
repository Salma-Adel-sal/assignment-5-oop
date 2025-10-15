using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace assignment_5_oop.Q2
{
    internal interface IAuthenticationService
    {
        public void AuthenticateUser(string username, string password);
        public void AuthorizeUser (string username, string role);

    }
}
