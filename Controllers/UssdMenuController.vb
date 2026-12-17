Imports System.Net
Imports System.Web.Http
Imports System.Web.Http.Description
Imports EVNamSwith.EVNamSwitch

Namespace Controllers
    Public Class UssdMenuController
        Inherits Web.Http.ApiController

        Public db As New eVoucherEntities

        <HttpGet>
        <ResponseType(GetType(List(Of UssdMenu)))>
        Function List() As IHttpActionResult

            Return Ok(Helper.AddMenu(db.menus.Where(Function(f) Not f.parent_menu_id Is Nothing And f.parent_menu_id > 0).ToList()))
        End Function




    End Class
End Namespace