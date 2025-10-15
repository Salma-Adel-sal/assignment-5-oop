using assignment_5_oop.Q1;
using assignment_5_oop.Q2;
using assignment_5_oop.Q3;

namespace assignment_5_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region 1
            //Circle circle = new Circle();
            //circle.Radious = 3;
            //circle.DisPlayInfo();

            //Rectangle rectangle = new Rectangle();
            //rectangle.Length = 4;
            //rectangle.Width = 6;
            //rectangle.DisPlayInfo(); 
            #endregion

            #region 2
            //IAuthenticationService authentication = new BasicAuthenticationService();
            //authentication.AuthenticateUser("salma", "12345");

            //authentication.AuthorizeUser("salma", "admin "); 
            #endregion

            #region 3
            //INotificationService email = new EmailNotificationService();
            //INotificationService sms = new SmsNotificationService();
            //INotificationService push = new PushNotificationService();

            //email.SendNotification("salma@gmail.com", "welcome salma");
            //sms.SendNotification("01112494324", "your code is 1234");
            //push.SendNotification("salma'device", "you have new message"); 
            #endregion
        }
    }
}
