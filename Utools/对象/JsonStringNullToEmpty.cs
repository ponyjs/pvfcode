using System.Linq;

namespace Utools
{
    /// <summary>
    /// 實作Newtonsoft.Json的DefaultContractResolver
    /// </summary>
    public class JsonStringNullToEmpty : Newtonsoft.Json.Serialization.DefaultContractResolver
    {
        public JsonStringNullToEmpty()
        { }

        protected override System.Collections.Generic.IList<Newtonsoft.Json.Serialization.JsonProperty> CreateProperties(System.Type oType, Newtonsoft.Json.MemberSerialization oMS)
        {
            return oType.GetProperties().Select(oP =>
            {
                var oJP = base.CreateProperty(oP, oMS);
                oJP.ValueProvider = new JsonStringNullToEmptyValueProvider(oP);
                return oJP;
            }).ToList();
        }
    }

    /// <summary>
    /// 實作Newtonsoft.Json的IValueProvider
    /// </summary>
    internal class JsonStringNullToEmptyValueProvider : Newtonsoft.Json.Serialization.IValueProvider
    {
        private System.Reflection.PropertyInfo _oMemberInfo;

        //建構子（將成員資訊帶入成為內部變數）
        public JsonStringNullToEmptyValueProvider(System.Reflection.PropertyInfo oMI)
        { _oMemberInfo = oMI; }

        //實作IValueProvider介面的寫入動作
        public void SetValue(object oTarget, object oValue)
        { _oMemberInfo.SetValue(oTarget, oValue); }

        //實作IValueProvider介面的寫入動作
        public object GetValue(object oTarget)
        {
            //設定回傳變數
            object oResult = _oMemberInfo.GetValue(oTarget);
            //若成員為字串型態，就處理他
            if (_oMemberInfo.PropertyType == typeof(System.String) && oResult == null) oResult = string.Empty;
            //若成員為表格型態，就進入巡訪
            if (_oMemberInfo.PropertyType == typeof(System.Data.DataTable))
            {
                System.Data.DataTable oDT = (System.Data.DataTable)oResult;
                foreach (System.Data.DataRow oDR in oDT.Rows)
                {
                    foreach (System.Data.DataColumn oDC in oDT.Columns)
                    {
                        if (oDC.DataType == typeof(System.String))
                        {
                            oDR[oDC.ColumnName] = oDR[oDC.ColumnName] as string ?? string.Empty;
                        }
                    }
                }
                oResult = oDT;
            }
            //回傳結果
            return oResult;
        }
    }
}