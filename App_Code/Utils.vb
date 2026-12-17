Imports System.Globalization

Public Class Utlis
    Public Shared Function FormatDate(ByVal dt As DateTime) As String

        Dim d = dt.ToString

        'Return Format(DateTime.Parse(d, ), "dd MMM yyyy hh:mm tt", )
        Return dt.ToString("dd MMM yyyy hh:mm", CultureInfo.InstalledUICulture)
    End Function

    Public Shared Sub log(ByVal text As String)
        IO.File.AppendAllText("C:\Debug\MTC.txt", text & vbCrLf)
    End Sub
End Class
