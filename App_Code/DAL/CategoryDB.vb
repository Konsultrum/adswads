
Imports System.Data.SqlClient
Imports System.Data

Partial Public Class AccountDB

#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objAccount As Account)

        objAccount.ID = NullValues.NullInteger
        objAccount.Name = String.Empty
        objAccount.Email = String.Empty
        objAccount.Password = String.Empty
        objAccount.Phone = String.Empty
        objAccount.CreatedOnDate = NullValues.NullDate
        objAccount.LastLoginDate = NullValues.NullDate
        objAccount.CreditHistory = String.Empty
        objAccount.Credit = NullValues.NullInteger
        objAccount.CreditUsed = NullValues.NullInteger
        objAccount.Level = Short.MinValue
        objAccount.Subscribed = False
        objAccount.Inactive = False
        objAccount.Deleted = False

    End Sub

    Public Function Add(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objAccount.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email", objAccount.Email, SqlDbType.NVarChar, 200)
            DB.AddParameter("Password", objAccount.Password, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone", objAccount.Phone, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAccount.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("LastLoginDate", IfNull(objAccount.LastLoginDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("CreditHistory", objAccount.CreditHistory, SqlDbType.NVarChar, 1000)
            DB.AddParameter("Credit", IfNull(objAccount.Credit, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("CreditUsed", IfNull(objAccount.CreditUsed, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("Level", IfNull(objAccount.Level, DBNull.Value), SqlDbType.SmallInt, 2)
            DB.AddParameter("Subscribed", objAccount.Subscribed, SqlDbType.Bit, 1)
            DB.AddParameter("Inactive", objAccount.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAccount.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Account_Add")

            objAccount.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount.ID

    End Function

    Public Function Update(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objAccount.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Email", objAccount.Email, SqlDbType.NVarChar, 200)
            DB.AddParameter("Password", objAccount.Password, SqlDbType.NVarChar, 20)
            DB.AddParameter("Phone", objAccount.Phone, SqlDbType.NVarChar, 20)
            DB.AddParameter("CreatedOnDate", objAccount.CreatedOnDate, SqlDbType.DateTime, 8)
            DB.AddParameter("LastLoginDate", IfNull(objAccount.LastLoginDate, DBNull.Value), SqlDbType.DateTime, 8)
            DB.AddParameter("CreditHistory", objAccount.CreditHistory, SqlDbType.NVarChar, 1000)
            DB.AddParameter("Credit", IfNull(objAccount.Credit, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("CreditUsed", IfNull(objAccount.CreditUsed, DBNull.Value), SqlDbType.Int, 4)
            DB.AddParameter("Level", IfNull(objAccount.Level, DBNull.Value), SqlDbType.SmallInt, 2)
            DB.AddParameter("Subscribed", objAccount.Subscribed, SqlDbType.Bit, 1)
            DB.AddParameter("Inactive", objAccount.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objAccount.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Account_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objAccount As Account, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objAccount.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Account_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Account_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Account

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Account_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As AccountList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Account_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Account_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Account

        Dim objAccount As Account

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objAccount = New Account()
                PopulateFromReaderRow(objAccount, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Account

        Dim objAccount As Account

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objAccount = New Account
                PopulateFromDataRow(objAccount, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccount

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As AccountList

        Dim objAccountList As New AccountList
        Dim objAccount As Account

        Try

            While SourceDataReader.Read()

                objAccount = New Account()
                PopulateFromReaderRow(objAccount, SourceDataReader)
                objAccountList.Add(objAccount)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccountList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As AccountList

        Dim objAccount As Account
        Dim objAccountList As AccountList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objAccountList = New AccountList

                For Each dr In SourceDataTable.Rows

                    objAccount = New Account
                    PopulateFromDataRow(objAccount, dr)
                    objAccountList.Add(objAccount)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objAccountList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objAccount As Account, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objAccount.ID = objReader("ID")
        objAccount.Name = objReader("Name")
        objAccount.Email = objReader("Email")
        objAccount.Password = objReader("Password")
        objAccount.Phone = objReader("Phone")
        objAccount.CreatedOnDate = objReader("CreatedOnDate")
        objAccount.LastLoginDate = IfDBNull(objReader("LastLoginDate"), NullValues.NullDate)
        objAccount.CreditHistory = objReader("CreditHistory")
        objAccount.Credit = IfDBNull(objReader("Credit"), NullValues.NullInteger)
        objAccount.CreditUsed = IfDBNull(objReader("CreditUsed"), NullValues.NullInteger)
        objAccount.Level = IfDBNull(objReader("Level"), Short.MinValue)
        objAccount.Subscribed = objReader("Subscribed")
        objAccount.Inactive = objReader("Inactive")
        objAccount.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objAccount As Account, ByVal objDataRow As DataRow)

        objAccount.ID = objDataRow("ID")
        objAccount.Name = objDataRow("Name")
        objAccount.Email = objDataRow("Email")
        objAccount.Password = objDataRow("Password")
        objAccount.Phone = objDataRow("Phone")
        objAccount.CreatedOnDate = objDataRow("CreatedOnDate")
        objAccount.LastLoginDate = IfDBNull(objDataRow("LastLoginDate"), NullValues.NullDate)
        objAccount.CreditHistory = objDataRow("CreditHistory")
        objAccount.Credit = IfDBNull(objDataRow("Credit"), NullValues.NullInteger)
        objAccount.CreditUsed = IfDBNull(objDataRow("CreditUsed"), NullValues.NullInteger)
        objAccount.Level = IfDBNull(objDataRow("Level"), Short.MinValue)
        objAccount.Subscribed = objDataRow("Subscribed")
        objAccount.Inactive = objDataRow("Inactive")
        objAccount.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objAccount As Account, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class

Partial Public Class CategoryDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objCategory As Category)

        objCategory.ID = NullValues.NullInteger
        objCategory.Name = String.Empty
        objCategory.Inactive = False
        objCategory.Deleted = False

    End Sub

    Public Function Add(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objCategory.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Inactive", objCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCategory.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("Category_Add")

            objCategory.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory.ID

    End Function

    Public Function Update(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objCategory.Name, SqlDbType.NVarChar, 100)
            DB.AddParameter("Inactive", objCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objCategory.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("Category_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objCategory As Category, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objCategory.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Category_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("Category_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Category

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("Category_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As CategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("Category_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("Category_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As Category

        Dim objCategory As Category

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objCategory = New Category()
                PopulateFromReaderRow(objCategory, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As Category

        Dim objCategory As Category

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objCategory = New Category
                PopulateFromDataRow(objCategory, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategory

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As CategoryList

        Dim objCategoryList As New CategoryList
        Dim objCategory As Category

        Try

            While SourceDataReader.Read()

                objCategory = New Category()
                PopulateFromReaderRow(objCategory, SourceDataReader)
                objCategoryList.Add(objCategory)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategoryList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As CategoryList

        Dim objCategory As Category
        Dim objCategoryList As CategoryList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objCategoryList = New CategoryList

                For Each dr In SourceDataTable.Rows

                    objCategory = New Category
                    PopulateFromDataRow(objCategory, dr)
                    objCategoryList.Add(objCategory)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objCategoryList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objCategory As Category, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objCategory.ID = objReader("ID")
        objCategory.Name = objReader("Name")
        objCategory.Inactive = objReader("Inactive")
        objCategory.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objCategory As Category, ByVal objDataRow As DataRow)

        objCategory.ID = objDataRow("ID")
        objCategory.Name = objDataRow("Name")
        objCategory.Inactive = objDataRow("Inactive")
        objCategory.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objCategory As Category, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class


Partial Public Class SubCategoryDB


#Region "Auto-Generated Methods"

    Public Sub Initialize(ByVal objSubCategory As SubCategory)

        objSubCategory.ID = NullValues.NullInteger
        objSubCategory.Name = String.Empty
        objSubCategory.CategoryID = NullValues.NullInteger
        objSubCategory.Inactive = False
        objSubCategory.Deleted = False

    End Sub

    Public Function Add(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)

        Try

            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4, ParameterDirection.Output)

            DB.AddParameter("Name", objSubCategory.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CategoryID", objSubCategory.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objSubCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objSubCategory.Deleted, SqlDbType.Bit, 1)

            DB.ExecuteNonQuery("SubCategory_Add")

            objSubCategory.ID = DB.Parameters("ID").Value

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory.ID

    End Function

    Public Function Update(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Dim DB As New DBHelper(objTransactionDB)
        Dim ReturnValue As Integer

        Try

            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4)

            DB.AddParameter("Name", objSubCategory.Name, SqlDbType.NVarChar, 200)
            DB.AddParameter("CategoryID", objSubCategory.CategoryID, SqlDbType.Int, 4)
            DB.AddParameter("Inactive", objSubCategory.Inactive, SqlDbType.Bit, 1)
            DB.AddParameter("Deleted", objSubCategory.Deleted, SqlDbType.Bit, 1)

            ReturnValue = DB.ExecuteNonQuery("SubCategory_Update")

        Catch ex As Exception

            Throw ex

        End Try

        Return ReturnValue

    End Function

    Public Function Delete(ByVal objSubCategory As SubCategory, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", objSubCategory.ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("SubCategory_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function Delete(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As Integer

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)
            DB.ExecuteNonQuery("SubCategory_Delete")

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategory

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("ID", ID, SqlDbType.Int, 4)

            Return LoadFromDataReader(DB.ExecuteReader("SubCategory_GetByID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetByCategoryID(ByVal ID As Integer, Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            DB.AddParameter("CategoryID", ID, SqlDbType.Int, 4)

            Return LoadListFromDataReader(DB.ExecuteReader("SubCategory_GetByCategoryID"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function


    Public Function GetAll(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SqlDataReader

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteReader("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function
    Public Function GetAll(ByVal Inactive As Boolean) As SqlDataReader

        Try

            Dim DB As New DBHelper()

            DB.AddParameter("Inactive", Inactive, SqlDbType.Bit, 1)

            Return DB.ExecuteReader("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsList(Optional ByVal objTransactionDB As TransactionDB = Nothing) As SubCategoryList

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return LoadListFromDataReader(DB.ExecuteReader("SubCategory_GetAll"))

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataTable(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataTable

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataTable("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function GetAllAsDataSet(Optional ByVal objTransactionDB As TransactionDB = Nothing) As DataSet

        Try

            Dim DB As New DBHelper(objTransactionDB)
            Return DB.ExecuteDataSet("SubCategory_GetAll")

        Catch ex As Exception

            Throw ex

        End Try

    End Function

    Public Function LoadFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As SubCategory

        Dim objSubCategory As SubCategory

        Try

            If SourceDataReader.HasRows Then

                SourceDataReader.Read()
                objSubCategory = New SubCategory()
                PopulateFromReaderRow(objSubCategory, SourceDataReader)

            End If

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory

    End Function


    Public Function LoadFromDataTable(ByVal SourceDataTable As DataTable) As SubCategory

        Dim objSubCategory As SubCategory

        Try

            If SourceDataTable.Rows.Count > 0 Then

                Dim dr As DataRow = SourceDataTable.Rows(0)
                objSubCategory = New SubCategory
                PopulateFromDataRow(objSubCategory, dr)

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategory

    End Function

    Public Function LoadListFromDataReader(ByVal SourceDataReader As System.Data.SqlClient.SqlDataReader, Optional ByVal CloseReader As Boolean = True) As SubCategoryList

        Dim objSubCategoryList As New SubCategoryList
        Dim objSubCategory As SubCategory

        Try

            While SourceDataReader.Read()

                objSubCategory = New SubCategory()
                PopulateFromReaderRow(objSubCategory, SourceDataReader)
                objSubCategoryList.Add(objSubCategory)

            End While

            If CloseReader = True Then
                SourceDataReader.Close()
            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategoryList

    End Function


    Public Function LoadListFromDataTable(ByVal SourceDataTable As DataTable) As SubCategoryList

        Dim objSubCategory As SubCategory
        Dim objSubCategoryList As SubCategoryList
        Dim dr As DataRow

        Try

            If SourceDataTable.Rows.Count > 0 Then

                objSubCategoryList = New SubCategoryList

                For Each dr In SourceDataTable.Rows

                    objSubCategory = New SubCategory
                    PopulateFromDataRow(objSubCategory, dr)
                    objSubCategoryList.Add(objSubCategory)

                Next

            End If

        Catch ex As Exception

            Throw ex

        End Try

        Return objSubCategoryList

    End Function

    Private Sub PopulateFromReaderRow(ByVal objSubCategory As SubCategory, ByVal objReader As System.Data.SqlClient.SqlDataReader)

        objSubCategory.ID = objReader("ID")
        objSubCategory.Name = objReader("Name")
        objSubCategory.CategoryID = objReader("CategoryID")
        objSubCategory.Inactive = objReader("Inactive")
        objSubCategory.Deleted = objReader("Deleted")

    End Sub

    Private Sub PopulateFromDataRow(ByVal objSubCategory As SubCategory, ByVal objDataRow As DataRow)

        objSubCategory.ID = objDataRow("ID")
        objSubCategory.Name = objDataRow("Name")
        objSubCategory.CategoryID = objDataRow("CategoryID")
        objSubCategory.Inactive = objDataRow("Inactive")
        objSubCategory.Deleted = objDataRow("Deleted")

    End Sub

    Public Function Validate(ByVal objSubCategory As SubCategory, Optional ByVal IsUpdate As Boolean = False) As Integer

    End Function

#End Region

#Region "Custom Methods"

#End Region

End Class

