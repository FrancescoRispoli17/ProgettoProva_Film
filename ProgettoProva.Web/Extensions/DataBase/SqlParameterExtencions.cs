using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using System.Web;

namespace ProgettoProva.Web.Extensions.DataBase
{
    public static class SqlParameterExtencions
    {
        public static void AddParameterWithValue(this SqlParameterCollection parameters, string parameterName, object value)
        {

            if (value == null)
            {
                parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else
            {
                parameters.AddWithValue(parameterName, value);
            }
            //commandParamemeters.AddWithValue(parameterName, value?? DBNull.Value);
        }

        public static void BindParameters(this SqlParameterCollection parameterCollection, Dictionary<string, object> parameters)
        {
            //parameters.Count(); conta senza ciclare
            foreach (KeyValuePair<string, object> parameter in parameters)
            {
                parameterCollection.AddParameterWithValue(parameter.Key, parameter.Value);
            }
        }
        public static void BindParameters(this SqlParameterCollection parametersCollection, object obj)
        {
            BindParameters(parametersCollection, obj, new string[0]);
        }

        public static void BindParameters(this SqlParameterCollection parametersCollection, object obj, string[] propToExclude = null)
        {
            if (parametersCollection == null)
            {
                throw new ArgumentNullException(nameof(parametersCollection));
            }
            if (obj == null)
            {
                throw new ArgumentNullException("obj");
            }
            if (propToExclude == null)
            {
                throw new ArgumentNullException("propToExclude");
            }
            PropertyInfo[] properties = obj.GetType().GetProperties();

            //if(propToExclude==null)
            //    propToExclude = new string[0];

            foreach (PropertyInfo property in properties)
            {
                string paramName = property.Name;

                //if (propToExclude!=null&&propToExclude.Contains(paramName)) sintassi milgiore sotto
                //    continue;
                //if (propToExclude?.Contains(paramName) ??false)
                if (propToExclude.Contains(paramName))
                    continue;

                object paramValue = property.GetValue(obj);

                parametersCollection.AddParameterWithValue(paramName, paramValue);
            }
        }

    }
}