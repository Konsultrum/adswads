
Public Class Ads

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _AdText As String = String.Empty
    Dim _Tags As String = String.Empty
    Dim _Phone1 As String = String.Empty
    Dim _Phone2 As String = String.Empty
    Dim _Email1 As String = String.Empty
    Dim _Email2 As String = String.Empty
    Dim _Link As String = String.Empty
    Dim _Fax As String = String.Empty
    Dim _CreatedOnDate As DateTime = NullValues.NullDate
    Dim _CreatedByAccountID As Integer = NullValues.NullInteger
    Dim _UpdatedOnDate As DateTime = NullValues.NullDate
    Dim _UpdatedByAccountID As Integer = NullValues.NullInteger
    Dim _IP As String = String.Empty
    Dim _CategoryID As Integer = NullValues.NullInteger
    Dim _LocID As Integer = NullValues.NullInteger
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

    Public Property AdText() As String
        Get
            Return _AdText
        End Get
        Set(ByVal value As String)
            _AdText = value
        End Set
    End Property

    Public Property Tags() As String
        Get
            Return _Tags
        End Get
        Set(ByVal value As String)
            _Tags = value
        End Set
    End Property

    Public Property Phone1() As String
        Get
            Return _Phone1
        End Get
        Set(ByVal value As String)
            _Phone1 = value
        End Set
    End Property

    Public Property Phone2() As String
        Get
            Return _Phone2
        End Get
        Set(ByVal value As String)
            _Phone2 = value
        End Set
    End Property

    Public Property Email1() As String
        Get
            Return _Email1
        End Get
        Set(ByVal value As String)
            _Email1 = value
        End Set
    End Property

    Public Property Email2() As String
        Get
            Return _Email2
        End Get
        Set(ByVal value As String)
            _Email2 = value
        End Set
    End Property

    Public Property Link() As String
        Get
            Return _Link
        End Get
        Set(ByVal value As String)
            _Link = value
        End Set
    End Property

    Public Property Fax() As String
        Get
            Return _Fax
        End Get
        Set(ByVal value As String)
            _Fax = value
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

    Public Property CreatedByAccountID() As Integer
        Get
            Return _CreatedByAccountID
        End Get
        Set(ByVal value As Integer)
            _CreatedByAccountID = value
        End Set
    End Property

    Public Property UpdatedOnDate() As DateTime
        Get
            Return _UpdatedOnDate
        End Get
        Set(ByVal value As DateTime)
            _UpdatedOnDate = value
        End Set
    End Property

    Public Property UpdatedByAccountID() As Integer
        Get
            Return _UpdatedByAccountID
        End Get
        Set(ByVal value As Integer)
            _UpdatedByAccountID = value
        End Set
    End Property

    Public Property IP() As String
        Get
            Return _IP
        End Get
        Set(ByVal value As String)
            _IP = value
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

    Public Property LocID() As Integer
        Get
            Return _LocID
        End Get
        Set(ByVal value As Integer)
            _LocID = value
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

Public Class AdsList
    Inherits List(Of Ads)
End Class
