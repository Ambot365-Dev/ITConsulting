using Microsoft.Extensions.Configuration;
using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Data;
using ITConsulting.Models;
using ITConsulting.Framework.Helper;

namespace ITConsulting.DBEngine
{
    public interface IPostgresHandler
    {
        //PostgresResult FetchData(string query, DataValue? dv = null, EnumCommand.DataSource dataSourceType = EnumCommand.DataSource.DataTable, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text);
        //ResultArgs ExecuteCommand(string query, DataValue? dv = null, bool getlastinsert_ID = false, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text, string spOutput = "@ReturnValue");
        //object ExecuteScalar(string query, DataValue? dv = null, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text);
        Task<PostgresResult> ExecuteFetchDataAsync(string query, DataValue? dv = null, EnumCommand.DataSource dataSourceType = EnumCommand.DataSource.DataTable, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text);
        Task<PostgresResult> ExecuteCommandAsync(string query, DataValue? dv = null, bool getlastinsert_ID = false, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text, string spOutput = "@ReturnValue");
        Task<object> ExecuteScalarAsync(string query, DataValue? dv = null, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text);
    }
    public class PostgresHandler : IPostgresHandler, IDisposable
    {
        private readonly NpgsqlConnection connection;

        public PostgresHandler(IConfiguration configuration)
        {
            connection = new NpgsqlConnection(configuration.GetConnectionString("ConnString"));
        }

        public PostgresHandler()
        {
        }

        private NpgsqlConnection OpenConnection()
        {
            try
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
                connection.Open();
            }
            catch (InvalidOperationException)
            {
            }
            catch (Exception)
            {
            }
            return connection;
        }

        #region Local methods

