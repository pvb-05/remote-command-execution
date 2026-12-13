using System;
using System.Collections.Generic;
using System.Text;

namespace Server
{
    public class Authentication
    {
        private string username;
        private string password;

        public Authentication(string username, string password)
        {
            this.username = username;
            this.password = password;
        }

        public bool Login(string inputUsername, string inputPassword)
        {
            return inputUsername == username && inputPassword == password;
        }
    }
}
