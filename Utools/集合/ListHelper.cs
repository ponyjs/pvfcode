using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Utools
{
    /// <summary>
    /// 集合操作类
    /// </summary>
    public static class ListHelper
    {
        /// <summary>
        /// 调换 物品位置
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="target"></param>
        /// <param name="source"></param>
        /// <param name="items"></param>
        public static void SwapItem<T>(this IList<T> items, T target, T source)
        {
            int targetIndex = items.IndexOf(target);
            int sourceIndex = items.IndexOf(source);
            var temp = items[targetIndex];
            items[targetIndex] = items[sourceIndex];
            items[sourceIndex] = temp;
        }

        public static void SwapItem<T>(this IList<T> source, T target, IList<T> list)
        {
            int targetIndex = source.IndexOf(target);
            //在source中 从target的前面开始插入 list list本身包含在source中 还需要从后面移除
            for (int i = 0; i < list.Count; i++)
            {
                source.Insert(targetIndex + i, list[i]);
            }
            for (int i = 0; i < list.Count; i++)
            {
                source.Remove(list[i]);
            }
        }

        /// <summary>
        /// 随机打乱LIST
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static List<T> RandomSortList<T>(this List<T> list)
        {
            var random = new Random();
            var newList = new List<T>();
            foreach (var item in list)
            {
                newList.Insert(random.Next(newList.Count), item);
            }
            return newList;
        }

        /// <summary>
        /// ASCII码从小到大排序（字典序）
        /// </summary>
        /// <param name="paramsMap"></param>
        /// <returns></returns>
        public static String GetParamSrc(Dictionary<string, string> paramsMap)
        {
            var vDic = (from objDic in paramsMap orderby objDic.Key ascending select objDic);
            StringBuilder str = new();
            foreach (KeyValuePair<string, string> kv in vDic)
            {
                string pkey = kv.Key;
                string pvalue = kv.Value;
                str.Append(pkey + "=" + pvalue + "&");
            }

            String result = str.ToString().Substring(0, str.ToString().Length - 1);
            return result;
        }

        /// <summary>
        /// 提取list某个成员为list 确保list不能为NULL
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <typeparam name="T2"></typeparam>
        /// <param name="list"></param>
        /// <param name="selector"></param>
        /// <returns></returns>
        public static List<Tresult> MemberToList<TSource, Tresult>(this List<TSource> list, Func<TSource, Tresult> selector)
        {
            return list.Select(selector).ToList();
        }

        /// <summary>
        /// LIST转 string
        /// </summary>
        /// <typeparam name="Tsoure"></typeparam>
        /// <param name="list"></param>
        /// <param name="separator">区分字符</param>
        /// <returns></returns>
        public static string ListToString<Tsoure>(this IEnumerable<Tsoure> list, string separator)
        {
            return string.Join(separator, list);
        }

        /// <summary>
        /// List去重复
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="list"></param>
        /// <returns></returns>
        public static HashSet<T> ToHasSetNew<T>(this List<T> list)
        {
            if (list == null)
            {
                return null;
            }
            return list.ToHashSet<T>();
        }

        /// <summary>
        /// 拆分LIST
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="source"></param>
        /// <param name="chunkSize"></param>
        /// <returns></returns>
        public static List<List<T>> ChunkBy<T>(this List<T> source, int chunkSize)
        {
            return source
                .Select((x, i) => new { Index = i, Value = x })
                .GroupBy(x => x.Index / chunkSize)
                .Select(x => x.Select(v => v.Value).ToList())
                .ToList();
        }
    }
}