using Azure.Core;
using Microsoft.Extensions.Configuration;
using ModelLayer;
using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Security.Cryptography;
using System.Text;

namespace InfrastructrureLayer
{
    public class ConfigContext
    {
        #region Database connection string
        public static string ConnectionString
        {
            get
            {
                var builder = new ConfigurationBuilder()
                              .SetBasePath(Directory.GetCurrentDirectory())
                              .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                IConfiguration configuration = builder.Build();

                // Now you can access configuration values:
                return configuration.GetConnectionString("DataConnection");
            }
        }
        #endregion

        #region Get IPAddress
        public static string GetIPAddress()
        {
            return Convert.ToString(Dns.GetHostEntry(Dns.GetHostName()).AddressList[0]);            
        }
        #endregion

        #region MD5Hash
        public static string MD5Hash(string text)
        {
            MD5 md5 = new MD5CryptoServiceProvider();
            //compute hash from the bytes of text  
            md5.ComputeHash(ASCIIEncoding.ASCII.GetBytes(text));

            //get hash result after compute it  
            byte[] result = md5.Hash;

            StringBuilder strBuilder = new StringBuilder();
            for (int i = 0; i < result.Length; i++)
            {
                //change it into 2 hexadecimal digits  
                //for each byte  
                strBuilder.Append(result[i].ToString("x2"));
            }

            return strBuilder.ToString();
        }
        #endregion
    }
}
