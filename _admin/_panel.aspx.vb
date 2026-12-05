
Partial Class _admin_panel
    Inherits System.Web.UI.Page


    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        If Not Page.IsPostBack Then
            ddlCategory.DataSource = New CategoryDB().GetAllAsDataTable()
            ddlCategory.DataValueField = "ID"
            ddlCategory.DataTextField = "Name"
            ddlCategory.DataBind()

            ddlSubCategory.DataSource = New SubCategoryDB().GetByCategoryID(ddlCategory.SelectedItem.Value)
            ddlSubCategory.DataValueField = "ID"
            ddlSubCategory.DataTextField = "Name"
            ddlSubCategory.DataBind()

            rptAds.DataSource = New AdDB().GetLatestAdded()
            rptAds.DataBind()
        End If

    End Sub

    Protected Sub ddlCategory_SelectedIndexChanged(ByVal sender As Object, ByVal e As System.EventArgs) Handles ddlCategory.SelectedIndexChanged
        ddlSubCategory.DataSource = New SubCategoryDB().GetByCategoryID(ddlCategory.SelectedItem.Value)
        ddlSubCategory.DataValueField = "ID"
        ddlSubCategory.DataTextField = "Name"
        ddlSubCategory.DataBind()
    End Sub

    Protected Sub btnSaveAd_Click(ByVal sender As Object, ByVal e As System.EventArgs) Handles btnSaveAd.Click
        Dim objAd As New Ad
        With objAd
            .AdText = txtAdText.Text
            .CategoryID = ddlCategory.SelectedItem.Value
            .SubCategoryID = ddlSubCategory.SelectedItem.Value
            .CityID = 1
            .CountryID = 1
            .CreatedOnDate = System.DateTime.Now
            .UpdatedOnDate = .CreatedOnDate
            .CreatedByAccountID = 1
            .Email1 = txtEmail1.Text
            .Email2 = txtEmail2.Text
            .Fax = txtFax.Text
            .IP = GetUserIPAddress()
            .Phone1 = txtPhone1.Text
            .Phone2 = txtPhone2.Text
            .Tags = txtTags.Text
            .Link = txtLink.Text
            .Deleted = False
            .Inactive = chkInactive.Checked
        End With
        Dim objAdDB As New AdDB
        objAdDB.Add(objAd)

        txtAdText.Text = ""
        txtEmail1.Text = ""
        txtEmail2.Text = ""
        txtFax.Text = ""
        txtPhone1.Text = ""
        txtPhone2.Text = ""
        txtTags.Text = ""
        txtLink.Text = ""
        chkInactive.Checked = False

        rptAds.DataSource = New AdDB().GetLatestAdded()
        rptAds.DataBind()

    End Sub
End Class
