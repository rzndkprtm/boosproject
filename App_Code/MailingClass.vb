Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports System.Net
Imports System.Net.Mail
Imports System.Security.Cryptography

Public Class MailingClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString

    Public Function GetDataRow(thisString As String) As DataRow
        Try
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand(thisString, thisConn)
                    Using thisAdapter As New SqlDataAdapter(thisCmd)
                        Dim thisTable As New DataTable()
                        thisAdapter.Fill(thisTable)
                        If thisTable.Rows.Count > 0 Then
                            Return thisTable.Rows(0)
                        Else
                            Return Nothing
                        End If
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function GetDataTable(thisString As String) As DataTable
        Try
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand(thisString, thisConn)
                    Using thisAdapter As New SqlDataAdapter(thisCmd)
                        Dim thisTable As New DataTable()
                        thisAdapter.Fill(thisTable)
                        Return thisTable
                    End Using
                End Using
            End Using
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    Public Function GetDataTableSP(spName As String, params As List(Of SqlParameter)) As DataTable
        Dim thisTable As New DataTable()
        Try
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand(spName, thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    If params IsNot Nothing Then
                        If params.Count > 0 Then
                            thisCmd.Parameters.AddRange(params.ToArray())
                        End If
                    End If
                    Using thisAdapter As New SqlDataAdapter(thisCmd)
                        thisAdapter.Fill(thisTable)
                    End Using
                End Using
            End Using
        Catch ex As Exception
            thisTable = New DataTable()
        End Try
        Return thisTable
    End Function

    Public Function GetItemData(thisString As String) As String
        Dim result As String = String.Empty
        Try
            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()
                Using thisCmd As New SqlCommand(thisString, thisConn)
                    Using rdResult = thisCmd.ExecuteReader
                        While rdResult.Read
                            result = rdResult.Item(0).ToString()
                        End While
                    End Using
                End Using
                thisConn.Close()
            End Using
        Catch ex As Exception
            result = String.Empty
        End Try
        Return result
    End Function

    Public Function GetItemData_Boolean(thisString As String) As Boolean
        Dim result As Boolean = False
        Try
            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()
                Using thisCmd As New SqlCommand(thisString, thisConn)
                    Using rdResult = thisCmd.ExecuteReader
                        While rdResult.Read
                            result = rdResult.Item(0)
                        End While
                    End Using
                End Using
                thisConn.Close()
            End Using
        Catch ex As Exception
            result = False
        End Try
        Return result
    End Function

    Public Function GetItemData_Integer(thisString As String) As Integer
        Dim result As Integer = 0
        Try
            Using thisConn As New SqlConnection(myConn)
                thisConn.Open()
                Using thisCmd As New SqlCommand(thisString, thisConn)
                    Using rdResult = thisCmd.ExecuteReader
                        While rdResult.Read
                            result = rdResult.Item(0)
                        End While
                    End Using
                End Using
                thisConn.Close()
            End Using
        Catch ex As Exception
            result = 0
        End Try
        Return result
    End Function

    Public Function Decrypt(cipherText As String) As String
        Try
            If String.IsNullOrWhiteSpace(cipherText) Then
                Return String.Empty
            End If

            Dim encryptionKey As String = "BUM11ND4H9L084L"
            Dim cipherBytes As Byte() = Convert.FromBase64String(cipherText)

            Using encryptor As Aes = Aes.Create()
                Dim pdb As New Rfc2898DeriveBytes(encryptionKey, New Byte() {&H49, &H76, &H61, &H6E, &H20, &H4D, &H65, &H64, &H76, &H65, &H64, &H65, &H76})

                encryptor.Key = pdb.GetBytes(32)
                encryptor.IV = pdb.GetBytes(16)

                Using ms As New MemoryStream()
                    Using cs As New CryptoStream(ms, encryptor.CreateDecryptor(), CryptoStreamMode.Write)
                        cs.Write(cipherBytes, 0, cipherBytes.Length)
                        cs.FlushFinalBlock()
                    End Using

                    Return Encoding.Unicode.GetString(ms.ToArray())
                End Using
            End Using
        Catch ex As Exception
            Return String.Empty
        End Try
    End Function

    Public Sub ResetPassword(userId As String, newPassword As String)
        Try
            If String.IsNullOrEmpty(userId) Then Exit Sub

            Dim thisData As DataRow = GetDataRow("SELECT Logins.*, Customers.CompanyId AS CompanyId FROM Logins LEFT JOIN Customers ON Logins.CustomerId=Customers.Id WHERE Logins.Id='" & userId & "'")
            If thisData Is Nothing Then Exit Sub

            Dim userName As String = thisData("UserName").ToString()
            Dim userEmail As String = thisData("Email").ToString()
            Dim fullName As String = thisData("FullName").ToString()
            Dim companyId As String = thisData("CompanyId").ToString()
            Dim companyName As String = GetItemData("SELECT Name FROM Companys WHERE Id='" & companyId & "'")
            If companyId = "3" Then companyName = "PT Bumi Indah Global"

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Reset Password' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html>"
            mailBody &= "<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial,Helvetica,sans-serif; color:#333333;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f4f6f9; padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table width='800' cellpadding='0' cellspacing='0' border='0' style='max-width:800px; width:100%; background-color:#ffffff; border:1px solid #e5e7eb; border-radius:8px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:30px 35px; background-color:#263849; border-radius:8px 8px 0 0;'>"
            mailBody &= "<div style='font-size:20px; font-weight:bold; color:#ffffff;'>" & companyName.ToUpper() & "</div>"
            mailBody &= "<div style='font-size:12px; color:#cbd5e1; margin-top:6px;'>ACCOUNT SECURITY NOTIFICATION</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px;'>"

            mailBody &= "<div style='font-size:22px; font-weight:bold; color:#263849; margin-bottom:20px;'>Password Reset Notification</div>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 15px 0;'>Dear <b>" & fullName & "</b>,</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 20px 0;'>A password reset request has been processed for your account. A temporary password has been generated and is provided below.</p>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f8fafc; border:1px solid #e5e7eb; border-radius:6px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 22px;'>"

            mailBody &= "<div style='font-size:12px; color:#6b7280; text-transform:uppercase; margin-bottom:6px;'>Username</div>"
            mailBody &= "<div style='font-size:16px; font-weight:bold; color:#263849; margin-bottom:18px;'>" & userName & "</div>"

            mailBody &= "<div style='font-size:12px; color:#6b7280; text-transform:uppercase; margin-bottom:6px;'>Temporary Password</div>"
            mailBody &= "<div style='font-size:18px; font-weight:bold; color:#2563eb;'>" & newPassword & "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:22px 0 10px 0;'>Please use the credentials above to log in to the system.</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 22px 0;'>For security reasons, you will be required to create a new password upon your first login. Please do not share your temporary password with anyone.</p>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#fff8e6; border-left:4px solid #eab308;'>"
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:15px 18px;'>"
            mailBody &= "<div style='font-size:13px; font-weight:bold; color:#92400e; margin-bottom:5px;'>Security Notice</div>"
            mailBody &= "<div style='font-size:13px; line-height:1.6; color:#78350f;'>If you did not request this password reset, please contact your system administrator immediately. We recommend changing your password as a precaution.</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:25px 0 0 0;'>Kind Regards,</p>"
            mailBody &= "<p style='font-size:15px; font-weight:bold; color:#263849; margin:12px 0 0 0;'>" & companyName.ToUpper() & "</p>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 35px; background-color:#f8fafc; border-top:1px solid #e5e7eb; border-radius:0 0 8px 8px;'>"
            mailBody &= "<div style='font-size:11px; line-height:1.6; color:#9ca3af; text-align:center;'>"
            mailBody &= "This is an automatically generated email. Please do not reply to this message.<br />"
            mailBody &= "&copy; " & DateTime.Now.Year.ToString() & " " & companyName & ". All rights reserved."
            mailBody &= "</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Dim myMail As New MailMessage()
            myMail.Subject = mailSubject
            myMail.From = New MailAddress(mailServer, mailAlias)

            myMail.To.Add(userEmail)
            If Not String.IsNullOrEmpty(mailCc) Then
                For Each thisMail In mailCc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub CustomerWelcome(customerId As String, loginId As String, Optional attachments As List(Of Attachment) = Nothing)
        Try
            Dim settingClass As New SettingClass

            If String.IsNullOrEmpty(customerId) OrElse String.IsNullOrEmpty(loginId) Then Exit Sub

            Dim customerData As DataRow = GetDataRow("SELECT Customers.*, Companys.Name AS CompanyName FROM Customers LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE Customers.Id='" & customerId & "'")
            If customerData Is Nothing Then Exit Sub

            Dim companyId As String = customerData("CompanyId").ToString()
            Dim customerName As String = customerData("Name").ToString()
            Dim companyName As String = customerData("CompanyName").ToString()

            Dim customerOperator As String = customerData("Operator").ToString()

            Dim contactData As DataRow = GetDataRow("SELECT * FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If contactData Is Nothing Then Exit Sub

            Dim contactName As String = contactData("Name").ToString()
            Dim contactEmail As String = contactData("Email").ToString()

            Dim loginData As DataTable = GetDataTable("SELECT * FROM Logins WHERE CustomerId='" & customerId & "' AND Status IN ('Active', 'Inactive', 'Blocked') ORDER BY UserName ASC")
            If loginData.Rows.Count = 0 Then Exit Sub

            Dim actionData As DataRow = GetDataRow("SELECT Logins.*, LoginRoles.Name AS RoleName FROM Logins LEFT JOIN LoginRoles ON Logins.RoleId=LoginRoles.Id WHERE Logins.Id='" & loginId & "'")
            If actionData Is Nothing Then Exit Sub

            Dim actionName As String = actionData("FullName").ToString()
            Dim actionEmail As String = actionData("Email").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Customer Welcome' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html>"
            mailBody &= "<head>"
            mailBody &= "<meta charset='UTF-8'>"
            mailBody &= "<meta name='viewport' content='width=device-width, initial-scale=1.0'>"
            mailBody &= "</head>"

            mailBody &= "<body style='margin:0;padding:0;background-color:#f3f5f8;font-family:Arial,Helvetica,sans-serif;color:#344054;'>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='background-color:#f3f5f8;padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table role='presentation' width='800' cellpadding='0' cellspacing='0' style='max-width:800px;width:100%;background-color:#ffffff;border:1px solid #e5eaf0;border-radius:8px;overflow:hidden;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='background-color:#263b5e;padding:30px 35px;'>"
            mailBody &= "<h1 style='margin:0;color:#ffffff;font-size:23px;font-weight:600;'>Welcome Aboard!</h1>"
            mailBody &= "<p style='margin:9px 0 0;color:#d5deeb;font-size:13px;'>Welcome to JPM Direct Pty Ltd</p>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px;'>"

            mailBody &= "<p style='margin:0 0 20px;color:#344054;font-size:15px;'>"
            mailBody &= "Dear <strong>" & contactName & "</strong>,"
            mailBody &= "</p>"

            mailBody &= "<p style='margin:0 0 18px;color:#475467;font-size:14px;line-height:1.8;'>"
            mailBody &= "Welcome and thank you for choosing us! We are delighted to have you as our new customer and look forward to working with you."
            mailBody &= "</p>"

            mailBody &= "<p style='margin:0 0 25px;color:#475467;font-size:14px;line-height:1.8;'>"
            mailBody &= "Please find below your customer information and login details for accessing our online ordering system."
            mailBody &= "</p>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='border:1px solid #e5eaf0;border-radius:6px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td colspan='2' style='padding:14px 16px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'>"
            mailBody &= "<strong style='color:#263b5e;font-size:14px;'>Customer Information</strong>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='width:35%;padding:12px 16px;color:#667085;font-size:13px;border-bottom:1px solid #e5eaf0;'>Customer Name</td>"
            mailBody &= "<td style='padding:12px 16px;color:#344054;font-size:13px;border-bottom:1px solid #e5eaf0;'><strong>" & customerName & "</strong></td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 16px;color:#667085;font-size:13px;'>Company</td>"
            mailBody &= "<td style='padding:12px 16px;color:#344054;font-size:13px;'><strong>" & companyName & "</strong></td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "<h3 style='margin:28px 0 12px;color:#263b5e;font-size:16px;'>Login Details</h3>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='border-collapse:collapse;font-size:13px;'>"

            mailBody &= "<tr style='background-color:#263b5e;color:#ffffff;text-align:center;'>"
            mailBody &= "<th style='padding:12px 8px;border:1px solid #e5eaf0;'>No.</th>"
            mailBody &= "<th style='padding:12px 8px;border:1px solid #e5eaf0;'>Username</th>"
            mailBody &= "<th style='padding:12px 8px;border:1px solid #e5eaf0;'>Password</th>"
            mailBody &= "</tr>"

            Dim no As Integer = 1
            For i As Integer = 0 To loginData.Rows.Count - 1
                mailBody &= "<tr>"
                mailBody &= "<td style='padding:11px 8px;border:1px solid #e5eaf0;text-align:center;color:#475467;'>" & no & "</td>"
                mailBody &= "<td style='padding:11px 10px;border:1px solid #e5eaf0;color:#344054;'>" & loginData.Rows(i)("UserName").ToString() & "</td>"
                mailBody &= "<td style='padding:11px 10px;border:1px solid #e5eaf0;color:#344054;'>" & settingClass.Decrypt(loginData.Rows(i)("Password").ToString()) & "</td>"
                mailBody &= "</tr>"
                no += 1
            Next

            mailBody &= "</table>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:28px;'>"
            mailBody &= "<tr>"
            mailBody &= "<td align='center' style='padding:22px;background-color:#f5f7fa;border-radius:6px;'>"

            mailBody &= "<p style='margin:0 0 16px;color:#475467;font-size:13px;line-height:1.6;'>"
            mailBody &= "You can access your account through our online ordering system."
            mailBody &= "</p>"

            mailBody &= "<a href='https://ordersblindonline.com/' target='_blank' style='display:inline-block;padding:13px 28px;background-color:#263b5e;color:#ffffff;text-decoration:none;font-size:14px;font-weight:bold;border-radius:5px;'>"
            mailBody &= "Access Online Ordering"
            mailBody &= "</a>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            If companyId = "2" Then
                mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:25px;'>"
                mailBody &= "<tr>"
                mailBody &= "<td style='padding:15px;background-color:#fff8e8;border-left:4px solid #e5a000;border-radius:4px;'>"
                mailBody &= "<strong style='display:block;margin-bottom:6px;color:#8a5b00;font-size:13px;'>Important Security Notice</strong>"
                mailBody &= "<p style='margin:0;color:#795b20;font-size:12px;line-height:1.7;'>"
                mailBody &= "For security reasons, you will be required to change your password after your first login."
                mailBody &= "</p>"
                mailBody &= "</td>"
                mailBody &= "</tr>"
                mailBody &= "</table>"

                mailBody &= "<h3 style='margin:28px 0 15px;color:#263b5e;font-size:16px;'>Who to Contact</h3>"
                mailBody &= "<p style='margin:0 0 15px;color:#667085;font-size:13px;line-height:1.6;'>For assistance, please contact the appropriate team below based on your enquiry.</p>"

                mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-bottom:15px;border:1px solid #e5eaf0;border-radius:6px;'>"
                mailBody &= "<tr><td style='padding:12px 15px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'>"
                mailBody &= "<strong style='color:#263b5e;font-size:13px;'>Sales / Orders</strong>"
                mailBody &= "</td></tr>"

                mailBody &= "<tr><td style='padding:12px 15px;color:#475467;font-size:13px;line-height:1.9;'>"
                mailBody &= "<div>Matt McCamey - matt@jpmdirect.com.au</div>"

                Dim operatorData As DataTable = GetDataTable("SELECT * FROM Logins WHERE Id IN (SELECT CAST(value AS INT) FROM STRING_SPLIT('" & customerOperator & "', ','))")

                If operatorData.Rows.Count > 0 Then
                    For i As Integer = 0 To operatorData.Rows.Count - 1
                        Dim operatorName As String = operatorData.Rows(i)("FullName").ToString()
                        Dim operatorEmail As String = operatorData.Rows(i)("Email").ToString()
                        mailBody &= "<div>" & operatorName & " - " & operatorEmail & "</div>"
                    Next
                End If

                mailBody &= "</td></tr>"
                mailBody &= "</table>"

                mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-bottom:15px;border:1px solid #e5eaf0;border-radius:6px;'>"
                mailBody &= "<tr><td style='padding:12px 15px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'>"
                mailBody &= "<strong style='color:#263b5e;font-size:13px;'>Customer Service / Order Status & Production Enquiries</strong>"
                mailBody &= "</td></tr>"
                mailBody &= "<tr><td style='padding:12px 15px;color:#475467;font-size:13px;'>Indra - order@jpmdirect.com.au</td></tr>"
                mailBody &= "</table>"

                mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-bottom:15px;border:1px solid #e5eaf0;border-radius:6px;'>"
                mailBody &= "<tr><td style='padding:12px 15px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'>"
                mailBody &= "<strong style='color:#263b5e;font-size:13px;'>Finance / Billing</strong>"
                mailBody &= "</td></tr>"
                mailBody &= "<tr><td style='padding:12px 15px;color:#475467;font-size:13px;line-height:1.9;'>"
                mailBody &= "<div>Bella - invoice@jpmdirect.com.au</div>"
                mailBody &= "<div>Fariz - fariz@jpmdirect.com.au</div>"
                mailBody &= "<div>Rosye - accounts@jpmdirect.com.au</div>"
                mailBody &= "</td></tr>"
                mailBody &= "</table>"
            End If

            mailBody &= "<h3 style='margin:30px 0 12px;color:#263b5e;font-size:16px;'>Order Process & Important Notes</h3>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='border:1px solid #e5eaf0;border-radius:6px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:15px 16px;color:#475467;font-size:13px;line-height:1.8;'>"

            mailBody &= "<div style='margin-bottom:12px;'><strong style='color:#263b5e;'>1.</strong>&nbsp; We will check and confirm each order within <strong>24 hours</strong>.</div>"

            mailBody &= "<div style='margin-bottom:12px;'><strong style='color:#263b5e;'>2.</strong>&nbsp; If there are any questions regarding order details, we will contact you. Otherwise, the order will be put into production and shipped on the earliest available container.</div>"

            mailBody &= "<div style='margin-bottom:12px;'><strong style='color:#263b5e;'>3.</strong>&nbsp; Once you have received and confirmed the order confirmation, the order <strong>cannot be cancelled</strong>.</div>"

            mailBody &= "<div style='margin-bottom:12px;'><strong style='color:#263b5e;'>4.</strong>&nbsp; When placing future orders, our factory will make all deductions. You only need to provide <strong>pin-to-pin</strong> or <strong>bracket-to-bracket</strong> measurements.</div>"

            mailBody &= "<div><strong style='color:#263b5e;'>5.</strong>&nbsp; If you have any questions about this procedure, please do not hesitate to ask.</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            If attachments IsNot Nothing AndAlso attachments.Count > 0 Then
                mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:25px;'>"
                mailBody &= "<tr>"
                mailBody &= "<td style='padding:15px;background-color:#eef5ff;border-left:4px solid #3975b9;border-radius:4px;'>"
                mailBody &= "<strong style='display:block;margin-bottom:6px;color:#263b5e;font-size:13px;'>Additional Documents</strong>"
                mailBody &= "<p style='margin:0;color:#475467;font-size:13px;line-height:1.6;'>"
                mailBody &= "We have also attached the relevant documents for your reference."
                mailBody &= "</p>"
                mailBody &= "</td>"
                mailBody &= "</tr>"
                mailBody &= "</table>"

            End If

            mailBody &= "<p style='margin:28px 0 0;color:#475467;font-size:14px;line-height:1.8;'>"
            mailBody &= "We look forward to building a long and prosperous relationship with you."
            mailBody &= "</p>"

            mailBody &= "<p style='margin:25px 0 0;color:#475467;font-size:13px;line-height:1.8;'>"
            mailBody &= "Kind regards,<br/><br/><br/>"
            mailBody &= "<strong style='color:#263b5e;font-size:14px;'>" & actionName & "</strong><br/>"
            mailBody &= "<strong style='color:#263b5e;'>" & companyName.ToUpper() & "</strong>"
            mailBody &= "</p>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 35px;background-color:#f5f7fa;border-top:1px solid #e5eaf0;text-align:center;'>"
            mailBody &= "<p style='margin:0;color:#98a2b3;font-size:11px;line-height:1.7;'>"
            mailBody &= "This is an automated email. Please do not reply directly to this message."
            mailBody &= "<br/>If you need assistance, please contact the relevant team listed above."
            mailBody &= "<br/><br/>© " & DateTime.Now.Year.ToString() & " " & companyName & ". All rights reserved."
            mailBody &= "</p>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Using myMail As New MailMessage()
                myMail.Subject = mailSubject
                myMail.From = New MailAddress(mailServer, mailAlias)
                myMail.To.Add(contactEmail)

                For Each thisMail In mailCc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next

                If companyId = "2" Then
                    Dim operatorEmail As String = GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id=TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & customerId & "';")

                    If Not String.IsNullOrEmpty(operatorEmail) Then
                        For Each email As String In operatorEmail.Split(";"c)
                            If Not String.IsNullOrWhiteSpace(email) Then myMail.CC.Add(email.Trim())
                        Next
                    End If
                End If

                If Not String.IsNullOrEmpty(mailBcc) Then
                    For Each thisMail In mailBcc.Split(";"c)
                        If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                    Next
                End If

                If attachments IsNot Nothing Then
                    For Each attachment As Attachment In attachments
                        myMail.Attachments.Add(attachment)
                    Next
                End If

                myMail.Body = mailBody
                myMail.IsBodyHtml = True

                Using smtpClient As New SmtpClient()
                    smtpClient.Host = mailHost
                    smtpClient.Port = mailPort
                    smtpClient.EnableSsl = mailEnableSSL
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
                    smtpClient.Timeout = 120000

                    If mailNetworkCredentials Then
                        smtpClient.UseDefaultCredentials = False
                        smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
                    Else
                        smtpClient.UseDefaultCredentials = mailDefaultCredentials
                    End If

                    smtpClient.Send(myMail)
                End Using
            End Using
        Catch ex As Exception
        End Try
    End Sub

    Public Sub CustomerLogin(customerId As String, loginEmail As String, actionBy As String, Optional attachments As List(Of Attachment) = Nothing)
        Try
            If String.IsNullOrEmpty(customerId) OrElse String.IsNullOrEmpty(loginEmail) OrElse String.IsNullOrEmpty(actionBy) Then Exit Sub

            Dim customerData As DataRow = GetDataRow("SELECT Customers.*, Companys.Name AS CompanyName FROM Customers LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE Customers.Id='" & customerId & "'")
            If customerData Is Nothing Then Exit Sub

            Dim customerName As String = customerData("Name").ToString()
            Dim companyId As String = customerData("CompanyId").ToString()
            Dim companyName As String = customerData("CompanyName").ToString()

            Dim contactData As DataRow = GetDataRow("SELECT * FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If contactData Is Nothing Then Exit Sub

            Dim loginData As DataTable = GetDataTable("SELECT * FROM Logins WHERE CustomerId='" & customerId & "' AND Status IN ('Active', 'Inactive', 'Blocked') ORDER BY UserName ASC")
            If loginData.Rows.Count = 0 Then Exit Sub

            Dim actionData As DataRow = GetDataRow("SELECT FullName, Email FROM Logins WHERE Id='" & actionBy & "'")
            If actionData Is Nothing Then Exit Sub

            Dim actionName As String = actionData("FullName").ToString()
            Dim actionEmail As String = actionData("Email").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Customer Login' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty
            Dim attachmentInfo As String = String.Empty

            If attachments IsNot Nothing AndAlso attachments.Count > 0 Then
                Dim attachmentList As String = String.Empty

                For Each thisAttachment As Attachment In attachments
                    If thisAttachment IsNot Nothing Then
                        attachmentList &= "<tr>"
                        attachmentList &= "<td style='padding:10px 14px;border-bottom:1px solid #e9edf2;color:#344054;font-size:13px;'>"
                        attachmentList &= "&#128206;&nbsp; " & HttpUtility.HtmlEncode(IO.Path.GetFileName(thisAttachment.Name))
                        attachmentList &= "</td>"
                        attachmentList &= "</tr>"
                    End If
                Next

                If Not String.IsNullOrEmpty(attachmentList) Then
                    attachmentInfo &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:25px;border:1px solid #e5eaf0;border-radius:6px;'>"
                    attachmentInfo &= "<tr><td style='padding:15px 16px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'><strong style='color:#263b5e;font-size:14px;'>Additional Documents</strong></td></tr>"
                    attachmentInfo &= "<tr><td style='padding:12px 16px 5px;color:#667085;font-size:13px;'>Please find the following documents attached for your reference:</td></tr>"
                    attachmentInfo &= attachmentList
                    attachmentInfo &= "</table>"
                End If
            End If

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html><head><meta charset='UTF-8'><meta name='viewport' content='width=device-width, initial-scale=1.0'></head>"
            mailBody &= "<body style='margin:0;padding:0;background-color:#f3f5f8;font-family:Arial,Helvetica,sans-serif;color:#344054;'>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='background-color:#f3f5f8;padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table role='presentation' width='800' cellpadding='0' cellspacing='0' style='max-width:800px;width:100%;background-color:#ffffff;border:1px solid #e5eaf0;border-radius:8px;overflow:hidden;'>"

            mailBody &= "<tr><td style='background-color:#263b5e;padding:28px 35px;'>"
            mailBody &= "<h1 style='margin:0;color:#ffffff;font-size:22px;font-weight:600;'>Customer Login Details</h1>"
            mailBody &= "<p style='margin:8px 0 0;color:#d5deeb;font-size:13px;'>Your account information and access details</p>"
            mailBody &= "</td></tr>"

            mailBody &= "<tr><td style='padding:35px;'>"

            mailBody &= "<p style='margin:0 0 18px;font-size:15px;'>Dear <strong>" & HttpUtility.HtmlEncode(contactData("Name").ToString()) & "</strong>,</p>"

            mailBody &= "<p style='margin:0 0 20px;line-height:1.7;font-size:14px;color:#475467;'>"
            mailBody &= "This email provides a summary of your customer account login details for accessing our online ordering system."
            mailBody &= "</p>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='border:1px solid #e5eaf0;border-radius:6px;'>"

            mailBody &= "<tr><td colspan='2' style='padding:14px 16px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'><strong style='color:#263b5e;font-size:14px;'>Account Information</strong></td></tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='width:35%;padding:12px 16px;color:#667085;font-size:13px;border-bottom:1px solid #e5eaf0;'>Customer</td>"
            mailBody &= "<td style='padding:12px 16px;color:#344054;font-size:13px;border-bottom:1px solid #e5eaf0;'><strong>" & HttpUtility.HtmlEncode(customerName) & "</strong></td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 16px;color:#667085;font-size:13px;'>Company</td>"
            mailBody &= "<td style='padding:12px 16px;color:#344054;font-size:13px;'><strong>" & HttpUtility.HtmlEncode(companyName) & "</strong></td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "<h3 style='margin:28px 0 12px;color:#263b5e;font-size:15px;'>Login Credentials</h3>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='border-collapse:collapse;font-size:13px;'>"
            mailBody &= "<tr style='background-color:#263b5e;color:#ffffff;text-align:center;'>"
            mailBody &= "<th style='padding:11px 8px;border:1px solid #e5eaf0;'>No.</th>"
            mailBody &= "<th style='padding:11px 8px;border:1px solid #e5eaf0;'>Username</th>"
            mailBody &= "<th style='padding:11px 8px;border:1px solid #e5eaf0;'>Password</th>"
            mailBody &= "<th style='padding:11px 8px;border:1px solid #e5eaf0;'>Status</th>"
            mailBody &= "</tr>"

            Dim no As Integer = 1

            For i As Integer = 0 To loginData.Rows.Count - 1
                mailBody &= "<tr>"
                mailBody &= "<td style='padding:10px 8px;border:1px solid #e5eaf0;text-align:center;'>" & no & "</td>"
                mailBody &= "<td style='padding:10px 8px;border:1px solid #e5eaf0;text-align:center;'>" & HttpUtility.HtmlEncode(loginData.Rows(i)("UserName").ToString()) & "</td>"
                mailBody &= "<td style='padding:10px 8px;border:1px solid #e5eaf0;text-align:center;'>" & HttpUtility.HtmlEncode(Decrypt(loginData.Rows(i)("Password").ToString())) & "</td>"
                mailBody &= "<td style='padding:10px 8px;border:1px solid #e5eaf0;text-align:center;'>" & HttpUtility.HtmlEncode(loginData.Rows(i)("Status").ToString()) & "</td>"
                mailBody &= "</tr>"

                no += 1
            Next

            mailBody &= "</table>"

            mailBody &= attachmentInfo

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:28px;'>"
            mailBody &= "<tr><td align='center' style='padding:20px;background-color:#f5f7fa;border-radius:6px;'>"
            mailBody &= "<p style='margin:0 0 15px;color:#475467;font-size:13px;'>Access our online ordering system using the button below.</p>"
            mailBody &= "<a href='https://ordersblindonline.com/' target='_blank' style='display:inline-block;padding:12px 28px;background-color:#263b5e;color:#ffffff;text-decoration:none;font-size:14px;font-weight:bold;border-radius:5px;'>Access Online Ordering</a>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:25px;'>"
            mailBody &= "<tr><td style='padding:15px;background-color:#fff8e8;border-left:4px solid #e5a000;border-radius:4px;'>"
            mailBody &= "<strong style='display:block;margin-bottom:6px;color:#8a5b00;font-size:13px;'>Security Notice</strong>"
            mailBody &= "<p style='margin:0;color:#795b20;font-size:12px;line-height:1.6;'>Please keep your login credentials confidential and do not share your password with anyone. If you believe your account has been accessed without authorisation, please contact our team immediately.</p>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='margin:28px 0 5px;color:#475467;font-size:13px;line-height:1.7;'>If you require any assistance, please do not hesitate to contact our team.</p>"

            mailBody &= "<p style='margin:20px 0 0;color:#475467;font-size:13px;line-height:1.7;'>"
            mailBody &= "Kind regards,<br/><br/><br/>"
            mailBody &= "<strong style='color:#263b5e;'>" & HttpUtility.HtmlEncode(actionName) & "</strong><br/>"
            mailBody &= HttpUtility.HtmlEncode(companyName)
            mailBody &= "</p>"

            mailBody &= "</td></tr>"

            mailBody &= "<tr><td style='padding:18px 35px;background-color:#f5f7fa;border-top:1px solid #e5eaf0;text-align:center;'>"
            mailBody &= "<p style='margin:0;color:#98a2b3;font-size:11px;line-height:1.6;'>"
            mailBody &= "This is an automatically generated email. Please do not reply directly to this message."
            mailBody &= "<br/>© " & DateTime.Now.Year.ToString() & " " & HttpUtility.HtmlEncode(companyName) & ". All rights reserved."
            mailBody &= "</p>"
            mailBody &= "</td></tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body></html>"

            Using myMail As New MailMessage()
                myMail.Subject = mailSubject
                myMail.From = New MailAddress(mailServer, mailAlias)
                myMail.To.Add(loginEmail)

                ' CC
                For Each thisMail As String In mailCc.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(thisMail) Then
                        myMail.CC.Add(thisMail.Trim())
                    End If
                Next

                ' Operator Email
                Dim operatorEmail As String = GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id=TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & customerId & "';")

                If Not String.IsNullOrWhiteSpace(operatorEmail) Then
                    For Each email As String In operatorEmail.Split(";"c)
                        email = email.Trim()

                        If Not String.IsNullOrWhiteSpace(email) Then
                            If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(email, StringComparison.OrdinalIgnoreCase)) Then
                                myMail.CC.Add(email)
                            End If
                        End If
                    Next
                End If

                ' Action Email
                If Not String.IsNullOrWhiteSpace(actionEmail) Then
                    actionEmail = actionEmail.Trim()
                    If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(actionEmail, StringComparison.OrdinalIgnoreCase)) Then
                        myMail.CC.Add(actionEmail)
                    End If
                End If

                ' BCC
                If Not String.IsNullOrEmpty(mailBcc) Then
                    For Each thisMail As String In mailBcc.Split(";"c)
                        If Not String.IsNullOrWhiteSpace(thisMail.Trim()) Then
                            myMail.Bcc.Add(thisMail.Trim())
                        End If
                    Next
                End If

                ' Attachments
                If attachments IsNot Nothing Then
                    For Each thisAttachment As Attachment In attachments
                        If thisAttachment IsNot Nothing Then
                            myMail.Attachments.Add(thisAttachment)
                        End If
                    Next
                End If

                myMail.Body = mailBody
                myMail.IsBodyHtml = True

                Using smtpClient As New SmtpClient()
                    smtpClient.Host = mailHost
                    smtpClient.Port = mailPort
                    smtpClient.EnableSsl = mailEnableSSL
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
                    smtpClient.Timeout = 120000

                    If mailNetworkCredentials Then
                        smtpClient.UseDefaultCredentials = False
                        smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
                    Else
                        smtpClient.UseDefaultCredentials = mailDefaultCredentials
                    End If

                    smtpClient.Send(myMail)
                End Using
            End Using
        Catch ex As Exception
            Throw
        End Try
    End Sub

    Public Sub PersonalLogin(loginId As String, loginEmail As String, actionBy As String)
        Try
            If String.IsNullOrEmpty(loginId) OrElse String.IsNullOrEmpty(loginEmail) OrElse String.IsNullOrEmpty(actionBy) Then Exit Sub

            Dim dataLogin As DataRow = GetDataRow("SELECT Logins.Email, Logins.Password, Logins.CustomerId, Logins.UserName, Logins.FullName, Logins.CustomerId, Customers.CompanyId, Companys.Name AS CompanyName FROM Logins LEFT JOIN Customers ON Logins.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE Logins.Id='" & loginId & "'")

            Dim companyName As String = dataLogin("CompanyName").ToString()

            Dim actionData As DataRow = GetDataRow("SELECT FullName, Email FROM Logins WHERE Id='" & actionBy & "'")
            If actionData Is Nothing Then Exit Sub
            Dim actionName As String = actionData("FullName").ToString()
            Dim actionEmail As String = actionData("Email").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & dataLogin("CompanyId").ToString() & "' AND Name='Personal Login' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html>"
            mailBody &= "<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial,Helvetica,sans-serif; color:#333333;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f4f6f9; padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table width='800' cellpadding='0' cellspacing='0' border='0' style='max-width:800px; width:100%; background-color:#ffffff; border:1px solid #e5e7eb; border-radius:8px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:30px 35px; background-color:#263849; border-radius:8px 8px 0 0;'>"
            mailBody &= "<div style='font-size:20px; font-weight:bold; color:#ffffff;'>" & companyName.ToUpper() & "</div>"
            mailBody &= "<div style='font-size:12px; color:#cbd5e1; margin-top:6px;'>ACCOUNT INFORMATION</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px;'>"

            mailBody &= "<div style='font-size:22px; font-weight:bold; color:#263849; margin-bottom:20px;'>Your Account Login Details</div>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 15px 0;'>Dear " & dataLogin("FullName").ToString() & ",</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 20px 0;'>Your personal account login details are provided below. You can use these credentials to access our online ordering system.</p>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f8fafc; border:1px solid #e5e7eb;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 22px;'>"

            mailBody &= "<div style='font-size:12px; color:#6b7280; text-transform:uppercase; margin-bottom:6px;'>Username</div>"
            mailBody &= "<div style='font-size:16px; font-weight:bold; color:#263849; margin-bottom:18px;'>" & dataLogin("UserName").ToString() & "</div>"

            mailBody &= "<div style='font-size:12px; color:#6b7280; text-transform:uppercase; margin-bottom:6px;'>Password</div>"
            mailBody &= "<div style='font-size:18px; font-weight:bold; color:#2563eb;'>" & Decrypt(dataLogin("Password").ToString()) & "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:25px 0 15px 0;'>To access your account, please visit our online ordering system:</p>"

            mailBody &= "<table cellpadding='0' cellspacing='0' border='0' style='margin-bottom:20px;'>"
            mailBody &= "<tr>"
            mailBody &= "<td align='center' style='background-color:#2563eb; border-radius:5px;'>"
            mailBody &= "<a href='https://ordersblindonline.com/' target='_blank' style='display:inline-block; padding:12px 25px; color:#ffffff; font-size:14px; font-weight:bold; text-decoration:none;'>Access Your Account</a>"
            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='font-size:13px; line-height:1.7; color:#6b7280; margin:0 0 20px 0;'>Alternatively, you can copy and paste the following address into your browser:<br /><a href='https://ordersblindonline.com/' style='color:#2563eb; text-decoration:none;'>https://ordersblindonline.com/</a></p>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#fff8e6; border-left:4px solid #eab308;'>"
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:15px 18px;'>"
            mailBody &= "<div style='font-size:13px; font-weight:bold; color:#92400e; margin-bottom:5px;'>Security Notice</div>"
            mailBody &= "<div style='font-size:13px; line-height:1.6; color:#78350f;'>Please keep your login credentials confidential and do not share them with anyone. If you experience any issues accessing your account, please contact us for assistance.</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:25px 0 5px 0;'>Kind regards,</p><br /><br />"
            mailBody &= "<div style='font-size:15px; font-weight:bold; color:#263849;'>" & actionName & "</div>"
            mailBody &= "<div style='font-size:13px; color:#6b7280; margin-top:3px;'>" & companyName & "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 35px; background-color:#f8fafc; border-top:1px solid #e5e7eb; border-radius:0 0 8px 8px;'>"
            mailBody &= "<div style='font-size:11px; line-height:1.6; color:#9ca3af; text-align:center;'>"
            mailBody &= "This is an automatically generated email. Please do not reply to this message.<br />"
            mailBody &= "&copy; " & DateTime.Now.Year.ToString() & " " & companyName & ". All rights reserved."
            mailBody &= "</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Dim myMail As New MailMessage()
            myMail.Subject = mailSubject
            myMail.From = New MailAddress(mailServer, mailAlias)

            myMail.To.Add(loginEmail)
            For Each thisMail In mailCc.Split(";"c)
                If Not String.IsNullOrWhiteSpace(thisMail) Then
                    myMail.CC.Add(thisMail.Trim())
                End If
            Next
            Dim operatorEmail As String = GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id=TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & dataLogin("CustomerId").ToString() & "';")
            If Not String.IsNullOrWhiteSpace(operatorEmail) Then
                For Each email As String In operatorEmail.Split(";"c)
                    email = email.Trim()

                    If Not String.IsNullOrWhiteSpace(email) Then
                        If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(email, StringComparison.OrdinalIgnoreCase)) Then

                            myMail.CC.Add(email)
                        End If
                    End If
                Next
            End If
            If Not String.IsNullOrWhiteSpace(actionEmail) Then
                actionEmail = actionEmail.Trim()
                If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(actionEmail, StringComparison.OrdinalIgnoreCase)) Then

                    myMail.CC.Add(actionEmail)
                End If
            End If
            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub CustomerFile(customerId As String, loginEmail As String, actionBy As String, Optional attachments As List(Of Attachment) = Nothing)
        Try
            If String.IsNullOrEmpty(customerId) OrElse String.IsNullOrEmpty(loginEmail) OrElse String.IsNullOrEmpty(actionBy) Then Exit Sub
            If attachments Is Nothing OrElse attachments.Count = 0 Then Exit Sub

            Dim customerData As DataRow = GetDataRow("SELECT Customers.*, Companys.Name AS CompanyName FROM Customers LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE Customers.Id='" & customerId & "'")
            If customerData Is Nothing Then Exit Sub

            Dim customerName As String = customerData("Name").ToString()
            Dim companyId As String = customerData("CompanyId").ToString()
            Dim companyName As String = customerData("CompanyName").ToString()

            Dim contactData As DataRow = GetDataRow("SELECT * FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If contactData Is Nothing Then Exit Sub

            Dim actionData As DataRow = GetDataRow("SELECT FullName, Email FROM Logins WHERE Id='" & actionBy & "'")
            If actionData Is Nothing Then Exit Sub

            Dim actionName As String = actionData("FullName").ToString()
            Dim actionEmail As String = actionData("Email").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Customer File' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty
            Dim attachmentInfo As String = String.Empty

            If attachments IsNot Nothing AndAlso attachments.Count > 0 Then
                Dim attachmentList As String = String.Empty

                For Each thisAttachment As Attachment In attachments
                    If thisAttachment IsNot Nothing Then
                        attachmentList &= "<tr>"
                        attachmentList &= "<td style='padding:10px 14px;border-bottom:1px solid #e9edf2;color:#344054;font-size:13px;'>"
                        attachmentList &= "&#128206;&nbsp; " & HttpUtility.HtmlEncode(IO.Path.GetFileName(thisAttachment.Name))
                        attachmentList &= "</td>"
                        attachmentList &= "</tr>"
                    End If
                Next

                If Not String.IsNullOrEmpty(attachmentList) Then
                    attachmentInfo &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='margin-top:25px;border:1px solid #e5eaf0;border-radius:6px;'>"
                    attachmentInfo &= "<tr><td style='padding:15px 16px;background-color:#f5f7fa;border-bottom:1px solid #e5eaf0;'><strong style='color:#263b5e;font-size:14px;'>Attached Documents</strong></td></tr>"
                    attachmentInfo &= "<tr><td style='padding:12px 16px 5px;color:#667085;font-size:13px;'>Please find the following documents attached for your reference:</td></tr>"
                    attachmentInfo &= attachmentList
                    attachmentInfo &= "</table>"
                End If
            End If

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html><head><meta charset='UTF-8'><meta name='viewport' content='width=device-width, initial-scale=1.0'></head>"
            mailBody &= "<body style='margin:0;padding:0;background-color:#f3f5f8;font-family:Arial,Helvetica,sans-serif;color:#344054;'>"

            mailBody &= "<table role='presentation' width='100%' cellpadding='0' cellspacing='0' style='background-color:#f3f5f8;padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table role='presentation' width='800' cellpadding='0' cellspacing='0' style='max-width:800px;width:100%;background-color:#ffffff;border:1px solid #e5eaf0;border-radius:8px;overflow:hidden;'>"

            mailBody &= "<tr><td style='background-color:#263b5e;padding:28px 35px;'>"
            mailBody &= "<h1 style='margin:0;color:#ffffff;font-size:22px;font-weight:600;'>Documents & Attachments</h1>"
            mailBody &= "<p style='margin:8px 0 0;color:#d5deeb;font-size:13px;'>Important documents for your reference</p>"
            mailBody &= "</td></tr>"

            mailBody &= "<tr><td style='padding:35px;'>"

            mailBody &= "<p style='margin:0 0 18px;font-size:15px;'>Dear <strong>" & HttpUtility.HtmlEncode(contactData("Name").ToString()) & "</strong>,</p>"

            mailBody &= "<p style='margin:0 0 20px;line-height:1.7;font-size:14px;color:#475467;'>"
            mailBody &= "Please find the attached documents for your reference. We have included the relevant files for your review and records."
            mailBody &= "</p>"

            mailBody &= attachmentInfo

            mailBody &= "<p style='margin:28px 0 5px;color:#475467;font-size:13px;line-height:1.7;'>"
            mailBody &= "If you have any questions or require further assistance, please do not hesitate to contact our team."
            mailBody &= "</p>"

            mailBody &= "<p style='margin:20px 0 0;color:#475467;font-size:13px;line-height:1.7;'>"
            mailBody &= "Kind regards,<br/><br/><br/>"
            mailBody &= "<strong style='color:#263b5e;'>" & HttpUtility.HtmlEncode(actionName) & "</strong><br/>"
            mailBody &= HttpUtility.HtmlEncode(companyName)
            mailBody &= "</p>"

            mailBody &= "</td></tr>"

            mailBody &= "<tr><td style='padding:18px 35px;background-color:#f5f7fa;border-top:1px solid #e5eaf0;text-align:center;'>"
            mailBody &= "<p style='margin:0;color:#98a2b3;font-size:11px;line-height:1.6;'>"
            mailBody &= "This is an automatically generated email. Please do not reply directly to this message."
            mailBody &= "<br/>© " & DateTime.Now.Year.ToString() & " " & HttpUtility.HtmlEncode(companyName) & ". All rights reserved."
            mailBody &= "</p>"
            mailBody &= "</td></tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body></html>"

            Using myMail As New MailMessage()
                myMail.Subject = mailSubject
                myMail.From = New MailAddress(mailServer, mailAlias)
                myMail.To.Add(loginEmail)

                For Each thisMail As String In mailCc.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(thisMail) Then
                        myMail.CC.Add(thisMail.Trim())
                    End If
                Next

                Dim operatorEmail As String = GetItemData("SELECT ISNULL(STRING_AGG(Logins.Email, ';'), '') FROM Customers OUTER APPLY STRING_SPLIT(Customers.Operator, ',') operatorArray LEFT JOIN Logins ON Logins.Id=TRY_CAST(operatorArray.value AS INT) WHERE Customers.Id='" & customerId & "';")

                If Not String.IsNullOrWhiteSpace(operatorEmail) Then
                    For Each email As String In operatorEmail.Split(";"c)
                        email = email.Trim()

                        If Not String.IsNullOrWhiteSpace(email) Then
                            If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(email, StringComparison.OrdinalIgnoreCase)) Then
                                myMail.CC.Add(email)
                            End If
                        End If
                    Next
                End If

                If Not String.IsNullOrWhiteSpace(actionEmail) Then
                    actionEmail = actionEmail.Trim()

                    If Not myMail.CC.Cast(Of MailAddress)().Any(Function(x) x.Address.Equals(actionEmail, StringComparison.OrdinalIgnoreCase)) Then
                        myMail.CC.Add(actionEmail)
                    End If
                End If

                If Not String.IsNullOrEmpty(mailBcc) Then
                    For Each thisMail As String In mailBcc.Split(";"c)
                        If Not String.IsNullOrWhiteSpace(thisMail.Trim()) Then
                            myMail.Bcc.Add(thisMail.Trim())
                        End If
                    Next
                End If

                If attachments IsNot Nothing Then
                    For Each thisAttachment As Attachment In attachments
                        If thisAttachment IsNot Nothing Then
                            myMail.Attachments.Add(thisAttachment)
                        End If
                    Next
                End If

                myMail.Body = mailBody
                myMail.IsBodyHtml = True

                Using smtpClient As New SmtpClient()
                    smtpClient.Host = mailHost
                    smtpClient.Port = mailPort
                    smtpClient.EnableSsl = mailEnableSSL
                    smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
                    smtpClient.Timeout = 120000

                    If mailNetworkCredentials Then
                        smtpClient.UseDefaultCredentials = False
                        smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
                    Else
                        smtpClient.UseDefaultCredentials = mailDefaultCredentials
                    End If

                    smtpClient.Send(myMail)
                End Using
            End Using
        Catch ex As Exception
        End Try
    End Sub

    Public Sub NewOrder(headerId As String)
        Try
            If String.IsNullOrEmpty(headerId) Then Exit Sub

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & headerId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim previewClass As New PreviewClass
            Dim pdfBytes As Byte() = previewClass.BindContent(headerId)

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()
            Dim orderNote As String = orderData("OrderNote").ToString()
            Dim orderCreated As String = orderData("CreatedBy").ToString()
            Dim orderFactory As String = orderData("OrderFactory").ToString()

            Dim customerName As String = orderData("CustomerName").ToString()
            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='New Order' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<!DOCTYPE html>"
            mailBody &= "<html>"
            mailBody &= "<body style='margin:0; padding:0; background-color:#f4f6f9; font-family:Arial,Helvetica,sans-serif; color:#333333;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f4f6f9; padding:30px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table width='800' cellpadding='0' cellspacing='0' border='0' style='max-width:800px; width:100%; background-color:#ffffff; border:1px solid #e5e7eb; border-radius:8px;'>"

            ' HEADER
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:30px 35px; background-color:#263849; border-radius:8px 8px 0 0;'>"
            mailBody &= "<div style='font-size:20px; font-weight:bold; color:#ffffff;'>" & HttpUtility.HtmlEncode(companyName.ToUpper()) & "</div>"
            mailBody &= "<div style='font-size:12px; color:#cbd5e1; margin-top:6px;'>ORDER MANAGEMENT NOTIFICATION</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' BODY
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px;'>"

            mailBody &= "<div style='font-size:22px; font-weight:bold; color:#263849; margin-bottom:20px;'>Order Confirmation</div>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 15px 0;'>Dear <b>" & HttpUtility.HtmlEncode(customerName) & "</b>,</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 15px 0;'>Thank you for placing your order with us. We sincerely appreciate your continued trust and support.</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 25px 0;'>We are pleased to confirm that your order has been successfully received and registered in our system. It has also been automatically forwarded to our production team for processing.</p>"

            ' ORDER DETAILS
            mailBody &= "<div style='font-size:15px; font-weight:bold; color:#263849; margin-bottom:12px;'>Order Details</div>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f8fafc; border:1px solid #e5e7eb; border-radius:6px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 22px;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0'>"

            mailBody &= "<tr>"
            mailBody &= "<td width='35%' style='padding:7px 0; font-size:13px; color:#6b7280;'>Order ID</td>"
            mailBody &= "<td style='padding:7px 0; font-size:14px; font-weight:bold; color:#263849;'>" & HttpUtility.HtmlEncode(orderId) & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td width='35%' style='padding:7px 0; font-size:13px; color:#6b7280;'>Order Number</td>"
            mailBody &= "<td style='padding:7px 0; font-size:14px; font-weight:bold; color:#263849;'>" & HttpUtility.HtmlEncode(orderNumber) & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td width='35%' style='padding:7px 0; font-size:13px; color:#6b7280;'>Order Note</td>"
            mailBody &= "<td style='padding:7px 0; font-size:14px; font-weight:bold; color:#263849;'>" & HttpUtility.HtmlEncode(orderNote) & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td width='35%' style='padding:7px 0; font-size:13px; color:#6b7280;'>Order Name</td>"
            mailBody &= "<td style='padding:7px 0; font-size:14px; color:#263849;'>" & HttpUtility.HtmlEncode(orderName) & "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            ' IMPORTANT NOTICE
            mailBody &= "<div style='font-size:15px; font-weight:bold; color:#263849; margin:25px 0 12px 0;'>Important Notice</div>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#fff8e6; border-left:4px solid #eab308;'>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:16px 18px;'>"

            mailBody &= "<div style='font-size:13px; line-height:1.7; color:#78350f;'>"
            mailBody &= "Once submitted, your order is automatically forwarded to our production system. Therefore, cancellations or modifications cannot be accommodated after submission."
            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            ' CLOSING
            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:25px 0 15px 0;'>Should you have any questions or require further assistance, please contact our office. Our team will be happy to assist you.</p>"

            mailBody &= "<p style='font-size:14px; line-height:1.7; color:#4b5563; margin:0 0 22px 0;'>Thank you for your understanding and continued business. We truly value your trust in our products and services.</p>"

            mailBody &= "<table cellpadding='0' cellspacing='0' border='0' style='margin-top:25px;'>"
            mailBody &= "<tr>"
            mailBody &= "<td style='font-size:14px; line-height:1.7; color:#4b5563;'>Kind Regards,</td>"
            mailBody &= "</tr>"
            mailBody &= "<tr>"
            mailBody &= "<td style='padding-top:12px; font-size:15px; font-weight:bold; color:#263849;'>" & HttpUtility.HtmlEncode(companyName.ToUpper()) & "</td>"
            mailBody &= "</tr>"
            mailBody &= "</table>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' FOOTER
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 35px; background-color:#f8fafc; border-top:1px solid #e5e7eb; border-radius:0 0 8px 8px;'>"

            mailBody &= "<div style='font-size:11px; line-height:1.6; color:#9ca3af; text-align:center;'>"
            mailBody &= "This is an automatically generated email. Please do not reply directly to this message. For any correspondence, kindly contact our team through the usual communication channels."
            mailBody &= "<br />"
            mailBody &= "&copy; " & DateTime.Now.Year.ToString() & " " & HttpUtility.HtmlEncode(companyName) & ". All rights reserved."
            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"
            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Dim subject As String = String.Format("Order Confirmation - {0} - {1} - #{2}", customerName, orderNumber, orderId)

            Dim myMail As New MailMessage
            myMail.Subject = subject
            myMail.From = New MailAddress(mailServer, mailAlias)

            Dim customerMail As String = GetItemData("SELECT Email FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If String.IsNullOrEmpty(customerMail) Then Exit Sub
            If Not String.IsNullOrEmpty(customerMail) Then
                myMail.To.Add(customerMail)
            End If

            Dim ccSet As New HashSet(Of String)(StringComparer.OrdinalIgnoreCase)
            Dim customerMail_CC As DataTable = GetDataTable("SELECT Email FROM CustomerContacts CROSS APPLY STRING_SPLIT(Tags, ',') AS thisArray WHERE CustomerId='" & customerId & "' AND thisArray.VALUE='Confirming' AND LTRIM(RTRIM(Email)) <> '' AND Email IS NOT NULL AND [Primary]=0")
            If customerMail_CC.Rows.Count > 0 Then
                For Each row As DataRow In customerMail_CC.Rows
                    ccSet.Add(row("Email").ToString().Trim())
                Next
            End If

            If Not String.IsNullOrWhiteSpace(mailCc) Then
                For Each email As String In mailCc.Split(";"c)
                    ccSet.Add(email.Trim())
                Next
            End If

            For Each ccEmail As String In ccSet
                If Not String.IsNullOrWhiteSpace(ccEmail) Then
                    myMail.CC.Add(ccEmail)
                End If
            Next

            If orderFactory.Contains("CHINA") Then
                myMail.Bcc.Add("no-reply@ordersblindonline.com")
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True

            Dim ms As New MemoryStream(pdfBytes)
            Dim attach As New Attachment(ms, "ORDER-" & orderId & ".pdf", "application/pdf")
            myMail.Attachments.Add(attach)

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub NewOrder_Proforma(headerId As String)
        Try
            If String.IsNullOrEmpty(headerId) Then Exit Sub

            Dim previewClass As New PreviewClass
            Dim pdfBytes As Byte() = previewClass.BindContent(headerId)

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Customers.Operator AS Operator, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & headerId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()
            Dim orderNote As String = orderData("OrderNote").ToString()
            Dim orderFactory As String = orderData("OrderFactory").ToString()

            Dim safeNote As String = HttpUtility.HtmlEncode(orderNote)
            safeNote = safeNote.Replace(vbCrLf, "<br>").Replace(vbLf, "<br>")

            Dim customerName As String = orderData("CustomerName").ToString()

            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='New Order | Proforma' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody = "<span style='font-family: Cambria; font-size: 16px;'>"
            mailBody &= "A new proforma order has been submitted."
            mailBody &= "<br />"
            mailBody &= "Please log in to the web order portal to review the order and proceed with invoice issuance."
            mailBody &= "</span>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<table cellpadding='3' cellspacing='0' style='font-family:Cambria; font-size: 16px;'>"
            mailBody &= "<tr><td valign='top'>Company</td><td valign='top'>:</td><td valign='top'><b>" & companyName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Customer Name</td><td valign='top'>:</td><td valign='top'><b>" & customerName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order #</td><td valign='top'>:</td><td valign='top'><b>" & orderId & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Number</td><td valign='top'>:</td><td valign='top'><b>" & orderNumber & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Name</td><td valign='top'>:</td><td valign='top'><b>" & orderName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Note</td><td valign='top'>:</td><td valign='top'><b>" & safeNote & "</b></td></tr>"
            mailBody &= "</table>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size:16px;'>Kind Regards,</span>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px; font-weight: bold;'>Reza Andika Pratama</span>"

            Dim subject As String = String.Format("{0} - {1} - {2} - New Proforma Order # {3}", customerName, orderNumber, orderName, orderId)

            Dim myMail As New MailMessage
            myMail.Subject = String.Format(subject)
            myMail.From = New MailAddress(mailServer, mailAlias)

            If Not String.IsNullOrEmpty(mailTo) Then
                Dim thisArray() As String = mailTo.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.To.Add(thisMail)
                Next
            End If

            If Not String.IsNullOrEmpty(mailCc) Then
                Dim thisArray() As String = mailCc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.CC.Add(thisMail)
                Next
            End If

            If orderFactory.Contains("CHINA") Then
                myMail.Bcc.Add("no-reply@ordersblindonline.com")
            End If
            Dim checkTeguh As Integer = GetItemData_Integer("SELECT COUNT(OrderDetails.Id) FROM OrderDetails LEFT JOIN Products ON OrderDetails.ProductId=Products.Id WHERE OrderDetails.HeaderId='" & headerId & "' AND OrderDetails.Active=1 AND Products.DesignId='21'")
            If checkTeguh > 0 Then
                myMail.CC.Add("teguh@rimbabr.com")
            End If

            If Not String.IsNullOrWhiteSpace(mailBcc) Then
                For Each thisMail As String In mailBcc.Split(";"c)
                    If Not String.IsNullOrWhiteSpace(thisMail) Then
                        myMail.Bcc.Add(thisMail.Trim())
                    End If
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                Dim thisArray() As String = mailBcc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.Bcc.Add(thisMail)
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True

            Dim ms As New MemoryStream(pdfBytes)
            Dim attach As New Attachment(ms, "Order_" & orderId & ".pdf", "application/pdf")
            myMail.Attachments.Add(attach)

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If
            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub NewOrder_PrintingFabric(headerId As String)
        Try
            If String.IsNullOrEmpty(headerId) Then Exit Sub

            Dim previewClass As New PreviewClass
            Dim pdfBytes As Byte() = previewClass.BindContent(headerId)

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & headerId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()
            Dim orderNote As String = orderData("OrderNote").ToString()
            Dim orderStatus As String = orderData("Status").ToString()

            Dim customerName As String = orderData("CustomerName").ToString()
            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Printing Fabric' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody = "<div style='font-family: Cambria, Arial, sans-serif; font-size: 16px; color: #333333;'>"

            mailBody &= "Hi <b>Tatang</b>,"
            mailBody &= "<br /><br />"

            mailBody &= "A new order containing printed fabric has been successfully submitted by the customer."
            mailBody &= "<br /><br />"

            mailBody &= "The customer's uploaded images are available via the link below for your review and download."
            mailBody &= "<br /><br />"

            mailBody &= "<b>Uploaded Order Files:</b>"
            mailBody &= "<br />"
            mailBody &= "<a href='https://ordersblindonline.com/filemanager?folder=" & HttpUtility.UrlEncode(orderId) & "' target='_blank' style='color: #435ebe; text-decoration: underline; font-weight: bold;'>"
            mailBody &= "Click here to access the uploaded order files"
            mailBody &= "</a>"

            If orderStatus = "Waiting Proforma" Then
                mailBody &= "<br /><br />"
                mailBody &= "<div style='padding: 12px; background-color: #fff4e5; border-left: 4px solid #f59e0b;'>"
                mailBody &= "<b style='color: #b45309;'>IMPORTANT: PROFORMA CUSTOMER</b>"
                mailBody &= "<br />"
                mailBody &= "This order belongs to a PROFORMA customer. Please coordinate with the Account Team before proceeding with any further processing."
                mailBody &= "</div>"
            End If

            mailBody &= "<br /><br />"

            mailBody &= "<b>ORDER INFORMATION</b>"
            mailBody &= "<br /><br />"

            mailBody &= "<table cellpadding='5' cellspacing='0' style='font-family: Cambria, Arial, sans-serif; font-size: 16px; color: #333333;'>"
            mailBody &= "<tr><td valign='top'>Company</td><td valign='top'>:</td><td valign='top'><b>" & companyName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Customer Name</td><td valign='top'>:</td><td valign='top'><b>" & customerName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order ID</td><td valign='top'>:</td><td valign='top'><b>" & orderId & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Number</td><td valign='top'>:</td><td valign='top'><b>" & orderNumber & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Name</td><td valign='top'>:</td><td valign='top'><b>" & orderName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Note</td><td valign='top'>:</td><td valign='top'><b>" & orderNote & "</b></td></tr>"
            mailBody &= "</table>"

            mailBody &= "<br /><br />"

            mailBody &= "Kind Regards,"
            mailBody &= "<br /><br />"
            mailBody &= "<b>Reza Andika Pratama</b>"

            mailBody &= "</div>"

            Dim subject As String = String.Format("{0} - {1} - {2} - New Order # {3}", customerName, orderNumber, orderName, orderId)

            Dim myMail As New MailMessage
            myMail.Subject = subject
            myMail.From = New MailAddress(mailServer, mailAlias)

            If Not String.IsNullOrEmpty(mailTo) Then
                Dim thisArray() As String = mailTo.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.To.Add(thisMail)
                Next
            End If

            If Not String.IsNullOrEmpty(mailCc) Then
                Dim thisArray() As String = mailCc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.CC.Add(thisMail)
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                Dim thisArray() As String = mailBcc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.Bcc.Add(thisMail)
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True

            Dim ms As New MemoryStream(pdfBytes)
            Dim attach As New Attachment(ms, "Order_" & orderId & ".pdf", "application/pdf")
            myMail.Attachments.Add(attach)

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If
            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub SentQuote(headerId As String, actionBy As String, toCust As String, ccCust As String, ccStaff As String)
        Try
            If String.IsNullOrEmpty(headerId) Then Exit Sub

            Dim previewClass As New PreviewClass
            Dim quoteClass As New QuoteClass

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Customers.Operator AS Operator, OrderHeaders.InvoiceNumber AS InvoiceNumber, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & headerId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()
            Dim orderType As String = orderData("OrderType").ToString()

            Dim customerName As String = orderData("CustomerName").ToString()

            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Send Quote' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString().ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")

            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()

            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()

            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim actionName As String = GetItemData("SELECT FullName FROM Logins WHERE Id='" & actionBy & "'")
            Dim actionEmail As String = GetItemData("SELECT Email FROM Logins WHERE Id='" & actionBy & "'")

            Dim mailBody As String = String.Empty

            mailBody = "<span style='font-family: Cambria; font-size: 16px;'>"
            mailBody &= "<i>- THIS IS AN AUTOMATED EMAIL. KINDLY DO NOT REPLY WITHOUT COPYING OUR TEAM. -</i>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "Hi <b>" & customerName & "</b>,"
            mailBody &= "<br /><br />"
            mailBody &= "Please find attached the quotation for your review."
            mailBody &= "<br /><br />"
            mailBody &= "Should you have any questions or require further information, please do not hesitate to contact us."
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for your attention."
            mailBody &= "</span>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size:16px;'>Kind Regards,</span>"
            mailBody &= "<br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px;font-weight: bold;'>" & actionName & "</span>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px; font-weight: bold;'>" & companyName.ToUpper() & "</span>"

            Dim subject As String = String.Format("{0} - {1} - {2} - Quote Order # {3}", customerName, orderNumber, orderName, orderId)

            Dim myMail As New MailMessage()
            myMail.Subject = subject
            myMail.From = New MailAddress(mailServer, mailAlias)

            myMail.To.Add(toCust)
            If Not String.IsNullOrEmpty(ccCust) Then
                For Each thisMail In ccCust.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(ccStaff) Then
                For Each thisMail In ccStaff.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.IsBodyHtml = True
            myMail.Body = mailBody

            Dim pdfOrder As Byte() = previewClass.BindContent(headerId)
            Dim pdfQuote As Byte() = quoteClass.BindContent(headerId)
            If orderType = "Builder" Then
                pdfQuote = quoteClass.BindContentBuilder(headerId)
            End If

            myMail.Attachments.Add(New Attachment(New MemoryStream(pdfOrder), "ORDER-" & orderId & ".pdf", "application/pdf"))
            myMail.Attachments.Add(New Attachment(New MemoryStream(pdfQuote), "QUOTE-" & orderId & ".pdf", "application/pdf"))

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub SendInvoice(headerId As String, actionBy As String, toCust As String, ccCust As String, ccStaff As String, type As String, itemdId As String)
        Try
            If String.IsNullOrEmpty(headerId) Then Exit Sub

            Dim previewClass As New PreviewClass
            Dim invoiceClass As New InvoiceClass

            Dim pdfOrder As Byte() = previewClass.BindContent(headerId)
            Dim pdfInvoice As Byte() = invoiceClass.BindContent(type, headerId, itemdId)

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Customers.Operator AS Operator, Customers.[Level] AS CustomerLevel, OrderHeaders.InvoiceNumber AS InvoiceNumber, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & headerId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()
            Dim orderStatus As String = orderData("Status").ToString()
            Dim invoiceNumber As String = orderData("InvoiceNumber").ToString()

            Dim customerLevel As String = orderData("CustomerLevel").ToString()

            Dim customerName As String = orderData("CustomerName").ToString()
            If customerLevel = "Linked" Then

            End If

            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Send Invoice' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")

            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()

            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()

            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim actionName As String = GetItemData("SELECT FullName FROM Logins WHERE Id='" & actionBy & "'")
            Dim actionEmail As String = GetItemData("SELECT Email FROM Logins WHERE Id='" & actionBy & "'")

            Dim mailBody As String = String.Empty

            mailBody = "<span style='font-family: Cambria; font-size: 16px;'>"
            mailBody &= "<i>- THIS IS AN AUTOMATED EMAIL. KINDLY DO NOT REPLY WITHOUT COPYING OUR TEAM. -</i>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "Dear Valued Customer,"
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for placing your order with us."
            mailBody &= "<br /><br />"
            mailBody &= "Please find attached the payment invoice for your order. We kindly ask you to proceed with the payment in accordance with the details provided in the invoice."
            mailBody &= "<br /><br />"

            mailBody &= "If you would like to make payment by credit card, please refer to the link below:"
            mailBody &= "<br />"
            mailBody &= "<a href='https://pay.b2bpay.com.au/JPMDi'>https://pay.b2bpay.com.au/JPMDi</a>"

            If orderStatus = "Proforma Sent" Then
                mailBody &= "<br /><br /><br />"
                mailBody &= "<table cellpadding='10' cellspacing='0' style='width:100%; border-left:4px solid #808080; background:#f8f8f8; font-family:Cambria, serif; font-size:16px; color:#555;'>"
                mailBody &= "<tr><td><i>"
                mailBody &= "<b>Please note that if payment is not confirmed within 14 days, this order will automatically be reverted to a <b>Pending Payment</b> order.</b><br /><br />"
                mailBody &= "Once the order has been reverted, any subsequent payment or resubmission may be processed using our latest pricing."
                mailBody &= "<br />"
                mailBody &= "If our prices have changed, the order value will be adjusted accordingly."
                mailBody &= "</i></td></tr>"
                mailBody &= "</table>"
            End If

            mailBody &= "<br /><br />"
            mailBody &= "Once the payment has been completed, please send your payment confirmation to the following email address:"
            mailBody &= "<br />"
            mailBody &= "<a href='mailto:invoice@jpmdirect.com.au'>invoice@jpmdirect.com.au</a>"

            mailBody &= "<br /><br />"
            mailBody &= "After the payment has been successfully received and confirmed, your order will be processed accordingly."
            mailBody &= "<br /><br />"
            mailBody &= "Should you have any questions or require further assistance, please do not hesitate to contact us."
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for your trust and cooperation."
            mailBody &= "</span>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size:16px;'>Kind Regards,</span>"
            mailBody &= "<br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px;font-weight: bold;'>" & actionName & "</span>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px; font-weight: bold;'>" & companyName.ToUpper() & "</span>"

            Dim myMail As New MailMessage()

            Dim subject As String = String.Format("{0} - {1} - {2} - Invoice Order # {3}", customerName, orderNumber, orderName, orderId)

            myMail.Subject = subject
            myMail.From = New MailAddress(mailServer, mailAlias)

            myMail.To.Add(toCust)
            If Not String.IsNullOrEmpty(ccCust) Then
                For Each thisMail In ccCust.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(ccStaff) Then
                For Each thisMail In ccStaff.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.IsBodyHtml = True
            myMail.Body = mailBody

            myMail.Attachments.Add(New Attachment(New MemoryStream(pdfOrder), "ORDER-" & orderId & ".pdf", "application/pdf"))
            myMail.Attachments.Add(New Attachment(New MemoryStream(pdfInvoice), invoiceNumber & ".pdf", "application/pdf"))

            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub ReworkOrder(reworkId As String)
        Try
            If String.IsNullOrEmpty(reworkId) Then Exit Sub

            Dim reworkData As DataRow = GetDataRow("SELECT OrderReworks.*, Logins.FullName AS CreatedFullName, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, OrderHeaders.OrderId AS OrderId, OrderHeaders.OrderNumber AS OrderNumber, OrderHeaders.OrderName AS OrderName, OrderHeaders.CustomerId AS CustomerId, OrderHeaders.OrderId, Companys.Name AS CompanyName FROM OrderReworks LEFT JOIN OrderHeaders ON OrderReworks.HeaderId=OrderHeaders.Id LEFT JOIN Logins ON OrderReworks.CreatedBy=Logins.Id LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderReworks.Id='" & reworkId & "'")
            If reworkData Is Nothing Then Exit Sub

            Dim customerId As String = reworkData("CustomerId").ToString()
            Dim customerName As String = reworkData("CustomerName").ToString()
            Dim orderId As String = reworkData("OrderId").ToString()
            Dim orderNumber As String = reworkData("OrderNumber").ToString()
            Dim orderName As String = reworkData("OrderName").ToString()
            Dim requestedBy As String = reworkData("CreatedFullName").ToString()
            Dim companyId As String = reworkData("CompanyId").ToString()
            Dim companyName As String = reworkData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Rework Order' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody = "<span style='font-family: Cambria; font-size: 16px;'>Rework request has been submitted.</span>"
            mailBody &= "<br /><br />"
            mailBody &= "<table cellpadding='3' cellspacing='0' style='font-family:Cambria; font-size: 16px;'>"
            mailBody &= "<tr><td valign='top'>Company</td><td valign='top'>:</td><td valign='top'><b>" & companyName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Customer Name</td><td valign='top'>:</td><td valign='top'><b>" & customerName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order #</td><td valign='top'>:</td><td valign='top'><b>" & orderId & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Number</td><td valign='top'>:</td><td valign='top'><b>" & orderNumber & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Order Name</td><td valign='top'>:</td><td valign='top'><b>" & orderName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Requested By</td><td valign='top'>:</td><td valign='top'><b>" & requestedBy & "</b></td></tr>"
            mailBody &= "</table>"

            mailBody &= "<br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size: 16px;'>"
            mailBody &= "Please check it on the online ordering portal and proceed with the next step — either <b>Approve</b> or <b>Reject</b> the request."
            mailBody &= "</span>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size:16px;'>Kind Regards,</span>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px;font-weight: bold;'>Reza Andika Pratama</span>"

            Dim subject As String = String.Format("{0} - {1} - {2} - Rework Order # {3}", customerName, orderNumber, orderName, orderId)

            Dim myMail As New MailMessage
            myMail.Subject = subject
            myMail.From = New MailAddress(mailServer, mailAlias)

            If Not mailTo = "" Then
                Dim thisArray() As String = mailTo.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.To.Add(thisMail)
                Next
            End If

            If Not mailCc = "" Then
                Dim thisArray() As String = mailCc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.CC.Add(thisMail)
                Next
            End If

            If Not mailBcc = "" Then
                Dim thisArray() As String = mailBcc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.Bcc.Add(thisMail)
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If
            smtpClient.Send(myMail)
        Catch ex As Exception

        End Try
    End Sub

    Public Sub ReworkApproved(newHeaderId As String)
        Try
            If String.IsNullOrEmpty(newHeaderId) Then Exit Sub

            Dim orderData As DataRow = GetDataRow("SELECT OrderHeaders.*, OrderReworks.HeaderId AS OriginalId, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM OrderHeaders LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN OrderReworks ON OrderHeaders.Id = OrderReworks.HeaderIdNew LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderHeaders.Id='" & newHeaderId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim customerName As String = orderData("CustomerName").ToString()

            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()

            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim originalId As String = orderData("OriginalId").ToString()

            Dim originalData As DataRow = GetDataRow("SELECT * FROM OrderHeaders WHERE Id='" & originalId & "'")
            If originalData Is Nothing Then Exit Sub

            Dim orderIdOriginal As String = originalData("OrderId").ToString()
            Dim orderNumberOriginal As String = originalData("OrderNumber").ToString()
            Dim orderNameOriginal As String = originalData("OrderName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Rework Approved' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim customerMail As DataTable = GetDataTable("SELECT Email FROM CustomerContacts CROSS APPLY STRING_SPLIT(Tags, ',') AS thisArray WHERE CustomerId='" & customerId & "' AND thisArray.VALUE='Confirming'")
            If customerMail.Rows.Count = 0 Then Exit Sub

            Dim mailBody As String = String.Empty

            mailBody = "<div style='font-family:Cambria; font-size:16px;'>"
            mailBody &= String.Format("Hi <b>{0}</b>,", customerName)
            mailBody &= "<br /><br />"
            mailBody &= "The rework request you submitted has been successfully approved for processing."
            mailBody &= "<br /><br />"
            mailBody &= "A new job has been created in our online ordering portal. Please find the details below for your reference."
            mailBody &= "</div>"

            mailBody &= "<br />"

            mailBody &= "<table cellpadding='8' cellspacing='0' style='font-family:Cambria; font-size:15px; border-collapse:collapse; border:1px solid #000; width:100%;'>"

            mailBody &= "<tr style='background-color:#e9ecef;'>"
            mailBody &= "<td style='font-weight:bold; border:1px solid #000;'>Data</td>"
            mailBody &= "<td style='font-weight:bold; border:1px solid #000;'>Original Order</td>"
            mailBody &= "<td style='font-weight:bold; border:1px solid #000;'>New Order (Rework)</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='border:1px solid #000;'>Customer Name</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & customerName & "</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & customerName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='border:1px solid #000;'>Order ID</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderIdOriginal & "</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderId & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='border:1px solid #000;'>Order Number</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderNumberOriginal & "</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderNumber & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='border:1px solid #000;'>Order Name</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderNameOriginal & "</td>"
            mailBody &= "<td style='border:1px solid #000;'>" & orderName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "<br /><br />"

            mailBody &= "<div style='font-family:Cambria; font-size:16px;'>"
            mailBody &= "Kind Regards,"
            mailBody &= "</div>"

            mailBody &= "<br /><br /><br />"

            If companyId = "2" Then
                mailBody &= "<span style='font-family:Cambria; font-size:16px;'>Customer Service</span>"
                mailBody &= "<br />"
                mailBody &= "<span style='font-family:Cambria; font-size:16px; font-weight:bold;'>" & companyName & "</span>"
            End If

            If companyId = "3" Then
                mailBody &= "<span style='font-family:Cambria; font-size:16px; font-weight:bold;'>Reza Andika Pratama</span>"
            End If

            Dim myMail As New MailMessage

            myMail.Subject = String.Format("{0} Original Order {1}", mailSubject, orderId)
            myMail.From = New MailAddress(mailServer, mailAlias)

            If customerMail.Rows.Count > 0 Then
                For i As Integer = 0 To customerMail.Rows.Count - 1
                    Dim thisEmail As String = customerMail.Rows(i)("Email").ToString()
                    myMail.To.Add(thisEmail)
                Next
            End If

            If Not mailCc = "" Then
                Dim thisArray() As String = mailCc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.CC.Add(thisMail)
                Next
            End If

            If Not mailBcc = "" Then
                Dim thisArray() As String = mailBcc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.Bcc.Add(thisMail)
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If
            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub ReworkRejected(reworkId As String)
        Try
            If String.IsNullOrEmpty(reworkId) Then Exit Sub

            Dim orderData As DataRow = GetDataRow("SELECT OrderReworks.*, OrderHeaders.OrderId, OrderHeaders.OrderNumber, OrderHeaders.OrderName, OrderHeaders.CustomerId AS CustomerId, Logins.FullName AS CreatedFullName, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM OrderReworks LEFT JOIN OrderHeaders ON OrderReworks.HeaderId=OrderHeaders.Id LEFT JOIN Logins ON OrderReworks.CreatedBy=Logins.Id LEFT JOIN Customers ON OrderHeaders.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE OrderReworks.Id='" & reworkId & "'")
            If orderData Is Nothing Then Exit Sub

            Dim customerId As String = orderData("CustomerId").ToString()
            Dim customerName As String = orderData("CustomerName").ToString()

            Dim orderId As String = orderData("OrderId").ToString()
            Dim orderNumber As String = orderData("OrderNumber").ToString()
            Dim orderName As String = orderData("OrderName").ToString()

            Dim companyId As String = orderData("CompanyId").ToString()
            Dim companyName As String = orderData("CompanyName").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Rework Rejected' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim customerMail As DataTable = GetDataTable("SELECT Email FROM CustomerContacts CROSS APPLY STRING_SPLIT(Tags, ',') AS thisArray WHERE CustomerId='" & customerId & "' AND thisArray.VALUE='Confirming'")
            If customerMail.Rows.Count = 0 Then Exit Sub

            Dim mailBody As String = String.Empty

            mailBody = "<div style='font-family:Cambria; font-size:16px;'>"
            mailBody &= String.Format("Hi <b>{0}</b>,", customerName)
            mailBody &= "<br /><br />"
            mailBody &= "We regret to inform you that your rework request has been rejected."
            mailBody &= "<br /><br />"
            mailBody &= "Please find the original order details below for your reference."
            mailBody &= "</div>"

            mailBody &= "<br />"

            mailBody &= "<table cellpadding='8' cellspacing='0' style='font-family:Cambria; font-size:15px; border-collapse:collapse; border:1px solid #000; width:100%;'>"
            mailBody &= "<tr style='background-color:#e9ecef;'><td colspan='2' style='font-weight:bold; border:1px solid #000;'>Original Order Details</td></tr>"
            mailBody &= "<tr><td style='border:1px solid #000; width:35%;'>Customer Name</td><td style='border:1px solid #000;'>" & customerName & "</td></tr>"
            mailBody &= "<tr><td style='border:1px solid #000;'>Order ID</td><td style='border:1px solid #000;'>" & orderId & "</td></tr>"
            mailBody &= "<tr><td style='border:1px solid #000;'>Order Number</td><td style='border:1px solid #000;'>" & orderNumber & "</td></tr>"
            mailBody &= "<tr><td style='border:1px solid #000;'>Order Name</td><td style='border:1px solid #000;'>" & orderName & "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "<br /><br />"
            mailBody &= "<div style='font-family:Cambria; font-size:16px;'>"
            mailBody &= "If you require further clarification, please contact our team."
            mailBody &= "<br /><br />"
            mailBody &= "Kind Regards,"
            mailBody &= "</div>"

            mailBody &= "<br /><br /><br />"

            If companyId = "2" Then
                mailBody &= "<span style='font-family:Cambria; font-size:16px;'>Customer Service</span><br />"
                mailBody &= "<span style='font-family:Cambria; font-size:16px; font-weight:bold;'>" & companyName & "</span>"
            End If

            If companyId = "3" Then
                mailBody &= "<span style='font-family:Cambria; font-size:16px; font-weight:bold;'>Reza Andika Pratama</span>"
            End If

            Dim myMail As New MailMessage

            myMail.Subject = String.Format("{0} Original Order {1}", mailSubject, orderId)
            myMail.From = New MailAddress(mailServer, mailAlias)

            If customerMail.Rows.Count > 0 Then
                For i As Integer = 0 To customerMail.Rows.Count - 1
                    Dim thisEmail As String = customerMail.Rows(i)("Email").ToString()
                    myMail.To.Add(thisEmail)
                Next
            End If

            If Not mailCc = "" Then
                Dim thisArray() As String = mailCc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.CC.Add(thisMail)
                Next
            End If

            If Not mailBcc = "" Then
                Dim thisArray() As String = mailBcc.Split(";")
                Dim thisMail As String = String.Empty
                For Each thisMail In thisArray
                    myMail.Bcc.Add(thisMail)
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If
            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub NewTicket(ticketId As String)
        Try
            If String.IsNullOrEmpty(ticketId) Then Exit Sub

            Dim ticketData As DataRow = GetDataRow("SELECT Tickets.*, Logins.FullName AS CreatedName, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM Tickets LEFT JOIN Logins ON Tickets.LoginId=Logins.Id LEFT JOIN Customers ON Logins.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id WHERE Tickets.Id='" & ticketId & "'")
            If ticketData Is Nothing Then Exit Sub

            Dim ticketNo As String = ticketData("TicketNo").ToString()
            Dim ticketType As String = ticketData("Type").ToString()
            Dim ticketSubject As String = ticketData("Subject").ToString()
            Dim ticketCustomerName As String = ticketData("CustomerName").ToString()
            Dim ticketCreatedName As String = ticketData("CreatedName").ToString()
            Dim ticketCompanyId As String = ticketData("CompanyId").ToString()
            Dim ticketCompanyName As String = ticketData("CompanyName").ToString()

            Dim mailName As String = String.Empty
            If ticketType = "General" Then mailName = "Ticket General"
            If ticketType = "Product" Then mailName = "Ticket Product"
            If ticketType = "Pricing" Then mailName = "Ticket Pricing"
            If ticketType = "Shipment" Then mailName = "Ticket Shipment"
            If String.IsNullOrEmpty(mailName) Then Exit Sub

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & ticketCompanyId & "' AND Name='" & mailName & "' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody = "<span style='font-family: Cambria; font-size: 16px;'>"
            mailBody &= "Hi Team,"
            mailBody &= "<br /><br />"
            mailBody &= "A new ticket has been assigned to you with the following details:"
            mailBody &= "</span>"

            mailBody &= "<br /><br />"

            mailBody &= "<table cellpadding='3' cellspacing='0' style='font-family:Cambria; font-size: 16px;'>"
            mailBody &= "<tr><td valign='top'>Company</td><td valign='top'>:</td><td valign='top'><b>" & ticketCompanyName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Customer Name</td><td valign='top'>:</td><td valign='top'><b>" & ticketCustomerName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Created By</td><td valign='top'>:</td><td valign='top'><b>" & ticketCreatedName & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Ticket No</td><td valign='top'>:</td><td valign='top'><b>" & ticketNo & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Type</td><td valign='top'>:</td><td valign='top'><b>" & ticketType & "</b></td></tr>"
            mailBody &= "<tr><td valign='top'>Subject</td><td valign='top'>:</td><td valign='top'><b>" & ticketSubject & "</b></td></tr>"
            mailBody &= "</table>"

            mailBody &= "<br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size: 16px;'>Please check it on the online ordering portal and take the necessary action as soon as possible.</span>"
            mailBody &= "<br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size: 14px; font-style: italic;'>* Please use the <u>Ticket No</u> as the keyword when searching on the Ticket page in BOOS.</span>"

            mailBody &= "<br /><br /><br />"

            mailBody &= "<span style='font-family: Cambria; font-size:16px;'>Kind Regards,</span>"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-family: Cambria; font-size:16px; font-weight: bold;'>Reza Andika Pratama</span>"
            mailBody &= "<br /><br /><br />"

            Dim myMail As New MailMessage()
            myMail.Subject = String.Format("New Ticket : {0} #{1}", ticketNo, ticketType)
            myMail.From = New MailAddress(mailServer, mailAlias)

            If Not String.IsNullOrEmpty(mailTo) Then
                For Each thisMail In mailTo.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.To.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailCc) Then
                For Each thisMail In mailCc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub NewBooking(bookingId As String)
        Try
            If String.IsNullOrEmpty(bookingId) Then Exit Sub

            Dim bookingData As DataRow = GetDataRow("SELECT Bookings.*, FabricColours.Name AS FabricColourNames, Logins.FullName AS CreatedName, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM Bookings LEFT JOIN Logins ON Bookings.CreatedBy=Logins.Id LEFT JOIN Customers ON Bookings.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id LEFT JOIN FabricColours ON Bookings.Type = 'FabricColours' AND FabricColours.Id = TRY_CONVERT(INT, Bookings.DataId) WHERE Bookings.Id='" & bookingId & "'")
            If bookingData Is Nothing Then Exit Sub

            Dim customerId As String = bookingData("CustomerId").ToString()
            Dim customerName As String = bookingData("CustomerName").ToString()
            Dim createdName As String = bookingData("CreatedName").ToString()
            Dim companyId As String = bookingData("CompanyId").ToString()
            Dim companyName As String = bookingData("CompanyName").ToString()
            Dim dataName As String = bookingData("FabricColourNames").ToString()
            Dim bookingRoll As String = bookingData("Roll").ToString()
            Dim bookingDesc As String = bookingData("Description").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='New Booking' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<html>"
            mailBody &= "<body style='margin:0; padding:0; background-color:#f5f6f8; font-family:Arial,Helvetica,sans-serif;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f5f6f8; padding:35px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table width='800' cellpadding='0' cellspacing='0' border='0' style='max-width:800px; width:100%; background-color:#ffffff;'>"

            ' Header
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px 40px 28px; border-bottom:3px solid #263746;'>"
            mailBody &= "<div style='font-size:11px; letter-spacing:2px; color:#89939e; text-transform:uppercase;'>BOOKING NOTIFICATION</div>"
            mailBody &= "<div style='font-size:25px; line-height:1.4; font-weight:bold; color:#263746; margin-top:12px;'>Booking Successfully Processed</div>"
            mailBody &= "<div style='font-size:13px; color:#7b8490; margin-top:8px;'>Your booking has been received and successfully processed.</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Main Content
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px 40px 20px;'>"

            mailBody &= "<div style='font-size:15px; color:#263746; line-height:1.6;'>Dear <b>" & customerName & "</b>,</div>"

            mailBody &= "<div style='font-size:14px; line-height:1.9; color:#626d79; margin-top:15px;'>"
            mailBody &= "We are pleased to confirm that your booking has been successfully processed."
            mailBody &= "<br /><br />"
            mailBody &= "Please find the booking information below for your reference. Our team will proceed with the necessary follow-up accordingly."
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for your continued trust and support. We look forward to assisting you."
            mailBody &= "</div>"

            ' Booking Information
            mailBody &= "<div style='font-size:12px; font-weight:bold; letter-spacing:1.2px; color:#263746; text-transform:uppercase; margin-top:30px; margin-bottom:15px;'>Booking Summary</div>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='font-size:13px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td width='38%' style='padding:12px 15px; background-color:#f7f8fa; color:#7b8490;'>Customer Name</td>"
            mailBody &= "<td style='padding:12px 15px; background-color:#f7f8fa; color:#263746; font-weight:bold;'>" & customerName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Created By</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & createdName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Created Date</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & Convert.ToDateTime(bookingData("CreatedDate")).ToString("dd MMM yyyy") & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Booking Data</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & dataName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Roll</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & bookingRoll & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Description</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & bookingDesc & "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Internal Team
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:15px 40px 35px;'>"

            mailBody &= "<div style='padding-top:22px; border-top:1px solid #e9ecef;'>"

            mailBody &= "<div style='font-size:13px; font-weight:bold; color:#263746;'>Internal Team – Follow-up Required</div>"

            mailBody &= "<div style='font-size:13px; line-height:1.9; color:#626d79; margin-top:12px;'>"
            mailBody &= "Hi Team,"
            mailBody &= "<br /><br />"
            mailBody &= "The above booking has been successfully processed. Please review the booking details and proceed with the necessary follow-up to ensure everything is handled accordingly."
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for your attention and cooperation."
            mailBody &= "</div>"

            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Signature
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:0 40px 35px;'>"

            mailBody &= "<div style='font-size:13px; color:#626d79; line-height:1.8;'>"
            mailBody &= "Kind Regards,"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-size:15px; font-weight:bold; color:#263746;'>Reza Andika Pratama</span>"
            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Footer
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 40px; background-color:#f7f8fa; border-top:1px solid #edf0f2; text-align:center;'>"
            mailBody &= "<div style='font-size:11px; line-height:1.7; color:#9aa2ac;'>"
            mailBody &= "This is an automatically generated notification.<br />"
            mailBody &= "Please do not reply directly to this email."
            mailBody &= "</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Dim myMail As New MailMessage()
            myMail.Subject = String.Format("Booking Confirmation – {0}", customerName)
            myMail.From = New MailAddress(mailServer, mailAlias)

            Dim customerMail As String = GetItemData("SELECT Email FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If String.IsNullOrEmpty(customerMail) Then Exit Sub
            If Not String.IsNullOrEmpty(customerMail) Then
                myMail.To.Add(customerMail)
            End If

            If Not String.IsNullOrEmpty(mailCc) Then
                For Each thisMail In mailCc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub

    Public Sub DeleteBooking(bookingId As String)
        ' GANTI JUGA DI BOE BOOS
        Try
            If String.IsNullOrEmpty(bookingId) Then Exit Sub

            Dim bookingData As DataRow = GetDataRow("SELECT Bookings.*, FabricColours.Name AS FabricColourNames, Logins.FullName AS CreatedName, Customers.Name AS CustomerName, Customers.CompanyId AS CompanyId, Companys.Name AS CompanyName FROM Bookings LEFT JOIN Logins ON Bookings.CreatedBy=Logins.Id LEFT JOIN Customers ON Bookings.CustomerId=Customers.Id LEFT JOIN Companys ON Customers.CompanyId=Companys.Id LEFT JOIN FabricColours ON Bookings.Type = 'FabricColours' AND FabricColours.Id = TRY_CONVERT(INT, Bookings.DataId) WHERE Bookings.Id='" & bookingId & "'")
            If bookingData Is Nothing Then Exit Sub

            Dim customerId As String = bookingData("CustomerId").ToString()
            Dim customerName As String = bookingData("CustomerName").ToString()
            Dim createdName As String = bookingData("CreatedName").ToString()
            Dim companyId As String = bookingData("CompanyId").ToString()
            Dim companyName As String = bookingData("CompanyName").ToString()
            Dim dataName As String = bookingData("FabricColourNames").ToString()
            Dim bookingRoll As String = bookingData("Roll").ToString()
            Dim bookingDesc As String = bookingData("Description").ToString()

            Dim mailData As DataRow = GetDataRow("SELECT * FROM Mailings WHERE CompanyId='" & companyId & "' AND Name='Delete Booking' AND Status='Active'")
            If mailData Is Nothing Then Exit Sub

            Dim mailServer As String = mailData("Server").ToString()
            Dim mailHost As String = mailData("Host").ToString()
            Dim mailPort As Integer = mailData("Port")
            Dim mailAccount As String = mailData("Account").ToString()
            Dim mailPassword As String = mailData("Password").ToString()
            Dim mailAlias As String = mailData("Alias").ToString()
            Dim mailSubject As String = mailData("Subject").ToString()
            Dim mailTo As String = mailData("To").ToString()
            Dim mailCc As String = mailData("Cc").ToString()
            Dim mailBcc As String = mailData("Bcc").ToString()
            Dim mailNetworkCredentials As Boolean = mailData("NetworkCredentials")
            Dim mailDefaultCredentials As Boolean = mailData("DefaultCredentials")
            Dim mailEnableSSL As Boolean = mailData("EnableSSL")

            Dim mailBody As String = String.Empty

            mailBody &= "<html>"
            mailBody &= "<body style='margin:0; padding:0; background-color:#f5f6f8; font-family:Arial,Helvetica,sans-serif;'>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='background-color:#f5f6f8; padding:35px 15px;'>"
            mailBody &= "<tr><td align='center'>"

            mailBody &= "<table width='800' cellpadding='0' cellspacing='0' border='0' style='max-width:800px; width:100%; background-color:#ffffff;'>"

            ' Header
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px 40px 28px; border-bottom:3px solid #263746;'>"
            mailBody &= "<div style='font-size:11px; letter-spacing:2px; color:#89939e; text-transform:uppercase;'>BOOKING NOTIFICATION</div>"
            mailBody &= "<div style='font-size:25px; line-height:1.4; font-weight:bold; color:#263746; margin-top:12px;'>Booking Successfully Deleted</div>"
            mailBody &= "<div style='font-size:13px; color:#7b8490; margin-top:8px;'>This booking has been successfully removed from our system.</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Main Content
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:35px 40px 20px;'>"

            mailBody &= "<div style='font-size:15px; color:#263746; line-height:1.6;'>Dear <b>" & customerName & "</b>,</div>"

            mailBody &= "<div style='font-size:14px; line-height:1.9; color:#626d79; margin-top:15px;'>"
            mailBody &= "We would like to inform you that your booking has been successfully deleted from our system."
            mailBody &= "<br /><br />"
            mailBody &= "Please refer to the booking details below for your records."
            mailBody &= "<br /><br />"
            mailBody &= "If you have any questions or require further assistance, please do not hesitate to contact our team."
            mailBody &= "</div>"

            ' Booking Information
            mailBody &= "<div style='font-size:12px; font-weight:bold; letter-spacing:1.2px; color:#263746; text-transform:uppercase; margin-top:30px; margin-bottom:15px;'>Booking Summary</div>"

            mailBody &= "<table width='100%' cellpadding='0' cellspacing='0' border='0' style='font-size:13px;'>"

            mailBody &= "<tr>"
            mailBody &= "<td width='38%' style='padding:12px 15px; background-color:#f7f8fa; color:#7b8490;'>Customer Name</td>"
            mailBody &= "<td style='padding:12px 15px; background-color:#f7f8fa; color:#263746; font-weight:bold;'>" & customerName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Created By</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & createdName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Created Date</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & Convert.ToDateTime(bookingData("CreatedDate")).ToString("dd MMM yyyy") & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Booking Data</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & dataName & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Roll</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & bookingRoll & "</td>"
            mailBody &= "</tr>"

            mailBody &= "<tr>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#7b8490;'>Description</td>"
            mailBody &= "<td style='padding:12px 15px; border-bottom:1px solid #edf0f2; color:#263746; font-weight:bold;'>" & bookingDesc & "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Internal Team
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:15px 40px 35px;'>"

            mailBody &= "<div style='padding-top:22px; border-top:1px solid #e9ecef;'>"

            mailBody &= "<div style='font-size:13px; font-weight:bold; color:#263746;'>Internal Team – Follow-up Required</div>"

            mailBody &= "<div style='font-size:13px; line-height:1.9; color:#626d79; margin-top:12px;'>"
            mailBody &= "Hi Team,"
            mailBody &= "<br /><br />"
            mailBody &= "The above booking has been deleted. Please take note of this change and ensure any related records, arrangements or pending actions are updated accordingly."
            mailBody &= "<br /><br />"
            mailBody &= "Thank you for your attention and cooperation."
            mailBody &= "</div>"

            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Signature
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:0 40px 35px;'>"

            mailBody &= "<div style='font-size:13px; color:#626d79; line-height:1.8;'>"
            mailBody &= "Kind Regards,"
            mailBody &= "<br /><br /><br />"
            mailBody &= "<span style='font-size:15px; font-weight:bold; color:#263746;'>Reza Andika Pratama</span>"
            mailBody &= "</div>"

            mailBody &= "</td>"
            mailBody &= "</tr>"

            ' Footer
            mailBody &= "<tr>"
            mailBody &= "<td style='padding:20px 40px; background-color:#f7f8fa; border-top:1px solid #edf0f2; text-align:center;'>"
            mailBody &= "<div style='font-size:11px; line-height:1.7; color:#9aa2ac;'>"
            mailBody &= "This is an automatically generated notification.<br />"
            mailBody &= "Please do not reply directly to this email."
            mailBody &= "</div>"
            mailBody &= "</td>"
            mailBody &= "</tr>"

            mailBody &= "</table>"

            mailBody &= "</td></tr>"
            mailBody &= "</table>"

            mailBody &= "</body>"
            mailBody &= "</html>"

            Dim myMail As New MailMessage()
            myMail.Subject = String.Format("Booking Cancellation – {0}", customerName)
            myMail.From = New MailAddress(mailServer, mailAlias)

            Dim customerMail As String = GetItemData("SELECT Email FROM CustomerContacts WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            If String.IsNullOrEmpty(customerMail) Then Exit Sub
            If Not String.IsNullOrEmpty(customerMail) Then
                myMail.To.Add(customerMail)
            End If

            If Not String.IsNullOrEmpty(mailCc) Then
                For Each thisMail In mailCc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.CC.Add(thisMail.Trim())
                Next
            End If

            If Not String.IsNullOrEmpty(mailBcc) Then
                For Each thisMail In mailBcc.Split(";"c)
                    If Not String.IsNullOrEmpty(thisMail.Trim()) Then myMail.Bcc.Add(thisMail.Trim())
                Next
            End If

            myMail.Body = mailBody
            myMail.IsBodyHtml = True
            Dim smtpClient As New SmtpClient()
            smtpClient.Host = mailHost
            smtpClient.Port = mailPort
            smtpClient.EnableSsl = mailEnableSSL
            smtpClient.DeliveryMethod = SmtpDeliveryMethod.Network
            smtpClient.Timeout = 120000

            If mailNetworkCredentials Then
                smtpClient.UseDefaultCredentials = False
                smtpClient.Credentials = New NetworkCredential(mailAccount, mailPassword)
            Else
                smtpClient.UseDefaultCredentials = mailDefaultCredentials
            End If

            smtpClient.Send(myMail)
        Catch ex As Exception
        End Try
    End Sub
End Class
