using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace ProgettoProva.Web.Extensions.DataBase
{
    public static class SqlCommandExtensions
    {
        public static void AddParameterWithValue(this SqlCommand command, string parameterName, object value){
            
            if(value == null)
            {
                command.Parameters.AddWithValue(parameterName, DBNull.Value);
            }
            else
            {
                command.Parameters.AddWithValue (parameterName, value);
            }
        }     
    }
}