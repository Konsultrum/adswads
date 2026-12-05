
Partial Class _Default
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        rptMenu.DataSource = New CategoryDB().GetAllAsDataTable()
        rptMenu.DataBind()
    End Sub

    Private _LocationID As Integer
    Public Property LocationID() As Integer
        Get
            Return _LocationID
        End Get
        Set(ByVal value As Integer)
            _LocationID = value
        End Set
    End Property

    Private _LocationName As String
    Public Property LocationName() As String
        Get
            Return _LocationName
        End Get
        Set(ByVal value As String)
            _LocationName = value
        End Set
    End Property

    Public Sub GetCurrentLocation()
        Dim ipAddress = System.Web.HttpContext.Current.Request.UserHostAddress



    End Sub

End Class
