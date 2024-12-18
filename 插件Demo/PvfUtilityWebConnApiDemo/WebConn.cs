using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace PvfUtilityWebApi
{
    public enum ConnType
    {
        GET,
        POST,
        PUT,
        DELETE
    }
    public class WebConn
    {
        /// <summary>
        /// GET方法
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string HttpRequestGet(string path)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(path);
                request.Method = ConnType.GET.ToString();

                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    string reponseString = sr.ReadToEnd();
                    sr.Close();

                    if (reponseString.Contains("请先载入PVF封包"))
                    {
                        return null;
                    }

                    if (!string.IsNullOrEmpty(reponseString))
                    {
                        return reponseString;
                    }
                    else
                    { return null; }

                }
            }
            catch (Exception)
            {
                //throw new Exception(WebConnectionStatus.ExcptionMessage);

                return null;
            }
        }
        /// <summary>
        /// POST方法
        /// </summary>
        /// <param name="path"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string HttpRequestPost(string path, string json)
        {
            var reponseString = string.Empty;
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(path);
                request.Method = ConnType.POST.ToString();
                request.ContentType = "application/json";
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                request.ContentLength = bytes.Length;
                Stream stream = request.GetRequestStream();
                stream.Write(bytes, 0, bytes.Length);
                stream.Close();
                using (HttpWebResponse reponse = (HttpWebResponse)request.GetResponse())
                {
                    var sr = new StreamReader(reponse.GetResponseStream(), Encoding.UTF8);
                    reponseString = sr.ReadToEnd();
                    if (!string.IsNullOrEmpty(reponseString))
                    {
                        return reponseString;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return reponseString;
        }

        /// <summary>
        /// PUT方法
        /// </summary>
        /// <param name="path"></param>
        /// <param name="json"></param>
        /// <returns></returns>
        public static string HttpRequestToPut(string path, string json)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(path);
                request.Method = ConnType.PUT.ToString();
                request.Credentials = CredentialCache.DefaultCredentials;
                request.ContentType = "application/json";
                byte[] bytes = Encoding.UTF8.GetBytes(json);
                request.ContentLength = bytes.Length;
                Stream stream = request.GetRequestStream();
                stream.Write(bytes, 0, bytes.Length);
                stream.Close();
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    var responseString = sr.ReadToEnd();
                    if (!string.IsNullOrEmpty(responseString))
                    {
                        return responseString;
                    }

                }



            }
            catch (Exception ex)
            {
                throw ex;
            }
            return "";
        }
        /// <summary>
        /// DELETE方法
        /// </summary>
        /// <param name="path"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static string HttpRequestToDelete(string path)
        {
            try
            {
                HttpWebRequest request = (HttpWebRequest)WebRequest.Create(path);
                request.Method = ConnType.DELETE.ToString();
                request.Credentials = CredentialCache.DefaultCredentials;
                request.ContentType = "application/json";
                request.Accept = "application/json";
                using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
                {
                    var sr = new StreamReader(response.GetResponseStream(), Encoding.UTF8);
                    var responseString = sr.ReadToEnd();
                    if (!string.IsNullOrEmpty(responseString))
                    {
                        return responseString;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception(ex.Message);
            }
            return "";
        }

    }
}
