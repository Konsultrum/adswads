
Imports System.Data.SqlClient
Imports System.Data

Partial Public Class GeoBlocksDB

#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objGeoBlocks As GeoBlocks)

        objGeoBlocks.startIpNum = String.Empty
        objGeoBlocks.endIpNum = String.Empty
        objGeoBlocks.ID = NullValues.NullInteger
        objGeoBlocks.GeoLocationID = NullValues.NullInteger

    End Sub

    Public Function Add(ByVal objGeoBlocks As GeoBlocks, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objGeoBlocks.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("startIpNum", IfNull(objGeoBlocks.startIpNum, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("endIpNum", IfNull(objGeoBlocks.endIpNum, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("GeoLocationID", IfNull(objGeoBlocks.GeoLocationID, DBNull.Value), SqlDbType.Int, 4)

            DB.ExecuteNonQuery("GeoBlocks_Add")

            objGeoBlocks.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoBlocks.ID

    End Function

    Public Function Update(ByVal objGeoBlocks As GeoBlocks, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objGeoBlocks.ID, SqlDbType.Int, 4)

            DB.AddParameter("startIpNum", IfNull(objGeoBlocks.startIpNum, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("endIpNum", IfNull(objGeoBlocks.endIpNum, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("GeoLocationID", IfNull(objGeoBlocks.GeoLocationID, DBNull.Value), SqlDbType.Int, 4)

            ReturnValue = DB.ExecuteNonQuery("GeoBlocks_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objGeoBlocks As GeoBlocks, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As GeoBlocks

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("GeoBlocks_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("GeoBlocks_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As GeoBlocksList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("GeoBlocks_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("GeoBlocks_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("GeoBlocks_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As GeoBlocks

        Dim objGeoBlocks As GeoBlocks

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objGeoBlocks = New GeoBlocks()
                PopulateFromReaderRow(objGeoBlocks, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoBlocks

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As GeoBlocks

        Dim objGeoBlocks As GeoBlocks

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objGeoBlocks = New GeoBlocks
                PopulateFromDataRow(objGeoBlocks, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoBlocks

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As GeoBlocksList

        Dim objGeoBlocksList As New GeoBlocksList
        Dim objGeoBlocks As GeoBlocks

        Try

            While SourceDataReader.Read()

                objGeoBlocks = New GeoBlocks()
                PopulateFromReaderRow(objGeoBlocks, SourceDataReader)
                objGeoBlocksList.Add(objGeoBlocks)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoBlocksList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As GeoBlocksList

        Dim objGeoBlocks As GeoBlocks
        Dim objGeoBlocksList As GeoBlocksList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objGeoBlocksList = New GeoBlocksList

                For Each dr In SourceDataTable.Rows

                    objGeoBlocks = New GeoBlocks
                    PopulateFromDataRow(objGeoBlocks, dr)
                    objGeoBlocksList.Add(objGeoBlocks)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoBlocksList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objGeoBlocks As GeoBlocks, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objGeoBlocks.startIpNum = IfDBNull(objReader("startIpNum"), String.Empty)
        objGeoBlocks.endIpNum = IfDBNull(objReader("endIpNum"), String.Empty)
        objGeoBlocks.ID = objReader("ID")
        objGeoBlocks.GeoLocationID = IfDBNull(objReader("GeoLocationID"), NullValues.NullInteger)

    End Sub

    Private Sub PopulateFromDataRow(ByVal objGeoBlocks As GeoBlocks, ByVal objDataRow As DataRow)

        objGeoBlocks.startIpNum = IfDBNull(objDataRow("startIpNum"), String.Empty)
        objGeoBlocks.endIpNum = IfDBNull(objDataRow("endIpNum"), String.Empty)
        objGeoBlocks.ID = objDataRow("ID")
        objGeoBlocks.GeoLocationID = IfDBNull(objDataRow("GeoLocationID"), NullValues.NullInteger)

    End Sub

    Public Function Validate(ByVal objGeoBlocks As GeoBlocks, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class
