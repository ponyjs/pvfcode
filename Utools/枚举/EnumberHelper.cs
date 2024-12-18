using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Utools
{
    public class EnumberHelper
    {
        /// <summary>
        /// 枚举转集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <returns></returns>
        public static List<EnumberEntity> EnumToList<T>()
        {
            List<EnumberEntity> list = new List<EnumberEntity>();

            foreach (var e in Enum.GetValues(typeof(T)))
            {
                EnumberEntity m = new EnumberEntity();
                object[] objArr = e.GetType().GetField(e.ToString()).GetCustomAttributes(typeof(DescriptionAttribute), true);
                if (objArr != null && objArr.Length > 0)
                {
                    DescriptionAttribute da = objArr[0] as DescriptionAttribute;
                    m.Desction = da.Description;
                }
                m.EnumValue = Convert.ToInt32(e);
                m.EnumName = e.ToString();
                list.Add(m);
            }
            return list;
        }

        /// <summary>
        /// 字符串转枚举
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <returns></returns>
        public static T StringToEnum<T>(string obj)
        {
            return (T)Enum.Parse(typeof(T), obj);
        }
  
    /// <summary>
    /// 枚举转枚举集合
    /// </summary>
    /// <returns></returns>
        public static List<T> EnumToEnumList<T>()
        {
            List<T> result = new List<T>();
            foreach (var item in Enum.GetValues(typeof(T)))
            {
                result.Add((T)Enum.Parse(typeof(T), item.ToString()));
            }
            return result;
        }
    }

    public class EnumberEntity
    {
        /// <summary>
        /// 枚举的描述
        /// </summary>
        public string Desction { set; get; }

        /// <summary>
        /// 枚举名称
        /// </summary>
        public string EnumName { set; get; }

        /// <summary>
        /// 枚举对象的值
        /// </summary>
        public int EnumValue { set; get; }
    }
}