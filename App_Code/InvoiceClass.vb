Imports System.Data
Imports System.Data.SqlClient
Imports System.Globalization
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf

Public Class InvoiceClass
    Dim myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Dim enUS As CultureInfo = New CultureInfo("en-US")
    Dim idID As New CultureInfo("id-ID")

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
                    If params IsNot Nothing AndAlso params.Count > 0 Then
                        thisCmd.Parameters.AddRange(params.ToArray())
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

    Protected Function GetItemData_Decimal(thisString As String) As Decimal
        Dim result As Decimal = 0D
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
            result = 0D
        End Try
        Return result
    End Function

    Public Function GetFabricName(fabricId As String) As String
        Dim result As String = String.Empty
        Try
            If Not String.IsNullOrEmpty(fabricId) Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("SELECT Name FROM Fabrics WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", fabricId)
                        thisConn.Open()
                        Dim obj = thisCmd.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            result = obj.ToString()
                        End If
                    End Using
                End Using
            End If
        Catch ex As Exception
            result = String.Empty
        End Try
        Return result
    End Function

    Public Function GetFabricColourName(fabricColourId As String) As String
        Dim result As String = String.Empty
        Try
            If Not String.IsNullOrEmpty(fabricColourId) Then
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("SELECT Name FROM FabricColours WHERE Id=@Id", thisConn)
                        thisCmd.Parameters.AddWithValue("@Id", fabricColourId)
                        thisConn.Open()
                        Dim obj = thisCmd.ExecuteScalar()
                        If obj IsNot Nothing AndAlso obj IsNot DBNull.Value Then
                            result = obj.ToString()
                        End If
                    End Using
                End Using
            End If
        Catch ex As Exception
            result = String.Empty
        End Try
        Return result
    End Function

    Private Function CreateCell(text As String, Optional isBold As Boolean = False, Optional alignV As Integer = Element.ALIGN_MIDDLE) As PdfPCell
        Try
            Dim style As Integer = If(isBold, Font.BOLD, Font.NORMAL)
            Dim thisFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, style)

            If text Is Nothing Then text = String.Empty

            Dim lines As Integer = text.Split({vbLf, vbCrLf}, StringSplitOptions.None).Length
            Dim lineHeight As Single = 13
            Dim calculatedHeight As Single = lines * lineHeight

            Dim cell As New PdfPCell(New Phrase(text, thisFont))
            cell.Border = 0
            cell.HorizontalAlignment = Element.ALIGN_LEFT
            cell.VerticalAlignment = alignV
            cell.MinimumHeight = calculatedHeight
            cell.PaddingBottom = 6

            Return cell
        Catch ex As Exception
            Dim fallbackFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, Font.NORMAL)
            Dim fallbackCell As New PdfPCell(New Phrase("", fallbackFont))
            fallbackCell.Border = 0
            fallbackCell.HorizontalAlignment = Element.ALIGN_LEFT
            fallbackCell.VerticalAlignment = alignV
            fallbackCell.MinimumHeight = 13
            fallbackCell.PaddingBottom = 6

            Return fallbackCell
        End Try
    End Function

    Private Function CreateCellDetail(text As String, Optional isBold As Boolean = False, Optional alignH As Integer = Element.ALIGN_LEFT) As PdfPCell
        Try
            If text Is Nothing Then text = String.Empty

            Dim normalFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, If(isBold, Font.BOLD, Font.NORMAL))
            Dim italicFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, Font.ITALIC)

            Dim paragraph As New Paragraph()

            Dim currentIndex As Integer = 0

            While currentIndex < text.Length
                Dim startItalic As Integer = text.IndexOf("<i>", currentIndex)

                If startItalic = -1 Then
                    paragraph.Add(New Chunk(text.Substring(currentIndex), normalFont))
                    Exit While
                End If

                If startItalic > currentIndex Then
                    paragraph.Add(New Chunk(text.Substring(currentIndex, startItalic - currentIndex), normalFont))
                End If

                Dim endItalic As Integer = text.IndexOf("</i>", startItalic)

                If endItalic = -1 Then
                    paragraph.Add(New Chunk(text.Substring(startItalic), normalFont))
                    Exit While
                End If

                Dim italicText As String = text.Substring(startItalic + 3, endItalic - (startItalic + 3))
                paragraph.Add(New Chunk(italicText, italicFont))

                currentIndex = endItalic + 4
            End While

            Dim cell As New PdfPCell(paragraph)
            cell.Border = Rectangle.BOTTOM_BORDER
            cell.BorderWidthBottom = 0.5F
            cell.HorizontalAlignment = alignH
            cell.VerticalAlignment = Element.ALIGN_MIDDLE
            cell.PaddingBottom = 6

            Return cell
        Catch ex As Exception
            Dim font As New Font(Font.FontFamily.TIMES_ROMAN, 10, If(isBold, Font.BOLD, Font.NORMAL))
            Dim cell As New PdfPCell(New Phrase(If(text, String.Empty), font))

            cell.Border = Rectangle.BOTTOM_BORDER
            cell.BorderWidthBottom = 0.5F
            cell.HorizontalAlignment = alignH
            cell.VerticalAlignment = Element.ALIGN_MIDDLE
            cell.PaddingBottom = 6

            Return cell
        End Try
    End Function

    Private Function CreateCellTotal(text As String, Optional isBold As Boolean = False) As PdfPCell
        Try
            If text Is Nothing Then text = String.Empty

            Dim style As Integer = If(isBold, Font.BOLD, Font.NORMAL)
            Dim thisFont As New Font(Font.FontFamily.TIMES_ROMAN, 12, style)

            Dim lines As Integer = Regex.Split(text, "\r\n|\r|\n").Length
            Dim lineHeight As Single = 22
            Dim calculatedHeight As Single = lines * lineHeight

            Dim cell As New PdfPCell(New Phrase(text, thisFont))
            cell.Border = Rectangle.NO_BORDER
            cell.BorderWidthBottom = 0.15F
            cell.HorizontalAlignment = Element.ALIGN_RIGHT
            cell.VerticalAlignment = Element.ALIGN_MIDDLE
            cell.MinimumHeight = calculatedHeight
            cell.PaddingBottom = 8

            Return cell
        Catch ex As Exception
            Dim fallbackFont As New Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL)
            Dim fallbackCell As New PdfPCell(New Phrase("", fallbackFont))
            fallbackCell.Border = Rectangle.NO_BORDER
            fallbackCell.HorizontalAlignment = Element.ALIGN_RIGHT
            fallbackCell.VerticalAlignment = Element.ALIGN_MIDDLE
            fallbackCell.MinimumHeight = 22
            fallbackCell.PaddingBottom = 8

            Return fallbackCell
        End Try
    End Function

    Private Function CreateCellTotal_Local(text As String, Optional isBold As Boolean = False, Optional alignH As Integer = Element.ALIGN_LEFT) As PdfPCell
        Try
            If text Is Nothing Then text = String.Empty

            Dim style As Integer = If(isBold, Font.BOLD, Font.NORMAL)
            Dim thisFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, style)

            Dim lines As Integer = Regex.Split(text, "\r\n|\r|\n").Length
            Dim lineHeight As Single = 22
            Dim calculatedHeight As Single = lines * lineHeight

            Dim cell As New PdfPCell(New Phrase(text, thisFont))
            cell.Border = Rectangle.NO_BORDER
            cell.BorderWidthBottom = 0.15F
            cell.HorizontalAlignment = alignH
            cell.VerticalAlignment = Element.ALIGN_MIDDLE
            cell.MinimumHeight = calculatedHeight
            cell.PaddingBottom = 8

            Return cell
        Catch ex As Exception
            Dim fallbackFont As New Font(Font.FontFamily.TIMES_ROMAN, 12, Font.NORMAL)
            Dim fallbackCell As New PdfPCell(New Phrase("", fallbackFont))
            fallbackCell.Border = Rectangle.NO_BORDER
            fallbackCell.HorizontalAlignment = alignH
            fallbackCell.VerticalAlignment = Element.ALIGN_MIDDLE
            fallbackCell.MinimumHeight = 22
            fallbackCell.PaddingBottom = 8

            Return fallbackCell
        End Try
    End Function

    Public Function BindContent(headerId As String, customerId As String, itemIds As String) As Byte()
        Dim ms As New MemoryStream()
        Dim doc As Document = Nothing
        Try
            Dim headerData As DataRow = GetDataRow("SELECT OrderId, OrderNumber, OrderName, InvoiceNumber, InvoiceDate, DueDate FROM OrderHeaders WHERE Id='" & headerId & "'")
            If headerData Is Nothing Then
                Return Nothing
            End If

            Dim orderId As String = headerData("OrderId").ToString()
            Dim orderNumber As String = headerData("OrderNumber").ToString()
            Dim orderName As String = headerData("OrderName").ToString()
            Dim invoiceNumber As String = headerData("InvoiceNumber").ToString()

            Dim issueDate As String = String.Empty
            Dim dueDate As String = String.Empty

            If Not String.IsNullOrEmpty(headerData("InvoiceDate").ToString()) Then
                If Not IsDBNull(headerData("InvoiceDate")) Then
                    Dim invDate As Date = Convert.ToDateTime(headerData("InvoiceDate"))
                    issueDate = invDate.ToString("dd MMM yyyy")
                End If
                If Not IsDBNull(headerData("DueDate")) Then
                    Dim dueDt As Date = Convert.ToDateTime(headerData("DueDate"))
                    dueDate = dueDt.ToString("dd MMM yyyy")
                End If
            End If

            Dim customerData As DataRow = GetDataRow("SELECT Name, CompanyId FROM Customers WHERE Id='" & customerId & "'")

            Dim customerName As String = customerData("Name").ToString()
            Dim companyId As String = customerData("CompanyId").ToString()

            Dim customerAddress As DataRow = GetDataRow("SELECT CONCAT(Customers.Name, CASE WHEN NULLIF(LTRIM(RTRIM(CustomerAddress.Address)), '') IS NOT NULL OR NULLIF(LTRIM(RTRIM(CustomerAddress.Suburb)), '') IS NOT NULL OR NULLIF(LTRIM(RTRIM(CustomerAddress.State)), '') IS NOT NULL OR NULLIF(LTRIM(RTRIM(CustomerAddress.PostCode)), '') IS NOT NULL THEN CONCAT(CHAR(13), CHAR(10), CHAR(13), CHAR(10), ISNULL(CustomerAddress.Address, ''), CHAR(13), CHAR(10), ISNULL(CustomerAddress.Suburb, ''), ', ', ISNULL(CustomerAddress.State, ''), ', ', ISNULL(CustomerAddress.PostCode, ''), CHAR(13), CHAR(10), 'Australia') ELSE '' END) AS InvoiceTo FROM Customers LEFT JOIN CustomerAddress ON CustomerAddress.CustomerId=Customers.Id AND CustomerAddress.Type='Billing' AND CustomerAddress.[Primary]=1 WHERE Customers.Id='" & customerId & "'")
            Dim invoiceTo As String = String.Empty
            If customerAddress IsNot Nothing Then
                invoiceTo = customerAddress("InvoiceTo").ToString()
            End If
            Dim customerAbn As String = GetItemData("SELECT ABNNumber FROM CustomerBusiness WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            Dim invoiceFrom As String = GetItemData("SELECT CONCAT(Name, CHAR(13), CHAR(10), 'Attention : ', Attention, CHAR(13), CHAR(10), CHAR(13), CHAR(10), Address) AS FullAddress FROM Companys WHERE Id='" & companyId & "'")
            Dim reference As String = String.Format("{0} - {1}", orderNumber, orderName)

            Dim sumPrice As Decimal = GetItemData_Decimal("SELECT SUM(SellPrice) AS SumPrice FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId IN (" & itemIds & ") AND Type='Final'")
            Dim gst As Decimal = sumPrice * 10 / 100
            Dim finaltotal As Decimal = sumPrice + gst

            Dim sumPriceText As String = sumPrice.ToString("N2", enUS)
            Dim gstText As String = gst.ToString("N2", enUS)
            Dim finalTotalText As String = finaltotal.ToString("N2", enUS)

            doc = New Document(PageSize.A4, 36, 36, 110, 180)
            Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

            writer.PageEvent = New InvoiceEvents(finalTotalText)
            doc.Open()

            Dim companyTable As New PdfPTable(2)
            companyTable.WidthPercentage = 100
            companyTable.SetWidths(New Single() {0.6F, 0.4F})
            companyTable.DefaultCell.Border = Rectangle.NO_BORDER

            Dim leftTable As New PdfPTable(3)
            leftTable.WidthPercentage = 100
            leftTable.SetWidths({0.27F, 0.03F, 0.7F})
            leftTable.DefaultCell.Border = Rectangle.NO_BORDER

            leftTable.AddCell(CreateCell("To", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(invoiceTo, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Invoice Number", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(invoiceNumber, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Reference", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(reference, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("ABN", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(customerAbn))

            leftTable.AddCell(CreateCell("Issue Date", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(issueDate))

            leftTable.AddCell(CreateCell("Due Date", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(dueDate))

            Dim leftCell As New PdfPCell(leftTable)
            leftCell.Border = Rectangle.NO_BORDER
            companyTable.AddCell(leftCell)

            Dim rightTable As New PdfPTable(3)
            rightTable.WidthPercentage = 100
            rightTable.SetWidths({0.2F, 0.03F, 0.77F})
            rightTable.DefaultCell.Border = Rectangle.NO_BORDER

            rightTable.AddCell(CreateCell("From", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(""))
            rightTable.AddCell(CreateCell(invoiceFrom, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("ABN", True))
            rightTable.AddCell(CreateCell(""))
            rightTable.AddCell(CreateCell("17 143 599 973"))

            Dim rightCell As New PdfPCell(rightTable)
            rightCell.Border = Rectangle.NO_BORDER
            companyTable.AddCell(rightCell)

            doc.Add(companyTable)

            Dim emptyLine As New Paragraph(" ", New Font(Font.FontFamily.TIMES_ROMAN, 10))
            emptyLine.SpacingBefore = 1
            doc.Add(emptyLine)

            Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -2)
            doc.Add(New Chunk(line))

            emptyLine.SpacingAfter = 3
            doc.Add(emptyLine)

            Dim table As New PdfPTable(3)
            table.WidthPercentage = 100
            table.SetWidths(New Single() {0.7F, 0.1F, 0.2F})

            table.AddCell(CreateCellDetail("Description", True))
            table.AddCell(CreateCellDetail("Qty", True, Element.ALIGN_CENTER))
            table.AddCell(CreateCellDetail("Unit Price", True, Element.ALIGN_RIGHT))

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", headerId),
                New SqlParameter("@ItemId", itemIds)
            }
            Dim detailData As DataTable = GetDataTableSP("sp_OrderDetails_List_Invoice", params)
            For i As Integer = 0 To detailData.Rows.Count - 1
                Dim itemNumber As Integer = detailData.Rows(i)("Item").ToString()
                Dim itemId As String = detailData.Rows(i)("Id").ToString()
                Dim serviceId As String = detailData.Rows(i)("ServiceId").ToString()
                Dim productName As String = detailData.Rows(i)("ProductName").ToString()
                Dim designName As String = detailData.Rows(i)("DesignName").ToString()
                Dim designType As String = detailData.Rows(i)("DesignType").ToString()
                Dim blindName As String = detailData.Rows(i)("BlindName").ToString()
                Dim fabricId As String = detailData.Rows(i)("FabricType").ToString()
                Dim fabricColourId As String = detailData.Rows(i)("FabricColour").ToString()
                Dim width As String = detailData.Rows(i)("Width").ToString()
                Dim drop As String = detailData.Rows(i)("Height").ToString()
                Dim size As String = String.Format("({0}x{1})", width, drop)
                Dim frameColour As String = detailData.Rows(i)("FrameColour").ToString()
                Dim trackType As String = detailData.Rows(i)("TrackType").ToString()
                Dim trackColour As String = detailData.Rows(i)("TrackColour").ToString()
                Dim itemNote As String = detailData.Rows(i)("Notes").ToString()

                Dim linearMetre As Decimal = 0D
                Dim squareMetre As Decimal = 0D

                If Not IsDBNull(detailData.Rows(i)("LM")) Then
                    linearMetre = Math.Round(Convert.ToDecimal(detailData.Rows(i)("LM")), 2)
                End If
                If Not IsDBNull(detailData.Rows(i)("SQM")) Then
                    squareMetre = Math.Round(Convert.ToDecimal(detailData.Rows(i)("SQM")), 2)
                End If

                Dim linearMetreText As String = String.Format("{0}lm", linearMetre.ToString("0.##", enUS))
                Dim squareMetreText As String = String.Format("{0}sqm", squareMetre.ToString("0.##", enUS))

                Dim invoiceName As String = detailData.Rows(i)("InvoiceName").ToString()
                Dim itemDescription As String = invoiceName

                If designName = "Aluminium Blind" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Cellular Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                    If blindName = "Day & Night" Then
                        Dim secondFabricColour As String = GetItemData("SELECT FabricColourIdB FROM OrderDetails WHERE Id='" & itemId & "'")
                        Dim fabricColourNameB As String = GetFabricColourName(secondFabricColour)

                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourName
                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourNameB
                    End If
                End If
                If designName = "Curtain" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("{0} {1} ({2}) {3}", trackType, trackColour, width, linearMetreText)

                    If blindName = "Curtain Only" Then
                        itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    End If
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} {1} ({2}) {3}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Design Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Door" Then
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, frameColour, size, squareMetreText)
                End If
                If designName = "Evolve Shutter Express" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Evolve Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Linea Valance" Then
                    itemDescription = String.Format("{0} ({1}mm) {2}", invoiceName, width, linearMetreText)
                End If
                If designName = "Panel Glide" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Pelmet" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, linearMetreText)
                End If
                If designName = "Privacy Venetian" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Roller Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Roller Horizon" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Roman Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Sample" Then
                    itemDescription = String.Format("{0} - {1}", designName, invoiceName)
                    If productName = "Roller Fabric" Then
                        Dim fabricName As String = GetFabricName(fabricId)
                        itemDescription = String.Format("{0} - {1} - {2}", designName, invoiceName, fabricName)
                    End If
                End If
                If designName = "Saphora Drape" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)

                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Service" Then
                    itemDescription = GetItemData("SELECT Name FROM PriceServices WHERE Id='" & serviceId & "'")
                End If
                If designName = "Skyline Shutter Express" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Skyline Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Soft Roman" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Venetian Blind" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Vertical" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    fabricColourName = fabricColourName.Replace("127mm ", "").Replace("89mm ", "").Trim()

                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Window" Then
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, frameColour, size, squareMetreText)
                End If

                If designName = "Aluminium Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Cellular Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Curtain Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Design Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Door Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Outdoor Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Panel Glide Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Privacy Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roller Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Saphora Drape Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Soft Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Venetian Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Vertical Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Window Part" Then
                    itemDescription = invoiceName
                End If

                Dim checkNote As String = GetItemData("SELECT Description FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Type='Note'")
                If Not String.IsNullOrEmpty(checkNote) Then
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("* <i>{0}</i>", checkNote)
                End If

                If designType = "Blinds" OrElse designType = "Shutters" Then
                    Dim pricingData As DataTable = GetDataTable("SELECT * FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "' AND Type='Surcharge'")
                    If pricingData.Rows.Count > 0 Then
                        Dim surchargeList As New List(Of String)

                        For iPricing As Integer = 0 To pricingData.Rows.Count - 1
                            Dim pricingDesc As String = pricingData.Rows(iPricing)("Description").ToString()
                            pricingDesc = pricingDesc.Replace("#" & itemNumber & " ", "")
                            surchargeList.Add(pricingDesc)
                        Next
                        itemDescription &= vbCrLf
                        itemDescription &= String.Join(", ", surchargeList)
                    End If
                End If

                Dim finalCost As Decimal = GetItemData_Decimal("SELECT SUM(SellPrice) FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "'")

                Dim finalCostText As String = finalCost.ToString("N2", enUS)

                table.AddCell(CreateCellDetail(itemDescription))
                table.AddCell(CreateCellDetail(detailData.Rows(i)("Qty").ToString(), False, Element.ALIGN_CENTER))
                table.AddCell(CreateCellDetail(finalCostText, True, Element.ALIGN_RIGHT))
            Next

            table.AddCell(CreateCellTotal("Sub Total"))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(sumPriceText))

            Dim textGST As String = "Total GST 10%"
            Dim textTotal As String = String.Format("AUD {0}", finalTotalText)

            table.AddCell(CreateCellTotal(textGST))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(gstText))

            table.AddCell(CreateCellTotal("TOTAL", isBold:=True))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(textTotal, isBold:=True))

            doc.Add(table)
            doc.Close()

            Return ms.ToArray()
        Catch ex As Exception
            Return Nothing
        Finally
            If doc IsNot Nothing Then
                If doc.IsOpen() Then
                    doc.Close()
                End If
                doc = Nothing
            End If
            ms.Dispose()
        End Try
    End Function

    Public Function BindContent_Local(headerId As String, customerId As String, itemIds As String) As Byte()
        Dim ms As New MemoryStream()
        Dim doc As Document = Nothing
        Try
            Dim headerData As DataRow = GetDataRow("SELECT OrderId, OrderNumber, OrderName, InvoiceNumber, InvoiceDate, DueDate FROM OrderHeaders WHERE Id='" & headerId & "'")
            If headerData Is Nothing Then
                Return Nothing
            End If

            Dim orderId As String = headerData("OrderId").ToString()
            Dim orderNumber As String = headerData("OrderNumber").ToString()
            Dim orderName As String = headerData("OrderName").ToString()
            Dim invoiceNumber As String = headerData("InvoiceNumber").ToString()

            Dim issueDate As String = String.Empty
            Dim dueDate As String = String.Empty

            If Not String.IsNullOrEmpty(headerData("InvoiceDate").ToString()) Then
                If Not IsDBNull(headerData("InvoiceDate")) Then
                    Dim invDate As Date = Convert.ToDateTime(headerData("InvoiceDate"))
                    issueDate = invDate.ToString("dd MMM yyyy")
                End If
                If Not IsDBNull(headerData("DueDate")) Then
                    Dim dueDt As Date = Convert.ToDateTime(headerData("DueDate"))
                    dueDate = dueDt.ToString("dd MMM yyyy")
                End If
            End If

            Dim customerData As DataRow = GetDataRow("SELECT Name, CompanyId FROM Customers WHERE Id='" & customerId & "'")

            Dim customerName As String = customerData("Name").ToString()
            Dim companyId As String = customerData("CompanyId").ToString()

            Dim customerAddress As DataRow = GetDataRow("SELECT CONCAT(ISNULL(CustomerAddress.Address, ''), CHAR(13), CHAR(10), ISNULL(CustomerAddress.Suburb, ''), ', ', ISNULL(CustomerAddress.State, ''), ', ', ISNULL(CustomerAddress.PostCode, ''), CHAR(13), CHAR(10), 'Indonesia') AS InvoiceTo FROM Customers LEFT JOIN CustomerAddress ON CustomerAddress.CustomerId = Customers.Id AND CustomerAddress.Type = 'Billing' AND CustomerAddress.[Primary] = 1 WHERE Customers.Id ='" & customerId & "'")
            Dim invoiceTo As String = String.Empty
            If customerAddress IsNot Nothing Then
                invoiceTo = customerAddress("InvoiceTo").ToString()
            End If
            Dim customerAbn As String = GetItemData("SELECT ABNNumber FROM CustomerBusiness WHERE CustomerId='" & customerId & "' AND [Primary]=1")
            Dim invoiceFrom As String = GetItemData("SELECT CONCAT(Name, CHAR(13), CHAR(10), 'Attention : ', Attention, CHAR(13), CHAR(10), CHAR(13), CHAR(10), Address) AS FullAddress FROM Companys WHERE Id='" & companyId & "'")
            Dim reference As String = String.Format("{0} - {1}", orderNumber, orderName)

            Dim subTotal As Decimal = GetItemData_Decimal("SELECT SUM(SellPrice) AS SumPrice FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId IN (" & itemIds & ") AND Type='Final'")
            Dim dpp As Decimal = subTotal * 11 / 12
            Dim ppn As Decimal = dpp * 12 / 100
            Dim finaltotal As Decimal = subTotal + ppn

            Dim subTotalText As String = subTotal.ToString("N2", idID)
            Dim dppText As String = dpp.ToString("N2", idID)
            Dim ppnText As String = ppn.ToString("N2", idID)
            Dim finalTotalText As String = finaltotal.ToString("N2", idID)

            doc = New Document(PageSize.A4, 36, 36, 80, 50)
            Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

            writer.PageEvent = New InvoiceLocalEvents()
            doc.Open()

            Dim emptyLine As New Paragraph(" ", New Font(Font.FontFamily.TIMES_ROMAN, 10))
            emptyLine.SpacingBefore = 1

            Dim emptyLine2 As New Paragraph(" ", New Font(Font.FontFamily.TIMES_ROMAN, 10))
            emptyLine.SpacingBefore = 1

            Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -2)

            Dim itemTable As New PdfPTable(5)
            itemTable.WidthPercentage = 100
            itemTable.SetWidths(New Single() {0.05F, 0.15F, 0.55F, 0.05F, 0.2F})

            itemTable.AddCell(CreateCellDetail("No", True))
            itemTable.AddCell(CreateCellDetail("Kode Barang", True))
            itemTable.AddCell(CreateCellDetail("Nama Barang", True))
            itemTable.AddCell(CreateCellDetail("Qty", True, Element.ALIGN_CENTER))
            itemTable.AddCell(CreateCellDetail("Harga (Rp)", True, Element.ALIGN_RIGHT))

            Dim commodityList As New List(Of String)

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", headerId),
                New SqlParameter("@ItemId", itemIds)
            }
            Dim detailData As DataTable = GetDataTableSP("sp_OrderDetails_List_Invoice", params)
            For i As Integer = 0 To detailData.Rows.Count - 1
                Dim itemId As String = detailData.Rows(i)("Id").ToString()
                Dim itemNumber As Integer = detailData.Rows(i)("Item").ToString()

                Dim designName As String = detailData.Rows(i)("DesignName").ToString()
                Dim designType As String = detailData.Rows(i)("DesignType").ToString()
                Dim blindName As String = detailData.Rows(i)("BlindName").ToString()
                Dim fabricColourId As String = detailData.Rows(i)("FabricColour").ToString()
                Dim width As String = detailData.Rows(i)("Width").ToString()
                Dim drop As String = detailData.Rows(i)("Height").ToString()
                Dim size As String = String.Format("({0}x{1})", width, drop)

                Dim trackType As String = detailData.Rows(i)("TrackType").ToString()
                Dim trackColour As String = detailData.Rows(i)("TrackColour").ToString()

                Dim itemNote As String = detailData.Rows(i)("Notes").ToString()

                Dim invoiceName As String = detailData.Rows(i)("InvoiceName").ToString()
                Dim itemDescription As String = invoiceName

                Dim namaBarang As String = String.Empty

                If designName = "Aluminium Blind" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    namaBarang = "Aluminium Venetian Blind"
                End If
                If designName = "Cellular Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    If blindName = "Day & Night" Then
                        Dim secondFabricColour As String = GetItemData("SELECT FabricColourIdB FROM OrderDetails WHERE Id='" & itemId & "'")
                        Dim fabricColourNameB As String = GetFabricColourName(secondFabricColour)

                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourName
                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourNameB
                    End If
                    namaBarang = designName
                End If
                If designName = "Curtain" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("{0} {1} ({2})", trackType, trackColour, width)

                    If blindName = "Curtain Only" Then
                        itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    End If

                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}))", invoiceName, width)
                    End If

                    If blindName = "Fabric Only" Then
                        itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    End If

                    namaBarang = "Roman Tailored"
                End If
                If designName = "Design Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = designName
                End If
                If designName = "Evolve Shutter Express" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    namaBarang = "Evolve Shutter"
                End If
                If designName = "Linea Valance" Then
                    itemDescription = String.Format("{0} ({1}mm)", invoiceName, width)
                    namaBarang = designName
                End If
                If designName = "Outdoor" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = designName
                End If
                If designName = "Panel Glide" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1})", invoiceName, width)
                    End If
                    namaBarang = designName
                End If
                If designName = "Pelmet" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = "Roller Pelmet"
                End If
                If designName = "Privacy Venetian" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    namaBarang = "Smart Privacy"
                End If
                If designName = "Roller Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = designName
                End If
                If designName = "Roman Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = designName
                End If
                If designName = "Sample" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Saphora Drape" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)

                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1})", invoiceName, width)
                    End If

                    namaBarang = designName
                End If
                If designName = "Service" Then
                    itemDescription = String.Format("{0}", invoiceName)
                    If Not String.IsNullOrEmpty(itemNote) Then
                        itemDescription &= vbCrLf
                        itemDescription &= itemNote
                    End If
                    namaBarang = designName
                End If
                If designName = "Skyline Shutter Express" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    namaBarang = "PVC Shutter"
                End If
                If designName = "Soft Roman" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    namaBarang = "Roman Blind"
                End If
                If designName = "Venetian Blind" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    If blindName = "Econo 50mm" OrElse blindName = "Econo 63mm" Then
                        namaBarang = "Ecowood Blind"
                    End If
                    If blindName = "Basswood 50mm" OrElse blindName = "Basswood 63mm" Then
                        namaBarang = "Basswood Blind"
                    End If
                End If
                If designName = "Vertical" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)

                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1})", invoiceName, width)
                    End If

                    namaBarang = designName
                End If
                If designName = "Window" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If

                If designName = "Aluminium Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Cellular Shades Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Curtain Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Design Shades Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Door Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Evolve Part Express" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Outdoor Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Panel Glide Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Privacy Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Roller Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Roman Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Saphora Drape Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Skyline Part Express" Then
                    itemDescription = invoiceName
                    namaBarang = "PVC Shutter"
                End If
                If designName = "Soft Roman Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Venetian Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Vertical Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If
                If designName = "Window Part" Then
                    itemDescription = invoiceName
                    namaBarang = designName
                End If

                Dim checkNote As String = GetItemData("SELECT Description FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Type='Note'")
                If Not String.IsNullOrEmpty(checkNote) Then
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("* <i>{0}</i>", checkNote)
                End If

                If designType = "Blinds" OrElse designType = "Shutters" Then
                    Dim pricingData As DataTable = GetDataTable("SELECT * FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "' AND Type='Surcharge'")
                    If pricingData.Rows.Count > 0 Then
                        Dim surchargeList As New List(Of String)

                        For iPricing As Integer = 0 To pricingData.Rows.Count - 1
                            Dim pricingDesc As String = pricingData.Rows(iPricing)("Description").ToString()
                            pricingDesc = pricingDesc.Replace("#" & itemNumber & " ", "")
                            surchargeList.Add(pricingDesc)
                        Next
                        itemDescription &= vbCrLf
                        itemDescription &= String.Join(", ", surchargeList)
                    End If
                End If

                Dim finalCost As Decimal = GetItemData_Decimal("SELECT SUM(SellPrice) FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "'")

                Dim finalCostText As String = finalCost.ToString("N2", idID)

                Dim kodeBarang As String = String.Empty
                If Not String.IsNullOrEmpty(namaBarang) Then
                    kodeBarang = GetItemData("SELECT ItemCode FROM AKZeros WHERE Name='" & namaBarang & "' AND Status='Active'")
                    If Not commodityList.Contains(namaBarang) Then
                        commodityList.Add(namaBarang)
                    End If
                End If

                itemTable.AddCell(CreateCellDetail(i + 1))
                itemTable.AddCell(CreateCellDetail(kodeBarang))
                itemTable.AddCell(CreateCellDetail(itemDescription))
                itemTable.AddCell(CreateCellDetail(detailData.Rows(i)("Qty").ToString(), False, Element.ALIGN_CENTER))
                itemTable.AddCell(CreateCellDetail(finalCostText, True, Element.ALIGN_RIGHT))
            Next

            Dim commoditiy As String = String.Join(", ", commodityList)

            Dim space As New Paragraph(" ")
            space.SpacingBefore = 5

            Dim footerTable As New PdfPTable(2)
            footerTable.WidthPercentage = 100
            footerTable.SetWidths(New Single() {0.55F, 0.45F})

            Dim paymentCell As New PdfPCell()
            paymentCell.Border = Rectangle.NO_BORDER
            paymentCell.VerticalAlignment = Element.ALIGN_TOP

            Dim normalFont As New Font(Font.FontFamily.TIMES_ROMAN, 10)
            Dim boldFont As New Font(Font.FontFamily.TIMES_ROMAN, 10, Font.BOLD)

            Dim payment As New Paragraph("", normalFont)
            payment.Leading = 14

            Dim paymentTerm As New Chunk("Jangka Waktu Pembayaran 14 Hari Dari Tanggal Invoice", boldFont)
            paymentTerm.SetUnderline(0.5F, -1.5F)

            payment.Add(paymentTerm)
            payment.Add(vbLf)
            payment.Add(New Chunk("Pembayaran :", boldFont))
            payment.Add(vbLf)
            payment.Add("A/N : PT Bumi Indah Global")
            payment.Add(vbLf)
            payment.Add("Nomor Rekening : 2968 0000 8330")
            payment.Add(vbLf)
            payment.Add("Bank : OCBC NISP Cabang Tangerang City")

            paymentCell.AddElement(payment)

            Dim totalTable As New PdfPTable(2)
            totalTable.WidthPercentage = 100
            totalTable.SetWidths(New Single() {0.65F, 0.35F})

            totalTable.AddCell(CreateCellTotal_Local("Total Qty (Set)"))
            totalTable.AddCell(CreateCellTotal_Local(detailData.Rows.Count.ToString(), alignH:=Element.ALIGN_RIGHT))

            totalTable.AddCell(CreateCellTotal_Local("Sub Total"))
            totalTable.AddCell(CreateCellTotal_Local("Rp " & subTotalText, alignH:=Element.ALIGN_RIGHT))

            totalTable.AddCell(CreateCellTotal_Local("Dasar Pengenaan Pajak"))
            totalTable.AddCell(CreateCellTotal_Local("Rp " & dppText, alignH:=Element.ALIGN_RIGHT))

            totalTable.AddCell(CreateCellTotal_Local("PPN 12%"))
            totalTable.AddCell(CreateCellTotal_Local("Rp " & ppnText, alignH:=Element.ALIGN_RIGHT))

            totalTable.AddCell(CreateCellTotal_Local("TOTAL", isBold:=True))
            totalTable.AddCell(CreateCellTotal_Local("Rp " & finalTotalText, isBold:=True, alignH:=Element.ALIGN_RIGHT))

            Dim totalCell As New PdfPCell(totalTable)
            totalCell.Border = Rectangle.NO_BORDER
            totalCell.Padding = 0

            footerTable.AddCell(paymentCell)
            footerTable.AddCell(totalCell)

            Dim signSpace As New Paragraph(" ")
            signSpace.SpacingBefore = 6
            doc.Add(signSpace)

            Dim signTable As New PdfPTable(2)
            signTable.WidthPercentage = 100
            signTable.SetWidths(New Single() {0.6F, 0.4F})

            Dim blankCell As New PdfPCell()
            blankCell.Border = Rectangle.NO_BORDER

            Dim signCell As New PdfPCell()
            signCell.Border = Rectangle.NO_BORDER
            signCell.HorizontalAlignment = Element.ALIGN_RIGHT

            Dim sign As New Paragraph()
            sign.Alignment = Element.ALIGN_RIGHT
            sign.Add(New Chunk("Serang, " & Date.Today.ToString("dd MMMM yyyy", idID), New Font(Font.FontFamily.TIMES_ROMAN, 11, Font.BOLD)))
            sign.Add(Chunk.NEWLINE)
            sign.Add(Chunk.NEWLINE)
            sign.Add(Chunk.NEWLINE)
            sign.Add(Chunk.NEWLINE)
            sign.Add(New Chunk("Saifullah Toyyib", New Font(Font.FontFamily.TIMES_ROMAN, 11, Font.BOLD)))

            signCell.AddElement(sign)

            signTable.AddCell(blankCell)
            signTable.AddCell(signCell)

            Dim headerTable As New PdfPTable(2)
            headerTable.WidthPercentage = 100
            headerTable.SetWidths(New Single() {0.6F, 0.4F})
            headerTable.DefaultCell.Border = Rectangle.NO_BORDER

            Dim leftTable As New PdfPTable(3)
            leftTable.WidthPercentage = 100
            leftTable.SetWidths({0.27F, 0.03F, 0.7F})
            leftTable.DefaultCell.Border = Rectangle.NO_BORDER

            leftTable.AddCell(CreateCell("Kepada", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(customerName, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Nama", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(customerName, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Alamat", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(invoiceTo, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell("", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(String.Empty))

            leftTable.AddCell(CreateCell("NPWP", True))
            leftTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(customerAbn, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Komoditas", True))
            leftTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(commoditiy, False, Element.ALIGN_TOP))

            Dim leftCell As New PdfPCell(leftTable)
            leftCell.Border = Rectangle.NO_BORDER
            headerTable.AddCell(leftCell)

            Dim rightTable As New PdfPTable(3)
            rightTable.WidthPercentage = 100
            rightTable.SetWidths({0.4F, 0.03F, 0.57F})
            rightTable.DefaultCell.Border = Rectangle.NO_BORDER

            rightTable.AddCell(CreateCell("Order Number", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(orderNumber, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("Order Name", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(orderName, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("No Faktur", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(invoiceNumber, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("Tgl Faktur", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(issueDate, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("Tgl Pengiriman", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(":", False, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(String.Empty, False, Element.ALIGN_TOP))

            Dim rightCell As New PdfPCell(rightTable)
            rightCell.Border = Rectangle.NO_BORDER
            headerTable.AddCell(rightCell)

            doc.Add(headerTable)
            doc.Add(emptyLine)
            doc.Add(New Chunk(line))
            doc.Add(emptyLine2)
            doc.Add(itemTable)
            doc.Add(space)
            doc.Add(footerTable)
            doc.Add(signSpace)
            doc.Add(signSpace)
            doc.Add(signTable)

            doc.Close()

            Return ms.ToArray()
        Catch ex As Exception
            Return Nothing
        Finally
            If doc IsNot Nothing Then
                If doc.IsOpen() Then
                    doc.Close()
                End If
                doc = Nothing
            End If
            ms.Dispose()
        End Try
    End Function

    Public Function BindContent_Trader(headerId As String, itemIds As String) As Byte()
        Dim ms As New MemoryStream()
        Dim doc As Document = Nothing
        Try
            Dim headerData As DataRow = GetDataRow("SELECT OrderSales.*, OrderHeaders.OrderId AS OrderId, OrderHeaders.OrderNumber AS OrderNumber, OrderHeaders.OrderName AS OrderName FROM OrderSales LEFT JOIN OrderHeaders ON OrderSales.HeaderId=OrderHeaders.Id WHERE OrderSales.HeaderId='" & headerId & "' AND OrderSales.Type='Buy'")
            If headerData Is Nothing Then
                Return Nothing
            End If

            Dim orderId As String = headerData("OrderId").ToString()
            Dim orderNumber As String = headerData("OrderNumber").ToString()
            Dim orderName As String = headerData("OrderName").ToString()

            Dim issueDate As String = String.Empty
            Dim dueDate As String = String.Empty

            If Not String.IsNullOrEmpty(headerData("InvoiceDate").ToString()) Then
                If Not IsDBNull(headerData("InvoiceDate")) Then
                    Dim invDate As Date = Convert.ToDateTime(headerData("InvoiceDate"))
                    issueDate = invDate.ToString("dd MMM yyyy")
                End If
                If Not IsDBNull(headerData("DueDate")) Then
                    Dim dueDt As Date = Convert.ToDateTime(headerData("DueDate"))
                    dueDate = dueDt.ToString("dd MMM yyyy")
                End If
            End If

            Dim invoiceTo As String = "JPM Direct Pty Ltd"
            invoiceTo &= vbCrLf
            invoiceTo &= vbCrLf
            invoiceTo &= "Ground Floor, 97-99 Bathrust St,"
            invoiceTo &= vbCrLf
            invoiceTo &= "Sydney NSW 2000"
            invoiceTo &= vbCrLf
            invoiceTo &= "Australia"

            Dim invoiceAbn As String = "17 143 599 973"
            Dim invoiceNumber As String = "Invoice Number"
            Dim reference As String = String.Format("{0} - {1}", orderNumber, orderName)

            Dim invoiceFrom As String = "JPM Trading"
            invoiceFrom &= vbCrLf
            invoiceFrom &= "Attention: Reza Andika Pratama"
            invoiceFrom &= vbCrLf
            invoiceFrom &= vbCrLf
            invoiceFrom &= "Ground Floor, 97-99 Bathrust St,"
            invoiceFrom &= vbCrLf
            invoiceFrom &= "Sydney NSW 2000"
            invoiceFrom &= vbCrLf
            invoiceFrom &= "Australia"

            Dim sumPrice As Decimal = GetItemData_Decimal("SELECT SUM(BuyPrice) AS SumPrice FROM OrderCostings WHERE HeaderId='" & headerId & "' AND Type='Final'")
            Dim gst As Decimal = sumPrice * 10 / 100
            Dim finaltotal As Decimal = sumPrice + gst

            Dim sumPriceText As String = sumPrice.ToString("N2", enUS)
            Dim gstText As String = gst.ToString("N2", enUS)
            Dim finalTotalText As String = finaltotal.ToString("N2", enUS)

            doc = New Document(PageSize.A4, 36, 36, 110, 180)
            Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

            writer.PageEvent = New InvoiceTraderEvents(finalTotalText)
            doc.Open()

            Dim companyTable As New PdfPTable(2)
            companyTable.WidthPercentage = 100
            companyTable.SetWidths(New Single() {0.6F, 0.4F})
            companyTable.DefaultCell.Border = Rectangle.NO_BORDER

            Dim leftTable As New PdfPTable(3)
            leftTable.WidthPercentage = 100
            leftTable.SetWidths({0.27F, 0.03F, 0.7F})
            leftTable.DefaultCell.Border = Rectangle.NO_BORDER

            leftTable.AddCell(CreateCell("To", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(invoiceTo, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Invoice Number", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(invoiceNumber, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("Reference", True, Element.ALIGN_TOP))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(reference, False, Element.ALIGN_TOP))

            leftTable.AddCell(CreateCell("ABN", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(invoiceAbn))

            leftTable.AddCell(CreateCell("Issue Date", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(issueDate))

            leftTable.AddCell(CreateCell("Due Date", True))
            leftTable.AddCell(CreateCell(""))
            leftTable.AddCell(CreateCell(dueDate))

            Dim leftCell As New PdfPCell(leftTable)
            leftCell.Border = Rectangle.NO_BORDER
            companyTable.AddCell(leftCell)

            Dim rightTable As New PdfPTable(3)
            rightTable.WidthPercentage = 100
            rightTable.SetWidths({0.2F, 0.03F, 0.77F})
            rightTable.DefaultCell.Border = Rectangle.NO_BORDER

            rightTable.AddCell(CreateCell("From", True, Element.ALIGN_TOP))
            rightTable.AddCell(CreateCell(""))
            rightTable.AddCell(CreateCell(invoiceFrom, False, Element.ALIGN_TOP))

            rightTable.AddCell(CreateCell("ABN", True))
            rightTable.AddCell(CreateCell(""))
            rightTable.AddCell(CreateCell("17 143 599 973"))

            Dim rightCell As New PdfPCell(rightTable)
            rightCell.Border = Rectangle.NO_BORDER
            companyTable.AddCell(rightCell)

            doc.Add(companyTable)

            Dim emptyLine As New Paragraph(" ", New Font(Font.FontFamily.TIMES_ROMAN, 10))
            emptyLine.SpacingBefore = 1
            doc.Add(emptyLine)

            Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -2)
            doc.Add(New Chunk(line))

            emptyLine.SpacingAfter = 3
            doc.Add(emptyLine)

            Dim table As New PdfPTable(3)
            table.WidthPercentage = 100
            table.SetWidths(New Single() {0.7F, 0.1F, 0.2F})

            table.AddCell(CreateCellDetail("Description", True))
            table.AddCell(CreateCellDetail("Qty", True, Element.ALIGN_CENTER))
            table.AddCell(CreateCellDetail("Unit Price", True, Element.ALIGN_RIGHT))

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", headerId),
                New SqlParameter("@ItemId", itemIds)
            }
            Dim detailData As DataTable = GetDataTableSP("sp_OrderDetails_List_Invoice", params)
            For i As Integer = 0 To detailData.Rows.Count - 1
                Dim itemNumber As Integer = detailData.Rows(i)("Item").ToString()
                Dim itemId As String = detailData.Rows(i)("Id").ToString()
                Dim serviceId As String = detailData.Rows(i)("ServiceId").ToString()
                Dim productName As String = detailData.Rows(i)("ProductName").ToString()
                Dim designName As String = detailData.Rows(i)("DesignName").ToString()
                Dim designType As String = detailData.Rows(i)("DesignType").ToString()
                Dim blindName As String = detailData.Rows(i)("BlindName").ToString()
                Dim fabricId As String = detailData.Rows(i)("FabricType").ToString()
                Dim fabricColourId As String = detailData.Rows(i)("FabricColour").ToString()
                Dim width As String = detailData.Rows(i)("Width").ToString()
                Dim drop As String = detailData.Rows(i)("Height").ToString()
                Dim size As String = String.Format("({0}x{1})", width, drop)
                Dim frameColour As String = detailData.Rows(i)("FrameColour").ToString()
                Dim trackType As String = detailData.Rows(i)("TrackType").ToString()
                Dim trackColour As String = detailData.Rows(i)("TrackColour").ToString()
                Dim itemNote As String = detailData.Rows(i)("Notes").ToString()

                Dim linearMetre As Decimal = 0D
                Dim squareMetre As Decimal = 0D

                If Not IsDBNull(detailData.Rows(i)("LM")) Then
                    linearMetre = Math.Round(Convert.ToDecimal(detailData.Rows(i)("LM")), 2)
                End If
                If Not IsDBNull(detailData.Rows(i)("SQM")) Then
                    squareMetre = Math.Round(Convert.ToDecimal(detailData.Rows(i)("SQM")), 2)
                End If

                Dim linearMetreText As String = String.Format("{0}lm", linearMetre.ToString("0.##", enUS))
                Dim squareMetreText As String = String.Format("{0}sqm", squareMetre.ToString("0.##", enUS))

                Dim invoiceName As String = detailData.Rows(i)("InvoiceName").ToString()
                Dim itemDescription As String = invoiceName

                If designName = "Aluminium Blind" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Cellular Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                    If blindName = "Day & Night" Then
                        Dim secondFabricColour As String = GetItemData("SELECT FabricColourIdB FROM OrderDetails WHERE Id='" & itemId & "'")
                        Dim fabricColourNameB As String = GetFabricColourName(secondFabricColour)

                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourName
                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourNameB
                    End If
                End If
                If designName = "Curtain" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("{0} {1} ({2}) {3}", trackType, trackColour, width, linearMetreText)

                    If blindName = "Curtain Only" Then
                        itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    End If
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} {1} ({2}) {3}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Design Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Door" Then
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, frameColour, size, squareMetreText)
                End If
                If designName = "Evolve Shutter Express" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Evolve Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Linea Valance" Then
                    itemDescription = String.Format("{0} ({1}mm) {2}", invoiceName, width, linearMetreText)
                End If
                If designName = "Panel Glide" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Pelmet" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, linearMetreText)
                End If
                If designName = "Privacy Venetian" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Roller Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Roller Horizon" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Roman Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Sample" Then
                    itemDescription = String.Format("{0} - {1}", designName, invoiceName)
                    If productName = "Roller Fabric" Then
                        Dim fabricName As String = GetFabricName(fabricId)
                        itemDescription = String.Format("{0} - {1} - {2}", designName, invoiceName, fabricName)
                    End If
                End If
                If designName = "Saphora Drape" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)

                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Service" Then
                    itemDescription = GetItemData("SELECT Name FROM PriceServices WHERE Id='" & serviceId & "'")
                End If
                If designName = "Skyline Shutter Express" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Skyline Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Soft Roman" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                End If
                If designName = "Venetian Blind" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, size, squareMetreText)
                End If
                If designName = "Vertical" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    fabricColourName = fabricColourName.Replace("127mm ", "").Replace("89mm ", "").Trim()

                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, fabricColourName, size, squareMetreText)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} ({1}) {2}", invoiceName, width, linearMetreText)
                    End If
                End If
                If designName = "Window" Then
                    itemDescription = String.Format("{0} {1} {2} {3}", invoiceName, frameColour, size, squareMetreText)
                End If

                If designName = "Aluminium Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Cellular Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Curtain Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Design Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Door Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Outdoor Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Panel Glide Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Privacy Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roller Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Saphora Drape Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Soft Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Venetian Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Vertical Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Window Part" Then
                    itemDescription = invoiceName
                End If

                Dim checkNote As String = GetItemData("SELECT Description FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Type='Note'")
                If Not String.IsNullOrEmpty(checkNote) Then
                    itemDescription &= vbCrLf
                    itemDescription &= String.Format("* <i>{0}</i>", checkNote)
                End If

                If designType = "Blinds" OrElse designType = "Shutters" Then
                    Dim pricingData As DataTable = GetDataTable("SELECT * FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "' AND Type='Surcharge'")
                    If pricingData.Rows.Count > 0 Then
                        Dim surchargeList As New List(Of String)

                        For iPricing As Integer = 0 To pricingData.Rows.Count - 1
                            Dim pricingDesc As String = pricingData.Rows(iPricing)("Description").ToString()
                            pricingDesc = pricingDesc.Replace("#" & itemNumber & " ", "")
                            surchargeList.Add(pricingDesc)
                        Next
                        itemDescription &= vbCrLf
                        itemDescription &= String.Join(", ", surchargeList)
                    End If
                End If

                Dim finalCost As Decimal = GetItemData_Decimal("SELECT SUM(BuyPrice) FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "'")

                Dim finalCostText As String = finalCost.ToString("N2", enUS)

                table.AddCell(CreateCellDetail(itemDescription))
                table.AddCell(CreateCellDetail(detailData.Rows(i)("Qty").ToString(), False, Element.ALIGN_CENTER))
                table.AddCell(CreateCellDetail(finalCostText, True, Element.ALIGN_RIGHT))
            Next

            table.AddCell(CreateCellTotal("Sub Total"))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(sumPriceText))

            Dim textGST As String = "Total GST 10%"
            Dim textTotal As String = String.Format("AUD {0}", finalTotalText)

            table.AddCell(CreateCellTotal(textGST))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(gstText))

            table.AddCell(CreateCellTotal("TOTAL", isBold:=True))
            table.AddCell(CreateCellTotal(String.Empty))
            table.AddCell(CreateCellTotal(textTotal, isBold:=True))

            doc.Add(table)
            doc.Close()

            Return ms.ToArray()
        Catch ex As Exception
            Return Nothing
        Finally
            If doc IsNot Nothing Then
                If doc.IsOpen() Then
                    doc.Close()
                End If
                doc = Nothing
            End If
            ms.Dispose()
        End Try
    End Function

    Public Function BindXero(headerId As String, customerId As String, itemIds As String) As String
        Try
            If String.IsNullOrEmpty(headerId) Then Return String.Empty

            Dim headerData As DataRow = GetDataRow("SELECT OrderId, OrderNumber, OrderName, InvoiceNumber, InvoiceDate, DueDate FROM OrderHeaders WHERE Id='" & headerId & "'")

            Dim orderId As String = headerData("OrderId").ToString()
            Dim orderNumber As String = headerData("OrderNumber").ToString()
            Dim orderName As String = headerData("OrderName").ToString()
            Dim invoiceNumber As String = headerData("InvoiceNumber").ToString()

            Dim invoicedDate As String = String.Empty
            If Not String.IsNullOrEmpty(headerData("InvoiceDate").ToString()) Then
                invoicedDate = Convert.ToDateTime(headerData("InvoiceDate")).ToString("dd/MM/yyyy")
            End If

            Dim dueDate As String = String.Empty
            If Not String.IsNullOrEmpty(headerData("DueDate").ToString()) Then
                dueDate = Convert.ToDateTime(headerData("DueDate")).ToString("dd/MM/yyyy")
            End If

            Dim customerData As DataRow = GetDataRow("SELECT C.Name, CC.Email, CA.Address, CA.Suburb, CA.State, CA.PostCode FROM Customers C LEFT JOIN CustomerContacts CC ON CC.CustomerId=C.Id AND CC.[Primary]=1 LEFT JOIN CustomerAddress CA ON CA.CustomerId=C.Id AND CA.Type='Billing' AND CA.[Primary]=1 WHERE C.Id='" & customerId & "'")

            Dim customerName As String = String.Empty
            Dim customerEmail As String = String.Empty
            Dim address As String = String.Empty
            Dim suburb As String = String.Empty
            Dim state As String = String.Empty
            Dim postCode As String = String.Empty

            If customerData IsNot Nothing Then
                customerName = customerData("Name").ToString()
                customerEmail = customerData("Email").ToString()
                address = customerData("Address").ToString()
                suburb = customerData("Suburb").ToString()
                state = customerData("State").ToString()
                postCode = customerData("PostCode").ToString()
            End If

            Dim sb As New StringBuilder()
            sb.AppendLine("*ContactName,EmailAddress,POAddressLine1,POAddressLine2,POAddressLine3,POAddressLine4,POCity,PORegion,POPostalCode,POCountry,*InvoiceNumber,Reference,*InvoiceDate,*DueDate,InventoryItemCode,*Description,*Quantity,*UnitAmount,Discount,*AccountCode,*TaxType,TrackingName1,TrackingOption1,TrackingName2,TrackingOption2,Currency,BrandingTheme")

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@HeaderId", headerId),
                New SqlParameter("@ItemId", itemIds)
            }
            Dim detailData As DataTable = GetDataTableSP("sp_OrderDetails_List_Invoice", params)
            For i As Integer = 0 To detailData.Rows.Count - 1
                Dim itemId As String = detailData.Rows(i)("Id").ToString()
                Dim itemNumber As Integer = Convert.ToInt32(detailData.Rows(i)("Item"))
                Dim serviceId As String = detailData.Rows(i)("ServiceId").ToString()
                Dim designName As String = detailData.Rows(i)("DesignName").ToString()
                Dim designType As String = detailData.Rows(i)("DesignType").ToString()
                Dim blindName As String = detailData.Rows(i)("BlindName").ToString()
                Dim fabricColourId As String = detailData.Rows(i)("FabricColour").ToString()

                Dim width As String = detailData.Rows(i)("Width").ToString()
                Dim drop As String = detailData.Rows(i)("Height").ToString()

                Dim size As String = String.Format("({0}x{1})", width, drop)
                Dim frameColour As String = detailData.Rows(i)("FrameColour").ToString()
                Dim trackType As String = detailData.Rows(i)("TrackType").ToString()
                Dim trackColour As String = detailData.Rows(i)("TrackColour").ToString()

                Dim invoiceName As String = detailData.Rows(i)("InvoiceName").ToString()
                Dim itemDescription As String = invoiceName

                If designName = "Aluminium Blind" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Cellular Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                    If blindName = "Day & Night" Then
                        Dim secondFabricColour As String = GetItemData("SELECT FabricColourIdB FROM OrderDetails WHERE Id='" & itemId & "'")
                        Dim fabricColourNameB As String = GetFabricColourName(secondFabricColour)

                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourName
                        itemDescription &= vbCrLf
                        itemDescription &= fabricColourNameB
                    End If
                End If
                If designName = "Curtain" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    itemDescription &= vbLf
                    itemDescription &= String.Format("{0} {1} {2}mm", trackType, trackColour, width)
                    If blindName = "Curtain Only" Then
                        itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    End If
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} {1} {2}mm", trackType, trackColour, width)
                    End If
                End If
                If designName = "Design Shades" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                End If
                If designName = "Door" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, frameColour, size)
                End If
                If designName = "Evolve Shutter Express" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Evolve Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Linea Valance" Then
                    itemDescription = String.Format("{0} {1}mm", invoiceName, width)
                End If
                If designName = "Outdoor" Then
                    itemDescription = String.Format("{0} {1}mm", invoiceName, width)
                End If
                If designName = "Panel Glide" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} {1}mm", invoiceName, size)
                    End If
                End If
                If designName = "Pelmet" Then
                    itemDescription = String.Format("{0} {1}mm", invoiceName, width)
                End If
                If designName = "Privacy Venetian" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Roller Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                End If
                If designName = "Roller Horizon" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                End If
                If designName = "Roman Blind" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                End If
                If designName = "Service" Then
                    itemDescription = GetItemData("SELECT Name FROM PriceServices WHERE Id='" & serviceId & "'")

                    Dim checkNote As String = GetItemData("SELECT Description FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Type='Note'")
                    If Not String.IsNullOrEmpty(checkNote) Then
                        itemDescription &= Chr(10) & checkNote
                    End If
                End If
                If designName = "Soft Roman" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                End If
                If designName = "Skyline Shutter Express" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Skyline Shutter Ocean" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Venetian Blind" Then
                    itemDescription = String.Format("{0} {1}", invoiceName, size)
                End If
                If designName = "Vertical" Then
                    Dim fabricColourName As String = GetFabricColourName(fabricColourId)

                    itemDescription = String.Format("{0} {1} {2}", invoiceName, fabricColourName, size)
                    If blindName = "Slat Only" Then
                        itemDescription = String.Format("{0} {1} {2}mm", invoiceName, fabricColourName, drop)
                    End If

                    If blindName = "Track Only" Then
                        itemDescription = String.Format("{0} {1} {2}mm", invoiceName, fabricColourName, width)
                    End If
                End If
                If designName = "Window" Then
                    itemDescription = String.Format("{0} {1} {2}", invoiceName, frameColour, size)
                End If

                If designName = "Aluminium Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Cellular Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Curtain Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Design Shades Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Door Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Evolve Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Outdoor Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Panel Glide Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Privacy Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roller Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Saphora Drape Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Express" Then
                    itemDescription = invoiceName
                End If
                If designName = "Skyline Part Ocean" Then
                    itemDescription = invoiceName
                End If
                If designName = "Soft Roman Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Venetian Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Vertical Part" Then
                    itemDescription = invoiceName
                End If
                If designName = "Window Part" Then
                    itemDescription = invoiceName
                End If

                If designType = "Blinds" OrElse designType = "Shutters" Then
                    Dim pricingData As DataTable = GetDataTable("SELECT * FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "' AND Type='Surcharge'")
                    For Each row As DataRow In pricingData.Rows
                        Dim pricingDesc As String = row("Description").ToString()
                        pricingDesc = pricingDesc.Replace("#" & itemNumber & " ", "")
                        itemDescription &= vbLf
                        itemDescription &= pricingDesc
                    Next
                End If

                Dim finalCost As Decimal = GetItemData_Decimal("SELECT SUM(SellPrice) FROM OrderCostings WHERE HeaderId='" & headerId & "' AND ItemId='" & itemId & "' AND Number='" & itemNumber & "'")

                Dim finalCostText As String = finalCost.ToString("N2")

                Dim xeroName As String = designName
                If designName = "Service" Then
                    xeroName = GetItemData("SELECT Name FROM PriceServices WHERE Id='" & serviceId & "'")
                End If

                Dim xeroItem As String = GetItemData("SELECT ItemCode FROM Xeros WHERE Name='" & xeroName & "' AND Status='Active'")
                Dim xeroAccount As String = GetItemData("SELECT AccountCode FROM Xeros WHERE Name='" & xeroName & "' AND Status='Active'")

                Dim safeDescription As String = itemDescription.Replace("""", """""")

                sb.Append(customerName.Replace(",", "") & ",")
                sb.Append(customerEmail & ",")
                sb.Append(address & ",")
                sb.Append("" & ",")
                sb.Append("" & ",")
                sb.Append("" & ",")
                sb.Append(suburb & ",")
                sb.Append(state & ",")
                sb.Append(postCode & ",")
                sb.Append("Australia" & ",")
                sb.Append(invoiceNumber.Replace(",", "") & ",")
                sb.Append(orderNumber & " " & orderName & ",")
                sb.Append(invoicedDate & ",")
                sb.Append(dueDate & ",")
                sb.Append(xeroItem & ",")

                If itemDescription.Contains(vbLf) OrElse itemDescription.Contains(vbCr) OrElse itemDescription.Contains(",") OrElse itemDescription.Contains("""") Then
                    sb.Append("""" & safeDescription & """" & ",")
                Else
                    sb.Append(safeDescription & ",")
                End If

                sb.Append("1" & ",")
                sb.Append(finalCostText & ",")
                sb.Append("" & ",")
                sb.Append(xeroAccount & ",")
                sb.Append("GST on Income" & ",")
                sb.Append("AUD")

                sb.AppendLine()
            Next

            Return sb.ToString()
        Catch ex As Exception
            Return String.Empty
        End Try
    End Function
End Class

Public Class InvoiceEvents
    Inherits PdfPageEventHelper

    Private totalPrice As String

    Public Sub New(totalPrice As String)
        Me.totalPrice = totalPrice
    End Sub

    Public Overrides Sub OnEndPage(writer As PdfWriter, document As Document)
        Dim cb As PdfContentByte = writer.DirectContent

        Dim headerTable As New PdfPTable(2)
        headerTable.TotalWidth = document.PageSize.Width - 72
        headerTable.LockedWidth = True
        headerTable.SetWidths(New Single() {0.6F, 0.4F})

        Dim imagePath As String = HttpContext.Current.Server.MapPath("~/assets/images/logo/jpmdirect.jpg")
        Dim img As Image = Image.GetInstance(imagePath)
        img.ScaleToFit(150, 60)

        Dim imgCell As New PdfPCell(img)
        imgCell.Border = 0
        imgCell.HorizontalAlignment = Element.ALIGN_LEFT
        imgCell.VerticalAlignment = Element.ALIGN_TOP
        headerTable.AddCell(imgCell)

        Dim finalPrice As String = String.Format("{0} AUD", Me.totalPrice)

        Dim phrase As New Paragraph()
        phrase.Alignment = Element.ALIGN_RIGHT
        phrase.Add(New Chunk("TAX INVOICE", New Font(Font.FontFamily.TIMES_ROMAN, 12, Font.BOLD)))
        phrase.Add(Chunk.NEWLINE)
        phrase.Add(New Chunk(finalPrice, New Font(Font.FontFamily.TIMES_ROMAN, 18, Font.BOLD, BaseColor.BLACK)))

        Dim headerCell As New PdfPCell(phrase)
        headerCell.Border = 0
        headerCell.HorizontalAlignment = Element.ALIGN_RIGHT
        headerCell.VerticalAlignment = Element.ALIGN_TOP
        headerCell.PaddingTop = 5
        headerTable.AddCell(headerCell)

        Dim headerTopY As Single = document.PageSize.Height - 20
        headerTable.WriteSelectedRows(0, -1, 36, headerTopY, cb)

        Dim headerHeight As Single = headerTable.TotalHeight

        Dim lineTable As New PdfPTable(1)
        lineTable.TotalWidth = document.PageSize.Width - 72
        lineTable.LockedWidth = True

        Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -1)
        Dim lineChunk As New Chunk(line)
        Dim linePhrase As New Phrase(lineChunk)

        Dim lineCell As New PdfPCell(linePhrase)
        lineCell.Border = 0
        lineCell.PaddingTop = 2
        lineCell.PaddingBottom = 2
        lineTable.AddCell(lineCell)

        Dim headerBottomY As Single = headerTopY - headerHeight - 5
        lineTable.WriteSelectedRows(0, -1, 36, headerBottomY, cb)

        Dim lineBeforeTermsTable As New PdfPTable(1)
        lineBeforeTermsTable.TotalWidth = document.PageSize.Width - 72
        lineBeforeTermsTable.LockedWidth = True

        Dim hr As New draw.LineSeparator(1.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -1)
        Dim hrChunk As New Chunk(hr)
        Dim hrPhrase As New Phrase(hrChunk)

        Dim hrCell As New PdfPCell(hrPhrase)
        hrCell.Border = 0
        hrCell.PaddingTop = 5
        hrCell.PaddingBottom = 5
        lineBeforeTermsTable.AddCell(hrCell)

        lineBeforeTermsTable.WriteSelectedRows(0, -1, 36, document.PageSize.GetBottom(120), cb)

        Dim termsTable As New PdfPTable(1)
        termsTable.TotalWidth = document.PageSize.Width - 72
        termsTable.LockedWidth = True

        Dim termsText As String = "Account Name : JPM Direct Pty Ltd" & vbCrLf &
                                  "BSB : 084 209" & vbCrLf &
                                  "Acct :  721 649 678" & vbCrLf &
                                  "Bank : National Australia Bank Limited (NAB)" & vbCrLf & vbCrLf &
                                  "https://pay.b2bpay.com.au/JPMDi"

        Dim termsPhrase As New Phrase()
        termsPhrase.Add(New Chunk("Terms & Conditions:" & vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10, Font.BOLD)))
        termsPhrase.Add(New Chunk(vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10)))
        termsPhrase.Add(New Chunk(termsText & vbCrLf & vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10)))

        Dim termsCell As New PdfPCell(termsPhrase)
        termsCell.Border = 0
        termsCell.HorizontalAlignment = Element.ALIGN_LEFT
        termsCell.VerticalAlignment = Element.ALIGN_TOP
        termsCell.PaddingTop = 5
        termsCell.PaddingBottom = 5
        termsTable.AddCell(termsCell)

        termsTable.WriteSelectedRows(0, -1, 36, document.PageSize.GetBottom(100), cb)
    End Sub
End Class

Public Class InvoiceLocalEvents
    Inherits PdfPageEventHelper

    Public Overrides Sub OnEndPage(writer As PdfWriter, document As Document)
        Dim cb As PdfContentByte = writer.DirectContent

        Dim headerTable As New PdfPTable(2)
        headerTable.TotalWidth = document.PageSize.Width - 72
        headerTable.LockedWidth = True
        headerTable.SetWidths(New Single() {0.8F, 0.2F})

        Dim imagePath As String = HttpContext.Current.Server.MapPath("~/assets/images/logo/big.jpg")

        Dim img As Image = Image.GetInstance(imagePath)
        Dim availableWidth As Single = (document.PageSize.Width - 72) * 0.7F
        Dim availableHeight As Single = 45

        img.ScaleToFit(availableWidth, availableHeight)

        Dim imgCell As New PdfPCell(img)
        imgCell.Border = Rectangle.NO_BORDER
        imgCell.PaddingLeft = 5
        imgCell.PaddingRight = 5
        imgCell.HorizontalAlignment = Element.ALIGN_LEFT
        imgCell.VerticalAlignment = Element.ALIGN_MIDDLE

        headerTable.AddCell(imgCell)

        Dim invoiceCell As New PdfPCell(New Phrase("INVOICE", New Font(Font.FontFamily.TIMES_ROMAN, 20, Font.BOLD)))

        invoiceCell.Border = Rectangle.NO_BORDER
        invoiceCell.HorizontalAlignment = Element.ALIGN_RIGHT
        invoiceCell.VerticalAlignment = Element.ALIGN_BOTTOM
        invoiceCell.PaddingBottom = 2

        headerTable.AddCell(invoiceCell)

        Dim headerTopY As Single = document.PageSize.Height - 20
        headerTable.WriteSelectedRows(0, -1, 36, headerTopY, cb)

        Dim headerHeight As Single = headerTable.TotalHeight

        Dim lineTable As New PdfPTable(1)
        lineTable.TotalWidth = document.PageSize.Width - 72
        lineTable.LockedWidth = True

        Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -1)
        Dim lineChunk As New Chunk(line)
        Dim linePhrase As New Phrase(lineChunk)

        Dim lineCell As New PdfPCell(linePhrase)
        lineCell.Border = 0
        lineCell.PaddingTop = 2
        lineCell.PaddingBottom = 2
        lineTable.AddCell(lineCell)

        Dim headerBottomY As Single = headerTopY - headerHeight - 5
        lineTable.WriteSelectedRows(0, -1, 36, headerBottomY, cb)
    End Sub
End Class

Public Class InvoiceTraderEvents
    Inherits PdfPageEventHelper

    Private totalPrice As String

    Public Sub New(totalPrice As String)
        Me.totalPrice = totalPrice
    End Sub

    Public Overrides Sub OnEndPage(writer As PdfWriter, document As Document)
        Dim cb As PdfContentByte = writer.DirectContent

        Dim headerTable As New PdfPTable(2)
        headerTable.TotalWidth = document.PageSize.Width - 72
        headerTable.LockedWidth = True
        headerTable.SetWidths(New Single() {0.6F, 0.4F})

        Dim imagePath As String = HttpContext.Current.Server.MapPath("~/assets/images/logo/jpmdirect.jpg")
        Dim img As Image = Image.GetInstance(imagePath)
        img.ScaleToFit(150, 60)

        Dim imgCell As New PdfPCell(img)
        imgCell.Border = 0
        imgCell.HorizontalAlignment = Element.ALIGN_LEFT
        imgCell.VerticalAlignment = Element.ALIGN_TOP
        headerTable.AddCell(imgCell)

        Dim finalPrice As String = String.Format("{0} AUD", Me.totalPrice)

        Dim phrase As New Paragraph()
        phrase.Alignment = Element.ALIGN_RIGHT
        phrase.Add(New Chunk("TAX INVOICE", New Font(Font.FontFamily.TIMES_ROMAN, 12, Font.BOLD)))
        phrase.Add(Chunk.NEWLINE)
        phrase.Add(New Chunk(finalPrice, New Font(Font.FontFamily.TIMES_ROMAN, 18, Font.BOLD, BaseColor.BLACK)))

        Dim headerCell As New PdfPCell(phrase)
        headerCell.Border = 0
        headerCell.HorizontalAlignment = Element.ALIGN_RIGHT
        headerCell.VerticalAlignment = Element.ALIGN_TOP
        headerCell.PaddingTop = 5
        headerTable.AddCell(headerCell)

        Dim headerTopY As Single = document.PageSize.Height - 20
        headerTable.WriteSelectedRows(0, -1, 36, headerTopY, cb)

        Dim headerHeight As Single = headerTable.TotalHeight

        Dim lineTable As New PdfPTable(1)
        lineTable.TotalWidth = document.PageSize.Width - 72
        lineTable.LockedWidth = True

        Dim line As New draw.LineSeparator(0.5F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -1)
        Dim lineChunk As New Chunk(line)
        Dim linePhrase As New Phrase(lineChunk)

        Dim lineCell As New PdfPCell(linePhrase)
        lineCell.Border = 0
        lineCell.PaddingTop = 2
        lineCell.PaddingBottom = 2
        lineTable.AddCell(lineCell)

        Dim headerBottomY As Single = headerTopY - headerHeight - 5
        lineTable.WriteSelectedRows(0, -1, 36, headerBottomY, cb)

        Dim lineBeforeTermsTable As New PdfPTable(1)
        lineBeforeTermsTable.TotalWidth = document.PageSize.Width - 72
        lineBeforeTermsTable.LockedWidth = True

        Dim hr As New draw.LineSeparator(1.0F, 100.0F, BaseColor.BLACK, Element.ALIGN_CENTER, -1)
        Dim hrChunk As New Chunk(hr)
        Dim hrPhrase As New Phrase(hrChunk)

        Dim hrCell As New PdfPCell(hrPhrase)
        hrCell.Border = 0
        hrCell.PaddingTop = 5
        hrCell.PaddingBottom = 5
        lineBeforeTermsTable.AddCell(hrCell)

        lineBeforeTermsTable.WriteSelectedRows(0, -1, 36, document.PageSize.GetBottom(120), cb)

        Dim termsTable As New PdfPTable(1)
        termsTable.TotalWidth = document.PageSize.Width - 72
        termsTable.LockedWidth = True

        Dim termsText As String = "Account Name : JPM Trading" & vbCrLf &
                                  "BSB : 084 209" & vbCrLf &
                                  "Acct :  721 649 678" & vbCrLf &
                                  "Bank : National Australia Bank Limited (NAB)" & vbCrLf & vbCrLf &
                                  "https://pay.b2bpay.com.au/JPMDi"

        Dim termsPhrase As New Phrase()
        termsPhrase.Add(New Chunk("Terms & Conditions:" & vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10, Font.BOLD)))
        termsPhrase.Add(New Chunk(vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10)))
        termsPhrase.Add(New Chunk(termsText & vbCrLf & vbCrLf, New Font(Font.FontFamily.TIMES_ROMAN, 10)))

        Dim termsCell As New PdfPCell(termsPhrase)
        termsCell.Border = 0
        termsCell.HorizontalAlignment = Element.ALIGN_LEFT
        termsCell.VerticalAlignment = Element.ALIGN_TOP
        termsCell.PaddingTop = 5
        termsCell.PaddingBottom = 5
        termsTable.AddCell(termsCell)

        termsTable.WriteSelectedRows(0, -1, 36, document.PageSize.GetBottom(100), cb)
    End Sub
End Class





