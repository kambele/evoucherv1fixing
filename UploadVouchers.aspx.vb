Imports System.IO

Public Class UploadVouchers
    Inherits System.Web.UI.Page

    Public db As New eVoucherEntities
    Protected Sub Page_Load(ByVal sender As Object, ByVal e As System.EventArgs) Handles Me.Load
        'If System.Web.HttpContext.Current.User.Identity.IsAuthenticated And Helper.IsAdmin(db) Then

        '    '    'By Tangeni
        '    '    'Is System Administrator?
        '    'ElseIf System.Web.HttpContext.Current.User.Identity.IsAuthenticated And Helper.IsSysAdmin(db) Then

        '    '    'End Is System Administrator?
        '    '    'End By Tangeni
        'Else
        '    Response.Redirect("~/503")
        'End If
    End Sub

    Protected Sub Butjton1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim folderPath As String = Server.MapPath("~/Files/")

        'Check whether Directory (Folder) exists.
        If Not Directory.Exists(folderPath) Then
            'If Directory (Folder) does not exists. Create it.
            Directory.CreateDirectory(folderPath)
        End If

        'Save the File to the Directory (Folder).
        FileUpload1.SaveAs(folderPath & Path.GetFileName(FileUpload1.FileName))

        'Display the success message.
        Dim added = 0
        Dim existing = 0

        log(FileUpload1.FileName, "Executing :" & folderPath & Path.GetFileName(FileUpload1.FileName))

        For Each l In File.ReadAllLines(folderPath & Path.GetFileName(FileUpload1.FileName))
            If l.Length > 0 Then
                log(FileUpload1.FileName, "Line :" & l)
                Try
                    Dim line = l.Split(",")

                    Dim pin = line(0)
                    Dim serial = line(1)
                    Dim denomination = line(2).Substring(0, line(2).Length - 2)
                    Dim denomination_code = line(3)

                    Try
                        Dim check = db.vouchers.Single(Function(f) f.voucher_pin = pin And f.serial_pin = serial And f.denomination = denomination And f.denomination_code = denomination_code)
                        existing = existing + 1
                        log(FileUpload1.FileName, "Existing : Serial: " & serial & ": PIN: " & pin)
                    Catch ex As Exception
                        log(FileUpload1.FileName, "New : Serial: " & serial & ": PIN: " & pin)
                        Dim voucher As New voucher
                        voucher.voucher_pin = line(0)
                        voucher.serial_pin = line(1)
                        voucher.denomination = line(2).Substring(0, line(2).Length - 2)
                        voucher.denomination_code = line(3)

                        ''voucher.voucher_expiry = Date.Parse(line(4).Substring(0, 3) & "-" & line(4).Substring(4, 5) & "-" & line(4).Substring(6, 7))
                        voucher.voucher_expiry = Date.ParseExact(line(4), "yyyyMMdd", System.Globalization.DateTimeFormatInfo.InvariantInfo)
                        voucher.delear = line(5)
                        voucher.voucher_description = line(6)
                        voucher.voucher_status = "Available"
                        voucher.amount = Double.Parse(voucher.denomination)

                        Try
                            Dim vt = db.voucher_types.First(Function(f) f.denomination_code = denomination_code And f.voucher_amount = voucher.amount)
                            log(FileUpload1.FileName, "Voucher Type: Founnd : " & vt.voucher_name)
                            voucher.voucher_type_id = vt.voucher_type_id
                        Catch ex1 As Exception
                            log(FileUpload1.FileName, "Voucher Type Not Found ")
                        End Try
                        added = added + 1
                        db.vouchers.Add(voucher)
                        log(FileUpload1.FileName, "To Be Added : Serial: " & serial & ": PIN: " & pin)
                    End Try





                Catch ex As Exception
                    log(FileUpload1.FileName, "Exception : " & l)
                    log(FileUpload1.FileName, "Exception : " & ex.Message)
                End Try



            End If

        Next
        Response.Write("Added: " & added)
        Response.Write("Existing: " & existing)
        Try
            db.SaveChanges()
            log(FileUpload1.FileName, FileUpload1.FileName & "Changes Saved : Okay")
        Catch ex As Exception
            Response.Write(ex.Message)
            Response.Write(ex.StackTrace)
            log(FileUpload1.FileName, FileUpload1.FileName & "Changes Saving : Error")
            log(FileUpload1.FileName, FileUpload1.FileName & "Changes Saving : " & ex.Message)
        End Try




    End Sub

    Private Sub log(ByVal filename As String, ByVal text As String)
        IO.File.AppendAllText("C:\Debug\" & filename, Date.Now.ToString("dd-MM-yyyy HH:mm:ss") & text & vbCrLf)
    End Sub
End Class