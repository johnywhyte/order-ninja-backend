namespace RestaurantManagementApp.Modules.Helper.Email;

public static class HTMLContentBuilder
{
    public static async Task<string> BuildHTMLContentAsync(ConfirmEmailDto email)
    {
      return $@"<!DOCTYPE html>
        <html lang=""en"">
        <head>
          <meta charset=""UTF-8"">
          <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"">
          <title>Restaurant Reservation Confirmation</title>
          <style>
            body {{
              font-family: Arial, sans-serif;
              color: #333;
              background-color: #f4f4f4;
              margin: 0;
              padding: 0;
            }}
            .container {{
              width: 100%;
              max-width: 600px;
              margin: 0 auto;
              background-color: #ffffff;
              padding: 20px;
              border-radius: 10px;
              box-shadow: 0 4px 8px rgba(0, 0, 0, 0.1);
            }}
            .header {{
              text-align: center;
              margin-bottom: 20px;
            }}
            .header img {{
              max-width: 150px;
              height: auto;
            }}
            .content {{
              margin-bottom: 20px;
            }}
            .content p {{
              font-size: 16px;
              line-height: 1.5;
            }}
            .schedule-table {{
              width: 100%;
              margin: 20px 0;
              border-collapse: collapse;
            }}
            .schedule-table th, .schedule-table td {{
              padding: 10px;
              text-align: left;
              border: 1px solid #ddd;
            }}
            .schedule-table th {{
              background-color: #f8f8f8;
            }}
            .footer {{
              text-align: center;
              font-size: 14px;
              color: #777;
            }}
            .footer a {{
              color: #007BFF;
              text-decoration: none;
            }}
          </style>
        </head>
        <body>
          <div class=""container"">
            <div class=""header"">
              <img src=""https://scontent.fbkk28-1.fna.fbcdn.net/v/t39.30808-6/500317500_122121527216832050_8120110929447963566_n.jpg?_nc_cat=102&ccb=1-7&_nc_sid=6ee11a&_nc_eui2=AeGKu8PpHxqTItjq7qYVD05p_tnITdIUVGf-2chN0hRUZyKsINvu8iDrM4m1LL0g9gBb-7VOMBhS9SXCye0vJWiO&_nc_ohc=Hfa9FiMRSg0Q7kNvwFh0lc1&_nc_oc=AdmxY34itoIPDcL4ZLlYY3o3S4BHRYD8BgZDmnhiNKHSlj27tDRdL64ru-zc21K8dAnS7tSIgVXmoB0T40h4SCzD&_nc_zt=23&_nc_ht=scontent.fbkk28-1.fna&_nc_gid=5M_fgSxuCe8I32a0e_TcHw&oh=00_AfS6YtZMjrjNn6IDmV4E86PMP0aIa0aNZRVH1U0fCYGWjQ&oe=6886B028"" alt=""OrderNinja Logo"">
              <h1>Order Ninja</h1>
            </div>
            <div class=""content"">
              <h2>Reservation Confirmation</h2>
              <p>Dear <strong>{email.Name}</strong>,</p>
              <p>Thank you for choosing OrderNinja. We are pleased to confirm your reservation as follows:</p>
            </div>
            <table class=""schedule-table"">
              <tr>
                <th>Date</th>
                <th>Time</th>
                <th>Number of People</th>
                <th>Table Number</th>
              </tr>
              <tr>
                <td>{email.Date}</td>
                <td>{email.Time}</td>
                <td>{email.NumberOfPeople}</td>
                <td>{email.TableNumber}</td>
              </tr>
            </table>
            <div class=""content"">
              <p>If you need to make any changes to your reservation, feel free to contact us:</p>
              <p><strong>Phone:</strong> {email.PhoneNumber}</p>
              <p><strong>Email:</strong> {email.Email}</p>
            </div>
            <div class=""footer"">
              <p>If you have any questions, don't hesitate to reach out to us.</p>
              <p>Looking forward to welcoming you!</p>
              <p><a href=""https://www.orderninjath.com/"">Visit our website</a></p>
            </div>
          </div>
        </body>
        </html>
        ";
    }
}