        /// <summary>
        /// This method helps in closing the connection
        /// </summary>
        private void CloseConnection()
        {
            if (connection != null)
            {
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        /// <summary>
        /// Get the .Net Data Type and return the corresponding SqlDbType Datatype
        /// </summary>
        /// <param name="fieldType">.Net DataType Enumerator</param>
        /// <returns>
        /// NpgsqlDbType
        /// </returns>
        private NpgsqlDbType GetNpgsqlFieldType(EnumCommand.DataType fieldType)
        {
            return fieldType switch
            {
                EnumCommand.DataType.Double => NpgsqlDbType.Double,
                EnumCommand.DataType.Integer => NpgsqlDbType.Integer,
                EnumCommand.DataType.Varchar => NpgsqlDbType.Varchar,
                EnumCommand.DataType.Date => NpgsqlDbType.Date,
                EnumCommand.DataType.Smallint => NpgsqlDbType.Smallint,
                EnumCommand.DataType.Timestamp => NpgsqlDbType.Timestamp,
                EnumCommand.DataType.Text => NpgsqlDbType.Text,
                EnumCommand.DataType.Boolean => NpgsqlDbType.Boolean,
                _ => NpgsqlDbType.Char,
            };
        }
        /// <summary>
        /// Add the parameter name, value and data type to the MyNpgsql Command Object
        /// </summary>
        /// <param name="dv">DataValue Object</param>
        /// <param name="query">The Insert,Update,Delete or Select Query</param>
        /// <param name="connection">The connection.</param>
        /// <param name="NpgsqlType">Type of the Npgsql.</param>
        /// <returns>
        /// MySql Command
        /// </returns>
        private NpgsqlCommand SetSqlCommand(DataValue dv, string query, NpgsqlCommand command)
        {
            if (dv != null)
            {
                string Param = "";
                string FieldName = "";
                foreach (DataValueBase dvBase in dv)
                {
                    try
                    {
                        FieldName = dvBase.FieldName;
                        Param = GetParameter(query, FieldName);
                        if (Param != string.Empty)
                        {
                            NpgsqlParameter Parameter = new NpgsqlParameter(Param, GetNpgsqlFieldType(dvBase.FieldDataType));
                            if (dvBase.FieldValue != string.Empty)
                            {
                                if (Parameter.NpgsqlDbType == NpgsqlDbType.Integer)
                                {
                                    Parameter.Value = Convert.ToInt32(dvBase.FieldValue);
                                }
                                else if (Parameter.NpgsqlDbType == NpgsqlDbType.Double)
                                {
                                    Parameter.Value = Convert.ToDouble(dvBase.FieldValue);
                                }
                                else if (Parameter.NpgsqlDbType == NpgsqlDbType.Boolean)
                                {
                                    Parameter.Value = Convert.ToBoolean(dvBase.FieldValue);
                                }
                                else if (Parameter.NpgsqlDbType == NpgsqlDbType.Date)
                                {
                                    Parameter.Value = DateTime.Parse(dvBase.FieldValue);
                                }
                                else
                                {
                                    Parameter.Value = dvBase.FieldValue;
                                }
                            }
                            else
                            {
                                Parameter.Value = DBNull.Value;
                            }
                            command.Parameters.Add(Parameter);
                        }
                    }
                    catch (Exception ex)
                    {
                        throw;
                    }
                }
            }
            return command;
        }

        /// <summary>
        /// Check a parameter is available in the query
        /// </summary>
        /// <param name="query">The Select,Insert,Update or Delete Query</param>
        /// <param name="fieldName">The Filed Name</param>
        /// <param name="sqlType">Type of the SQL.</param>
        /// <returns>
        /// if the query contains the field,it return the filed name other wise returns the empty
        /// </returns>
        private string GetParameter(string query, string fieldName)
        {
            string param = "@" + fieldName;
            param = query.Contains(fieldName) ? param : string.Empty;
            return param;
        }

        #endregion

        #region Interface methods
        public PostgresResult FetchData(string query, DataValue? dv = null, EnumCommand.DataSource dataSourceType = EnumCommand.DataSource.DataTable, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text)
        {
            PostgresResult result = new PostgresResult();
            OpenConnection();
            NpgsqlDataAdapter adapter;
            NpgsqlCommand? command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                command = new NpgsqlCommand(query, conn);
                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                try
                {
                    if (conn.State == ConnectionState.Open && command != null)
                    {
                        switch (dataSourceType)
                        {
                            case EnumCommand.DataSource.DataSet:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataSet dSource = new DataSet();
                                    result.RowsAffected = adapter.Fill(dSource);
                                    result.TableSet = dSource;
                                    result.Success = true;
                                    break;
                                }
                            case EnumCommand.DataSource.DataTable:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataTable dSource = new DataTable();
                                    result.RowsAffected = adapter.Fill(dSource);
                                    result.Table = dSource;
                                    result.Success = true;
                                    break;
                                }
                            case EnumCommand.DataSource.Scalar:
                                {
                                    result.Scalar = command.ExecuteScalar();
                                    if (result.Scalar != null)
                                    {
                                        result.RowsAffected = 1;
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.RowsAffected = 0;
                                        result.Success = true;
                                    }

                                    break;
                                }
                            default:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataTable dSource = new DataTable();
                                    result.RowsAffected = adapter.Fill(dSource);
                                    result.Success = true;
                                    break;
                                }
                        }
                    }
                }
                catch (Exception)
                {
                    result.Success = false;
                }
                finally
                {
                    CloseConnection();
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
            }
            finally
            {
                command?.Dispose();
                command = null;
                CloseConnection();
            }
            CloseConnection();
            return result;
        }
        public PostgresResult ExecuteCommand(string query, DataValue? dv = null, bool getlastinsert_ID = false, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text, string spOutput = "id")
        {
            PostgresResult result = new PostgresResult();
            result.Success = false;
            NpgsqlCommand? command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                if (getlastinsert_ID)
                {
                    command = new NpgsqlCommand(query + " RETURNING " + spOutput, conn);
                }
                else
                {
                    command = new NpgsqlCommand(query, conn);
                }
                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (getlastinsert_ID)
                {
                    result.RowUniqueId = command.ExecuteScalar().ToString();
                    result.RowsAffected = ConversionHelper.ToInt32(result.RowUniqueId) > 0 ? 1 : 0;
                }
                else
                {
                    result.RowsAffected = command.ExecuteNonQuery();
                }
                result.Success = true;

            }
            catch (InvalidOperationException ex)
            {
                //throw new InvalidOperationException("Problem in Execute Command " + iex.Message, iex);
                result.RowsAffected = ex.Message.Contains("foreign keys", StringComparison.CurrentCultureIgnoreCase) ? -1 : ex.Message.Contains("integrity constraint", StringComparison.CurrentCultureIgnoreCase) ? -2 : 0;
            }
            catch (Exception ex)
            {
                //integrity constraint - This will be thrown when you try to insert NULL value to non nullable column
                //foreign key/reference constraint - This is for foreign key constraint.

                result.RowsAffected = ex.Message.Contains("integrity constraint", StringComparison.CurrentCultureIgnoreCase) ? -1 : ex.Message.Contains("reference constraint", StringComparison.CurrentCultureIgnoreCase) ? -2 : 0;
            }
            finally
            {
                command?.Dispose();
                command = null;
                CloseConnection();
            }
            return result;
        }
        public object ExecuteScalar(string query, DataValue? dv = null, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text)
        {
            object ScalarValue = new object();
            NpgsqlCommand command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                command = new NpgsqlCommand(query, conn);
                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                Object obj = command.ExecuteScalar();
                if (obj != null)
                {
                    ScalarValue = obj.ToString();
                }
            }
            catch (InvalidOperationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                command?.Dispose();
                CloseConnection();
            }
            return ScalarValue;
        }
        public void Dispose()
        {
            GC.SuppressFinalize(this);
        }
        public async Task<PostgresResult> ExecuteFetchDataAsync(string query, DataValue? dv = null, EnumCommand.DataSource dataSourceType = EnumCommand.DataSource.DataTable, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text)
        {
            PostgresResult result = new PostgresResult();
            NpgsqlDataAdapter adapter;
            NpgsqlCommand? command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                command = new NpgsqlCommand(query, conn);
                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                try
                {
                    if (conn.State == ConnectionState.Open && command != null)
                    {
                        switch (dataSourceType)
                        {
                            case EnumCommand.DataSource.DataSet:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataSet dsTableSet = new DataSet();
                                    result.RowsAffected = await Task.Run(() => adapter.Fill(dsTableSet));
                                    result.TableSet = dsTableSet;
                                    result.Success = true;
                                    break;
                                }
                            case EnumCommand.DataSource.DataTable:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataTable dtTable = new DataTable();
                                    result.RowsAffected = await Task.Run(() => adapter.Fill(dtTable));
                                    result.Table = dtTable;
                                    result.Success = true;
                                    break;
                                }
                            case EnumCommand.DataSource.Scalar:
                                {
                                    result.Scalar = await command.ExecuteScalarAsync();
                                    if (result.Scalar != null)
                                    {
                                        result.RowsAffected = 1;
                                        result.Success = true;
                                    }
                                    else
                                    {
                                        result.RowsAffected = 0;
                                        result.Success = true;
                                    }

                                    break;
                                }
                            default:
                                {
                                    adapter = new NpgsqlDataAdapter(command);
                                    DataTable dtTable = new DataTable();
                                    result.RowsAffected = await Task.Run(() => adapter.Fill(dtTable));
                                    result.Table = dtTable;
                                    break;
                                }
                        }
                    }
                }
                catch (Exception)
                {
                    result.Success = false;
                }
                finally
                {
                    CloseConnection();
                }
            }
            catch (Exception ex)
            {
                result.Success = false;
            }
            finally
            {
                command?.Dispose();
                command = null;
                CloseConnection();
            }
            return result;
        }
        public async Task<PostgresResult> ExecuteCommandAsync(string query, DataValue? dv = null, bool getlastinsert_ID = false, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text, string spOutput = "@ReturnValue")
        {
            PostgresResult result = new PostgresResult();
            result.Success = false;
            NpgsqlCommand? command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                if (getlastinsert_ID)
                {
                    command = new NpgsqlCommand(query, conn);
                }
                else
                {
                    command = new NpgsqlCommand(query, conn);
                }

                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (getlastinsert_ID)
                {
                    result.RowUniqueId = command.ExecuteScalar().ToString();
                    result.RowsAffected = ConversionHelper.ToInt32(result.RowUniqueId) > 0 ? 1 : 0;
                }
                else
                {
                    result.RowsAffected = command.ExecuteNonQuery();
                }
                result.Success = true;

            }
            catch (InvalidOperationException ex)
            {
                //throw new InvalidOperationException("Problem in Execute Command " + iex.Message, iex);
                result.RowsAffected = ex.Message.Contains("foreign keys", StringComparison.CurrentCultureIgnoreCase) ? -1 : ex.Message.Contains("integrity constraint", StringComparison.CurrentCultureIgnoreCase) ? -2 : 0;
            }
            catch (Exception ex)
            {
                //integrity constraint - This will be thrown when you try to insert NULL value to non nullable column
                //foreign key/reference constraint - This is for foreign key constraint.

                result.RowsAffected = ex.Message.Contains("integrity constraint", StringComparison.CurrentCultureIgnoreCase) ? -1 : ex.Message.Contains("reference constraint", StringComparison.CurrentCultureIgnoreCase) ? -2 : 0;
            }
            finally
            {
                command?.Dispose();
                command = null;
                CloseConnection();
            }
            return result;
        }
        public async Task<object> ExecuteScalarAsync(string query, DataValue? dv = null, EnumCommand.NpgSQLType sqlType = EnumCommand.NpgSQLType.Text)
        {
            object ScalarValue = new object();
            NpgsqlCommand command = null;
            NpgsqlConnection conn = OpenConnection();
            try
            {
                command = new NpgsqlCommand(query, conn);
                command.CommandTimeout = 0;
                command.CommandType = (sqlType == EnumCommand.NpgSQLType.StoredProcedure) ? CommandType.StoredProcedure : CommandType.Text;

                if (dv != null)
                {
                    command = SetSqlCommand(dv, query, command);
                }

                object obj = await command.ExecuteScalarAsync();
                if (obj != null)
                {
                    ScalarValue = obj.ToString();
                }
            }
            catch (InvalidOperationException ex)
            {
                throw ex;
            }
            catch (Exception ex)
            {
                throw ex;
            }
            finally
            {
                command?.Dispose();
                CloseConnection();
            }
            return ScalarValue;
        }

        #endregion
    }
}
