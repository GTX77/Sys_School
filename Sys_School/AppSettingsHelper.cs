using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace Sys_School
{
    public static class AppSettingsHelper
    {
        private static readonly string ServerFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "server.txt");

        // قراءة اسم السيرفر
        public static string GetServerName()
        {
            if (!File.Exists(ServerFilePath))
            {
                // إذا لم يوجد الملف، نعيد اسم السيرفر الافتراضي
                return @".\SQLEXPRESS";
            }

            return File.ReadAllText(ServerFilePath).Trim();
        }

        // حفظ اسم السيرفر
        public static void SetServerName(string serverName)
        {
            File.WriteAllText(ServerFilePath, serverName.Trim());
        }
    }
}
