using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
    public static class UserSession
    {
        public static string Username { get; set; }
        public static string Role { get; set; } // "admin" или "user"
    }
}