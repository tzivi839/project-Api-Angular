using System.Net;
using System.Net.Mail;

namespace project_server.BLL.Services
{
    public class EmailService
    {
        public async Task SendWinnerEmailAsync(string winnerEmail, string winnerName, string giftName)
        {
            try
            {
                // הגדרת שרת המייל של גוגל
                var smtpClient = new SmtpClient("smtp.gmail.com")
                {
                    Port = 587,
                    Credentials = new NetworkCredential("tb0548550839@gmail.com", "nlgd cyqq oriu eygn"),
                    EnableSsl = true,
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress("tb0548550839@gmail.com", "המכירה הסינית"),
                    Subject = "מזל טוב! זכית במתנה",
                    Body = $@"
                        <div dir='rtl' style='font-family: Arial, sans-serif;'>
                            <h2>שלום {winnerName},</h2>
                            <p>איזה כיף! אנחנו שמחים לעדכן אותך שזכית במתנה: <strong>{giftName}</strong>.</p>
                            <p>ניצור איתך קשר בהקדם לתיאום קבלת הפרס.</p>
                            <br>
                            <p>בברכה,<br>צוות המכירה הסינית</p>
                        </div>",
                    IsBodyHtml = true,
                };

                mailMessage.To.Add(winnerEmail);

                // שליחת המייל
                await smtpClient.SendMailAsync(mailMessage);
                Console.WriteLine("-----------------------------------------");
                Console.WriteLine("SUCCESS: Email sent successfully to " + winnerEmail);
                Console.WriteLine("-----------------------------------------");
            }
            catch (Exception ex)
            {
                // הדפסת השגיאה המפורטת לחלונית ה-Output
                Console.WriteLine("*****************************************");
                Console.WriteLine("שגיאה בשליחת מייל:");
                Console.WriteLine("Message: " + ex.Message);
                if (ex.InnerException != null)
                {
                    Console.WriteLine("Inner Exception: " + ex.InnerException.Message);
                }
                Console.WriteLine("*****************************************");
                throw;
            }
        }
    }
}