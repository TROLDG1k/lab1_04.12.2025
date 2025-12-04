using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Security.Cryptography;
namespace nnnnn
{
    internal class SHA256Builder
    {
        public static string ConvertToHash(string text)
        {
            SHA256 sHA = SHA256.Create();
            byte[] bytes = Encoding.ASCII.GetBytes(text);
            byte[] hash = sHA.ComputeHash(bytes);
            StringBuilder sb = new StringBuilder();
            foreach (byte h in hash)
                sb.Append(h.ToString("X2"));
            return sb.ToString();
        }
    }
}
