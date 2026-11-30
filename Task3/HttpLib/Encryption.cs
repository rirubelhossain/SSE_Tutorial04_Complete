using System.Security.Cryptography;
using System.Text;
namespace HttpLib;
// Retains the assignment's MD5/TripleDES-ECB scheme for interoperability only.
// This legacy teaching cipher is not suitable for production security.
public static class Encryption {
 public static string Encrypt(string input,string key) {
  using var cipher=TripleDES.Create();cipher.Key=MD5.HashData(Encoding.UTF8.GetBytes(key));cipher.Mode=CipherMode.ECB;cipher.Padding=PaddingMode.PKCS7;
  using var transform=cipher.CreateEncryptor();byte[] bytes=Encoding.UTF8.GetBytes(input);return Convert.ToBase64String(transform.TransformFinalBlock(bytes,0,bytes.Length));
 }
 public static string Decrypt(string input,string key) {
  using var cipher=TripleDES.Create();cipher.Key=MD5.HashData(Encoding.UTF8.GetBytes(key));cipher.Mode=CipherMode.ECB;cipher.Padding=PaddingMode.PKCS7;
  using var transform=cipher.CreateDecryptor();byte[] bytes=Convert.FromBase64String(input);return Encoding.UTF8.GetString(transform.TransformFinalBlock(bytes,0,bytes.Length));
 }
}
