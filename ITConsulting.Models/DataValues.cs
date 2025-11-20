using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ITConsulting.Models
{
    public class DataValueBase(string fieldName, string fieldValue, EnumCommand.DataType dataType)
    {
        public string FieldName { set; get; } = fieldName;

        public string FieldValue { set; get; } = fieldValue;
        public EnumCommand.DataType FieldDataType { set; get; } = dataType;
    }
    /// <summary>
    /// Store the Values in the List object 
    /// </summary>
    public class DataValue
    {
        private List<DataValueBase> DataItem = new();
        public int Count => DataItem.Count;
        public DataValueBase this[int index]
        {
            get => DataItem[index];
        }
        public void Add(string fieldName, string fieldValue, EnumCommand.DataType dataType = EnumCommand.DataType.Varchar)
        {
            DataItem.Add(new DataValueBase(fieldName, fieldValue, dataType));
        }
        public void Add(string fieldName, object fieldValue, EnumCommand.DataType dataType = EnumCommand.DataType.Varchar)
        {
            Add(fieldName, fieldValue.ToString(), dataType);
        }
        public DataValueBase GetItem(int index)
        {
            return DataItem[index];
        }

        // Added by Justine on 23-Nov-2017 - Get Index by Field name  
        public DataValueBase GetItem(string byKey)
        {

            var index = 0;
            try
            {
                index = DataItem.FindIndex(a => a.FieldName == byKey);
            }
            catch (Exception)
            {
            }

            return DataItem[index];
        }
        // Added by Justine on 23-Nov-2017 - Get Index by Field name  
        public string GetItembyName(string byKey = "")
        {

            var index = 0;
            var FieldValue = string.Empty;
            try
            {
                index = DataItem.FindIndex(a => a.FieldName == byKey);
                FieldValue = DataItem[index].FieldValue;
            }
            catch (Exception)
            {
            }

            return FieldValue;
        }
        public void Clear()
        {
            DataItem.Clear();
        }
        public void Remove(DataValueBase dv)
        {
            DataItem.Remove(dv);
        }
        public void RemoveItem(int index)
        {
            DataItem.RemoveAt(index);
        }
        public void RemoveItem(string byKey)
        {
            var index = 0;
            try
            {
                index = DataItem.FindIndex(a => a.FieldName == byKey);
            }
            catch (Exception)
            {
            }
            DataItem.RemoveAt(index);
        }
        public IEnumerator GetEnumerator()
        {
            return DataItem.GetEnumerator();
        }

        public IEnumerable<object> GetList<T>(string v)
        {
            throw new NotImplementedException();
        }
    }
}
