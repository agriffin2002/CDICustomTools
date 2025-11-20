using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
using System.Data.OleDb;


namespace CDI_Custom_Tools
{
    public class clsOfficeFunctions
    {
        /// <summary>
        /// Get the tables in a Microsoft Access file.
        /// </summary>
        /// <param name="strAccessFile">.mdb file name</param>
        /// <returns>DataTable of tables</returns>
        public static DataTable GetAccessTablesForFile(string strAccessFile)
        {
            // Local Variables
            string strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= " + strAccessFile;
            OleDbConnection objConnection = new OleDbConnection(strConn);
            DataTable dtAccessTables;

            try
            {
                objConnection.ConnectionString = strConn;
                objConnection.Open();

                dtAccessTables = objConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });

                return dtAccessTables;
            }
            catch (Exception oEX)
            {
                return null;
            }
        }

        /// <summary>
        /// Get the columns in a table within a Microsoft Access file.
        /// </summary>
        /// <param name="strAccessFile">.mdb file name</param>
        /// <param name="strAccessTable">table within a .mdb file</param>
        /// <returns>DataTable of columns</returns>
        public static DataTable GetAccessTableColumns(string strAccessFile, string strAccessTable)
        {
            // Local Variables
            DataTable dtAccessTables;
            string strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source= " + strAccessFile;
            OleDbConnection objConnection = new OleDbConnection(strConn);
            DataTable dtColumns = null;
            

            try
            {
                objConnection.ConnectionString = strConn;
                objConnection.Open();

                dtAccessTables = GetAccessTablesForFile(strAccessFile);

                foreach (DataRow dr in dtAccessTables.Rows)
                {
                    if ((string)dr[2] == strAccessTable)
                    {
                        dtColumns = objConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, dr[2], null });
                        break;
                    }
                }

                return dtColumns;
            }
            catch (Exception oEX)
            {
                return null;
            }
        }

        /// <summary>
        /// Gets the worksheets within a .xls or .xlsx file.
        /// </summary>
        /// <param name="strXLSFile">.xls or .xlsx file</param>
        /// <returns>DataTable of worksheet names in workbook</returns>
        public static DataTable GetExcelWorkSheets(string strXLSFile)
        {
            // Local Variables
            DataTable dtXLSWorksheets;
            string strConn;
            OleDbConnection objConnection;


            try
            {
                if (strXLSFile.Contains(".xlsx"))
                    strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strXLSFile + ";Extended Properties=" + (char)34 + "Excel 12.0 Xml;HDR=YES;IMEX=1" + (char)34;
                else if (strXLSFile.Contains(".xls"))
                    strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strXLSFile + ";Extended Properties=" + (char)34 + "Excel 8.0;HDR=Yes;IMEX=1" + (char)34;
                else
                    throw new System.IO.InvalidDataException("File is not a .xls or .xlsx file type: " + strXLSFile);

                objConnection = new OleDbConnection(strConn);
                objConnection.Open();

                dtXLSWorksheets = objConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Tables, new object[] { null, null, null, "TABLE" });

                return dtXLSWorksheets;
            }
            catch (Exception oEX)
            {
                throw oEX;
            }
        }

        /// <summary>
        /// Gets the columns for a worksheet in a .xls or .xlsx file.
        /// </summary>
        /// <param name="strXLSFile">.xls or .xlsx file</param>
        /// <param name="strXLSWorksheet">Name of worksheet in workbook</param>
        /// <returns>DataTable of columns in worksheet</returns>
        public static DataTable GetExcelWorksheetColumns(string strXLSFile, string strXLSWorksheet)
        {
            // Local Variables
            DataTable dtXLSWorksheets;
            string strConn;
            OleDbConnection objConnection;
            DataTable dtColumns = null;


            try
            {
                if (strXLSFile.Contains(".xlsx"))
                    strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strXLSFile + ";Extended Properties=" + (char)34 + "Excel 12.0 Xml;HDR=YES;IMEX=1" + (char)34;
                else if (strXLSFile.Contains(".xls"))
                    strConn = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=" + strXLSFile + ";Extended Properties=" + (char)34 + "Excel 8.0;HDR=Yes;IMEX=1" + (char)34;
                else
                    throw new System.IO.InvalidDataException("File is not a .xls or .xlsx file type: " + strXLSFile);


                objConnection = new OleDbConnection(strConn);
                objConnection.Open();

                //dtXLSWorksheets = GetAccessTablesForFile(strXLSFile);

                //foreach (DataRow dr in dtXLSWorksheets.Rows)
                //{
                    //if ((string)dr[2] == strXLSWorksheet)
                    //{
                        dtColumns = objConnection.GetOleDbSchemaTable(OleDbSchemaGuid.Columns, new object[] { null, null, strXLSWorksheet, null });
                    //    break;
                    //}
                //}

                return dtColumns;
            }
            catch (Exception oEX)
            {
                throw oEX;
            }
        }
    }
}
