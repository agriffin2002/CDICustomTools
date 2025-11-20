using System;
using System.Collections.Generic;
using System.Text;
using System.Data;


namespace CDI_Custom_Tools
{
    public class clsDataFunctions
    {
        public static object Nz(object value, object valueIfNull)
        {
            if (value == DBNull.Value)
                return valueIfNull;
            else
                return value;
        }
    }
}
