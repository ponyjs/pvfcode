using Newtonsoft.Json;
using System;
using System.Reflection;

namespace Utools
{
    /// <summary>
    /// 对象操作类
    /// </summary>
    public static class ObjectConversion
    {

        public static T JsonToObject<T>(this string json)
        {
            return JsonConvert.DeserializeObject<T>(json);
        }
        /// <summary>
        /// 深拷贝对象
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T DeepCopy<T>(this T obj)
        {
            //如果是字符串或值类型则直接返回
            if (obj == null || obj is string || obj.GetType().IsValueType) return obj;

            object retval = Activator.CreateInstance(obj.GetType());
            System.Reflection.FieldInfo[] fields = obj.GetType().GetFields(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);
            foreach (System.Reflection.FieldInfo field in fields)
            {
                try { field.SetValue(retval, DeepCopy(field.GetValue(obj))); }
                catch { }
            }
            return (T)retval;
        }

        /// <summary>
        /// 转换成 long 失败返回-1
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static long ToLong(this object obj)
        {
            try
            {
                return Convert.ToInt64(obj);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        /// <summary>
        /// 转换成 int 失败返回-1
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static int ToInt(this object obj)
        {
            try
            {
                return Convert.ToInt32(obj);
            }
            catch (Exception)
            {
                return -1;
            }
        }

        public static bool ToBoolen(this object obj)
        {
            if (obj == null)
            {
                return false;
            }
            return bool.TryParse(obj.ToString(), out var val) ? val : false;
        }
        public static string ToJson(this object obj)
        {
            return JsonConvert.SerializeObject(obj);
        }

        public static string XmlToJson(this string xmlStr)
        {
            System.Xml.XmlDocument doc = new System.Xml.XmlDocument(); //new 一个xml文档 使之标准化不new 会出错哦
            doc.LoadXml(xmlStr); //吧结果加载到xml 文档里
            return JsonConvert.SerializeXmlNode(doc); //这个方法很重要
        }
    }
}