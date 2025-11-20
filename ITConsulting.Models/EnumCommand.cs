using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models
{
    public class EnumCommand
    {
        public enum DataType
        {
            Boolean,
            Date,
            Integer,
            Double,
            Smallint,
            Varchar,
            Timestamp,
            Text
        }
        public enum NpgSQLType
        {
            Text,
            StoredProcedure
        }
        public enum DataSource
        {
            DataSet,
            DataTable,
            Scalar
        }
    }
}
