<%@ WebHandler Language="C#" Class="CaptchaHandler" %>

using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Web;
using System.Web.SessionState;

public class CaptchaHandler : IHttpHandler, IRequiresSessionState
{
    public void ProcessRequest(HttpContext context)
    {
        string captchaText = GenerateRandomCode(6);
        context.Session["CaptchaCode"] = captchaText;
        byte[] imageBytes = GenerateCaptchaImage(captchaText);
        context.Response.ContentType = "image/png";
        context.Response.BinaryWrite(imageBytes);
    }

    private string GenerateRandomCode(int length)
    {
        const string chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        Random random = new Random();
        char[] result = new char[length];
        // Gets each character
        for (int i = 0; i < length; i++)
        {
            result[i] = chars[random.Next(chars.Length)];
        }
        return new string(result);
    }

    private byte[] GenerateCaptchaImage(string text)
    {
        // Creates a bitmap for the captcha
        int width = 200;
        int height = 60;
        Bitmap bitmap = new Bitmap(width, height);
        Graphics graphics = Graphics.FromImage(bitmap);
        Random random = new Random();
        
        graphics.Clear(Color.White); // Fills the graphic background
        
        Pen noisePen = new Pen(Color.LightGray, 1);
        for (int i = 0; i < 10; i++)
        {
            graphics.DrawLine(noisePen, random.Next(width), random.Next(height), random.Next(width), random.Next(height)); // Adds lines to the captcha
        }
        
        for (int i = 0; i < 100; i++)
        {
            bitmap.SetPixel(random.Next(width), random.Next(height), Color.FromArgb(random.Next(256), random.Next(256), random.Next(256))); // Creates dots in the captcha
        }
        
        Font font = new Font("Arial", 24, FontStyle.Bold);
        SolidBrush brush = new SolidBrush(Color.DarkBlue);
        
        // Randomizes letter position
        for (int i = 0; i < text.Length; i++)
        {
            float x = 10 + (i * 30) + random.Next(-5, 5);
            float y = 15 + random.Next(-5, 5);
            GraphicsState state = graphics.Save();
            graphics.TranslateTransform(x, y);
            graphics.RotateTransform(random.Next(-15, 15));
            graphics.DrawString(text[i].ToString(), font, brush, 0, 0);
            graphics.Restore(state);
        }
        
        
        MemoryStream ms = new MemoryStream();
        bitmap.Save(ms, ImageFormat.Png);
        byte[] imageBytes = ms.ToArray();

        // Cleans up the image 
        graphics.Dispose();
        bitmap.Dispose();
        ms.Dispose();

        return imageBytes; // retuns the final image
    }

    public bool IsReusable
    {
        get { return false; }
    }
}