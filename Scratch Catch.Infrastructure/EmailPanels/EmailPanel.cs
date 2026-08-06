namespace Scratch_Catch.Infrastructure.EmailPanels;
internal class EmailPanel : IEmailPanel {

    private readonly string FromEmail = Environment.GetEnvironmentVariable("From-mail");
    private readonly string AppPassword = Environment.GetEnvironmentVariable("AppPassword");
    private readonly string SmtpServer = Environment.GetEnvironmentVariable("SmtpServer");
    private readonly int SmtpPort = int.Parse(Environment.GetEnvironmentVariable("SmtpPort"));
    public async Task<string> SendEmail (string email, int code) {
        try {
            var mail = new MailMessage {
                From = new MailAddress(FromEmail),
                Subject = "Your Scratch Catch App Login Code",
                IsBodyHtml = true,
                Body = GenerateEmailBody(code)
            };
            mail.To.Add(email);

            using var smtp = new SmtpClient(SmtpServer, SmtpPort) {
                Credentials = new NetworkCredential(FromEmail, AppPassword),
                EnableSsl = true
            };

            await smtp.SendMailAsync(mail);
            return "Ok";
        }
        catch (Exception ex) {
            return $"Error-Message = {ex.Message}\nError-InnerException = {ex.InnerException}";
        }
    }

    private static string GenerateEmailBody (int code) {
        return $@"
<html>
<head>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background-color: #f9fafb;
            margin: 0;
            padding: 0;
            text-align: center;
        }}
        .container {{
            background: white;
            max-width: 520px;
            margin: 40px auto;
            border-radius: 16px;
            box-shadow: 0 20px 40px rgba(0, 0, 0, 0.1);
            overflow: hidden;
            border: 1px solid #e5e7eb;
        }}
        .header {{
            background: linear-gradient(135deg, #22c55e, #16a34a);
            color: white;
            padding: 40px 20px;
            font-size: 30px;
            font-weight: bold;
            letter-spacing: 1px;
        }}
        .content {{
            padding: 30px 25px;
            color: #111827;
            line-height: 1.7;
            font-size: 17px;
        }}
        .code-box {{
            font-size: 44px;
            font-weight: bold;
            color: white;
            background: #16a34a;
            padding: 20px 35px;
            border-radius: 12px;
            display: inline-block;
            margin: 25px 0;
            letter-spacing: 3px;
            box-shadow: 0 6px 18px rgba(22, 163, 74, 0.3);
        }}
        .note {{
            font-size: 14px;
            color: #6b7280;
            margin-top: 25px;
        }}
        .footer {{
            background-color: #f3f4f6;
            padding: 25px;
            font-size: 14px;
            color: #6b7280;
            border-top: 1px solid #e5e7eb;
        }}
        .logo {{
            width: 40px;
            vertical-align: middle;
            margin-right: 8px;
        }}
        .highlight {{
            color: #16a34a;
            font-weight: 600;
        }}
        @media only screen and (max-width: 600px) {{
            .container {{ width: 95%; }}
            .code-box {{ font-size: 36px; }}
        }}
    </style>
</head>
<body>
    <div class='container'>
        <div class='header'>🚗 Scratch Catch</div>
        <div class='content'>
            <p>Hello there 👋,</p>
            <p>We’ve received a request to log in to your <span class='highlight'>Scratch Catch</span> account.</p>
            <p>Here is your verification code:</p>
            <div class='code-box'>{code}</div>
            <p>This code is valid for the next few minutes. Don’t share it with anyone!</p>
            <p>If you didn’t request this, feel free to ignore this email. Your account remains secure.</p>
            <div class='note'>Made for car showrooms. Designed for speed & simplicity.</div>
        </div>
        <div class='footer'>
            <strong>Scratch Catch Team</strong><br />
        </div>
    </div>
</body>
</html>";
    }

}
