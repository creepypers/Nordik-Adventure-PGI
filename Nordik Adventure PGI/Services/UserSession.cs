using Nordik_Adventure_PGI.Models;

namespace Nordik_Adventure_PGI.Services
{
    public static class UserSession
    {
        public static User? CurrentUser { get; private set; }

        public static void Login(User user)
        {
            CurrentUser = user;
        }

        public static void Logout()
        {
            CurrentUser = null;
        }

        public static bool IsAdmin => CurrentUser?.Role == "Administrateur";
        public static bool IsManager => CurrentUser?.Role == "Manager" || IsAdmin;
    }
}
