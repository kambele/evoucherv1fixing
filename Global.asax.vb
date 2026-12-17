Imports System.Web.Http
Imports System.Web.Mvc
Imports System.Web.Optimization
Imports Newtonsoft.Json

Public Class Global_asax
    Inherits HttpApplication

    Sub Application_Start(sender As Object, e As EventArgs)
        ' Fires when the application is started
        MvcHandler.DisableMvcResponseHeader = True
        AreaRegistration.RegisterAllAreas()
        GlobalConfiguration.Configure(AddressOf WebApiConfig.Register)
        RouteConfig.RegisterRoutes(RouteTable.Routes)
        BundleConfig.RegisterBundles(BundleTable.Bundles)

        Dim config As HttpConfiguration = GlobalConfiguration.Configuration


        config.Formatters.JsonFormatter.SerializerSettings.ReferenceLoopHandling = Newtonsoft.Json.ReferenceLoopHandling.Ignore


    End Sub
End Class