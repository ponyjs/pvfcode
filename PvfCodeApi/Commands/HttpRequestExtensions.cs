using System.Text;
using System.Xml;

namespace PvfCodeApi
{
    /// <summary>
    /// URL操作类
    /// </summary>
    public static class HttpRequestExtensions
    {
        /// <summary>
        /// 获取当前访问链接
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetAbsoluteUri(this HttpRequest request)
        {
            return new StringBuilder()
             .Append(request.Scheme)
             .Append("://")
             .Append(request.Host)
             .Append(request.PathBase)
             .Append(request.Path)
             .Append(request.QueryString)
             .ToString();
        }

        /// <summary>
        /// 获取当前域名 示例：http:www.dnf.group 结尾没有反斜杠
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static string GetBaseUri(this HttpRequest request)
        {
            return new StringBuilder()
             .Append(request.Scheme)
             .Append("://")
             .Append(request.Host)
             .Append(request.PathBase)
             .ToString();
        }

        /// <summary>
        /// 是否为移动浏览器
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public static bool IsMobileBrowser(this HttpRequest request)
        {
            var userAgent = request.UserAgent().ToLower();
            if (string.IsNullOrEmpty(userAgent))
            {
                return false;
            }
            string arrStr = "phone|pad|pod|iPhone|iPod|ios|iPad|Android|Mobile|BlackBerry|IEMobile|MQQBrowser|JUC|Fennec|wOSBrowser|BrowserNG|WebOS|Symbian|Windows Phone";
            var arr = arrStr.Split("|", StringSplitOptions.RemoveEmptyEntries);
            foreach (var item in arr)
            {
                if (userAgent.Contains(item.ToLower()))
                {
                    return true;
                }
            }
            return false;
        }

        public static string UserAgent(this HttpRequest request)
        {
            return request.Headers["User-Agent"];
        }

        public static string ToIP(this HttpContext httpcontext)
        {
            //if (httpcontext.Request.Headers.ContainsKey("X-Forwarded-For"))
            //{
            //    string x_forwarded_for = httpcontext.Request.Headers["X-Forwarded-For"];
            //    if (x_forwarded_for.Any())
            //    {
            //        var ip_list = x_forwarded_for.Split(',', StringSplitOptions.RemoveEmptyEntries);
            //        if (ip_list.Any())
            //        {
            //            return ip_list.First().Trim();
            //        }
            //    }
            //}
            //return "...";
            //如果不是Linux直接用下面的
            var ip = httpcontext.Connection.RemoteIpAddress.ToString();
            if (string.IsNullOrEmpty(ip))
            {
                return "...";
            }
            return ip.Replace("::ffff:", "");
        }

        /// <summary>
        /// 将xml转为WxData对象并返回对象内部的数据
        /// </summary>
        /// <param name="xml">待转换的xml串</param>
        /// <param name="appKey">string</param>
        /// <returns>经转换得到的Dictionary</returns>
        public static SortedDictionary<string, object> FromXml(this string xml)
        {
            var sortedDict = new SortedDictionary<string, object>();

            if (string.IsNullOrEmpty(xml)) return sortedDict;

            XmlDocument xmlDoc = new XmlDocument();
            xmlDoc.LoadXml(xml);
            XmlNode xmlNode = xmlDoc.FirstChild; //获取到根节点<xml>
            XmlNodeList nodes = xmlNode.ChildNodes;
            foreach (XmlNode xn in nodes)
            {
                XmlElement xe = (XmlElement)xn;
                sortedDict[xe.Name] = xe.InnerText;
            }

            return sortedDict;
        }
    }
}