
Public Class GeoLocation

#Region " Private Members "

    Dim _ID As Integer = NullValues.NullInteger
    Dim _Country As String = String.Empty
    Dim _region As String = String.Empty
    Dim _city As String = String.Empty
    Dim _postalCode As String = String.Empty
    Dim _latitude As String = String.Empty
    Dim _longitude As String = String.Empty
    Dim _metroCode As String = String.Empty
    Dim _areaCode As String = String.Empty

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

    Public Property Country() As String
        Get
            Return _Country
        End Get
        Set(ByVal value As String)
            _Country = value
        End Set
    End Property

    Public Property region() As String
        Get
            Return _region
        End Get
        Set(ByVal value As String)
            _region = value
        End Set
    End Property

    Public Property city() As String
        Get
            Return _city
        End Get
        Set(ByVal value As String)
            _city = value
        End Set
    End Property

    Public Property postalCode() As String
        Get
            Return _postalCode
        End Get
        Set(ByVal value As String)
            _postalCode = value
        End Set
    End Property

    Public Property latitude() As String
        Get
            Return _latitude
        End Get
        Set(ByVal value As String)
            _latitude = value
        End Set
    End Property

    Public Property longitude() As String
        Get
            Return _longitude
        End Get
        Set(ByVal value As String)
            _longitude = value
        End Set
    End Property

    Public Property metroCode() As String
        Get
            Return _metroCode
        End Get
        Set(ByVal value As String)
            _metroCode = value
        End Set
    End Property

    Public Property areaCode() As String
        Get
            Return _areaCode
        End Get
        Set(ByVal value As String)
            _areaCode = value
        End Set
    End Property

#End Region

End Class

Public Class GeoLocationList
    Inherits List(Of GeoLocation)
End Class
