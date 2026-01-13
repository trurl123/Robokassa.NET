namespace Robokassa.NET
{
    public class RobokassaOptions(string shopName, string password1, string password2, string testPassword1, string testPassword2)
    {
        public string ShopName { get; set; } = shopName;
        public string Password1 { get; set; } = password1;
        public string Password2 { get; set; } = password2;
        public string TestPassword1 { get; set; } = testPassword1;
        public string TestPassword2 { get; set; } = testPassword2;
    }
}