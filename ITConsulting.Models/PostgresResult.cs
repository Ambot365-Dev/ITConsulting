using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models
{
    public class PostgresResult
    {

        private bool success;
        private bool isShowExceptionMessage = true;
        private object rowUniqueId = "";
        private Dictionary<string, object>? rowUniqueIdCollection;

        public PostgresResult()
        {

        }

        public PostgresResult(bool isShowExceptionMessage)
        {
            this.isShowExceptionMessage = isShowExceptionMessage;
        }

        public bool Success { get; set; }

        public bool IsShowExceptionMessage { get; set; }

        public int RowsAffected { get; set; }

        public object RowUniqueId { get; set; }

        public DataSet TableSet { get; set; }
        /// <summary>
        /// Get Data Table Object
        /// </summary>
        public DataTable Table { get; set; }
        public object Scalar { get; set; }

        public Dictionary<string, object> RowUniqueIdCollection
        {
            get
            {
                rowUniqueIdCollection ??= new Dictionary<string, object>();
                return rowUniqueIdCollection;
            }
            set
            {
                success = true;
                rowUniqueIdCollection = value;
            }
        }

        public object ReturnValue { get; set; }

        #region IDisposable Members

        public void Dispose()
        {
            GC.Collect();
        }

        #endregion
    }
}
