Imports System.Web.Script.Serialization
Imports System.Web.Services
Imports System.Data

Partial Class ajax_PlaceAnAdd
    Inherits System.Web.UI.Page

    <WebMethod(EnableSession:=True)> _
    Public Shared Function GetLocationListByKey(ByVal key As String) As String
        Dim _serializer = New JavaScriptSerializer()
        Dim jSonRes As String = String.Empty

        Dim objects As List(Of Object) = New List(Of Object)

        Dim tblArea As DataTable = GeoLocationDB.GetLocationListByKey(key)

        If tblArea Is Nothing = False Then
            objects.Add(New With {.Name = tblArea.Rows(0).Item(0).ToString})
        Else
            jSonRes = _serializer.Serialize(New With {._Status = "Error", ._Message = "No Area Name Found"})
        End If

        If (objects.Count.Equals(0)) Then
            jSonRes = _serializer.Serialize(New With {._Status = "Error", ._Message = "No Area Name Found"})
        Else
            jSonRes = _serializer.Serialize(New With {._Status = "OK", ._Data = objects})
        End If

        Return jSonRes


    End Function


End Class
