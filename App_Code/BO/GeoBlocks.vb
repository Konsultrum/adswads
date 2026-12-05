Public Class GeoBlocks

#Region " Private Members "

    Dim _startIpNum As String = String.Empty
    Dim _endIpNum As String = String.Empty
    Dim _ID As Integer = NullValues.NullInteger
    Dim _GeoLocationID As Integer = NullValues.NullInteger

#End Region

#Region " Properties "

    Public Property startIpNum() As String
        Get
            Return _startIpNum
        End Get
        Set(ByVal value As String)
            _startIpNum = value
        End Set
    End Property

    Public Property endIpNum() As String
        Get
            Return _endIpNum
        End Get
        Set(ByVal value As String)
            _endIpNum = value
        End Set
    End Property

    Public Property ID() As Integer
        Get
            Return _ID
        End Get
        Set(ByVal value As Integer)
            _ID = value
        End Set
    End Property

    Public Property GeoLocationID() As Integer
        Get
            Return _GeoLocationID
        End Get
        Set(ByVal value As Integer)
            _GeoLocationID = value
        End Set
    End Property

#End Region

End Class

Public Class GeoBlocksList
    Inherits List(Of GeoBlocks)
End Class