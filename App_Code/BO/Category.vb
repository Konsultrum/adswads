Public Class Account

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _Email As String = String.Empty
    Dim _Password As String = String.Empty
    Dim _Phone As String = String.Empty
    Dim _CreatedOnDate As DateTime = NullValues.NullDate
    Dim _LastLoginDate As DateTime = NullValues.NullDate
    Dim _CreditHistory As String = String.Empty
    Dim _Credit As Integer = NullValues.NullInteger
    Dim _CreditUsed As Integer = NullValues.NullInteger
    Dim _Level As Short = Short.MinValue
    Dim _Subscribed As Boolean = False
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Email() As String
        Get
            Return _Email
        End Get
        Set(ByVal value As String)
            _Email = value
        End Set
    End Property

    Public Property Password() As String
        Get
            Return _Password
        End Get
        Set(ByVal value As String)
            _Password = value
        End Set
    End Property

    Public Property Phone() As String
        Get
            Return _Phone
        End Get
        Set(ByVal value As String)
            _Phone = value
        End Set
    End Property

    Public Property CreatedOnDate() As DateTime
        Get
            Return _CreatedOnDate
        End Get
        Set(ByVal value As DateTime)
            _CreatedOnDate = value
        End Set
    End Property

    Public Property LastLoginDate() As DateTime
        Get
            Return _LastLoginDate
        End Get
        Set(ByVal value As DateTime)
            _LastLoginDate = value
        End Set
    End Property

    Public Property CreditHistory() As String
        Get
            Return _CreditHistory
        End Get
        Set(ByVal value As String)
            _CreditHistory = value
        End Set
    End Property

    Public Property Credit() As Integer
        Get
            Return _Credit
        End Get
        Set(ByVal value As Integer)
            _Credit = value
        End Set
    End Property

    Public Property CreditUsed() As Integer
        Get
            Return _CreditUsed
        End Get
        Set(ByVal value As Integer)
            _CreditUsed = value
        End Set
    End Property

    Public Property Level() As Short
        Get
            Return _Level
        End Get
        Set(ByVal value As Short)
            _Level = value
        End Set
    End Property

    Public Property Subscribed() As Boolean
        Get
            Return _Subscribed
        End Get
        Set(ByVal value As Boolean)
            _Subscribed = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class AccountList
    Inherits List(Of Account)
End Class

Public Class Category

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class CategoryList
    Inherits List(Of Category)
End Class

Public Class SubCategory

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Name As String = String.Empty
    Dim _CategoryID As Integer = NullValues.NullInteger
    Dim _Inactive As Boolean = False
    Dim _Deleted As Boolean = False

#End Region

#Region " Properties "

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property Name() As String
        Get
            Return _Name
        End Get
        Set(ByVal value As String)
            _Name = value
        End Set
    End Property

    Public Property CategoryID() As Integer
        Get
            Return _CategoryID
        End Get
        Set(ByVal value As Integer)
            _CategoryID = value
        End Set
    End Property

    Public Property Inactive() As Boolean
        Get
            Return _Inactive
        End Get
        Set(ByVal value As Boolean)
            _Inactive = value
        End Set
    End Property

    Public Property Deleted() As Boolean
        Get
            Return _Deleted
        End Get
        Set(ByVal value As Boolean)
            _Deleted = value
        End Set
    End Property

#End Region

End Class

Public Class SubCategoryList
    Inherits List(Of SubCategory)
End Class