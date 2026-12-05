
Imports System.Data.SqlClient
Imports System.Data

Public Class AdsDB

#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objAds As Ads)

        objAds.ID = NullValues.NullInteger
        objAds.AdText = String.Empty
        objAds.Tags = String.Empty
        objAds.Phone1 = String.Empty
        objAds.Phone2 = String.Empty
        objAds.Email1 = String.Empty
        objAds.Email2 = String.Empty
        objAds.Link = String.Empty
        objAds.Fax = String.Empty
        objAds.CreatedOnDate = NullValues.NullDate
        objAds.CreatedByAccountID = NullValues.NullInteger
        objAds.UpdatedOnDate = NullValues.NullDate
        objAds.UpdatedByAccountID = NullValues.NullInteger
        objAds.IP = String.Empty
        objAds.CategoryID = NullValues.NullInteger
        objAds.LocID = NullValues.NullInteger
        objAds.Inactive = False
        objAds.Deleted = False

    End Sub

    Public Function Add(ByVal objAds As Ads, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objAds.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("AdText", objAds.AdText, SqlDbType.NVarChar, 500)
            DB.AddParameter("Tags", objAds.Tags, SqlDbType.NVarChar, 500)
            DB.AddParameter("Phone1", objAds.Phone1, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone2", objAds.Phone2, SqlDbType.NVarChar, 20)
            DB.AddParameter("Email1", objAds.Email1, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email2", objAds.Email2, SqlDbType.NVarChar, 100)
            DB.AddParameter("Link", objAds.Link, SqlDbType.NVarChar, 200)
            DB.AddParameter("Fax", objAds.Fax, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAds.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("CreatedByAccountID", objAds.CreatedByAccountID, SqlDbType.Int, 4)
            DB.AddParameter("UpdatedOnDate", IfNull(objAds.UpdatedOnDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("UpdatedByAccountID", IfNull(objAds.UpdatedByAccountID, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("IP", objAds.IP, SqlDbType.NVarChar, 15)
            DB.AddParameter("CategoryID", objAds.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("LocID", objAds.LocID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objAds.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAds.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Ads_Add")

            objAds.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objAds.ID

    End Function

    Public Function Update(ByVal objAds As Ads, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objAds.ID, SqlDbType.Int, 4)

            DB.AddParameter("AdText", objAds.AdText, SqlDbType.NVarChar, 500)
            DB.AddParameter("Tags", objAds.Tags, SqlDbType.NVarChar, 500)
            DB.AddParameter("Phone1", objAds.Phone1, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone2", objAds.Phone2, SqlDbType.NVarChar, 20)
            DB.AddParameter("Email1", objAds.Email1, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email2", objAds.Email2, SqlDbType.NVarChar, 100)
            DB.AddParameter("Link", objAds.Link, SqlDbType.NVarChar, 200)
            DB.AddParameter("Fax", objAds.Fax, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAds.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("CreatedByAccountID", objAds.CreatedByAccountID, SqlDbType.Int, 4)
            DB.AddParameter("UpdatedOnDate", IfNull(objAds.UpdatedOnDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("UpdatedByAccountID", IfNull(objAds.UpdatedByAccountID, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("IP", objAds.IP, SqlDbType.NVarChar, 15)
            DB.AddParameter("CategoryID", objAds.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("LocID", objAds.LocID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objAds.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAds.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Ads_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objAds As Ads, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objAds.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Ads_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Ads_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Ads

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Ads_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Ads_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Ads_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As AdsList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Ads_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Ads_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Ads_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Ads

        Dim objAds As Ads

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objAds = New Ads()
                PopulateFromReaderRow(objAds, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAds

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Ads

        Dim objAds As Ads

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objAds = New Ads
                PopulateFromDataRow(objAds, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAds

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As AdsList

        Dim objAdsList As New AdsList
        Dim objAds As Ads

        Try

            While SourceDataReader.Read()

                objAds = New Ads()
                PopulateFromReaderRow(objAds, SourceDataReader)
                objAdsList.Add(objAds)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAdsList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As AdsList

        Dim objAds As Ads
        Dim objAdsList As AdsList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objAdsList = New AdsList

                For Each dr In SourceDataTable.Rows

                    objAds = New Ads
                    PopulateFromDataRow(objAds, dr)
                    objAdsList.Add(objAds)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAdsList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objAds As Ads, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objAds.ID = objReader("ID")
        objAds.AdText = objReader("AdText")
        objAds.Tags = objReader("Tags")
        objAds.Phone1 = objReader("Phone1")
        objAds.Phone2 = objReader("Phone2")
        objAds.Email1 = objReader("Email1")
        objAds.Email2 = objReader("Email2")
        objAds.Link = objReader("Link")
        objAds.Fax = objReader("Fax")
        objAds.CreatedOnDate = objReader("CreatedOnDate")
        objAds.CreatedByAccountID = objReader("CreatedByAccountID")
        objAds.UpdatedOnDate = IfDBNull(objReader("UpdatedOnDate"), NullValues.NullDate)
        objAds.UpdatedByAccountID = IfDBNull(objReader("UpdatedByAccountID"), NullValues.NullInteger)
        objAds.IP = objReader("IP")
        objAds.CategoryID = objReader("CategoryID")
        objAds.LocID = objReader("LocID")
        objAds.Inactive = objReader("Inactive")
        objAds.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objAds As Ads, ByVal objDataRow As DataRow)

        objAds.ID = objDataRow("ID")
        objAds.AdText = objDataRow("AdText")
        objAds.Tags = objDataRow("Tags")
        objAds.Phone1 = objDataRow("Phone1")
        objAds.Phone2 = objDataRow("Phone2")
        objAds.Email1 = objDataRow("Email1")
        objAds.Email2 = objDataRow("Email2")
        objAds.Link = objDataRow("Link")
        objAds.Fax = objDataRow("Fax")
        objAds.CreatedOnDate = objDataRow("CreatedOnDate")
        objAds.CreatedByAccountID = objDataRow("CreatedByAccountID")
        objAds.UpdatedOnDate = IfDBNull(objDataRow("UpdatedOnDate"), NullValues.NullDate)
        objAds.UpdatedByAccountID = IfDBNull(objDataRow("UpdatedByAccountID"), NullValues.NullInteger)
        objAds.IP = objDataRow("IP")
        objAds.CategoryID = objDataRow("CategoryID")
        objAds.LocID = objDataRow("LocID")
        objAds.Inactive = objDataRow("Inactive")
        objAds.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objAds As Ads, Optional ByVal IsUpdate As Boolean = False) As Integer
        Return True
    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class