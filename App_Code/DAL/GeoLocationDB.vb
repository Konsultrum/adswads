

Imports System.Data.SqlClient
Imports System.Data

Public Class GeoLocationDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objGeoLocation As GeoLocation)

        objGeoLocation.ID = NullValues.NullInteger
        objGeoLocation.Country = String.Empty
        objGeoLocation.region = String.Empty
        objGeoLocation.city = String.Empty
        objGeoLocation.postalCode = String.Empty
        objGeoLocation.latitude = String.Empty
        objGeoLocation.longitude = String.Empty
        objGeoLocation.metroCode = String.Empty
        objGeoLocation.areaCode = String.Empty

    End Sub

    Public Function Add(ByVal objGeoLocation As GeoLocation, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objGeoLocation.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Country", IfNull(objGeoLocation.Country, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("region", IfNull(objGeoLocation.region, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("city", IfNull(objGeoLocation.city, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("postalCode", IfNull(objGeoLocation.postalCode, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("latitude", IfNull(objGeoLocation.latitude, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("longitude", IfNull(objGeoLocation.longitude, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("metroCode", IfNull(objGeoLocation.metroCode, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("areaCode", IfNull(objGeoLocation.areaCode, DBNull.Value), SqlDbType.NVarChar, 50)

            DB.ExecuteNonQuery("GeoLocation_Add")

            objGeoLocation.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoLocation.ID

    End Function

    Public Function Update(ByVal objGeoLocation As GeoLocation, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objGeoLocation.ID, SqlDbType.Int, 4)

            DB.AddParameter("Country", IfNull(objGeoLocation.Country, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("region", IfNull(objGeoLocation.region, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("city", IfNull(objGeoLocation.city, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("postalCode", IfNull(objGeoLocation.postalCode, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("latitude", IfNull(objGeoLocation.latitude, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("longitude", IfNull(objGeoLocation.longitude, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("metroCode", IfNull(objGeoLocation.metroCode, DBNull.Value), SqlDbType.NVarChar, 50)
            DB.AddParameter("areaCode", IfNull(objGeoLocation.areaCode, DBNull.Value), SqlDbType.NVarChar, 50)

            ReturnValue = DB.ExecuteNonQuery("GeoLocation_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objGeoLocation As GeoLocation, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As GeoLocation

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("GeoLocation_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("GeoLocation_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As GeoLocationList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("GeoLocation_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("GeoLocation_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("GeoLocation_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As GeoLocation

        Dim objGeoLocation As GeoLocation

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objGeoLocation = New GeoLocation()
                PopulateFromReaderRow(objGeoLocation, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoLocation

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As GeoLocation

        Dim objGeoLocation As GeoLocation

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objGeoLocation = New GeoLocation
                PopulateFromDataRow(objGeoLocation, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoLocation

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As GeoLocationList

        Dim objGeoLocationList As New GeoLocationList
        Dim objGeoLocation As GeoLocation

        Try

            While SourceDataReader.Read()

                objGeoLocation = New GeoLocation()
                PopulateFromReaderRow(objGeoLocation, SourceDataReader)
                objGeoLocationList.Add(objGeoLocation)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoLocationList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As GeoLocationList

        Dim objGeoLocation As GeoLocation
        Dim objGeoLocationList As GeoLocationList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objGeoLocationList = New GeoLocationList

                For Each dr In SourceDataTable.Rows

                    objGeoLocation = New GeoLocation
                    PopulateFromDataRow(objGeoLocation, dr)
                    objGeoLocationList.Add(objGeoLocation)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objGeoLocationList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objGeoLocation As GeoLocation, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objGeoLocation.ID = objReader("ID")
        objGeoLocation.Country = IfDBNull(objReader("Country"), String.Empty)
        objGeoLocation.region = IfDBNull(objReader("region"), String.Empty)
        objGeoLocation.city = IfDBNull(objReader("city"), String.Empty)
        objGeoLocation.postalCode = IfDBNull(objReader("postalCode"), String.Empty)
        objGeoLocation.latitude = IfDBNull(objReader("latitude"), String.Empty)
        objGeoLocation.longitude = IfDBNull(objReader("longitude"), String.Empty)
        objGeoLocation.metroCode = IfDBNull(objReader("metroCode"), String.Empty)
        objGeoLocation.areaCode = IfDBNull(objReader("areaCode"), String.Empty)

    End Sub

    Private Sub PopulateFromDataRow(ByVal objGeoLocation As GeoLocation, ByVal objDataRow As DataRow)

        objGeoLocation.ID = objDataRow("ID")
        objGeoLocation.Country = IfDBNull(objDataRow("Country"), String.Empty)
        objGeoLocation.region = IfDBNull(objDataRow("region"), String.Empty)
        objGeoLocation.city = IfDBNull(objDataRow("city"), String.Empty)
        objGeoLocation.postalCode = IfDBNull(objDataRow("postalCode"), String.Empty)
        objGeoLocation.latitude = IfDBNull(objDataRow("latitude"), String.Empty)
        objGeoLocation.longitude = IfDBNull(objDataRow("longitude"), String.Empty)
        objGeoLocation.metroCode = IfDBNull(objDataRow("metroCode"), String.Empty)
        objGeoLocation.areaCode = IfDBNull(objDataRow("areaCode"), String.Empty)

    End Sub

    Public Function Validate(ByVal objGeoLocation As GeoLocation, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"
    Public Function GetLocationListByKey(ByVal Key As String) As GeoLocationList
        Dim DB As New DBHelper()
        DB.AddParameter("Key", Key, SqlDbType.NVarChar, 50)
        Return LoadListFromDataReader(DB.ExecuteReader("GeoLocation_GetLocationListByKey"))
    End Function
#End Region

End Class