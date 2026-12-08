Imports System.Data
Imports System.Data.SqlClient
Imports System.IO
Imports iTextSharp.text
Imports iTextSharp.text.pdf
Imports OfficeOpenXml
Imports OfficeOpenXml.Style

Public Class ReportClass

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

    Private Function EscapeCsv(value As String) As String
        Try
            If value.Contains(",") OrElse value.Contains("""") Then
                value = value.Replace("""", """""")
                Return """" & value & """"
            End If
            Return value
        Catch ex As Exception
            Return String.Empty
        End Try
    End Function

    Public Sub Logs(data As Object())
        Try
            If data.Length = 4 Then
                Dim type As String = Convert.ToString(data(0))
                Dim dataId As String = Convert.ToString(data(1))
                Dim loginId As String = Convert.ToString(data(2))
                Dim description As String = Convert.ToString(data(3))

                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As SqlCommand = New SqlCommand("INSERT INTO Logs VALUES (NEWID(), @Type, @DataId, @ActionBy, GETDATE(), @Description)", thisConn)
                        thisCmd.Parameters.AddWithValue("@Type", type)
                        thisCmd.Parameters.AddWithValue("@DataId", If(String.IsNullOrEmpty(dataId), CType(DBNull.Value, Object), dataId))
                        thisCmd.Parameters.AddWithValue("@ActionBy", loginId)
                        thisCmd.Parameters.AddWithValue("@Description", description)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using
            End If
        Catch ex As Exception
        End Try
    End Sub

    ' START ORDER HEADER

    Public Function OrderHeader_PDF(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Using ms As New MemoryStream()
                Dim companyName As String = GetItemData("SELECT Alias FROM Companys WHERE Id='" & companyId & "'")
                Dim companyDetailName As String = GetItemData("SELECT Name FROM CompanyDetails WHERE Id='" & companyId & "'")
                Dim pageCompany As String = companyName & " - " & companyDetailName

                Dim pageTitle As String = "REPORT - ORDER HEADERS"
                Dim doc As New Document(PageSize.A4.Rotate(), 25, 25, 125, 85)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

                Dim customCustomer As String = "All Customers"
                If Not String.IsNullOrEmpty(customerId) Then
                    customCustomer = GetItemData("SELECT CASE WHEN MAX(RunningLength) > 300 THEN STRING_AGG(CASE WHEN RunningLength <= 289 THEN Name END, ', ') WITHIN GROUP (ORDER BY Id) + ' and Others' ELSE STRING_AGG(Name, ', ') WITHIN GROUP (ORDER BY Id) END AS Name FROM (SELECT C.Id, C.Name, SUM(LEN(C.Name) + 2) OVER (ORDER BY C.Id) - 2 AS RunningLength FROM Customers C WHERE C.Id IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT('" & customerId & "', ','))) X")
                End If

                Dim pageEvent As New ReportDataOrderEvents() With {
                    .PageTitle = pageTitle, .PageCompany = pageCompany,
                    .PageCustomerName = customCustomer,
                    .PageStartDate = startDate, .PageEndDate = endDate
                }

                writer.PageEvent = pageEvent
                doc.Open()

                Dim table As New PdfPTable(7)
                table.WidthPercentage = 100
                table.SetWidths(New Single() {0.09F, 0.21F, 0.16F, 0.24F, 0.1F, 0.1F, 0.1F})
                table.HeaderRows = 1
                table.SplitLate = False
                table.KeepTogether = False
                table.SpacingBefore = 5
                table.SpacingAfter = 5

                Dim headerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE)
                Dim headerBackground As New BaseColor(36, 52, 71)
                Dim borderColor As New BaseColor(226, 232, 240)

                Dim headers As String() = {"ORDER ID", "CUSTOMER NAME", "ORDER NUMBER", "ORDER NAME", "SUBMITTED", "PRODUCTION", "SHIPMENT"}

                For Each header As String In headers
                    Dim cell As New PdfPCell(New Phrase(header, headerFont))
                    cell.BackgroundColor = headerBackground
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.PaddingTop = 9
                    cell.PaddingBottom = 9
                    cell.PaddingLeft = 5
                    cell.PaddingRight = 5
                    cell.BorderColor = borderColor
                    cell.BorderWidth = 0.5F
                    cell.Border = Rectangle.BOX
                    table.AddCell(cell)
                Next

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
                Dim thisData As DataTable = GetDataTableSP("sp_ReportOrder_OrderHeaders", params)

                Dim bodyFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(51, 65, 85))
                Dim alternateBackground As New BaseColor(248, 250, 252)
                Dim whiteBackground As BaseColor = BaseColor.WHITE

                If thisData.Rows.Count > 0 Then
                    For i As Integer = 0 To thisData.Rows.Count - 1
                        Dim orderId As String = thisData.Rows(i)("OrderId").ToString()
                        Dim customerName As String = thisData.Rows(i)("CustomerName").ToString()
                        Dim orderNumber As String = thisData.Rows(i)("OrderNumber").ToString()
                        Dim orderName As String = thisData.Rows(i)("OrderName").ToString()

                        Dim submitDate As String = String.Empty
                        Dim prodDate As String = String.Empty
                        Dim shipmentDate As String = String.Empty

                        If Not IsDBNull(thisData.Rows(i)("SubmittedDate")) Then
                            submitDate = Convert.ToDateTime(thisData.Rows(i)("SubmittedDate")).ToString("dd MMM yyyy")
                        End If
                        If Not IsDBNull(thisData.Rows(i)("ProductionDate")) Then
                            prodDate = Convert.ToDateTime(thisData.Rows(i)("ProductionDate")).ToString("dd MMM yyyy")
                        End If
                        If Not IsDBNull(thisData.Rows(i)("ShipmentDate")) Then
                            shipmentDate = Convert.ToDateTime(thisData.Rows(i)("ShipmentDate")).ToString("dd MMM yyyy")
                        End If

                        Dim rowBackground As BaseColor = If(i Mod 2 = 0, whiteBackground, alternateBackground)
                        Dim values As String() = {orderId, customerName, orderNumber, orderName, submitDate, prodDate, shipmentDate}
                        For col As Integer = 0 To values.Length - 1
                            Dim cell As New PdfPCell(New Phrase(If(String.IsNullOrWhiteSpace(values(col)), "-", values(col)), bodyFont))
                            cell.BackgroundColor = rowBackground
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE
                            cell.PaddingTop = 7
                            cell.PaddingBottom = 7
                            cell.PaddingLeft = 6
                            cell.PaddingRight = 6
                            cell.BorderColor = borderColor
                            cell.BorderWidth = 0.5F
                            cell.Border = Rectangle.BOX
                            cell.HorizontalAlignment = Element.ALIGN_CENTER

                            table.AddCell(cell)
                        Next
                    Next
                Else
                    Dim emptyCell As New PdfPCell(New Phrase("NO ORDER RECORDS FOUND FOR THE SELECTED PERIOD !", New Font(Font.FontFamily.HELVETICA, 9, Font.ITALIC, New BaseColor(107, 114, 128))))
                    emptyCell.Colspan = 6
                    emptyCell.HorizontalAlignment = Element.ALIGN_CENTER
                    emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE
                    emptyCell.PaddingTop = 18
                    emptyCell.PaddingBottom = 18
                    emptyCell.BackgroundColor = New BaseColor(248, 250, 252)
                    emptyCell.BorderColor = borderColor
                    emptyCell.BorderWidth = 0.5F
                    table.AddCell(emptyCell)
                End If

                doc.Add(table)
                doc.Close()

                Return ms.ToArray()
            End Using
        Catch ex As Exception
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderHeader_Excel(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                    .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                },
                New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
            }
            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderHeaders", params)

            Using package As New ExcelPackage()
                Dim ws = package.Workbook.Worksheets.Add("REPORT - ORDER HEADERS")

                If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                    ws.Cells(1, 1).Value = "NO DATA AVAILABLE"
                    Return package.GetAsByteArray()
                End If

                ' SELECTED COLUMNS ONLY
                Dim selectedColumns As String() = {"OrderId", "CustomerName", "OrderNumber", "OrderName", "SubmittedDate", "ProductionDate", "ShipmentDate"}

                ' VALIDATE COLUMNS
                For Each columnName As String In selectedColumns
                    If Not thisTable.Columns.Contains(columnName) Then
                        Throw New Exception("Column not found: " & columnName)
                    End If
                Next

                Dim columnCount As Integer = selectedColumns.Length

                ' HEADER
                For col As Integer = 0 To columnCount - 1
                    Select Case selectedColumns(col)
                        Case "OrderId"
                            ws.Cells(1, col + 1).Value = "ORDER ID"
                        Case "CustomerName"
                            ws.Cells(1, col + 1).Value = "CUSTOMER NAME"
                        Case "OrderNumber"
                            ws.Cells(1, col + 1).Value = "ORDER NUMBER"
                        Case "OrderName"
                            ws.Cells(1, col + 1).Value = "ORDER NAME"
                        Case "SubmittedDate"
                            ws.Cells(1, col + 1).Value = "SUBMITTED"
                        Case "ProductionDate"
                            ws.Cells(1, col + 1).Value = "PRODUCTION"
                        Case "ShipmentDate"
                            ws.Cells(1, col + 1).Value = "SHIPMENT"
                    End Select
                Next

                ' HEADER STYLE
                Using rng = ws.Cells(1, 1, 1, columnCount)
                    rng.Style.Font.Bold = True
                    rng.Style.Font.Color.SetColor(System.Drawing.Color.White)

                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                    rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(36, 52, 71))

                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    rng.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(220, 226, 232))
                End Using

                ws.Row(1).Height = 25

                ' DATA
                Dim rowIndex As Integer = 2

                For Each dr As DataRow In thisTable.Rows
                    For col As Integer = 0 To columnCount - 1
                        Dim columnName As String = selectedColumns(col)
                        Dim cell = ws.Cells(rowIndex, col + 1)

                        If dr.IsNull(columnName) Then
                            cell.Value = Nothing
                        ElseIf columnName = "SubmittedDate" OrElse columnName = "ProductionDate" OrElse columnName = "ShipmentDate" Then
                            Dim dateValue As DateTime

                            If DateTime.TryParse(Convert.ToString(dr(columnName)), dateValue) Then
                                cell.Value = dateValue
                                cell.Style.Numberformat.Format = "dd MMM yyyy"
                            Else
                                cell.Value = Nothing
                            End If
                        Else
                            cell.Value = dr(columnName)
                        End If

                        ' ALIGNMENT
                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                        ' BORDER
                        cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                        cell.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(226, 232, 240))

                        ' ALTERNATING ROW COLORS
                        If rowIndex Mod 2 = 1 Then
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(245, 247, 250))
                        End If
                    Next
                    rowIndex += 1
                Next

                ' COLUMN WIDTHS
                ws.Column(1).Width = 15
                ws.Column(2).Width = 50
                ws.Column(3).Width = 30
                ws.Column(4).Width = 60
                ws.Column(5).Width = 20
                ws.Column(6).Width = 20
                ws.Column(7).Width = 20

                ' FREEZE HEADER
                ws.View.FreezePanes(2, 1)

                ' FILTER
                ws.Cells(1, 1, Math.Max(1, rowIndex - 1), columnCount).AutoFilter = True

                ' PRINT SETTINGS
                ws.PrinterSettings.Orientation = eOrientation.Landscape
                ws.PrinterSettings.FitToPage = True
                ws.PrinterSettings.FitToWidth = 1
                ws.PrinterSettings.FitToHeight = 0

                Return package.GetAsByteArray()

            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderHeaderExcel Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderHeader_CSV(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                    .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                },
                New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
            }
            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderHeaders", params)

            Dim sb As New StringBuilder()
            sb.AppendLine("ORDER ID,CUSTOMER NAME,ORDER NUMBER,ORDER NAME,SUBMITTED,PRODUCTION,SHIPMENT")

            For Each dr As DataRow In thisTable.Rows
                Dim submitted As String = String.Empty
                If Not IsDBNull(dr("SubmittedDate")) Then
                    submitted = Convert.ToDateTime(dr("SubmittedDate")).ToString("dd MMM yyyy")
                End If

                Dim prod As String = String.Empty
                If Not IsDBNull(dr("ProductionDate")) Then
                    prod = Convert.ToDateTime(dr("ProductionDate")).ToString("dd MMM yyyy")
                End If

                Dim shipment As String = String.Empty
                If Not IsDBNull(dr("ShipmentDate")) Then
                    shipment = Convert.ToDateTime(dr("ShipmentDate")).ToString("dd MMM yyyy")
                End If

                Dim line As String = dr("OrderId").ToString() & "," & EscapeCsv(dr("CustomerName").ToString()) & "," & EscapeCsv(dr("OrderNumber").ToString()) & "," & EscapeCsv(dr("OrderName").ToString()) & "," & submitted & "," & prod & "," & shipment

                sb.AppendLine(line)
            Next

            Return Encoding.UTF8.GetBytes(sb.ToString())
        Catch ex As Exception
            Return New Byte() {}
        End Try
    End Function

    ' END ORDER HEADERS


    ' START ORDER DETAILS

    Public Function OrderDetail_PDF(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date) As Byte()
        Try
            Using ms As New MemoryStream()
                Dim companyName As String = GetItemData("SELECT Alias FROM Companys WHERE Id='" & companyId & "'")
                Dim companyDetailName As String = GetItemData("SELECT Name FROM CompanyDetails WHERE Id='" & companyId & "'")
                Dim pageCompany As String = companyName & " - " & companyDetailName

                Dim pageTitle As String = "REPORT - ORDER DETAILS"
                Dim doc As New Document(PageSize.A4.Rotate(), 25, 25, 125, 85)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

                Dim customCustomer As String = "All Customers"
                If Not String.IsNullOrEmpty(customerId) Then
                    customCustomer = GetItemData("SELECT CASE WHEN MAX(RunningLength) > 300 THEN STRING_AGG(CASE WHEN RunningLength <= 289 THEN Name END, ', ') WITHIN GROUP (ORDER BY Id) + ' and Others' ELSE STRING_AGG(Name, ', ') WITHIN GROUP (ORDER BY Id) END AS Name FROM (SELECT C.Id, C.Name, SUM(LEN(C.Name) + 2) OVER (ORDER BY C.Id) - 2 AS RunningLength FROM Customers C WHERE C.Id IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT('" & customerId & "', ','))) X")
                End If

                Dim pageEvent As New ReportDataOrderEvents() With {
                    .PageTitle = pageTitle, .PageCompany = pageCompany,
                    .PageCustomerName = customCustomer,
                    .PageStartDate = startDate, .PageEndDate = endDate
                }

                writer.PageEvent = pageEvent
                doc.Open()

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", If(String.IsNullOrWhiteSpace(companyId), CType(DBNull.Value, Object), companyId)),
                    New SqlParameter("@CompanyDetailId", If(String.IsNullOrWhiteSpace(companyDetailId), CType(DBNull.Value, Object), companyDetailId)),
                    New SqlParameter("@DesignId", If(String.IsNullOrWhiteSpace(designType), CType(DBNull.Value, Object), designType)),
                    New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                    New SqlParameter("@StartDate", startDate),
                    New SqlParameter("@EndDate", endDate)
                }
                Dim thisData As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails", params)

                If thisData IsNot Nothing AndAlso thisData.Columns.Count > 0 Then
                    Dim identityColumns As New List(Of String) From {"OrderId", "CustomerName", "ProductionDate", "ShipmentDate"}
                    Dim productColumns As New List(Of DataColumn)

                    For Each column As DataColumn In thisData.Columns
                        If Not identityColumns.Contains(column.ColumnName, StringComparer.OrdinalIgnoreCase) Then
                            productColumns.Add(column)
                        End If
                    Next

                    Dim maxProductsPerPage As Integer = 8
                    Dim productGroups As New List(Of List(Of DataColumn))

                    For i As Integer = 0 To productColumns.Count - 1 Step maxProductsPerPage
                        productGroups.Add(productColumns.Skip(i).Take(maxProductsPerPage).ToList())
                    Next

                    If productGroups.Count = 0 Then
                        productGroups.Add(New List(Of DataColumn))
                    End If

                    Dim headerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE)
                    Dim dataFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(45, 55, 72))
                    Dim totalFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(31, 41, 55))

                    For groupIndex As Integer = 0 To productGroups.Count - 1
                        If groupIndex > 0 Then
                            doc.NewPage()
                        End If

                        Dim currentColumns As New List(Of DataColumn)

                        For Each identityName As String In identityColumns
                            If thisData.Columns.Contains(identityName) Then
                                currentColumns.Add(thisData.Columns(identityName))
                            End If
                        Next

                        currentColumns.AddRange(productGroups(groupIndex))

                        Dim columnCount As Integer = currentColumns.Count
                        If columnCount = 0 Then Continue For

                        Dim widths(columnCount - 1) As Single

                        For i As Integer = 0 To columnCount - 1
                            Select Case currentColumns(i).ColumnName.ToUpperInvariant()
                                Case "ORDERID"
                                    widths(i) = 1.0F
                                Case "CUSTOMERNAME"
                                    widths(i) = 2.5F
                                Case "PRODUCTIONDATE"
                                    widths(i) = 1.0F
                                Case "SHIPMENTDATE"
                                    widths(i) = 1.0F
                                Case Else
                                    widths(i) = 0.8F
                            End Select
                        Next

                        Dim table As New PdfPTable(columnCount)
                        table.WidthPercentage = 100
                        table.SetWidths(widths)
                        table.HeaderRows = 1
                        table.SplitLate = False
                        table.KeepTogether = False
                        table.SpacingBefore = 5
                        table.SpacingAfter = 5

                        For Each column As DataColumn In currentColumns
                            Dim columnTitle As String = column.ColumnName

                            Select Case column.ColumnName
                                Case "OrderId"
                                    columnTitle = "Order ID"
                                Case "CustomerName"
                                    columnTitle = "Customer"
                                Case "ProductionDate"
                                    columnTitle = "Production"
                                Case "ShipmentDate"
                                    columnTitle = "Shipment"
                            End Select

                            Dim headerCell As New PdfPCell(New Phrase(columnTitle, headerFont))
                            headerCell.BackgroundColor = New BaseColor(36, 52, 71)
                            headerCell.HorizontalAlignment = Element.ALIGN_CENTER
                            headerCell.VerticalAlignment = Element.ALIGN_MIDDLE
                            headerCell.PaddingTop = 8
                            headerCell.PaddingBottom = 8
                            headerCell.PaddingLeft = 5
                            headerCell.PaddingRight = 5
                            headerCell.BorderColor = New BaseColor(220, 226, 232)
                            headerCell.BorderWidth = 0.5F
                            table.AddCell(headerCell)
                        Next

                        If thisData.Rows.Count > 0 Then
                            Dim rowIndex As Integer = 0

                            For Each row As DataRow In thisData.Rows
                                Dim isTotal As Boolean = thisData.Columns.Contains("OrderId") AndAlso String.Equals(Convert.ToString(row("OrderId")), "TOTAL", StringComparison.OrdinalIgnoreCase)
                                Dim rowBackground As BaseColor

                                If isTotal Then
                                    rowBackground = New BaseColor(219, 234, 254)
                                ElseIf rowIndex Mod 2 = 0 Then
                                    rowBackground = BaseColor.WHITE
                                Else
                                    rowBackground = New BaseColor(245, 247, 250)
                                End If

                                For Each column As DataColumn In currentColumns
                                    Dim cellValue As String = If(row.IsNull(column), String.Empty, Convert.ToString(row(column)))

                                    If (String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(column.ColumnName, "ShipmentDate", StringComparison.OrdinalIgnoreCase)) AndAlso Not row.IsNull(column) Then
                                        Dim dateValue As DateTime

                                        If DateTime.TryParse(Convert.ToString(row(column)), dateValue) Then
                                            cellValue = dateValue.ToString("dd MMM yyyy")
                                        End If
                                    End If

                                    Dim cellFont As Font = If(isTotal, totalFont, dataFont)
                                    Dim dataCell As New PdfPCell(New Phrase(cellValue, cellFont))
                                    dataCell.BackgroundColor = rowBackground
                                    dataCell.VerticalAlignment = Element.ALIGN_MIDDLE
                                    dataCell.PaddingTop = 6
                                    dataCell.PaddingBottom = 6
                                    dataCell.PaddingLeft = 5
                                    dataCell.PaddingRight = 5
                                    dataCell.BorderColor = New BaseColor(226, 232, 240)
                                    dataCell.BorderWidth = 0.5F

                                    dataCell.HorizontalAlignment = Element.ALIGN_CENTER

                                    table.AddCell(dataCell)
                                Next

                                rowIndex += 1
                            Next
                        Else
                            Dim emptyCell As New PdfPCell(New Phrase("NO DATA AVAILABLE", New Font(Font.FontFamily.HELVETICA, 9, Font.ITALIC, New BaseColor(107, 114, 128))))
                            emptyCell.Colspan = columnCount
                            emptyCell.HorizontalAlignment = Element.ALIGN_CENTER
                            emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE
                            emptyCell.Padding = 15
                            emptyCell.BorderColor = New BaseColor(226, 232, 240)
                            table.AddCell(emptyCell)
                        End If

                        doc.Add(table)
                    Next
                Else
                    Dim emptyParagraph As New Paragraph("NO DATA AVAILABLE", New Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC, New BaseColor(107, 114, 128)))
                    emptyParagraph.Alignment = Element.ALIGN_CENTER
                    emptyParagraph.SpacingBefore = 20
                    doc.Add(emptyParagraph)
                End If

                doc.Close()
                Return ms.ToArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailPDF Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderDetail_Excel(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date) As Byte()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial

            Using package As New ExcelPackage()
                Dim ws = package.Workbook.Worksheets.Add("REPORT - ORDER DETAILS")

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", If(String.IsNullOrWhiteSpace(companyId), CType(DBNull.Value, Object), companyId)),
                    New SqlParameter("@CompanyDetailId", If(String.IsNullOrWhiteSpace(companyDetailId), CType(DBNull.Value, Object), companyDetailId)),
                    New SqlParameter("@DesignId", If(String.IsNullOrWhiteSpace(designType), CType(DBNull.Value, Object), designType)),
                    New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                    New SqlParameter("@StartDate", startDate),
                    New SqlParameter("@EndDate", endDate)
                }
                Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails", params)

                If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                    ws.Cells(1, 1).Value = "NO DATA AVAILABLE"
                    Return package.GetAsByteArray()
                End If

                Dim identityColumns As New List(Of String) From {"OrderId", "CustomerName", "ProductionDate", "ShipmentDate"}
                Dim columnCount As Integer = thisTable.Columns.Count

                ' HEADER
                For col As Integer = 0 To columnCount - 1
                    Dim columnName As String = thisTable.Columns(col).ColumnName

                    Select Case columnName
                        Case "OrderId"
                            ws.Cells(1, col + 1).Value = "ORDER ID"
                        Case "CustomerName"
                            ws.Cells(1, col + 1).Value = "CUSTOMER"
                        Case "ProductionDate"
                            ws.Cells(1, col + 1).Value = "PRODUCTION"
                        Case "ShipmentDate"
                            ws.Cells(1, col + 1).Value = "SHIPMENT"
                        Case Else
                            ws.Cells(1, col + 1).Value = columnName.ToUpperInvariant()
                    End Select
                Next

                ' HEADER STYLE
                Using rng = ws.Cells(1, 1, 1, columnCount)
                    rng.Style.Font.Bold = True
                    rng.Style.Font.Color.SetColor(System.Drawing.Color.White)
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                    rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(36, 52, 71))
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center
                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    rng.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(220, 226, 232))
                End Using

                ws.Row(1).Height = 25

                ' DATA
                Dim rowIndex As Integer = 2

                For Each dr As DataRow In thisTable.Rows
                    Dim isTotal As Boolean = thisTable.Columns.Contains("OrderId") AndAlso String.Equals(Convert.ToString(dr("OrderId")), "TOTAL", StringComparison.OrdinalIgnoreCase)
                    For col As Integer = 0 To columnCount - 1
                        Dim column As DataColumn = thisTable.Columns(col)
                        Dim cell = ws.Cells(rowIndex, col + 1)

                        If dr.IsNull(column) Then
                            cell.Value = Nothing
                        ElseIf String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(column.ColumnName, "ShipmentDate", StringComparison.OrdinalIgnoreCase) Then
                            Dim dateValue As DateTime

                            If DateTime.TryParse(Convert.ToString(dr(column)), dateValue) Then
                                cell.Value = dateValue
                                cell.Style.Numberformat.Format = "dd MMM yyyy"
                            Else
                                cell.Value = Nothing
                            End If
                        Else
                            cell.Value = dr(column)
                        End If

                        ' ALIGNMENT
                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                        ' BORDER
                        cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                        cell.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(226, 232, 240))

                        ' ALTERNATING ROW COLORS
                        If isTotal Then
                            cell.Style.Font.Bold = True
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(31, 41, 55))
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(219, 234, 254))
                        ElseIf rowIndex Mod 2 = 1 Then
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(245, 247, 250))
                        End If
                    Next

                    rowIndex += 1
                Next

                ' COLUMN WIDTHS
                For col As Integer = 0 To columnCount - 1
                    Select Case thisTable.Columns(col).ColumnName.ToUpperInvariant()
                        Case "ORDERID"
                            ws.Column(col + 1).Width = 15
                        Case "CUSTOMERNAME"
                            ws.Column(col + 1).Width = 30
                        Case "PRODUCTIONDATE"
                            ws.Column(col + 1).Width = 20
                        Case "SHIPMENTDATE"
                            ws.Column(col + 1).Width = 20
                        Case Else
                            ws.Column(col + 1).Width = Math.Max(12, Math.Min(25, thisTable.Columns(col).ColumnName.Length + 3))
                    End Select
                Next

                ' FREEZE HEADER
                ws.View.FreezePanes(2, 1)

                ' FILTER
                ws.Cells(1, 1, Math.Max(1, rowIndex - 1), columnCount).AutoFilter = True

                ' PRINT SETTINGS
                ws.PrinterSettings.Orientation = eOrientation.Landscape
                ws.PrinterSettings.FitToPage = True
                ws.PrinterSettings.FitToWidth = 1
                ws.PrinterSettings.FitToHeight = 0

                Return package.GetAsByteArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailExcel Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderDetail_CSV(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date) As Byte()
        Try
            Dim sb As New StringBuilder()

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", If(String.IsNullOrWhiteSpace(companyId), CType(DBNull.Value, Object), companyId)),
                New SqlParameter("@CompanyDetailId", If(String.IsNullOrWhiteSpace(companyDetailId), CType(DBNull.Value, Object), companyDetailId)),
                New SqlParameter("@DesignId", If(String.IsNullOrWhiteSpace(designType), CType(DBNull.Value, Object), designType)),
                New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                New SqlParameter("@StartDate", startDate),
                New SqlParameter("@EndDate", endDate)
            }
            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails", params)

            If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                Return Encoding.UTF8.GetBytes("")
            End If

            ' HEADER
            Dim headers As New List(Of String)

            For Each column As DataColumn In thisTable.Columns
                Select Case column.ColumnName
                    Case "OrderId"
                        headers.Add("ORDER ID")
                    Case "CustomerName"
                        headers.Add("CUSTOMER NAME")
                    Case "ProductionDate"
                        headers.Add("PRODUCTION DATE")
                    Case Else
                        headers.Add(column.ColumnName.ToUpperInvariant())
                End Select
            Next

            sb.AppendLine(String.Join(",", headers.Select(Function(h) EscapeCsv(h))))

            ' DATA
            For Each dr As DataRow In thisTable.Rows
                Dim values As New List(Of String)

                For Each column As DataColumn In thisTable.Columns
                    Dim cellValue As String = ""

                    If Not dr.IsNull(column) Then
                        If String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) Then
                            Dim productionDate As DateTime
                            If DateTime.TryParse(Convert.ToString(dr(column)), productionDate) Then
                                cellValue = productionDate.ToString("dd MMM yyyy")
                            Else
                                cellValue = Convert.ToString(dr(column))
                            End If
                        Else
                            cellValue = Convert.ToString(dr(column))
                        End If
                    End If
                    values.Add(EscapeCsv(cellValue))
                Next
                sb.AppendLine(String.Join(",", values))
            Next

            Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailCSV Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    ' END ORDER DETAILS

    ' START ORDER DETAILS CUSTOM

    Public Function OrderDetailCustom_PDF(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date, reportType As String) As Byte()
        Try
            Using ms As New MemoryStream()
                Dim companyName As String = GetItemData("SELECT Alias FROM Companys WHERE Id='" & companyId & "'")
                Dim companyDetailName As String = GetItemData("SELECT Name FROM CompanyDetails WHERE Id='" & companyId & "'")
                Dim pageCompany As String = companyName & " - " & companyDetailName

                Dim pageTitle As String = "REPORT - ORDER DETAIL (CUSTOM)"
                Dim doc As New Document(PageSize.A4.Rotate(), 25, 25, 125, 85)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

                Dim customCustomer As String = "All Customers"
                If Not String.IsNullOrEmpty(customerId) Then
                    customCustomer = GetItemData("SELECT CASE WHEN MAX(RunningLength) > 300 THEN STRING_AGG(CASE WHEN RunningLength <= 289 THEN Name END, ', ') WITHIN GROUP (ORDER BY Id) + ' and Others' ELSE STRING_AGG(Name, ', ') WITHIN GROUP (ORDER BY Id) END AS Name FROM (SELECT C.Id, C.Name, SUM(LEN(C.Name) + 2) OVER (ORDER BY C.Id) - 2 AS RunningLength FROM Customers C WHERE C.Id IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT('" & customerId & "', ','))) X")
                End If

                Dim pageEvent As New ReportDataOrderEvents() With {
                    .PageTitle = pageTitle, .PageCompany = pageCompany,
                    .PageCustomerName = customCustomer,
                    .PageStartDate = startDate, .PageEndDate = endDate
                }

                writer.PageEvent = pageEvent
                doc.Open()

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", companyId),
                    New SqlParameter("@CompanyDetailId", companyDetailId),
                    New SqlParameter("@DesignId", designType),
                    New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                    New SqlParameter("@StartDate", startDate),
                    New SqlParameter("@EndDate", endDate),
                    New SqlParameter("@ReportType", reportType)
                }
                Dim thisData As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails_Custom", params)

                If thisData IsNot Nothing AndAlso thisData.Columns.Count > 0 Then
                    Dim identityColumns As New List(Of String) From {"OrderId", "CustomerName", "ProductionDate", "ShipmentDate"}
                    Dim productColumns As New List(Of DataColumn)

                    For Each column As DataColumn In thisData.Columns
                        If Not identityColumns.Contains(column.ColumnName, StringComparer.OrdinalIgnoreCase) Then
                            productColumns.Add(column)
                        End If
                    Next

                    Dim maxProductsPerPage As Integer = 6
                    Dim productGroups As New List(Of List(Of DataColumn))

                    For i As Integer = 0 To productColumns.Count - 1 Step maxProductsPerPage
                        productGroups.Add(productColumns.Skip(i).Take(maxProductsPerPage).ToList())
                    Next

                    If productGroups.Count = 0 Then
                        productGroups.Add(New List(Of DataColumn))
                    End If

                    Dim headerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE)
                    Dim dataFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(45, 55, 72))
                    Dim totalFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(31, 41, 55))

                    For groupIndex As Integer = 0 To productGroups.Count - 1
                        If groupIndex > 0 Then
                            doc.NewPage()
                        End If

                        Dim currentColumns As New List(Of DataColumn)

                        For Each identityName As String In identityColumns
                            If thisData.Columns.Contains(identityName) Then
                                currentColumns.Add(thisData.Columns(identityName))
                            End If
                        Next

                        currentColumns.AddRange(productGroups(groupIndex))

                        Dim columnCount As Integer = currentColumns.Count
                        If columnCount = 0 Then Continue For

                        Dim widths(columnCount - 1) As Single

                        For i As Integer = 0 To columnCount - 1
                            Select Case currentColumns(i).ColumnName.ToUpperInvariant()
                                Case "ORDERID"
                                    widths(i) = 1.2F
                                Case "CUSTOMERNAME"
                                    widths(i) = 2.5F
                                Case "PRODUCTIONDATE"
                                    widths(i) = 1.0F
                                Case "SHIPMENTDATE"
                                    widths(i) = 1.0F
                                Case Else
                                    widths(i) = 1.1F
                            End Select
                        Next

                        Dim table As New PdfPTable(columnCount)
                        table.WidthPercentage = 100
                        table.SetWidths(widths)
                        table.HeaderRows = 1
                        table.SplitLate = False
                        table.KeepTogether = False
                        table.SpacingBefore = 5
                        table.SpacingAfter = 5

                        For Each column As DataColumn In currentColumns
                            Dim columnTitle As String = column.ColumnName

                            Select Case column.ColumnName
                                Case "OrderId"
                                    columnTitle = "Order ID"
                                Case "CustomerName"
                                    columnTitle = "Customer"
                                Case "ProductionDate"
                                    columnTitle = "Production"
                                Case "ShipmentDate"
                                    columnTitle = "Shipment"
                            End Select

                            Dim headerCell As New PdfPCell(New Phrase(columnTitle, headerFont))
                            headerCell.BackgroundColor = New BaseColor(36, 52, 71)
                            headerCell.HorizontalAlignment = Element.ALIGN_CENTER
                            headerCell.VerticalAlignment = Element.ALIGN_MIDDLE
                            headerCell.PaddingTop = 8
                            headerCell.PaddingBottom = 8
                            headerCell.PaddingLeft = 5
                            headerCell.PaddingRight = 5
                            headerCell.BorderColor = New BaseColor(220, 226, 232)
                            headerCell.BorderWidth = 0.5F
                            table.AddCell(headerCell)
                        Next

                        If thisData.Rows.Count > 0 Then
                            Dim rowIndex As Integer = 0

                            For Each row As DataRow In thisData.Rows
                                Dim isTotal As Boolean = thisData.Columns.Contains("OrderId") AndAlso String.Equals(Convert.ToString(row("OrderId")), "TOTAL", StringComparison.OrdinalIgnoreCase)
                                Dim rowBackground As BaseColor

                                If isTotal Then
                                    rowBackground = New BaseColor(219, 234, 254)
                                ElseIf rowIndex Mod 2 = 0 Then
                                    rowBackground = BaseColor.WHITE
                                Else
                                    rowBackground = New BaseColor(245, 247, 250)
                                End If

                                For Each column As DataColumn In currentColumns
                                    Dim cellValue As String = If(row.IsNull(column), String.Empty, Convert.ToString(row(column)))

                                    If String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) AndAlso Not row.IsNull(column) Then
                                        Dim productionDate As DateTime
                                        If DateTime.TryParse(Convert.ToString(row(column)), productionDate) Then
                                            cellValue = productionDate.ToString("dd MMM yyyy")
                                        End If
                                    End If

                                    If String.Equals(column.ColumnName, "ShipmentDate", StringComparison.OrdinalIgnoreCase) AndAlso Not row.IsNull(column) Then
                                        Dim productionDate As DateTime
                                        If DateTime.TryParse(Convert.ToString(row(column)), productionDate) Then
                                            cellValue = productionDate.ToString("dd MMM yyyy")
                                        End If
                                    End If

                                    Dim cellFont As Font = If(isTotal, totalFont, dataFont)
                                    Dim dataCell As New PdfPCell(New Phrase(cellValue, cellFont))
                                    dataCell.BackgroundColor = rowBackground
                                    dataCell.VerticalAlignment = Element.ALIGN_MIDDLE
                                    dataCell.PaddingTop = 6
                                    dataCell.PaddingBottom = 6
                                    dataCell.PaddingLeft = 5
                                    dataCell.PaddingRight = 5
                                    dataCell.BorderColor = New BaseColor(226, 232, 240)
                                    dataCell.BorderWidth = 0.5F
                                    dataCell.HorizontalAlignment = Element.ALIGN_CENTER

                                    table.AddCell(dataCell)
                                Next

                                rowIndex += 1
                            Next
                        Else
                            Dim emptyCell As New PdfPCell(New Phrase("NO DATA AVAILABLE", New Font(Font.FontFamily.HELVETICA, 9, Font.ITALIC, New BaseColor(107, 114, 128))))
                            emptyCell.Colspan = columnCount
                            emptyCell.HorizontalAlignment = Element.ALIGN_CENTER
                            emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE
                            emptyCell.Padding = 15
                            emptyCell.BorderColor = New BaseColor(226, 232, 240)
                            table.AddCell(emptyCell)
                        End If

                        doc.Add(table)
                    Next
                Else
                    Dim emptyParagraph As New Paragraph("NO DATA AVAILABLE", New Font(Font.FontFamily.HELVETICA, 10, Font.ITALIC, New BaseColor(107, 114, 128)))
                    emptyParagraph.Alignment = Element.ALIGN_CENTER
                    emptyParagraph.SpacingBefore = 20
                    doc.Add(emptyParagraph)
                End If

                doc.Close()
                Return ms.ToArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailPDF Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderDetailCustom_Excel(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date, reportType As String) As Byte()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial

            Using package As New ExcelPackage()
                Dim ws = package.Workbook.Worksheets.Add("ORDER CUSTOM PRODUCT")

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", companyId),
                    New SqlParameter("@CompanyDetailId", companyDetailId),
                    New SqlParameter("@DesignId", designType),
                    New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                    New SqlParameter("@StartDate", startDate),
                    New SqlParameter("@EndDate", endDate),
                    New SqlParameter("@ReportType", reportType)
                }
                Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails_Custom", params)

                If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                    ws.Cells(1, 1).Value = "No data available"
                    Return package.GetAsByteArray()
                End If

                Dim identityColumns As New List(Of String) From {"OrderId", "CustomerName", "ProductionDate", "ShipmentDate"}
                Dim columnCount As Integer = thisTable.Columns.Count

                ' HEADER
                For col As Integer = 0 To columnCount - 1
                    Dim columnName As String = thisTable.Columns(col).ColumnName

                    Select Case columnName
                        Case "OrderId"
                            ws.Cells(1, col + 1).Value = "ORDER ID"
                        Case "CustomerName"
                            ws.Cells(1, col + 1).Value = "CUSTOMER"
                        Case "ProductionDate"
                            ws.Cells(1, col + 1).Value = "PRODUCTION"
                        Case "ShipmentDate"
                            ws.Cells(1, col + 1).Value = "SHIPMENT"
                        Case Else
                            ws.Cells(1, col + 1).Value = columnName.ToUpperInvariant()
                    End Select
                Next

                ' HEADER STYLE
                Using rng = ws.Cells(1, 1, 1, columnCount)
                    rng.Style.Font.Bold = True
                    rng.Style.Font.Color.SetColor(System.Drawing.Color.White)
                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                    rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(36, 52, 71))
                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center
                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    rng.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(220, 226, 232))
                End Using

                ws.Row(1).Height = 25

                ' DATA
                Dim rowIndex As Integer = 2

                For Each dr As DataRow In thisTable.Rows
                    Dim isTotal As Boolean = thisTable.Columns.Contains("OrderId") AndAlso String.Equals(Convert.ToString(dr("OrderId")), "TOTAL", StringComparison.OrdinalIgnoreCase)
                    For col As Integer = 0 To columnCount - 1
                        Dim column As DataColumn = thisTable.Columns(col)
                        Dim cell = ws.Cells(rowIndex, col + 1)

                        If dr.IsNull(column) Then
                            cell.Value = Nothing
                        ElseIf String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) OrElse String.Equals(column.ColumnName, "ShipmentDate", StringComparison.OrdinalIgnoreCase) Then

                            Dim dateValue As DateTime

                            If DateTime.TryParse(Convert.ToString(dr(column)), dateValue) Then
                                cell.Value = dateValue
                                cell.Style.Numberformat.Format = "dd MMM yyyy"
                            Else
                                cell.Value = Nothing
                            End If
                        Else
                            cell.Value = dr(column)
                        End If

                        ' ALIGNMENT
                        cell.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        cell.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                        ' BORDER
                        cell.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                        cell.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(226, 232, 240))

                        ' ALTERNATING ROW COLORS
                        If isTotal Then
                            cell.Style.Font.Bold = True
                            cell.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(31, 41, 55))
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(219, 234, 254))
                        ElseIf rowIndex Mod 2 = 1 Then
                            cell.Style.Fill.PatternType = ExcelFillStyle.Solid
                            cell.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(245, 247, 250))
                        End If
                    Next

                    rowIndex += 1
                Next

                ' COLUMN WIDTHS
                For col As Integer = 0 To columnCount - 1
                    Select Case thisTable.Columns(col).ColumnName.ToUpperInvariant()
                        Case "ORDERID"
                            ws.Column(col + 1).Width = 18
                        Case "CUSTOMERNAME"
                            ws.Column(col + 1).Width = 50
                        Case "PRODUCTIONDATE"
                            ws.Column(col + 1).Width = 15
                        Case "SHIPMENTDATE"
                            ws.Column(col + 1).Width = 20
                        Case Else
                            ws.Column(col + 1).Width = Math.Max(12, Math.Min(25, thisTable.Columns(col).ColumnName.Length + 3))
                    End Select
                Next

                ' FREEZE HEADER
                ws.View.FreezePanes(2, 1)

                ' FILTER
                ws.Cells(1, 1, Math.Max(1, rowIndex - 1), columnCount).AutoFilter = True

                ' PRINT SETTINGS
                ws.PrinterSettings.Orientation = eOrientation.Landscape
                ws.PrinterSettings.FitToPage = True
                ws.PrinterSettings.FitToWidth = 1
                ws.PrinterSettings.FitToHeight = 0

                Return package.GetAsByteArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailExcel Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderDetailCustom_CSV(companyId As String, companyDetailId As String, customerId As String, designType As String, startDate As Date, endDate As Date, reportType As String) As Byte()
        Try
            Dim sb As New StringBuilder()

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", companyId),
                New SqlParameter("@CompanyDetailId", companyDetailId),
                New SqlParameter("@DesignId", designType),
                New SqlParameter("@CustomerId", If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId)),
                New SqlParameter("@StartDate", startDate),
                New SqlParameter("@EndDate", endDate),
                New SqlParameter("@ReportType", reportType)
            }
            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_OrderDetails", params)

            If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                Return Encoding.UTF8.GetBytes("")
            End If

            ' HEADER
            Dim headers As New List(Of String)

            For Each column As DataColumn In thisTable.Columns
                Select Case column.ColumnName
                    Case "OrderId"
                        headers.Add("ORDER ID")
                    Case "CustomerName"
                        headers.Add("CUSTOMER")
                    Case "ProductionDate"
                        headers.Add("PRODUCTION")
                    Case Else
                        headers.Add(column.ColumnName.ToUpperInvariant())
                End Select
            Next

            sb.AppendLine(String.Join(",", headers.Select(Function(h) EscapeCsv(h))))

            ' DATA
            For Each dr As DataRow In thisTable.Rows
                Dim values As New List(Of String)

                For Each column As DataColumn In thisTable.Columns
                    Dim cellValue As String = ""

                    If Not dr.IsNull(column) Then
                        If String.Equals(column.ColumnName, "ProductionDate", StringComparison.OrdinalIgnoreCase) Then
                            Dim productionDate As DateTime
                            If DateTime.TryParse(Convert.ToString(dr(column)), productionDate) Then
                                cellValue = productionDate.ToString("dd MMM yyyy")
                            Else
                                cellValue = Convert.ToString(dr(column))
                            End If
                        Else
                            cellValue = Convert.ToString(dr(column))
                        End If
                    End If

                    values.Add(EscapeCsv(cellValue))
                Next

                sb.AppendLine(String.Join(",", values))
            Next

            Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderDetailCSV Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    ' END ORDER DETAILS CUSTOM

    ' START ORDER DETAIL (FABRIC TYPE)

    Public Function OrderFabric_PDF(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Using ms As New MemoryStream()
                Dim companyName As String = GetItemData("SELECT Alias FROM Companys WHERE Id='" & companyId & "'")
                Dim companyDetailName As String = GetItemData("SELECT Name FROM CompanyDetails WHERE Id='" & companyId & "'")
                Dim pageCompany As String = companyName & " - " & companyDetailName

                Dim pageTitle As String = "REPORT - ORDER FABRIC TYPES"
                Dim doc As New Document(PageSize.A4.Rotate(), 25, 25, 125, 85)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

                Dim customCustomer As String = "All Customers"
                If Not String.IsNullOrEmpty(customerId) Then
                    customCustomer = GetItemData("SELECT CASE WHEN MAX(RunningLength) > 300 THEN STRING_AGG(CASE WHEN RunningLength <= 289 THEN Name END, ', ') WITHIN GROUP (ORDER BY Id) + ' and Others' ELSE STRING_AGG(Name, ', ') WITHIN GROUP (ORDER BY Id) END AS Name FROM (SELECT C.Id, C.Name, SUM(LEN(C.Name) + 2) OVER (ORDER BY C.Id) - 2 AS RunningLength FROM Customers C WHERE C.Id IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT('" & customerId & "', ','))) X")
                End If

                Dim pageEvent As New ReportDataOrderEvents() With {
                    .PageTitle = pageTitle, .PageCompany = pageCompany,
                    .PageCustomerName = customCustomer,
                    .PageStartDate = startDate, .PageEndDate = endDate
                }

                writer.PageEvent = pageEvent
                doc.Open()

                Dim table As New PdfPTable(3)
                table.WidthPercentage = 100
                table.SetWidths(New Single() {0.2F, 0.6F, 0.2F})
                table.HeaderRows = 1
                table.SplitLate = False
                table.KeepTogether = False
                table.SpacingBefore = 5
                table.SpacingAfter = 5

                Dim headerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE)
                Dim headerBackground As New BaseColor(36, 52, 71)
                Dim borderColor As New BaseColor(226, 232, 240)

                Dim headers As String() = {"NO", "FABRIC TYPE", "TOTAL"}

                For Each header As String In headers
                    Dim cell As New PdfPCell(New Phrase(header, headerFont))
                    cell.BackgroundColor = headerBackground
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.PaddingTop = 9
                    cell.PaddingBottom = 9
                    cell.PaddingLeft = 5
                    cell.PaddingRight = 5
                    cell.BorderColor = borderColor
                    cell.BorderWidth = 0.5F
                    cell.Border = Rectangle.BOX
                    table.AddCell(cell)
                Next

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
                Dim thisData As DataTable = GetDataTableSP("sp_ReportOrder_Fabrics", params)

                Dim bodyFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(51, 65, 85))
                Dim alternateBackground As New BaseColor(248, 250, 252)
                Dim whiteBackground As BaseColor = BaseColor.WHITE

                If thisData.Rows.Count > 0 Then
                    For i As Integer = 0 To thisData.Rows.Count - 1
                        Dim fabricType As String = thisData.Rows(i)("Fabric").ToString()
                        Dim fabricTotal As String = thisData.Rows(i)("Total").ToString()

                        Dim isTotal As Boolean = String.Equals(fabricType.Trim(), "TOTAL", StringComparison.OrdinalIgnoreCase)

                        Dim noUrut As String = If(isTotal, "", (i + 1).ToString())

                        Dim rowBackground As BaseColor

                        If isTotal Then
                            rowBackground = New BaseColor(219, 234, 254)
                        Else
                            rowBackground = If(i Mod 2 = 0, whiteBackground, alternateBackground)
                        End If

                        Dim rowFont As Font = If(isTotal, New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(31, 41, 55)), bodyFont)

                        Dim values As String() = {noUrut, fabricType, fabricTotal}

                        For col As Integer = 0 To values.Length - 1
                            Dim cell As New PdfPCell(New Phrase(If(String.IsNullOrWhiteSpace(values(col)), "-", values(col)), rowFont))
                            cell.BackgroundColor = rowBackground
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE
                            cell.PaddingTop = 7
                            cell.PaddingBottom = 7
                            cell.PaddingLeft = 6
                            cell.PaddingRight = 6
                            cell.BorderColor = borderColor
                            cell.BorderWidth = 0.5F
                            cell.Border = Rectangle.BOX
                            cell.HorizontalAlignment = Element.ALIGN_CENTER

                            table.AddCell(cell)
                        Next
                    Next
                Else
                    Dim emptyCell As New PdfPCell(New Phrase("NO ORDER RECORDS FOUND FOR THE SELECTED PERIOD !", New Font(Font.FontFamily.HELVETICA, 9, Font.ITALIC, New BaseColor(107, 114, 128))))
                    emptyCell.Colspan = 6
                    emptyCell.HorizontalAlignment = Element.ALIGN_CENTER
                    emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE
                    emptyCell.PaddingTop = 18
                    emptyCell.PaddingBottom = 18
                    emptyCell.BackgroundColor = New BaseColor(248, 250, 252)
                    emptyCell.BorderColor = borderColor
                    emptyCell.BorderWidth = 0.5F
                    table.AddCell(emptyCell)
                End If

                doc.Add(table)
                doc.Close()

                Return ms.ToArray()
            End Using
        Catch ex As Exception
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderFabric_Excel(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial

            Using package As New ExcelPackage()
                Dim ws = package.Workbook.Worksheets.Add("FABRIC TYPE")

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
                Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_Fabrics", params)

                If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                    ws.Cells(1, 1).Value = "NO DATA AVAILABLE"
                    Return package.GetAsByteArray()
                End If

                ' VALIDATE COLUMNS
                Dim selectedColumns As String() = {"Fabric", "Total"}

                For Each columnName As String In selectedColumns
                    If Not thisTable.Columns.Contains(columnName) Then
                        Throw New Exception("Column not found: " & columnName)
                    End If
                Next

                Dim columnCount As Integer = 3

                ' HEADER
                Dim headers As String() = {"NO", "FABRIC TYPE", "TOTAL"}

                For col As Integer = 0 To columnCount - 1
                    ws.Cells(1, col + 1).Value = headers(col)
                Next

                ' HEADER STYLE
                Using rng = ws.Cells(1, 1, 1, columnCount)
                    rng.Style.Font.Bold = True
                    rng.Style.Font.Size = 10
                    rng.Style.Font.Color.SetColor(System.Drawing.Color.White)

                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                    rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(36, 52, 71))

                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    rng.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(220, 226, 232))
                End Using

                ws.Row(1).Height = 25

                ' DATA
                Dim rowIndex As Integer = 2
                Dim noUrut As Integer = 1

                Dim bodyColor As System.Drawing.Color = System.Drawing.Color.FromArgb(51, 65, 85)
                Dim totalBackground As System.Drawing.Color = System.Drawing.Color.FromArgb(219, 234, 254)
                Dim alternateBackground As System.Drawing.Color = System.Drawing.Color.FromArgb(248, 250, 252)
                Dim borderColor As System.Drawing.Color = System.Drawing.Color.FromArgb(226, 232, 240)

                If thisTable.Rows.Count > 0 Then
                    For Each dr As DataRow In thisTable.Rows
                        Dim fabricType As String = Convert.ToString(dr("Fabric"))
                        Dim fabricTotal As Object = If(dr.IsNull("Total"), Nothing, dr("Total"))

                        Dim isTotal As Boolean = String.Equals(fabricType.Trim(), "TOTAL", StringComparison.OrdinalIgnoreCase)

                        ' NO
                        ws.Cells(rowIndex, 1).Value = If(isTotal, Nothing, CType(noUrut, Object))

                        ' FABRIC TYPE
                        ws.Cells(rowIndex, 2).Value = fabricType

                        ' TOTAL
                        ws.Cells(rowIndex, 3).Value = fabricTotal

                        ' ROW STYLE
                        Using rng = ws.Cells(rowIndex, 1, rowIndex, columnCount)
                            rng.Style.Font.Name = "Arial"
                            rng.Style.Font.Size = 10

                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Bottom.Color.SetColor(borderColor)

                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Left.Color.SetColor(borderColor)

                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Right.Color.SetColor(borderColor)

                            If isTotal Then
                                rng.Style.Font.Bold = True
                                rng.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(31, 41, 55))

                                rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                                rng.Style.Fill.BackgroundColor.SetColor(totalBackground)
                            Else
                                rng.Style.Font.Color.SetColor(bodyColor)

                                If rowIndex Mod 2 = 1 Then
                                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                                    rng.Style.Fill.BackgroundColor.SetColor(alternateBackground)
                                End If
                            End If
                        End Using

                        ws.Row(rowIndex).Height = 22

                        If Not isTotal Then
                            noUrut += 1
                        End If

                        rowIndex += 1
                    Next
                Else
                    ws.Cells(2, 1).Value = "NO ORDER RECORDS FOUND FOR THE SELECTED PERIOD !"

                    Using rng = ws.Cells(2, 1, 2, columnCount)
                        rng.Merge = True
                        rng.Style.Font.Italic = True
                        rng.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(107, 114, 128))
                        rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                        rng.Style.Fill.BackgroundColor.SetColor(alternateBackground)
                    End Using

                    ws.Row(2).Height = 30
                    rowIndex += 1
                End If

                ' COLUMN WIDTHS
                ws.Column(1).Width = 15
                ws.Column(2).Width = 50
                ws.Column(3).Width = 20

                ' FREEZE HEADER
                ws.View.FreezePanes(2, 1)

                ' FILTER
                ws.Cells(1, 1, Math.Max(1, rowIndex - 1), columnCount).AutoFilter = True

                ' PRINT SETTINGS
                ws.PrinterSettings.Orientation = eOrientation.Landscape
                ws.PrinterSettings.FitToPage = True
                ws.PrinterSettings.FitToWidth = 1
                ws.PrinterSettings.FitToHeight = 0

                Return package.GetAsByteArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderFabricExcel Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderFabric_CSV(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Dim sb As New StringBuilder()

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_Fabrics", params)

            If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("")).ToArray()
            End If

            ' VALIDATE COLUMNS
            If Not thisTable.Columns.Contains("Fabric") OrElse Not thisTable.Columns.Contains("Total") Then
                Throw New Exception("Required columns not found in stored procedure result.")
            End If

            ' HEADER
            Dim headers As String() = {"NO", "FABRIC TYPE", "TOTAL"}

            sb.AppendLine(String.Join(",", headers.Select(Function(h) EscapeCsv(h))))

            ' DATA
            Dim noUrut As Integer = 1

            For Each dr As DataRow In thisTable.Rows
                Dim fabricType As String = Convert.ToString(dr("Fabric"))
                Dim fabricTotal As String = If(dr.IsNull("Total"), "", Convert.ToString(dr("Total")))

                Dim isTotal As Boolean = String.Equals(fabricType.Trim(), "TOTAL")
                Dim no As String = If(isTotal, "", noUrut.ToString())
                Dim values As String() = {no, fabricType, fabricTotal}
                sb.AppendLine(String.Join(",", values.Select(Function(v) EscapeCsv(v))))

                If Not isTotal Then
                    noUrut += 1
                End If
            Next
            Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderFabricCSV Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    ' END ORDER DETAIL (FABRIC TYPE)

    Public Function OrderFabricColour_PDF(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Using ms As New MemoryStream()
                Dim companyName As String = GetItemData("SELECT Alias FROM Companys WHERE Id='" & companyId & "'")
                Dim companyDetailName As String = GetItemData("SELECT Name FROM CompanyDetails WHERE Id='" & companyId & "'")
                Dim pageCompany As String = companyName & " - " & companyDetailName

                Dim pageTitle As String = "REPORT - ORDER FABRIC COLOURS"
                Dim doc As New Document(PageSize.A4.Rotate(), 25, 25, 125, 85)
                Dim writer As PdfWriter = PdfWriter.GetInstance(doc, ms)

                Dim customCustomer As String = "All Customers"
                If Not String.IsNullOrEmpty(customerId) Then
                    customCustomer = GetItemData("SELECT CASE WHEN MAX(RunningLength) > 300 THEN STRING_AGG(CASE WHEN RunningLength <= 289 THEN Name END, ', ') WITHIN GROUP (ORDER BY Id) + ' and Others' ELSE STRING_AGG(Name, ', ') WITHIN GROUP (ORDER BY Id) END AS Name FROM (SELECT C.Id, C.Name, SUM(LEN(C.Name) + 2) OVER (ORDER BY C.Id) - 2 AS RunningLength FROM Customers C WHERE C.Id IN (SELECT TRY_CONVERT(INT, value) FROM STRING_SPLIT('" & customerId & "', ','))) X")
                End If

                Dim pageEvent As New ReportDataOrderEvents() With {
                    .PageTitle = pageTitle, .PageCompany = pageCompany,
                    .PageCustomerName = customCustomer,
                    .PageStartDate = startDate, .PageEndDate = endDate
                }

                writer.PageEvent = pageEvent
                doc.Open()

                Dim table As New PdfPTable(3)
                table.WidthPercentage = 100
                table.SetWidths(New Single() {0.2F, 0.6F, 0.2F})
                table.HeaderRows = 1
                table.SplitLate = False
                table.KeepTogether = False
                table.SpacingBefore = 5
                table.SpacingAfter = 5

                Dim headerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, BaseColor.WHITE)
                Dim headerBackground As New BaseColor(36, 52, 71)
                Dim borderColor As New BaseColor(226, 232, 240)

                Dim headers As String() = {"NO", "FABRIC COLOUR", "TOTAL"}

                For Each header As String In headers
                    Dim cell As New PdfPCell(New Phrase(header, headerFont))
                    cell.BackgroundColor = headerBackground
                    cell.HorizontalAlignment = Element.ALIGN_CENTER
                    cell.VerticalAlignment = Element.ALIGN_MIDDLE
                    cell.PaddingTop = 9
                    cell.PaddingBottom = 9
                    cell.PaddingLeft = 5
                    cell.PaddingRight = 5
                    cell.BorderColor = borderColor
                    cell.BorderWidth = 0.5F
                    cell.Border = Rectangle.BOX
                    table.AddCell(cell)
                Next

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
                Dim thisData As DataTable = GetDataTableSP("sp_ReportOrder_FabricColours", params)

                Dim bodyFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(51, 65, 85))
                Dim alternateBackground As New BaseColor(248, 250, 252)
                Dim whiteBackground As BaseColor = BaseColor.WHITE

                If thisData.Rows.Count > 0 Then
                    For i As Integer = 0 To thisData.Rows.Count - 1
                        Dim FabricColoursType As String = thisData.Rows(i)("FabricColour").ToString()
                        Dim FabricColoursTotal As String = thisData.Rows(i)("Total").ToString()

                        Dim isTotal As Boolean = String.Equals(FabricColoursType.Trim(), "TOTAL", StringComparison.OrdinalIgnoreCase)

                        Dim noUrut As String = If(isTotal, "", (i + 1).ToString())

                        Dim rowBackground As BaseColor

                        If isTotal Then
                            rowBackground = New BaseColor(219, 234, 254)
                        Else
                            rowBackground = If(i Mod 2 = 0, whiteBackground, alternateBackground)
                        End If

                        Dim rowFont As Font = If(isTotal, New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(31, 41, 55)), bodyFont)

                        Dim values As String() = {noUrut, FabricColoursType, FabricColoursTotal}

                        For col As Integer = 0 To values.Length - 1
                            Dim cell As New PdfPCell(New Phrase(If(String.IsNullOrWhiteSpace(values(col)), "-", values(col)), rowFont))
                            cell.BackgroundColor = rowBackground
                            cell.VerticalAlignment = Element.ALIGN_MIDDLE
                            cell.PaddingTop = 7
                            cell.PaddingBottom = 7
                            cell.PaddingLeft = 6
                            cell.PaddingRight = 6
                            cell.BorderColor = borderColor
                            cell.BorderWidth = 0.5F
                            cell.Border = Rectangle.BOX
                            cell.HorizontalAlignment = Element.ALIGN_CENTER

                            table.AddCell(cell)
                        Next
                    Next
                Else
                    Dim emptyCell As New PdfPCell(New Phrase("NO ORDER RECORDS FOUND FOR THE SELECTED PERIOD !", New Font(Font.FontFamily.HELVETICA, 9, Font.ITALIC, New BaseColor(107, 114, 128))))
                    emptyCell.Colspan = 6
                    emptyCell.HorizontalAlignment = Element.ALIGN_CENTER
                    emptyCell.VerticalAlignment = Element.ALIGN_MIDDLE
                    emptyCell.PaddingTop = 18
                    emptyCell.PaddingBottom = 18
                    emptyCell.BackgroundColor = New BaseColor(248, 250, 252)
                    emptyCell.BorderColor = borderColor
                    emptyCell.BorderWidth = 0.5F
                    table.AddCell(emptyCell)
                End If

                doc.Add(table)
                doc.Close()

                Return ms.ToArray()
            End Using
        Catch ex As Exception
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderFabricColour_Excel(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial

            Using package As New ExcelPackage()
                Dim ws = package.Workbook.Worksheets.Add("FABRIC COLOUR")

                Dim params As New List(Of SqlParameter) From {
                    New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                    New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                    New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                        .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                    },
                    New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                    New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
                }
                Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_FabricColours", params)

                If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                    ws.Cells(1, 1).Value = "NO DATA AVAILABLE"
                    Return package.GetAsByteArray()
                End If

                ' VALIDATE COLUMNS
                Dim selectedColumns As String() = {"FabricColour", "Total"}

                For Each columnName As String In selectedColumns
                    If Not thisTable.Columns.Contains(columnName) Then
                        Throw New Exception("Column not found: " & columnName)
                    End If
                Next

                Dim columnCount As Integer = 3

                ' HEADER
                Dim headers As String() = {"NO", "FABRIC COLOUR", "TOTAL"}

                For col As Integer = 0 To columnCount - 1
                    ws.Cells(1, col + 1).Value = headers(col)
                Next

                ' HEADER STYLE
                Using rng = ws.Cells(1, 1, 1, columnCount)
                    rng.Style.Font.Bold = True
                    rng.Style.Font.Size = 10
                    rng.Style.Font.Color.SetColor(System.Drawing.Color.White)

                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                    rng.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.FromArgb(36, 52, 71))

                    rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                    rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                    rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                    rng.Style.Border.Bottom.Color.SetColor(System.Drawing.Color.FromArgb(220, 226, 232))
                End Using

                ws.Row(1).Height = 25

                ' DATA
                Dim rowIndex As Integer = 2
                Dim noUrut As Integer = 1

                Dim bodyColor As System.Drawing.Color = System.Drawing.Color.FromArgb(51, 65, 85)
                Dim totalBackground As System.Drawing.Color = System.Drawing.Color.FromArgb(219, 234, 254)
                Dim alternateBackground As System.Drawing.Color = System.Drawing.Color.FromArgb(248, 250, 252)
                Dim borderColor As System.Drawing.Color = System.Drawing.Color.FromArgb(226, 232, 240)

                If thisTable.Rows.Count > 0 Then
                    For Each dr As DataRow In thisTable.Rows
                        Dim fabricColour As String = Convert.ToString(dr("FabricColour"))
                        Dim fabricColourTotal As Object = If(dr.IsNull("Total"), Nothing, dr("Total"))

                        Dim isTotal As Boolean = String.Equals(fabricColour.Trim(), "TOTAL", StringComparison.OrdinalIgnoreCase)

                        ' NO
                        ws.Cells(rowIndex, 1).Value = If(isTotal, Nothing, CType(noUrut, Object))

                        ' FabricColours TYPE
                        ws.Cells(rowIndex, 2).Value = fabricColour

                        ' TOTAL
                        ws.Cells(rowIndex, 3).Value = fabricColourTotal

                        ' ROW STYLE
                        Using rng = ws.Cells(rowIndex, 1, rowIndex, columnCount)
                            rng.Style.Font.Name = "Arial"
                            rng.Style.Font.Size = 10

                            rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                            rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                            rng.Style.Border.Bottom.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Bottom.Color.SetColor(borderColor)

                            rng.Style.Border.Left.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Left.Color.SetColor(borderColor)

                            rng.Style.Border.Right.Style = ExcelBorderStyle.Thin
                            rng.Style.Border.Right.Color.SetColor(borderColor)

                            If isTotal Then
                                rng.Style.Font.Bold = True
                                rng.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(31, 41, 55))

                                rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                                rng.Style.Fill.BackgroundColor.SetColor(totalBackground)
                            Else
                                rng.Style.Font.Color.SetColor(bodyColor)

                                If rowIndex Mod 2 = 1 Then
                                    rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                                    rng.Style.Fill.BackgroundColor.SetColor(alternateBackground)
                                End If
                            End If
                        End Using

                        ws.Row(rowIndex).Height = 22

                        If Not isTotal Then
                            noUrut += 1
                        End If

                        rowIndex += 1
                    Next
                Else
                    ws.Cells(2, 1).Value = "NO ORDER RECORDS FOUND FOR THE SELECTED PERIOD !"

                    Using rng = ws.Cells(2, 1, 2, columnCount)
                        rng.Merge = True
                        rng.Style.Font.Italic = True
                        rng.Style.Font.Color.SetColor(System.Drawing.Color.FromArgb(107, 114, 128))
                        rng.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center
                        rng.Style.VerticalAlignment = ExcelVerticalAlignment.Center

                        rng.Style.Fill.PatternType = ExcelFillStyle.Solid
                        rng.Style.Fill.BackgroundColor.SetColor(alternateBackground)
                    End Using

                    ws.Row(2).Height = 30
                    rowIndex += 1
                End If

                ' COLUMN WIDTHS
                ws.Column(1).Width = 15
                ws.Column(2).Width = 50
                ws.Column(3).Width = 20

                ' FREEZE HEADER
                ws.View.FreezePanes(2, 1)

                ' FILTER
                ws.Cells(1, 1, Math.Max(1, rowIndex - 1), columnCount).AutoFilter = True

                ' PRINT SETTINGS
                ws.PrinterSettings.Orientation = eOrientation.Landscape
                ws.PrinterSettings.FitToPage = True
                ws.PrinterSettings.FitToWidth = 1
                ws.PrinterSettings.FitToHeight = 0

                Return package.GetAsByteArray()
            End Using
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderFabricColoursExcel Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function

    Public Function OrderFabricColour_CSV(companyId As String, companyDetailId As String, customerId As String, startDate As Date, endDate As Date) As Byte()
        Try
            Dim sb As New StringBuilder()

            Dim params As New List(Of SqlParameter) From {
                New SqlParameter("@CompanyId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyId)},
                New SqlParameter("@CompanyDetailId", SqlDbType.Int) With {.Value = Convert.ToInt32(companyDetailId)},
                New SqlParameter("@CustomerId", SqlDbType.VarChar, -1) With {
                    .Value = If(String.IsNullOrWhiteSpace(customerId), CType(DBNull.Value, Object), customerId.Trim())
                },
                New SqlParameter("@StartDate", SqlDbType.Date) With {.Value = startDate.Date},
                New SqlParameter("@EndDate", SqlDbType.Date) With {.Value = endDate.Date}
            }

            Dim thisTable As DataTable = GetDataTableSP("sp_ReportOrder_FabricColours", params)

            If thisTable Is Nothing OrElse thisTable.Columns.Count = 0 Then
                Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes("")).ToArray()
            End If

            ' VALIDATE COLUMNS
            If Not thisTable.Columns.Contains("FabricColour") OrElse Not thisTable.Columns.Contains("Total") Then
                Throw New Exception("Required columns not found in stored procedure result.")
            End If

            ' HEADER
            Dim headers As String() = {"NO", "FABRIC COLOUR", "TOTAL"}

            sb.AppendLine(String.Join(",", headers.Select(Function(h) EscapeCsv(h))))

            ' DATA
            Dim noUrut As Integer = 1

            For Each dr As DataRow In thisTable.Rows
                Dim fabricColour As String = Convert.ToString(dr("FabricColour"))
                Dim fabricColourTotal As String = If(dr.IsNull("Total"), "", Convert.ToString(dr("Total")))

                Dim isTotal As Boolean = String.Equals(fabricColour.Trim(), "TOTAL")
                Dim no As String = If(isTotal, "", noUrut.ToString())
                Dim values As String() = {no, fabricColour, fabricColourTotal}
                sb.AppendLine(String.Join(",", values.Select(Function(v) EscapeCsv(v))))

                If Not isTotal Then
                    noUrut += 1
                End If
            Next
            Return Encoding.UTF8.GetPreamble().Concat(Encoding.UTF8.GetBytes(sb.ToString())).ToArray()
        Catch ex As Exception
            System.Diagnostics.Debug.WriteLine("OrderFabricColoursCSV Error: " & ex.ToString())
            Return New Byte() {}
        End Try
    End Function
End Class

Public Class ReportDataOrderEvents
    Inherits PdfPageEventHelper

    Public PageTitle As String
    Public PageCompany As String
    Public PageCustomerName As String
    Public PageStartDate As Date
    Public PageEndDate As Date

    Public Overrides Sub OnEndPage(writer As PdfWriter, document As Document)
        Dim cb As PdfContentByte = writer.DirectContent

        Dim titleFont As New Font(Font.FontFamily.HELVETICA, 16, Font.BOLD, New BaseColor(36, 52, 71))
        Dim labelFont As New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(107, 114, 128))
        Dim valueFont As New Font(Font.FontFamily.HELVETICA, 9, Font.BOLD, New BaseColor(31, 41, 55))
        Dim smallFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(107, 114, 128))
        Dim footerFont As New Font(Font.FontFamily.HELVETICA, 8, Font.NORMAL, New BaseColor(107, 114, 128))

        Dim leftMargin As Single = document.LeftMargin
        Dim rightMargin As Single = document.PageSize.Width - document.RightMargin
        Dim contentWidth As Single = rightMargin - leftMargin

        ' HEADER TITLE
        Dim titleTable As New PdfPTable(2)
        titleTable.TotalWidth = contentWidth
        titleTable.LockedWidth = True
        titleTable.SetWidths(New Single() {0.68F, 0.32F})

        Dim titleCell As New PdfPCell(New Phrase(If(String.IsNullOrWhiteSpace(PageTitle), "REPORT", PageTitle), titleFont))
        titleCell.Border = Rectangle.NO_BORDER
        titleCell.HorizontalAlignment = Element.ALIGN_LEFT
        titleCell.VerticalAlignment = Element.ALIGN_MIDDLE
        titleCell.PaddingBottom = 5
        titleTable.AddCell(titleCell)

        Dim generatedCell As New PdfPCell(New Phrase("GENERATED ON" & vbLf & DateTime.Now.ToString("dd MMM yyyy HH:mm"), smallFont))
        generatedCell.Border = Rectangle.NO_BORDER
        generatedCell.HorizontalAlignment = Element.ALIGN_RIGHT
        generatedCell.VerticalAlignment = Element.ALIGN_MIDDLE
        generatedCell.PaddingBottom = 5
        titleTable.AddCell(generatedCell)

        titleTable.WriteSelectedRows(0, -1, leftMargin, document.PageSize.Height - 22, cb)

        ' HEADER DIVIDER
        Dim lineY As Single = document.PageSize.Height - 57

        cb.SaveState()
        cb.SetColorStroke(New BaseColor(37, 99, 235))
        cb.SetLineWidth(2.0F)
        cb.MoveTo(leftMargin, lineY)
        cb.LineTo(rightMargin, lineY)
        cb.Stroke()
        cb.RestoreState()

        ' COMPANY, CUSTOMER AND REPORT PERIOD
        Dim infoTable As New PdfPTable(3)
        infoTable.TotalWidth = contentWidth
        infoTable.LockedWidth = True
        infoTable.SetWidths(New Single() {0.2F, 0.6F, 0.2F})

        ' COMPANY
        Dim companyCell As New PdfPCell()
        companyCell.Border = Rectangle.NO_BORDER
        companyCell.HorizontalAlignment = Element.ALIGN_LEFT
        companyCell.VerticalAlignment = Element.ALIGN_TOP
        companyCell.PaddingTop = 9
        companyCell.PaddingBottom = 5
        companyCell.PaddingLeft = 0
        companyCell.PaddingRight = 10
        companyCell.AddElement(New Paragraph("COMPANY", labelFont))
        companyCell.AddElement(New Paragraph(If(String.IsNullOrWhiteSpace(PageCompany), "ALL COMPANIES", PageCompany), valueFont))
        infoTable.AddCell(companyCell)

        ' CUSTOMER NAME
        Dim customerCell As New PdfPCell()
        customerCell.Border = Rectangle.NO_BORDER
        customerCell.HorizontalAlignment = Element.ALIGN_LEFT
        customerCell.VerticalAlignment = Element.ALIGN_TOP
        customerCell.PaddingTop = 9
        customerCell.PaddingBottom = 5
        customerCell.PaddingLeft = 0
        customerCell.PaddingRight = 10
        customerCell.AddElement(New Paragraph("CUSTOMER NAME", labelFont))
        customerCell.AddElement(New Paragraph(If(String.IsNullOrWhiteSpace(PageCustomerName), "ALL CUSTOMERS", PageCustomerName), valueFont))
        infoTable.AddCell(customerCell)

        ' REPORT PERIOD
        Dim periodText As String = PageStartDate.ToString("dd MMM yyyy") & " - " & PageEndDate.ToString("dd MMM yyyy")

        Dim periodCell As New PdfPCell()
        periodCell.Border = Rectangle.NO_BORDER
        periodCell.HorizontalAlignment = Element.ALIGN_LEFT
        periodCell.VerticalAlignment = Element.ALIGN_TOP
        periodCell.PaddingTop = 9
        periodCell.PaddingBottom = 5
        periodCell.PaddingLeft = 0
        periodCell.PaddingRight = 10
        periodCell.AddElement(New Paragraph("REPORT PERIOD", labelFont))
        periodCell.AddElement(New Paragraph(periodText, valueFont))
        infoTable.AddCell(periodCell)

        infoTable.WriteSelectedRows(0, -1, leftMargin, lineY - 3, cb)

        ' FOOTER DIVIDER
        Dim footerLineY As Single = 42

        cb.SaveState()
        cb.SetColorStroke(New BaseColor(226, 232, 240))
        cb.SetLineWidth(0.7F)
        cb.MoveTo(leftMargin, footerLineY)
        cb.LineTo(rightMargin, footerLineY)
        cb.Stroke()
        cb.RestoreState()

        ' FOOTER
        Dim footerTable As New PdfPTable(2)
        footerTable.TotalWidth = contentWidth
        footerTable.LockedWidth = True
        footerTable.SetWidths(New Single() {0.75F, 0.25F})

        Dim leftFooterCell As New PdfPCell(New Phrase("CONFIDENTIAL  |  All information within this report is private and confidential.", footerFont))
        leftFooterCell.Border = Rectangle.NO_BORDER
        leftFooterCell.HorizontalAlignment = Element.ALIGN_LEFT
        leftFooterCell.VerticalAlignment = Element.ALIGN_MIDDLE
        leftFooterCell.PaddingTop = 5
        footerTable.AddCell(leftFooterCell)

        Dim rightFooterCell As New PdfPCell(New Phrase("Page " & writer.PageNumber, New Font(Font.FontFamily.HELVETICA, 8, Font.BOLD, New BaseColor(36, 52, 71))))
        rightFooterCell.Border = Rectangle.NO_BORDER
        rightFooterCell.HorizontalAlignment = Element.ALIGN_RIGHT
        rightFooterCell.VerticalAlignment = Element.ALIGN_MIDDLE
        rightFooterCell.PaddingTop = 5
        footerTable.AddCell(rightFooterCell)

        footerTable.WriteSelectedRows(0, -1, leftMargin, footerLineY - 3, cb)
    End Sub
End Class
