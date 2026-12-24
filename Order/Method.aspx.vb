Imports System.Data
Imports System.Data.SqlClient
Imports System.Web.Services

Partial Class Order_Method
    Inherits Page

    Private Shared ReadOnly myConn As String = ConfigurationManager.ConnectionStrings("DefaultConnection").ConnectionString
    Private Shared ReadOnly orderClass As New OrderClass()

    <WebMethod>
    Public Shared Function GetOrderHeader(headerId As String) As Object
        Try
            If String.IsNullOrWhiteSpace(headerId) Then Return Nothing

            Dim row As DataRow = orderClass.GetDataRow("SELECT OrderId, CustomerId, OrderNumber, OrderName, Status FROM OrderHeaders WHERE Id='" & headerId & "'")
            If row Is Nothing Then Return Nothing

            Dim dataHeader As New Dictionary(Of String, String) From {
                {"OrderId", row("OrderId").ToString()},
                {"CustomerId", row("CustomerId").ToString()},
                {"OrderNumber", row("OrderNumber").ToString()},
                {"OrderName", row("OrderName").ToString()},
                {"OrderStatus", row("Status").ToString()}
            }
            Return dataHeader
        Catch ex As Exception
            Return Nothing
        End Try
    End Function

    <WebMethod()>
    Public Shared Function StringData(type As String, dataId As String) As String
        Dim resultName As String = String.Empty
        Try
            If type = "DesignName" Then resultName = orderClass.GetDesignName(dataId)
            If type = "BlindName" Then resultName = orderClass.GetBlindName(dataId)
            If type = "ProductName" Then resultName = orderClass.GetProductName(dataId)
            If type = "TubeName" Then resultName = orderClass.GetTubeName(dataId)
            If type = "ControlName" Then resultName = orderClass.GetControlName(dataId)
            If type = "ColourName" Then resultName = orderClass.GetColourName(dataId)
            If type = "FabricName" Then resultName = orderClass.GetFabricName(dataId)
            If type = "BottomName" Then resultName = orderClass.GetBottomName(dataId)
            If type = "CompanyName" Then resultName = orderClass.GetCompanyName(dataId)
            If type = "CompanyDetailName" Then resultName = orderClass.GetCompanyDetailName(dataId)
            If type = "ChainLength" Then resultName = orderClass.GetChainLength(dataId)
            If type = "CompanyOrder" Then resultName = orderClass.GetCompanyIdByOrder(dataId)
            If type = "CompanyDetailOrder" Then resultName = orderClass.GetCompanyDetailIdByOrder(dataId)
            If type = "CustomerPriceAccess" Then resultName = orderClass.GetCustomerPriceAccess(dataId)
            If type = "RoleAccess" Then resultName = orderClass.GetUserRoleName(dataId)
            If type = "OrderContext" Then resultName = orderClass.GetOrderContext(dataId)
        Catch ex As Exception
            resultName = String.Empty
        End Try
        Return resultName
    End Function

    <WebMethod()>
    Public Shared Function ListData(data As JSONList) As List(Of Object)
        Dim result As New List(Of Object)

        Dim type As String = data.type
        Dim customtype As String = data.customtype
        Dim designtype As String = data.designtype
        Dim blindtype As String = data.blindtype
        Dim tubetype As String = data.tubetype
        Dim controltype As String = data.controltype
        Dim colourtype As String = data.colourtype
        Dim fabrictype As String = data.fabrictype
        Dim bottomtype As String = data.bottomtype
        Dim chaincolour As String = data.chaincolour
        Dim companyid As String = data.companyid
        Dim companydetailid As String = data.companydetailid
        Dim orderstatus As String = data.orderstatus
        Dim rolename As String = data.rolename
        Dim action As String = data.action

        If type = "BlindType" Then
            Dim param As New List(Of SqlParameter) From {
                New SqlParameter("@Type", type),
                New SqlParameter("@DesignType", designtype),
                New SqlParameter("@CompanyDetail", companydetailid),
                New SqlParameter("@Action", action)
            }
            Dim thisTable As DataTable = orderClass.GetDataTableSP("sp_Blinds_List_Order", param)

            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "BlindTypeCS" Then
            Dim param As New List(Of SqlParameter) From {
                New SqlParameter("@Type", type),
                New SqlParameter("@DesignType", designtype),
                New SqlParameter("@CompanyDetail", companydetailid),
                New SqlParameter("@Action", action)
            }
            Dim thisTable As DataTable = orderClass.GetDataTableSP("sp_Blinds_List_Order", param)

            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "BlindTypeRoller" Then
            Dim param As New List(Of SqlParameter) From {
                New SqlParameter("@Type", type),
                New SqlParameter("@DesignType", designtype),
                New SqlParameter("@CompanyDetail", companydetailid),
                New SqlParameter("@Action", action)
            }
            Dim thisTable As DataTable = orderClass.GetDataTableSP("sp_Blinds_List_Order", param)

            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "BlindTypeSkyline" Then
            Dim param As New List(Of SqlParameter) From {
                New SqlParameter("@Type", type),
                New SqlParameter("@DesignType", designtype),
                New SqlParameter("@CompanyDetail", companydetailid),
                New SqlParameter("@Action", action)
            }
            Dim thisTable As DataTable = orderClass.GetDataTableSP("sp_Blinds_List_Order", param)

            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "BlindTypeEvolve" Then
            Dim param As New List(Of SqlParameter) From {
                New SqlParameter("@Type", type),
                New SqlParameter("@DesignType", designtype),
                New SqlParameter("@CompanyDetail", companydetailid),
                New SqlParameter("@Action", action)
            }
            Dim thisTable As DataTable = orderClass.GetDataTableSP("sp_Blinds_List_Order", param)

            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "TubeType" Then
            Dim thisQuery As String = "SELECT Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') GROUP BY Products.TubeType, ProductTubes.Name ORDER BY ProductTubes.Name ASC"
            If blindtype = "73" OrElse blindtype = "74" OrElse blindtype = "75" OrElse blindtype = "76" Then
                thisQuery = "SELECT Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') GROUP BY Products.TubeType, ProductTubes.Name ORDER BY CASE WHEN ProductTubes.Name = 'Hinged Single' THEN 0 WHEN ProductTubes.Name = 'Hinged Double' THEN 1 WHEN ProductTubes.Name = 'Sliding Single' THEN 2 WHEN ProductTubes.Name = 'Sliding Double' THEN 3 WHEN ProductTubes.Name = 'Sliding Stacker' THEN 4 ELSE 5 END ASC"
            End If
            If action = "view" Then
                thisQuery = "SELECT Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' GROUP BY Products.TubeType, ProductTubes.Name ORDER BY ProductTubes.Name ASC"

                If blindtype = "73" OrElse blindtype = "74" OrElse blindtype = "75" OrElse blindtype = "76" Then
                    thisQuery = "SELECT Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' GROUP BY Products.TubeType, ProductTubes.Name ORDER BY CASE WHEN ProductTubes.Name = 'Hinged Single' THEN 0 WHEN ProductTubes.Name = 'Hinged Double' THEN 1 WHEN ProductTubes.Name = 'Sliding Single' THEN 2 WHEN ProductTubes.Name = 'Sliding Double' THEN 3 WHEN ProductTubes.Name = 'Sliding Stacker' THEN 4 ELSE 5 END ASC"
                End If
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("TextValue").ToString(), .Text = row("TextName").ToString()})
            Next
        End If
        If type = "ControlTypeRoller" Then
            Dim thisQuery As String = "SELECT Products.ControlType AS TextValue, ProductControls.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductControls ON Products.ControlType=ProductControls.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') GROUP BY Products.ControlType, ProductControls.Name ORDER BY ProductControls.Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Products.ControlType AS TextValue, ProductControls.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductControls ON Products.ControlType=ProductControls.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' GROUP BY Products.ControlType, ProductControls.Name ORDER BY ProductControls.Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("TextValue").ToString(), .Text = row("TextName").ToString()})
            Next
        End If
        If type = "TubeTypeRoller" Then
            Dim thisQuery As String = "SELECT ProductTubes.Id, Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.ControlType='" & controltype & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') GROUP BY ProductTubes.Id, Products.TubeType, ProductTubes.Name ORDER BY ProductTubes.Id ASC"
            If action = "view" Then
                thisQuery = "SELECT ProductTubes.Id, Products.TubeType AS TextValue, ProductTubes.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductTubes ON Products.TubeType=ProductTubes.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.ControlType='" & controltype & "' GROUP BY ProductTubes.Id, Products.TubeType, ProductTubes.Name ORDER BY ProductTubes.Id ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("TextValue").ToString(), .Text = row("TextName").ToString()})
            Next
        End If
        If type = "ControlType" Then
            Dim thisQuery As String = "SELECT Products.ControlType AS TextValue, ProductControls.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductControls ON Products.ControlType=ProductControls.Id WHERE Products.BlindId='" & blindtype & "' AND Products.TubeType='" & tubetype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') GROUP BY Products.ControlType, ProductControls.Name ORDER BY ProductControls.Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Products.ControlType AS TextValue, ProductControls.Name AS TextName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductControls ON Products.ControlType=ProductControls.Id WHERE Products.BlindId='" & blindtype & "' AND Products.TubeType='" & tubetype & "' AND companyArray.VALUE='" & companydetailid & "' GROUP BY Products.ControlType, ProductControls.Name ORDER BY ProductControls.Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("TextValue").ToString(), .Text = row("TextName").ToString()})
            Next
        End If
        If type = "ColourType" Then
            Dim thisQuery As String = "SELECT Products.Id, ProductColours.Name AS ColourName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductColours ON Products.ColourType=ProductColours.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.TubeType='" & tubetype & "' AND Products.ControlType='" & controltype & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') ORDER BY ProductColours.Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Products.*, ProductColours.Name AS ColourName FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductColours ON Products.ColourType=ProductColours.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.TubeType='" & tubetype & "' AND Products.ControlType='" & controltype & "' ORDER BY ProductColours.Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("ColourName").ToString()})
            Next
        End If
        If type = "ProductName" Then
            Dim thisQuery As String = "SELECT Products.Id, Products.Name FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductColours ON Products.ColourType=ProductColours.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.TubeType='" & tubetype & "' AND Products.ControlType='" & controltype & "' AND (Products.Status='In Stock' OR Products.Status='Limited Stock') ORDER BY Products.Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Products.Id, Products.Name FROM Products CROSS APPLY STRING_SPLIT(Products.CompanyDetailId, ',') AS companyArray INNER JOIN ProductColours ON Products.ColourType=ProductColours.Id WHERE Products.BlindId='" & blindtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Products.TubeType='" & tubetype & "' AND Products.ControlType='" & controltype & "' ORDER BY Products.Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If

        If type = "Mounting" Then
            Dim thisQuery As String = "SELECT Name FROM Mountings CROSS APPLY STRING_SPLIT(BlindId, ',') AS blindArray WHERE blindArray.VALUE='" & blindtype & "' AND Status='Active' ORDER BY Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Name FROM Mountings CROSS APPLY STRING_SPLIT(BlindId, ',') AS blindArray WHERE blindArray.VALUE='" & blindtype & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Name").ToString(), .Text = row("Name").ToString()})
            Next
        End If

        If type = "FabricType" Then
            Dim thisQuery As String = "SELECT Id, Name FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(TubeId, ',') AS tubeArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND tubeArray.VALUE='" & tubetype & "' AND companyArray.VALUE='" & companydetailid & "' AND Status='Active' ORDER BY Name ASC"
            If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                thisQuery = "SELECT Id, Name FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(TubeId, ',') AS tubeArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND tubeArray.VALUE='" & tubetype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC"
            End If
            If action = "view" Then
                thisQuery = "SELECT Id, Name FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(TubeId, ',') AS tubeArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND tubeArray.VALUE='" & tubetype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "FabricTypeByDesign" Then
            Dim thisQuery As String = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Status='Active' ORDER BY Name ASC"
            If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                thisQuery = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC"
            End If
            If designtype = "3" Then
                thisQuery = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Status='Active' ORDER BY CASE WHEN [Group] LIKE '%Express%' THEN 1 ELSE 2 END, Name ASC"
                If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                    thisQuery = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='Active' OR Status='Inactive') ORDER BY CASE WHEN [Group] LIKE '%Express%' THEN 1 ELSE 2 END, Name ASC"
                End If
                If companydetailid = "5" Or companydetailid = "6" OrElse companydetailid = "8" OrElse companydetailid = "9" Then
                    thisQuery = "SELECT Fabrics.Id, REPLACE(Name, ' (Express)', '') AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Status='Active' ORDER BY CASE WHEN [Group] LIKE '%Express%' THEN 1 ELSE 2 END, Name ASC"
                    If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                        thisQuery = "SELECT Fabrics.Id, REPLACE(Name, ' (Express)', '') AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='Active' OR Status='Inactive') ORDER BY CASE WHEN [Group] LIKE '%Express%' THEN 1 ELSE 2 END, Name ASC"
                    End If
                End If
            End If
            If action = "view" Then
                thisQuery = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY Name ASC"
                If designtype = "3" Then
                    thisQuery = "SELECT Fabrics.Id, Name AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY CASE WHEN [Group]='Group Express' THEN 1 ELSE 2 END, Name ASC"

                    If companydetailid = "5" Or companydetailid = "6" OrElse companydetailid = "8" OrElse companydetailid = "9" Then
                        thisQuery = "SELECT Fabrics.Id, REPLACE(Name, ' (Express)', '') AS FinalName FROM Fabrics CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY CASE WHEN [Group] LIKE '%Express%' THEN 1 ELSE 2 END, Name ASC"
                    End If
                End If
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("FinalName").ToString()})
            Next
        End If
        If type = "FabricColour" Then
            Dim thisQuery As String = "SELECT FabricColours.Id, Colour AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY CASE WHEN Factory='Express' THEN 1 ELSE 2 END, Colour ASC"
            If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                thisQuery = "SELECT FabricColours.Id, Colour AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' AND (Status='In Stock' OR Status='Limited Stock' OR Status='Out of Stock' OR Status='Discontinued') ORDER BY CASE WHEN Factory='Express' THEN 1 ELSE 2 END, Colour ASC"
            End If

            If action = "view" Then
                thisQuery = "SELECT FabricColours.Id, Colour AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' ORDER BY CASE WHEN Factory='Express' THEN 1 ELSE 2 END, Colour ASC"
            End If

            If companydetailid = "5" OrElse companydetailid = "6" OrElse companydetailid = "8" OrElse companydetailid = "9" Then
                thisQuery = "SELECT FabricColours.Id, REPLACE(Colour, '(Express)', '') AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' AND Factory='Express' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY Colour ASC"
                If action = "edit" AndAlso (orderstatus = "In Production" OrElse orderstatus = "On Hold" OrElse orderstatus = "Canceled") Then
                    thisQuery = "SELECT FabricColours.Id, REPLACE(Colour, '(Express)', '') AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' AND Factory='Express' AND (Status='In Stock' OR Status='Limited Stock' OR Status='Out of Stock' OR Status='Discontinued') ORDER BY Colour ASC"
                End If
                If action = "view" Then
                    thisQuery = "SELECT FabricColours.Id, REPLACE(Colour   , '(Express)', '') AS FinalColour FROM FabricColours CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyDetailArray WHERE FabricId='" & fabrictype & "' AND companyDetailArray.VALUE='" & companydetailid & "' AND Factory='Express' ORDER BY Colour ASC"
                End If
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("FinalColour").ToString()})
            Next
        End If

        If type = "BottomType" Then
            Dim thisQuery As String = "SELECT Id, Name FROM Bottoms CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND Status='Active' ORDER BY Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Id, Name FROM Bottoms CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='Active' OR Status='Inactive') ORDER BY Name ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "BottomColour" Then
            Dim thisQuery As String = "SELECT Id, Colour FROM BottomColours WHERE BottomId='" & bottomtype & "' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY Colour ASC"
            If action = "view" Then
                thisQuery = "SELECT * FROM BottomColours WHERE BottomId='" & bottomtype & "' ORDER BY Colour ASC"
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Colour").ToString()})
            Next
        End If

        If type = "ControlColour" Then
            Dim thisQuery As String = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY Name ASC"
            If action = "view" Then
                thisQuery = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY Name ASC"
            End If

            If customtype = "Cassette" Then
                thisQuery = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY Name ASC"
                If action = "view" Then
                    thisQuery = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' ORDER BY Name ASC"
                End If

                If controltype = "1" Then
                    thisQuery = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' AND ChainType='Continuous' AND (Status='In Stock' OR Status='Limited Stock') ORDER BY Name ASC"
                    If action = "view" Then
                        thisQuery = "SELECT Id, Name FROM Chains CROSS APPLY STRING_SPLIT(DesignId, ',') AS designArray CROSS APPLY STRING_SPLIT(ControlTypeId, ',') AS controlArray CROSS APPLY STRING_SPLIT(CompanyDetailId, ',') AS companyArray WHERE designArray.VALUE='" & designtype & "' AND controlArray.VALUE='" & controltype & "' AND companyArray.VALUE='" & companydetailid & "' AND ChainType='Continuous' ORDER BY Name ASC"
                    End If
                End If
            End If

            Dim thisTable As DataTable = orderClass.GetDataTable(thisQuery)
            For Each row As DataRow In thisTable.Rows
                result.Add(New With {.Value = row("Id").ToString(), .Text = row("Name").ToString()})
            Next
        End If
        If type = "ChainStopper" Then
            Dim chainType As String = orderClass.GetItemData("SELECT ChainType FROM Chains WHERE Id='" & chaincolour & "'")
            If chainType = "Continuous" Then
                result.Add(New With {.Value = "With Stopper", .Text = "With Stopper"})
                result.Add(New With {.Value = "No Stopper", .Text = "No Stopper"})
            End If
            If chainType = "Non Continuous" Then
                result.Add(New With {.Value = "With Stopper", .Text = "With Stopper"})
            End If
        End If
        If type = "ChainStopper_Part" Then
            result.Add(New With {.Value = "With Stopper", .Text = "With Stopper"})
            result.Add(New With {.Value = "No Stopper", .Text = "No Stopper"})
            If chaincolour = "Non Continuous" Then
                result.Clear()
                result.Add(New With {.Value = "With Stopper", .Text = "With Stopper"})
            End If
        End If

        If type = "CurtainTrackType" Then
            result.Clear()
            If companydetailid = "2" OrElse companydetailid = "4" Then
                result.Clear()
                result.Add(New With {.Value = "Express Track", .Text = "Express Track"})
                result.Add(New With {.Value = "Styletrack", .Text = "Styletrack"})
                result.Add(New With {.Value = "Commercial", .Text = "Commercial"})

                If customtype = "S-Wave" Then
                    result.Clear()
                    result.Add(New With {.Value = "Express Track", .Text = "Express Track"})
                    result.Add(New With {.Value = "Commercial", .Text = "Commercial"})
                End If
            End If

            If companydetailid = "5" OrElse companydetailid = "6" OrElse companydetailid = "8" Then
                result.Clear()
                result.Add(New With {.Value = "Express Track", .Text = "Express Track"})
            End If
        End If
        If type = "CurtainTrackColour" Then
            If Not String.IsNullOrEmpty(customtype) Then
                result.Add(New With {.Value = "Black", .Text = "Black"})
                result.Add(New With {.Value = "Birch White", .Text = "Birch White"})
                result.Add(New With {.Value = "Matt Satin", .Text = "Matt Satin"})
                result.Add(New With {.Value = "White", .Text = "White"})

                If customtype = "Express Track" Then
                    result.Clear()
                    result.Add(New With {.Value = "Black", .Text = "Black"})
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
            End If
        End If
        If type = "CurtainTrackDraw" Then
            If Not String.IsNullOrEmpty(customtype) Then
                result.Add(New With {.Value = "Flick Stick", .Text = "Flick Stick"})
                result.Add(New With {.Value = "Hand", .Text = "Hand"})

                If customtype = "Express Track" Then
                    result.Clear()
                    result.Add(New With {.Value = "Hand", .Text = "Hand"})
                End If
            End If
        End If

        If type = "PanelPG" Then
            If Not String.IsNullOrEmpty(customtype) Then
                If customtype = "2" Then
                    result.Add(New With {.Value = "2", .Text = "2"})
                End If
                If customtype = "3" Then
                    result.Add(New With {.Value = "3", .Text = "3"})
                    result.Add(New With {.Value = "5", .Text = "5"})
                End If
                If customtype = "4" Then
                    result.Add(New With {.Value = "4", .Text = "4"})
                    result.Add(New With {.Value = "5", .Text = "5"})
                    result.Add(New With {.Value = "6", .Text = "6"})
                    result.Add(New With {.Value = "7", .Text = "7"})
                End If
                If customtype = "5" Then
                    result.Add(New With {.Value = "5", .Text = "5"})
                    result.Add(New With {.Value = "7", .Text = "7"})
                    result.Add(New With {.Value = "8", .Text = "8"})
                    result.Add(New With {.Value = "9", .Text = "9"})
                End If
            End If
        End If
        If type = "LayoutCodePG" Then
            If Not String.IsNullOrEmpty(customtype) Then
                If customtype = "2 - 2" Then
                    result.Add(New With {.Value = "A", .Text = "Layout A"})
                    result.Add(New With {.Value = "B", .Text = "Layout B"})
                End If
                If customtype = "3 - 3" Then
                    result.Add(New With {.Value = "C", .Text = "Layout C"})
                    result.Add(New With {.Value = "D", .Text = "Layout D"})
                End If
                If customtype = "3 - 5" Then
                    result.Add(New With {.Value = "E", .Text = "Layout E"})
                    result.Add(New With {.Value = "F", .Text = "Layout F"})
                End If
                If customtype = "4 - 4" Then
                    result.Add(New With {.Value = "G", .Text = "Layout G"})
                    result.Add(New With {.Value = "H", .Text = "Layout H"})
                End If
                If customtype = "4 - 5" Then
                    result.Add(New With {.Value = "I", .Text = "Layout I"})
                    result.Add(New With {.Value = "J", .Text = "Layout J"})
                End If
                If customtype = "4 - 6" Then
                    result.Add(New With {.Value = "K", .Text = "Layout K"})
                    result.Add(New With {.Value = "L", .Text = "Layout L"})
                End If
                If customtype = "4 - 7" Then
                    result.Add(New With {.Value = "M", .Text = "Layout M"})
                    result.Add(New With {.Value = "N", .Text = "Layout N"})
                End If
                If customtype = "5 - 5" Then
                    result.Add(New With {.Value = "O", .Text = "Layout O"})
                    result.Add(New With {.Value = "P", .Text = "Layout P"})
                End If
                If customtype = "5 - 7" Then
                    result.Add(New With {.Value = "Q", .Text = "Q"})
                    result.Add(New With {.Value = "R", .Text = "R"})
                End If
                If customtype = "5 - 8" Then
                    result.Add(New With {.Value = "S", .Text = "Layout S"})
                    result.Add(New With {.Value = "T", .Text = "Layout T"})
                End If
                If customtype = "5 - 9" Then
                    result.Add(New With {.Value = "U", .Text = "Layout U"})
                    result.Add(New With {.Value = "V", .Text = "Layout V"})
                End If
            End If
        End If

        If type = "ValanceRoman" Then
            Dim controlTypeName As String = orderClass.GetControlType(controltype)
            If Not String.IsNullOrEmpty(controlTypeName) Then
                'result.Add(New With {.Value = "Facade", .Text = "Facade"})
                'result.Add(New With {.Value = "Retrousse", .Text = "Retrousse"})
                'If controlName = "Chain" Then
                '    result.Clear()
                '    result.Add(New With {.Value = "Retrousse", .Text = "Retrousse"})
                'End If

                'result.Add(New With {.Value = "Front", .Text = "Front"})
                'result.Add(New With {.Value = "Back", .Text = "Back"})
                'If controlName = "Chain" Then
                '    result.Clear()
                '    result.Add(New With {.Value = "Back", .Text = "Back"})
                'End If

                If controlTypeName = "Cord" Then
                    result.Add(New With {.Value = "Cover Valance and Cord at Front", .Text = "Cover Valance & Cord at Front"})
                    result.Add(New With {.Value = "No Cover Valance and Cord at Back", .Text = "No Cover Valance & Cord at Back"})
                End If
                If controlTypeName = "Motorised" Then
                    result.Add(New With {.Value = "Cover Valance", .Text = "Cover Valance"})
                    result.Add(New With {.Value = "No Cover Valance", .Text = "No Cover Valance"})
                End If
                If controlTypeName = "Chain" Then
                    result.Clear()
                    result.Add(New With {.Value = "No Cover Valance", .Text = "No Cover Valance"})
                End If
            End If
        End If

        If type = "SubType" Then
            Dim blindname As String = orderClass.GetItemData("SELECT Name FROM Blinds WHERE Id='" & blindtype & "'")

            If blindname = "0.21mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Aluminium"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Aluminium (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Aluminium (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Aluminium (Left-Right)"})
            End If

            If blindname = "Basswood 50mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Basswood 63mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Econo 50mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Econo 63mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Ultraslat 50mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Ultraslat 63mm" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
                result.Add(New With {.Value = "2 on 1 Left-Left", .Text = "2 on 1 Venetian (Left-Left)"})
                result.Add(New With {.Value = "2 on 1 Right-Right", .Text = "2 on 1 Venetian (Right-Right)"})
                result.Add(New With {.Value = "2 on 1 Left-Right", .Text = "2 on 1 Venetian (Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Left-Right", .Text = "3 on 1 Venetian (Left-Left-Right)"})
                result.Add(New With {.Value = "3 on 1 Left-Right-Right", .Text = "3 on 1 Venetian (Left-Right-Right)"})
                'result.Add(New With {.Value = "Valance Only", .Text = "Valance Only"})
            End If

            If blindname = "Econo 50mm (Cordless)" OrElse blindname = "Ultraslat 50mm (Cordless)" Then
                result.Add(New With {.Value = "Single", .Text = "Single Venetian"})
            End If
        End If
        If type = "ValanceType" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Basswood 50mm" OrElse blindName = "Basswood 63mm" Then
                result.Add(New With {.Value = "75mm Valance", .Text = "75mm"})
                result.Add(New With {.Value = "89mm Valance", .Text = "89mm"})
            End If
            If blindName = "Econo 50mm" OrElse blindName = "Econo 63mm" Then
                result.Add(New With {.Value = "76mm Valance", .Text = "76mm"})
            End If
            If blindName = "Ultraslat 50mm" OrElse blindName = "Ultraslat 63mm" Then
                result.Add(New With {.Value = "76mm Valance", .Text = "76mm"})
            End If
            If blindName = "Econo 50mm (Cordless)" OrElse blindName = "Ultraslat 50mm (Cordless)" Then
                result.Add(New With {.Value = "Standard", .Text = "Standard"})
            End If
        End If
        If type = "ValancePosition" Then
            If Not String.IsNullOrEmpty(blindtype) Then
                result.Add(New With {.Value = "Left", .Text = "Left"})
                result.Add(New With {.Value = "Right", .Text = "Right"})
                result.Add(New With {.Value = "Both Sides", .Text = "Both Sides"})
            End If
        End If

        If type = "ValanceType_Part" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Basswood Valance" Then
                result.Add(New With {.Value = "75mm Valance", .Text = "75mm"})
                result.Add(New With {.Value = "89mm Valance", .Text = "89mm"})
            End If
            If blindName = "Econo Valance" OrElse blindName = "Ultraslat Valance" Then
                result.Add(New With {.Value = "76mm Valance", .Text = "76mm"})
            End If
        End If
        If type = "ValancePosition_Part" Then
            If Not String.IsNullOrEmpty(blindtype) Then
                result.Add(New With {.Value = "Left", .Text = "Left"})
                result.Add(New With {.Value = "Right", .Text = "Right"})
                result.Add(New With {.Value = "Both Sides", .Text = "Both Sides"})
            End If
        End If

        ' SKYLINE
        If type = "LayoutCodeSkyline_Express" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" Then
                result.Add(New With {.Value = "L", .Text = "L"})
                result.Add(New With {.Value = "R", .Text = "R"})
                result.Add(New With {.Value = "LR", .Text = "LR"})
                result.Add(New With {.Value = "LD-R", .Text = "LD-R"})
                result.Add(New With {.Value = "L-DR", .Text = "L-DR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "LLLL", .Text = "LLLL"})
                result.Add(New With {.Value = "RRRR", .Text = "RRRR"})
                result.Add(New With {.Value = "LLRRRR", .Text = "LLRRRR"})
                result.Add(New With {.Value = "LLLLRR", .Text = "LLLLRR"})
                result.Add(New With {.Value = "LLLLLL", .Text = "LLLLLL"})
                result.Add(New With {.Value = "RRRRRR", .Text = "RRRRRR"})
                result.Add(New With {.Value = "LLRRRRRR", .Text = "LLRRRRRR"})
                result.Add(New With {.Value = "LLLLRRRR", .Text = "LLLLRRRR"})
                result.Add(New With {.Value = "LLLLLLRR", .Text = "LLLLLLRR"})
                result.Add(New With {.Value = "LLLLLLLL", .Text = "LLLLLLLL"})
                result.Add(New With {.Value = "RRRRRRRR", .Text = "RRRRRRRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "BF", .Text = "BF"})
                result.Add(New With {.Value = "FB", .Text = "FB"})
                result.Add(New With {.Value = "BFB", .Text = "BFB"})
                result.Add(New With {.Value = "FBF", .Text = "FBF"})
                result.Add(New With {.Value = "BFFB", .Text = "BFFB"})
                result.Add(New With {.Value = "FBBF", .Text = "FBBF"})
                result.Add(New With {.Value = "BBFF", .Text = "BBFF"})
                result.Add(New With {.Value = "FFBB", .Text = "FFBB"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Fixed" Then
                result.Add(New With {.Value = "", .Text = ""})
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "FFFFFF", .Text = "FFFFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
        End If
        If type = "FrameTypeSkyline_Express" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" OrElse blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "Beaded L 48mm", .Text = "Beaded L 48mm"})
                result.Add(New With {.Value = "Insert L 50mm", .Text = "Insert L 50mm"})
                result.Add(New With {.Value = "Insert L 63mm", .Text = "Insert L 63mm"})
                If customtype = "Inside" Then
                    result.Add(New With {.Value = "Small Bullnose Z Frame", .Text = "Small Bullnose Z Frame"})
                    result.Add(New With {.Value = "Large Bullnose Z Frame", .Text = "Large Bullnose Z Frame"})
                    result.Add(New With {.Value = "Colonial Z Frame", .Text = "Colonial Z Frame"})
                End If
                result.Add(New With {.Value = "No Frame", .Text = "No Frame"})
            End If

            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
                result.Add(New With {.Value = "160mm", .Text = "160mm"})
            End If

            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
                result.Add(New With {.Value = "160mm", .Text = "160mm"})
                result.Add(New With {.Value = "200mm", .Text = "200mm"})
            End If

            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
            End If

            If blindName = "Fixed" Then
                result.Add(New With {.Value = "U Channel", .Text = "U Channel"})
                result.Add(New With {.Value = "19x19 Light Block", .Text = "19x19 Light Block"})
            End If
        End If
        If type = "LeftFrameSkyline_Express" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "L Strip", .Text = "L Strip"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "RightFrameSkyline_Express" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "L Strip", .Text = "L Strip"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "TopFrameSkyline_Express" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomFrameSkyline_Express" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomTrackSkyline_Express" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Track Bi-fold" OrElse blindName = "Track Sliding" OrElse blindName = "Track Sliding Single Track" Then
                If Not String.IsNullOrEmpty(customtype) Then
                    result.Add(New With {.Value = "M Track", .Text = "M Track"})
                    result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    If customtype = "Yes" Then
                        result.Clear()
                        result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    End If
                End If
            End If
        End If

        If type = "LayoutCodeSkyline_Ocean" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" Then
                result.Add(New With {.Value = "L", .Text = "L"})
                result.Add(New With {.Value = "R", .Text = "R"})
                result.Add(New With {.Value = "LR", .Text = "LR"})
                result.Add(New With {.Value = "LD-R", .Text = "LD-R"})
                result.Add(New With {.Value = "L-DR", .Text = "L-DR"})
                result.Add(New With {.Value = "LTLR", .Text = "LTLR"})
                result.Add(New With {.Value = "LRTR", .Text = "LRTR"})
                result.Add(New With {.Value = "LRTLR", .Text = "LRTLR"})
                result.Add(New With {.Value = "LTLRTR", .Text = "LTLRTR"})
                result.Add(New With {.Value = "LD-RTLD-R", .Text = "LD-RTLD-R"})
                result.Add(New With {.Value = "L-DRTL-DR", .Text = "L-DRTL-DR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "LLLL", .Text = "LLLL"})
                result.Add(New With {.Value = "RRRR", .Text = "RRRR"})
                result.Add(New With {.Value = "LLRRRR", .Text = "LLRRRR"})
                result.Add(New With {.Value = "LLLLRR", .Text = "LLLLRR"})
                result.Add(New With {.Value = "LLLLLL", .Text = "LLLLLL"})
                result.Add(New With {.Value = "RRRRRR", .Text = "RRRRRR"})
                result.Add(New With {.Value = "LLRRRRRR", .Text = "LLRRRRRR"})
                result.Add(New With {.Value = "LLLLRRRR", .Text = "LLLLRRRR"})
                result.Add(New With {.Value = "LLLLLLRR", .Text = "LLLLLLRR"})
                result.Add(New With {.Value = "LLLLLLLL", .Text = "LLLLLLLL"})
                result.Add(New With {.Value = "RRRRRRRR", .Text = "RRRRRRRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "BF", .Text = "BF"})
                result.Add(New With {.Value = "FB", .Text = "FB"})
                result.Add(New With {.Value = "BFB", .Text = "BFB"})
                result.Add(New With {.Value = "FBF", .Text = "FBF"})
                result.Add(New With {.Value = "BFFB", .Text = "BFFB"})
                result.Add(New With {.Value = "FBBF", .Text = "FBBF"})
                result.Add(New With {.Value = "BBFF", .Text = "BBFF"})
                result.Add(New With {.Value = "FFBB", .Text = "FFBB"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
            If blindName = "Fixed" Then
                result.Add(New With {.Value = "", .Text = ""})
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "FFFFFF", .Text = "FFFFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
        End If
        If type = "FrameTypeSkyline_Ocean" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" OrElse blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "Beaded L 48mm", .Text = "Beaded L 48mm"})
                result.Add(New With {.Value = "Insert L 50mm", .Text = "Insert L 50mm"})
                result.Add(New With {.Value = "Insert L 63mm", .Text = "Insert L 63mm"})
                If customtype = "Inside" Then
                    result.Add(New With {.Value = "Small Bullnose Z Frame", .Text = "Small Bullnose Z Frame"})
                    result.Add(New With {.Value = "Large Bullnose Z Frame", .Text = "Large Bullnose Z Frame"})
                    result.Add(New With {.Value = "Colonial Z Frame", .Text = "Colonial Z Frame"})
                End If
                result.Add(New With {.Value = "No Frame", .Text = "No Frame"})
            End If

            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
                result.Add(New With {.Value = "160mm", .Text = "160mm"})
            End If

            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
                result.Add(New With {.Value = "160mm", .Text = "160mm"})
                result.Add(New With {.Value = "200mm", .Text = "200mm"})
            End If

            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "100mm", .Text = "100mm"})
            End If

            If blindName = "Fixed" Then
                result.Add(New With {.Value = "U Channel", .Text = "U Channel"})
                result.Add(New With {.Value = "19x19 Light Block", .Text = "19x19 Light Block"})
            End If
        End If
        If type = "LeftFrameSkyline_Ocean" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "L Strip", .Text = "L Strip"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "RightFrameSkyline_Ocean" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "L Strip", .Text = "L Strip"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "TopFrameSkyline_Ocean" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomFrameSkyline_Ocean" Then
            If customtype = "Beaded L 48mm" OrElse customtype = "Insert L 50mm" OrElse customtype = "Insert L 63mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "100mm" OrElse customtype = "160mm" OrElse customtype = "200mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomTrackSkyline_Ocean" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Track Bi-fold" OrElse blindName = "Track Sliding" OrElse blindName = "Track Sliding Single Track" Then
                If Not String.IsNullOrEmpty(customtype) Then
                    result.Add(New With {.Value = "M Track", .Text = "M Track"})
                    result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    If customtype = "Yes" Then
                        result.Clear()
                        result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    End If
                End If
            End If
        End If
        If type = "PartColour_Skyline" Then
            Dim designName As String = orderClass.GetDesignName(designtype)
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            Dim productName As String = orderClass.GetProductName(colourtype)

            If designName = "Skyline Part Express" Then
                If blindName = "Extrusion" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Fixed Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinged Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Sliding Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinges" Then
                    result.Add(New With {.Value = "Stainless Steel", .Text = "Stainless Steel"})
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Louvres" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    If productName = "Standard Louvre Pin" OrElse productName = "Repair Louvre Pin" Then
                        result.Clear()
                        result.Add(New With {.Value = "White", .Text = "White"})
                    End If
                End If
                If blindName = "Magnets & Strikers" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Misc" Then
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Posts" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
            End If
            If designName = "Skyline Part Ocean" Then
                If blindName = "Extrusion" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Fixed Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinged Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Sliding Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinges" Then
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "White", .Text = "White"})
                    result.Add(New With {.Value = "Stainless Steel", .Text = "Stainless Steel"})
                End If
                If blindName = "Louvres" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    If productName = "Standard Louvre Pin" OrElse productName = "Repair Louvre Pin" Then
                        result.Clear()
                        result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                        result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                        result.Add(New With {.Value = "Off White", .Text = "Off White"})
                        result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    End If
                End If
                If blindName = "Magnets & Strikers" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Misc" Then
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Posts" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
            End If
        End If

        ' EVOLVE
        If type = "LayoutCodeEvolve" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" Then
                result.Add(New With {.Value = "L", .Text = "L"})
                result.Add(New With {.Value = "R", .Text = "R"})
                result.Add(New With {.Value = "LR", .Text = "LR"})
                result.Add(New With {.Value = "LD-R", .Text = "LD-R"})
                result.Add(New With {.Value = "L-DR", .Text = "L-DR"})
                result.Add(New With {.Value = "LTLR", .Text = "LTLR"})
                result.Add(New With {.Value = "LRTR", .Text = "LRTR"})
                result.Add(New With {.Value = "LRTLR", .Text = "LRTLR"})
                result.Add(New With {.Value = "LTLRTR", .Text = "LTLRTR"})
                result.Add(New With {.Value = "LD-RTLD-R", .Text = "LD-RTLD-R"})
                result.Add(New With {.Value = "L-DRTL-DR", .Text = "L-DRTL-DR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If

            If blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If

            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "LL", .Text = "LL"})
                result.Add(New With {.Value = "RR", .Text = "RR"})
                result.Add(New With {.Value = "LLRR", .Text = "LLRR"})
                result.Add(New With {.Value = "LLLL", .Text = "LLLL"})
                result.Add(New With {.Value = "RRRR", .Text = "RRRR"})
                result.Add(New With {.Value = "LLRRRR", .Text = "LLRRRR"})
                result.Add(New With {.Value = "LLLLRR", .Text = "LLLLRR"})
                result.Add(New With {.Value = "LLLLLL", .Text = "LLLLLL"})
                result.Add(New With {.Value = "RRRRRR", .Text = "RRRRRR"})
                result.Add(New With {.Value = "LLRRRRRR", .Text = "LLRRRRRR"})
                result.Add(New With {.Value = "LLLLRRRR", .Text = "LLLLRRRR"})
                result.Add(New With {.Value = "LLLLLLRR", .Text = "LLLLLLRR"})
                result.Add(New With {.Value = "LLLLLLLL", .Text = "LLLLLLLL"})
                result.Add(New With {.Value = "RRRRRRRR", .Text = "RRRRRRRR"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If

            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "BF", .Text = "BF"})
                result.Add(New With {.Value = "FB", .Text = "FB"})
                result.Add(New With {.Value = "BFB", .Text = "BFB"})
                result.Add(New With {.Value = "FBF", .Text = "FBF"})
                result.Add(New With {.Value = "BFFB", .Text = "BFFB"})
                result.Add(New With {.Value = "FBBF", .Text = "FBBF"})
                result.Add(New With {.Value = "BBFF", .Text = "BBFF"})
                result.Add(New With {.Value = "FFBB", .Text = "FFBB"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If

            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If

            If blindName = "Fixed" Then
                result.Add(New With {.Value = "", .Text = ""})
                result.Add(New With {.Value = "F", .Text = "F"})
                result.Add(New With {.Value = "FF", .Text = "FF"})
                result.Add(New With {.Value = "FFF", .Text = "FFF"})
                result.Add(New With {.Value = "FFFF", .Text = "FFFF"})
                result.Add(New With {.Value = "FFFFFF", .Text = "FFFFFF"})
                result.Add(New With {.Value = "Other", .Text = "Other"})
            End If
        End If
        If type = "FrameTypeEvolve" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Hinged" OrElse blindName = "Hinged Bi-fold" Then
                result.Add(New With {.Value = "Beaded L 49mm", .Text = "Beaded L 49mm"})
                result.Add(New With {.Value = "Insert L 49mm", .Text = "Insert L 49mm"})
                If customtype = "Inside" Then
                    result.Add(New With {.Value = "Small Bullnose Z Frame", .Text = "Small Bullnose Z Frame"})
                    result.Add(New With {.Value = "Large Bullnose Z Frame", .Text = "Large Bullnose Z Frame"})
                End If
                result.Add(New With {.Value = "No Frame", .Text = "No Frame"})
            End If

            If blindName = "Track Bi-fold" Then
                result.Add(New With {.Value = "92mm", .Text = "92mm"})
                result.Add(New With {.Value = "152mm", .Text = "152mm"})
                result.Add(New With {.Value = "185mm", .Text = "185mm"})
            End If

            If blindName = "Track Sliding" Then
                result.Add(New With {.Value = "152mm", .Text = "152mm"})
                result.Add(New With {.Value = "185mm", .Text = "185mm"})
            End If

            If blindName = "Track Sliding Single Track" Then
                result.Add(New With {.Value = "92mm", .Text = "92mm"})
                result.Add(New With {.Value = "152mm", .Text = "152mm"})
                result.Add(New With {.Value = "185mm", .Text = "185mm"})
            End If

            If blindName = "Fixed" Then
                result.Add(New With {.Value = "U Channel", .Text = "U Channel"})
                result.Add(New With {.Value = "19x19 Light Block", .Text = "19x19 Light Block"})
            End If
        End If
        If type = "LeftFrameEvolve" Then
            If customtype = "Beaded L 49mm" OrElse customtype = "Insert L 49mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "92mm" OrElse customtype = "152mm" OrElse customtype = "185mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "RightFrameEvolve" Then
            If customtype = "Beaded L 49mm" OrElse customtype = "Insert L 49mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (9.5mm)", .Text = "Sill Plate (9.5mm)"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "92mm" OrElse customtype = "152mm" OrElse customtype = "185mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "TopFrameEvolve" Then
            If customtype = "Beaded L 49mm" OrElse customtype = "Insert L 49mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "Roller Catch Ramp", .Text = "Roller Catch Ramp"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "92mm" OrElse customtype = "152mm" OrElse customtype = "185mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomFrameEvolve" Then
            If customtype = "Beaded L 49mm" OrElse customtype = "Insert L 49mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
            End If
            If customtype = "Small Bullnose Z Frame" OrElse customtype = "Large Bullnose Z Frame" OrElse customtype = "Colonial Z Frame" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "Sill Plate (Bullnose Z)", .Text = "Sill Plate (Bullnose Z)"})
                result.Add(New With {.Value = "Roller Catch Ramp", .Text = "Roller Catch Ramp"})
            End If
            If customtype = "No Frame" Then
                result.Add(New With {.Value = "Light Block", .Text = "Light Block"})
                result.Add(New With {.Value = "L Striker Plate", .Text = "L Striker Plate"})
            End If
            If customtype = "92mm" OrElse customtype = "152mm" OrElse customtype = "185mm" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If

            If customtype = "U Channel" Then
                result.Add(New With {.Value = "Yes", .Text = "Yes"})
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
            If customtype = "19x19 Light Block" Then
                result.Add(New With {.Value = "No", .Text = "No"})
            End If
        End If
        If type = "BottomTrackEvolve" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Track Bi-fold" OrElse blindName = "Track Sliding" OrElse blindName = "Track Sliding Single Track" Then
                If Not String.IsNullOrEmpty(customtype) Then
                    result.Add(New With {.Value = "M Track", .Text = "M Track"})
                    result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    If customtype = "Yes" Then
                        result.Clear()
                        result.Add(New With {.Value = "U Track", .Text = "U Track"})
                    End If
                End If
            End If
        End If
        If type = "PartColour_Evolve" Then
            Dim designName As String = orderClass.GetDesignName(designtype)
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            Dim productName As String = orderClass.GetProductName(colourtype)
            If designName = "Evolve Part Express" Then
                If blindName = "Extrusion" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Fixed Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinged Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Sliding Frame" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinges" Then
                    result.Add(New With {.Value = "Stainless Steel", .Text = "Stainless Steel"})
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Louvres" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    If productName = "Standard Louvre Pin" OrElse productName = "Repair Louvre Pin" Then
                        result.Clear()
                        result.Add(New With {.Value = "White", .Text = "White"})
                    End If
                End If
                If blindName = "Magnets & Strikers" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Misc" Then
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Posts" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
            End If
            If designName = "Evolve Part Ocean" Then
                If blindName = "Extrusion" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Fixed Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinged Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Sliding Frame" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Hinges" Then
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "White", .Text = "White"})
                    result.Add(New With {.Value = "Stainless Steel", .Text = "Stainless Steel"})
                End If
                If blindName = "Louvres" Then
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    If productName = "Standard Louvre Pin" OrElse productName = "Repair Louvre Pin" Then
                        result.Clear()
                        result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                        result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                        result.Add(New With {.Value = "Off White", .Text = "Off White"})
                        result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                    End If
                End If
                If blindName = "Magnets & Strikers" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
                If blindName = "Misc" Then
                    result.Add(New With {.Value = "White", .Text = "White"})
                End If
                If blindName = "Posts" Then
                    result.Add(New With {.Value = "Bright White", .Text = "Bright White"})
                    result.Add(New With {.Value = "Classic White", .Text = "Classic White"})
                    result.Add(New With {.Value = "Off White", .Text = "Off White"})
                    result.Add(New With {.Value = "Snow White", .Text = "Snow White"})
                End If
            End If
        End If

        ' DOOR & WINDOW
        If type = "LayoutCodeDoor" Then
            Dim tubeName As String = orderClass.GetTubeName(tubetype)
            If tubeName = "Hinged Single" Then
                result.Add(New With {.Value = "L", .Text = "L"})
                result.Add(New With {.Value = "R", .Text = "R"})
            End If
            If tubeName = "Hinged Double" Then
                result.Add(New With {.Value = "L-RA", .Text = "L-RA"})
                result.Add(New With {.Value = "AL-R", .Text = "AL-R"})
            End If
            If tubeName = "Sliding Single" Then
                result.Add(New With {.Value = "AL", .Text = "AL"})
                result.Add(New With {.Value = "RA", .Text = "RA"})
            End If
            If tubeName = "Sliding Double" Then
                result.Add(New With {.Value = "RA-L", .Text = "RA-L"})
                result.Add(New With {.Value = "R-AL", .Text = "R-AL"})
            End If
            If tubeName = "Sliding Stacker" Then
                result.Add(New With {.Value = "RRA", .Text = "RRA"})
                result.Add(New With {.Value = "ALL", .Text = "ALL"})
                result.Add(New With {.Value = "FRA", .Text = "FRA"})
                result.Add(New With {.Value = "ALF", .Text = "ALF"})
                result.Add(New With {.Value = "RRRA", .Text = "RRRA"})
                result.Add(New With {.Value = "ALLL", .Text = "ALLL"})
                result.Add(New With {.Value = "FRRA", .Text = "FRRA"})
                result.Add(New With {.Value = "ALLF", .Text = "ALLF"})
                result.Add(New With {.Value = "RRA-LL", .Text = "RRA-LL"})
                result.Add(New With {.Value = "RR-ALL", .Text = "RR-ALL"})
                result.Add(New With {.Value = "FRA-LF", .Text = "FRA-LF"})
                result.Add(New With {.Value = "FR-ALF", .Text = "FR-ALF"})
                result.Add(New With {.Value = "RRRA-LLL", .Text = "RRRA-LLL"})
                result.Add(New With {.Value = "RRR-ALLL", .Text = "RRR-ALLL"})
                result.Add(New With {.Value = "FRRA-LLF", .Text = "FRRA-LLF"})
                result.Add(New With {.Value = "FRR-ALLF", .Text = "FRR-ALLF"})
            End If
        End If
        If type = "MeshDoor" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Safety" Then
                result.Add(New With {.Value = "304 SS Mesh", .Text = "304 SS Mesh"})
            End If
            If blindName = "Diamond Grille" Then
                result.Add(New With {.Value = "Fibreglass Mesh", .Text = "Fibreglass Mesh"})
                result.Add(New With {.Value = "Pawproof", .Text = "Pawproof"})
                result.Add(New With {.Value = "SS Mesh", .Text = "SS Mesh"})
            End If
            If blindName = "Security" Then
                result.Add(New With {.Value = "316 SS Mesh", .Text = "316 SS Mesh"})
            End If
            If blindName = "Flyscreen" Then
                result.Add(New With {.Value = "Fibreglass Mesh", .Text = "Fibreglass Mesh"})
                result.Add(New With {.Value = "Pawproof", .Text = "Pawproof"})
                result.Add(New With {.Value = "SS Mesh", .Text = "SS Mesh"})
            End If
        End If
        If type = "MeshWindow" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Safety" Then
                result.Add(New With {.Value = "304 SS Mesh", .Text = "304 SS Mesh"})
            End If
            If blindName = "Diamond Grille" Then
                result.Add(New With {.Value = "Fibreglass Mesh", .Text = "Fibreglass Mesh"})
                result.Add(New With {.Value = "Pawproof", .Text = "Pawproof"})
                result.Add(New With {.Value = "SS Mesh", .Text = "SS Mesh"})
            End If
            If blindName = "Security" Then
                result.Add(New With {.Value = "316 SS Mesh", .Text = "316 SS Mesh"})
            End If
            If blindName = "Flyscreen" Then
                result.Add(New With {.Value = "Fibreglass Mesh", .Text = "Fibreglass Mesh"})
                result.Add(New With {.Value = "Pawproof", .Text = "Pawproof"})
                'result.Add(New With {.Value = "SS Mesh", .Text = "SS Mesh"})
            End If
        End If
        If type = "FrameColourDoor" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Safety" Then
                'result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
            End If
            If blindName = "Diamond Grille" Then
                'result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
            End If
            If blindName = "Security" Then
                result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                'result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
            End If
            If blindName = "Flyscreen" Then
                'result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
            End If

            If Not String.IsNullOrEmpty(blindName) AndAlso companydetailid = "2" Then
                result.Add(New With {.Value = "Apo Grey (Regular)", .Text = "Apo Grey (Regular)"})
                result.Add(New With {.Value = "Beige (Regular)", .Text = "Beige (Regular)"})
                result.Add(New With {.Value = "Birch White (Regular)", .Text = "Birch White (Regular)"})
                result.Add(New With {.Value = "Black (Regular)", .Text = "Black (Regular)"})
                result.Add(New With {.Value = "Brown (Regular)", .Text = "Brown (Regular)"})
                result.Add(New With {.Value = "Charcoal (Regular)", .Text = "Charcoal (Regular)"})
                result.Add(New With {.Value = "Deep Ocean (Regular)", .Text = "Deep Ocean (Regular)"})
                result.Add(New With {.Value = "Dune (Regular)", .Text = "Dune (Regular)"})
                result.Add(New With {.Value = "Hawthorne Green (Regular)", .Text = "Hawthorne Green (Regular)"})
                result.Add(New With {.Value = "Jasper (Regular)", .Text = "Jasper (Regular)"})
                result.Add(New With {.Value = "Monument (Regular)", .Text = "Monument (Regular)"})
                result.Add(New With {.Value = "Notre Dame (Regular)", .Text = "Notre Dame (Regular)"})
                result.Add(New With {.Value = "Pale Eucalypt (Regular)", .Text = "Pale Eucalypt (Regular)"})
                result.Add(New With {.Value = "Paperbark (Regular)", .Text = "Paperbark (Regular)"})
                result.Add(New With {.Value = "Primrose (Regular)", .Text = "Primrose (Regular)"})
                result.Add(New With {.Value = "Silver (Regular)", .Text = "Silver (Regular)"})
                result.Add(New With {.Value = "Surf Mist (Regular)", .Text = "Surf Mist (Regular)"})
                result.Add(New With {.Value = "White (Regular)", .Text = "White (Regular)"})
                result.Add(New With {.Value = "Woodland Grey (Regular)", .Text = "Woodland Grey (Regular)"})
            End If
        End If
        If type = "FrameColourWindow" Then
            Dim blindName As String = orderClass.GetBlindName(blindtype)
            If blindName = "Safety" Then
                result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                'result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
            End If
            If blindName = "Diamond Grille" Then
                'result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
            End If
            If blindName = "Security" Then
                ' result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                'result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                ' result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                ' result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
                'result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
            End If
            If blindName = "Flyscreen" Then
                result.Add(New With {.Value = "Black (Express)", .Text = "Black (Express)"})
                'result.Add(New With {.Value = "Monument (Express)", .Text = "Monument (Express)"})
                result.Add(New With {.Value = "Primrose (Express)", .Text = "Primrose (Express)"})
                result.Add(New With {.Value = "White Birch (Express)", .Text = "White Birch (Express)"})
                result.Add(New With {.Value = "Pearl White (Express)", .Text = "Pearl White (Express)"})
            End If

            If Not String.IsNullOrEmpty(blindName) AndAlso companydetailid = "2" Then
                result.Add(New With {.Value = "Apo Grey (Regular)", .Text = "Apo Grey (Regular)"})
                result.Add(New With {.Value = "Beige (Regular)", .Text = "Beige (Regular)"})
                result.Add(New With {.Value = "Birch White (Regular)", .Text = "Birch White (Regular)"})
                result.Add(New With {.Value = "Black (Regular)", .Text = "Black (Regular)"})
                result.Add(New With {.Value = "Brown (Regular)", .Text = "Brown (Regular)"})
                result.Add(New With {.Value = "Charcoal (Regular)", .Text = "Charcoal (Regular)"})
                result.Add(New With {.Value = "Deep Ocean (Regular)", .Text = "Deep Ocean (Regular)"})
                result.Add(New With {.Value = "Dune (Regular)", .Text = "Dune (Regular)"})
                result.Add(New With {.Value = "Hawthorne Green (Regular)", .Text = "Hawthorne Green (Regular)"})
                result.Add(New With {.Value = "Jasper (Regular)", .Text = "Jasper (Regular)"})
                result.Add(New With {.Value = "Monument (Regular)", .Text = "Monument (Regular)"})
                result.Add(New With {.Value = "Notre Dame (Regular)", .Text = "Notre Dame (Regular)"})
                result.Add(New With {.Value = "Pale Eucalypt (Regular)", .Text = "Pale Eucalypt (Regular)"})
                result.Add(New With {.Value = "Paperbark (Regular)", .Text = "Paperbark (Regular)"})
                result.Add(New With {.Value = "Primrose (Regular)", .Text = "Primrose (Regular)"})
                result.Add(New With {.Value = "Silver (Regular)", .Text = "Silver (Regular)"})
                result.Add(New With {.Value = "Surf Mist (Regular)", .Text = "Surf Mist (Regular)"})
                result.Add(New With {.Value = "White (Regular)", .Text = "White (Regular)"})
                result.Add(New With {.Value = "Woodland Grey (Regular)", .Text = "Woodland Grey (Regular)"})
            End If
        End If
        If type = "InterlockDoor" Then
            Dim tubeName As String = orderClass.GetTubeName(tubetype)
            result.Add(New With {.Value = "", .Text = ""})
            If tubeName = "Sliding Single" Then
                result.Add(New With {.Value = "HD3 Offset (5mm)", .Text = "HD3 Offset (5mm)"})
                result.Add(New With {.Value = "HD2 Flat (1.5mm)", .Text = "HD2 Flat (1.5mm)"})
                result.Add(New With {.Value = "HD10 Large Offset", .Text = "HD10 Large Offset"})
                result.Add(New With {.Value = "HD9 F Interlock", .Text = "HD9 F Interlock"})
            End If
            If tubeName = "Sliding Double" Then
                result.Add(New With {.Value = "HD9 F Interlock", .Text = "HD9 F Interlock"})
            End If
            If tubeName = "Sliding Stacker" Then
                result.Add(New With {.Value = "HD3 Offset (5 mm) with HD9 F Interlock", .Text = "HD3 Offset (5 mm) with HD9 F Interlock"})
                result.Add(New With {.Value = "HD2 Flat (1.5 mm) with HD9 F Interlock", .Text = "HD2 Flat (1.5 mm) with HD9 F Interlock"})
                result.Add(New With {.Value = "HD10 Large Offset with HD9 F Interlock", .Text = "HD10 Large Offset with HD9 F Interlock"})
            End If
        End If

        Return result
    End Function

    ' PROCESS

    <WebMethod()>
    Public Shared Function AluminiumProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer = 0
        Dim width As Integer = 0 : Dim widthb As Integer = 0
        Dim drop As Integer = 0 : Dim dropb As Integer = 0

        Dim controlpositionb As String = String.Empty
        Dim tilterpositionb As String = String.Empty

        Dim controllengthvalue As Integer = 0 : Dim controllengthvalueb As Integer = 0
        Dim wandlengthvalue As Integer = 0 : Dim wandlengthvalueb As Integer = 0

        Dim cuttopleftwidth As Integer = 0
        Dim cuttopleftheight As Integer = 0
        Dim cuttoprightwidth As Integer = 0
        Dim cuttoprightheight As Integer = 0
        Dim cutbottomleftwidth As Integer = 0
        Dim cutbottomleftheight As Integer = 0
        Dim cutbottomrightwidth As Integer = 0
        Dim cutbottomrightheight As Integer = 0

        Dim cuttopleftwidthb As Integer = 0
        Dim cuttopleftheightb As Integer = 0
        Dim cuttoprightwidthb As Integer = 0
        Dim cuttoprightheightb As Integer = 0
        Dim cutbottomleftwidthb As Integer = 0
        Dim cutbottomleftheightb As Integer = 0
        Dim cutbottomrightwidthb As Integer = 0
        Dim cutbottomrightheightb As Integer = 0

        Dim linearmetre As Decimal = 0D : Dim linearmetreb As Decimal = 0D
        Dim squaremetre As Decimal = 0D : Dim squaremetreb As Decimal = 0D

        Dim markup As Integer = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "ALUMINIUM TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "COLOUR TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.subtype) Then Return "ALUMINIUM SUB TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then
            If data.subtype.Contains("2 on 1") Then Return "FIRST WIDTH IS REQUIRED !"
            Return "WIDTH IS REQUIRED !"
        End If
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then
            If data.subtype.Contains("2 on 1") Then Return "PLEASE CHECK YOUR FIRST WIDTH !"
            Return "PLEASE CHECK YOUR WIDTH !"
        End If
        If data.subtype = "Single" Then
            If width < 200 Then Return "MINIMUM WIDTH IS 200MM !"
        End If
        If data.subtype.Contains("2 on 1") Then
            If width < 300 Then Return "MINIMUM WIDTH IS 300MM FOR 2 ON 1 HEADRAIL !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 3010 Then Return "MAXIMUM WIDTH IS 3010MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then
            If data.subtype.Contains("2 on 1") Then Return "FIRST DROP IS REQUIRED !"
            Return "DROP IS REQUIRED !"
        End If
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then
            If data.subtype.Contains("2 on 1") Then Return "PLEASE CHECK YOUR FIRST DROP !"
            Return "PLEASE CHECK YOUR DROP !"
        End If
        If drop < 250 Then Return "MINIMUM DROP IS 250MM !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop > 3200 Then
                If data.subtype.Contains("2 on 1") Then Return "MAXIMUM FIRST DROP IS 3200MM !"
                Return "MAXIMUM DROP IS 3200MM !"
            End If
        End If
        If data.subtype = "Single" Then
            If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQURIED !"
            If String.IsNullOrEmpty(data.tilterposition) Then Return "TILTER POSITION IS REQURIED !"
            If width < 250 AndAlso (data.controlposition = "Left" OrElse data.controlposition = "Right") Then Return "PLEASE USE N/A CONTROL POSITION !"
            If width < 250 AndAlso (data.tilterposition = "Left" OrElse data.tilterposition = "Right") Then Return "PLEASE USE CENTRE TILTER POSITION !"
            If width > 250 AndAlso width <= 299 AndAlso data.controlposition = data.tilterposition Then Return "PLEASE USE OPPOSITE CONTROL AND TILTER POSITIONS !"
            If width > 300 AndAlso data.controlposition = "N/A" Then Return "PLEASE USE LEFT OR RIGHT CONTROL POSITION !"
            If width > 300 AndAlso data.tilterposition = "N/A" Then Return "PLEASE USE LEFT OR RIGHT TILTER POSITION !"
        End If
        If String.IsNullOrEmpty(data.controllength) Then
            If data.subtype.Contains("2 on 1") Then Return "FIRST CORD LENGTH IS REQUIRED !"
            Return "CORD LENGTH IS REQUIRED !"
        End If
        If data.controllength = "Custom" Then
            If String.IsNullOrEmpty(data.controllengthvalue) Then
                If data.subtype.Contains("2 on 1") Then Return "FIRST CORD LENGTH VALUE IS REQUIRED !"
                Return "CORD LENGTH VALUE IS REQUIRED !"
            End If
            If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then
                If data.subtype.Contains("2 on 1") Then Return "PLEASE CHECK YOUR FIRST CONTROL LENGTH !"
                Return "PLEASE CHECK YOUR CONTROL LENGTH !"
            End If
        End If
        If data.subtype = "Single" OrElse data.subtype = "2 on 1 Left-Left" OrElse data.subtype = "2 on 1 Left-Right" Then
            If String.IsNullOrEmpty(data.wandlength) Then
                If data.subtype.Contains("2 on 1") Then Return "FIRST WAND LENGTH IS REQUIRED !"
                Return "WAND LENGTH IS REQUIRED !"
            End If
            If data.wandlength = "Custom" Then
                If String.IsNullOrEmpty(data.wandlengthvalue) Then
                    If data.subtype.Contains("2 on 1") Then Return "FIRST WAND LENGTH VALUE IS REQUIRED !"
                    Return "WAND LENGTH VALUE IS REQUIRED !"
                End If
                If Not Integer.TryParse(data.wandlengthvalue, wandlengthvalue) OrElse wandlengthvalue <= 0 Then
                    If data.subtype.Contains("2 on 1") Then Return "PLEASE CHECK YOUR FIRST WAND LENGTH !"
                    Return "PLEASE CHECK YOUR WAND LENGTH !"
                End If
            End If
        End If
        If data.cutout = "Yes" Then
            If String.IsNullOrEmpty(data.cuttopleftwidth) AndAlso String.IsNullOrEmpty(data.cuttoprightwidth) AndAlso String.IsNullOrEmpty(data.cutbottomleftwidth) AndAlso String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                Return "CUT OUT VALUE IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.cuttopleftwidth) Then
                If Not Integer.TryParse(data.cuttopleftwidth, cuttopleftwidth) OrElse cuttopleftwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP LEFT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP LEFT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cuttopleftheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP LEFT HEIGHT IS REQURIED !"
                    End If
                    Return "CUT TOP LEFT HEIGHT IS REQURIED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cuttopleftheight) Then
                If Not Integer.TryParse(data.cuttopleftheight, cuttopleftheight) OrElse cuttopleftheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP LEFT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP LEFT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cuttopleftwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP LEFT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT TOP LEFT WIDTH IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cuttoprightwidth) Then
                If Not Integer.TryParse(data.cuttoprightwidth, cuttoprightwidth) OrElse cuttoprightwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP RIGHT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP RIGHT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cuttoprightheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP RIGHT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT TOP RIGHT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cuttoprightheight) Then
                If Not Integer.TryParse(data.cuttoprightheight, cuttoprightheight) OrElse cuttoprightheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP RIGHT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP RIGHT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cuttoprightwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP RIGHT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT TOP RIGHT WIDTH IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomleftwidth) Then
                If Not Integer.TryParse(data.cutbottomleftwidth, cutbottomleftwidth) OrElse cutbottomleftwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM LEFT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM LEFT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cutbottomleftheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomleftheight) Then
                If Not Integer.TryParse(data.cutbottomleftheight, cutbottomleftheight) OrElse cutbottomleftheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM LEFT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM LEFT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cutbottomleftwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                If Not Integer.TryParse(data.cutbottomrightwidth, cutbottomrightwidth) OrElse cutbottomrightwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM RIGHT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM RIGHT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cutbottomrightheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM RIGHT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM RIGHT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomrightheight) Then
                If Not Integer.TryParse(data.cutbottomrightheight, cutbottomrightheight) OrElse cutbottomrightheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM RIGHT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM RIGHT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM RIGHT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM RIGHT WIDTH IS REQUIRED !"
                End If
            End If
        End If
        If data.subtype.Contains("2 on 1") Then
            If String.IsNullOrEmpty(data.widthb) Then Return "SECOND WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR SECOND WIDTH !"
            If widthb < 300 Then Return "MINIMUM WIDTH FOR SECOND BLIND IS 300MM !"
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If widthb > 3010 Then Return "MAXIMUM WIDTH FOR SECOND BLIND IS 3010MM !"
                If width + widthb >= 3010 Then Return "MAXIMUM TOTAL WIDTH IS 3010MM !"
            End If
            If String.IsNullOrEmpty(data.dropb) Then Return "SECOND DROP IS REQUIRED !"
            If Not Integer.TryParse(data.dropb, dropb) OrElse dropb <= 0 Then
                Return "PLEASE CHECK YOUR SECOND DROP !"
            End If
            If dropb < 250 Then Return "MINIMUM SECOND DROP IS 250MM !"
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If drop > 3200 Then Return "MAXIMUM SECOND DROP IS 3200MM !"
            End If
            If String.IsNullOrEmpty(data.controllengthb) Then Return "SECOND CORD LENGTH IS REQUIRED !"
            If data.controllengthb = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalueb) Then Return "SECOND CORD LENGTH VALUE IS REQUIRED !"
                If Not String.IsNullOrEmpty(data.controllengthvalueb) Then
                    If Not Integer.TryParse(data.controllengthvalueb, controllengthvalueb) OrElse controllengthvalueb <= 0 Then Return "PLEASE CHECK YOUR SECOND CORD LENGTH !"
                End If
            End If
            If data.subtype = "2 on 1 Right-Right" OrElse data.subtype = "2 on 1 Left-Right" Then
                If String.IsNullOrEmpty(data.wandlengthb) Then Return "SECOND WAND LENGTH IS REQUIRED !"
                If data.wandlengthb = "Custom" Then
                    If String.IsNullOrEmpty(data.wandlengthvalueb) Then Return "SECOND WAND LENGTH VALUE IS REQUIRED !"
                    If Not String.IsNullOrEmpty(data.wandlengthvalueb) Then
                        If Not Integer.TryParse(data.wandlengthvalueb, wandlengthvalueb) OrElse controllengthvalueb <= 0 Then Return "PLEASE CHECK YOUR SECOND WAND LENGTH !"
                    End If
                End If
            End If
            If data.cutoutb = "Yes" Then
                If String.IsNullOrEmpty(data.cuttopleftwidthb) AndAlso String.IsNullOrEmpty(data.cuttoprightwidthb) AndAlso String.IsNullOrEmpty(data.cutbottomleftwidthb) AndAlso String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                    Return "SECOND CUT OUT VALUE IS REQUIRED !"
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftwidthb) Then
                    If Not Integer.TryParse(data.cuttopleftwidthb, cuttopleftwidthb) OrElse cuttopleftwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftheightb) Then
                        Return "SECOND CUT TOP LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftheightb) Then
                    If Not Integer.TryParse(data.cuttopleftheightb, cuttopleftheightb) OrElse cuttopleftheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftwidthb) Then
                        Return "SECOND CUT TOP LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightwidthb) Then
                    If Not Integer.TryParse(data.cuttoprightwidthb, cuttoprightwidthb) OrElse cuttoprightwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightheightb) Then
                        Return "SECOND CUT TOP RIGHT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightheightb) Then
                    If Not Integer.TryParse(data.cuttoprightheightb, cuttoprightheightb) OrElse cuttoprightheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightwidthb) Then
                        Return "SECOND CUT TOP RIGHT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftwidthb) Then
                    If Not Integer.TryParse(data.cutbottomleftwidthb, cutbottomleftwidthb) OrElse cutbottomleftwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftheightb) Then
                        Return "SECOND CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftheightb) Then
                    If Not Integer.TryParse(data.cutbottomleftheightb, cutbottomleftheightb) OrElse cutbottomleftheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftwidthb) Then
                        Return "SECOND CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                    If Not Integer.TryParse(data.cutbottomrightwidthb, cutbottomrightwidthb) OrElse cutbottomrightwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightheightb) Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT HEIGHT !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightheightb) Then
                    If Not Integer.TryParse(data.cutbottomrightheightb, cutbottomrightheightb) OrElse cutbottomrightheight < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT WIDTH !"
                    End If
                End If
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP ORDER !"
        End If

        linearmetre = width / 1000D
        squaremetre = width * drop / 1000000D

        If data.subtype = "Single" Then
            widthb = 0 : dropb = 0
            data.controllengthb = String.Empty : data.wandlengthb = String.Empty
            controllengthvalueb = 0 : wandlengthvalueb = 0
            data.cutoutb = String.Empty
        End If
        If data.subtype = "2 on 1 Left-Left" Then
            data.controlposition = "Left" : data.tilterposition = "Left"
            controlpositionb = "Left" : tilterpositionb = String.Empty
            data.wandlengthb = String.Empty : wandlengthvalueb = 0

            linearmetreb = widthb / 1000D
            squaremetreb = widthb * dropb / 1000000D

            totalitems = 2
        End If
        If data.subtype = "2 on 1 Right-Right" Then
            data.controlposition = "Right" : data.tilterposition = String.Empty
            controlpositionb = "Right" : tilterpositionb = "Right"
            data.wandlength = String.Empty : wandlengthvalue = 0

            linearmetreb = widthb / 1000D
            squaremetreb = widthb * dropb / 1000000D

            totalitems = 2
        End If
        If data.subtype = "2 on 1 Left-Right" Then
            data.controlposition = "Left" : data.tilterposition = "Left"
            controlpositionb = "Right" : tilterpositionb = "Right"

            linearmetreb = widthb / 1000D
            squaremetreb = widthb * dropb / 1000000D

            totalitems = 2
        End If

        ' CUT OUT
        If String.IsNullOrEmpty(data.cutout) Then
            cuttopleftwidth = 0
            cuttopleftheight = 0
            cuttoprightwidth = 0
            cuttoprightheight = 0
            cutbottomleftwidth = 0
            cutbottomleftheight = 0
            cutbottomrightwidth = 0
            cutbottomrightheight = 0
        End If
        If String.IsNullOrEmpty(data.cutoutb) Then
            cuttopleftwidthb = 0
            cuttopleftheightb = 0
            cuttoprightwidthb = 0
            cuttoprightheightb = 0
            cutbottomleftwidthb = 0
            cutbottomleftheightb = 0
            cutbottomrightwidthb = 0
            cutbottomrightheightb = 0
        End If

        ' CONTROL LENGTH
        If data.controllength = "Standard" Then
            controllengthvalue = Math.Ceiling(drop * 2 / 3)
            If controllengthvalue < 450 Then controllengthvalue = 450
        End If
        If data.controllengthb = "Standard" Then
            controllengthvalueb = Math.Ceiling(dropb * 2 / 3)
            If controllengthvalueb < 450 Then controllengthvalueb = 450
        End If

        ' WAND LENGTH
        If data.wandlength = "Standard" Then
            wandlengthvalue = Math.Ceiling(drop * 2 / 3)
            If wandlengthvalue < 450 Then wandlengthvalue = 450
        End If
        If data.wandlengthb = "Standard" Then
            wandlengthvalueb = Math.Ceiling(dropb * 2 / 3)
            If wandlengthvalueb < 450 Then wandlengthvalueb = 450
        End If

        Dim productgroupname As String = String.Format("{0} - {1}", designname, blindname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(productgroupname, data.designid, pricegroupid)
        Dim priceproductgroupb As String = String.Empty
        If data.subtype.Contains("2 on 1") Then priceproductgroupb = priceproductgroup

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Aluminium", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@SubType", data.subtype)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@WandLength", data.wandlength)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                        thisCmd.Parameters.AddWithValue("@ControlPositionB", controlpositionb)
                        thisCmd.Parameters.AddWithValue("@TilterPositionB", tilterpositionb)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@DropB", dropb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthvalueb)
                        thisCmd.Parameters.AddWithValue("@WandLengthB", data.wandlengthb)
                        thisCmd.Parameters.AddWithValue("@WandLengthValueB", wandlengthvalueb)
                        thisCmd.Parameters.AddWithValue("@CutOut", data.cutout)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftWidth", cuttopleftwidth)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftHeight", cuttopleftheight)
                        thisCmd.Parameters.AddWithValue("@CutTopRightWidth", cuttoprightwidth)
                        thisCmd.Parameters.AddWithValue("@CutTopRightHeight", cuttoprightheight)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftWidth", cutbottomleftwidth)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftHeight", cutbottomleftheight)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightWidth", cutbottomrightwidth)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightHeight", cutbottomrightheight)
                        thisCmd.Parameters.AddWithValue("@CutOutB", data.cutoutb)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftWidthB", cuttopleftwidthb)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftHeightB", cuttopleftheightb)
                        thisCmd.Parameters.AddWithValue("@CutTopRightWidthB", cuttoprightwidthb)
                        thisCmd.Parameters.AddWithValue("@CutTopRightHeightB", cuttoprightheightb)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthB", cutbottomleftwidthb)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightB", cutbottomleftheightb)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightWidthB", cutbottomrightwidthb)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightHeightB", cutbottomrightheightb)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Aluminium", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@SubType", data.subtype)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@WandLength", data.wandlength)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                    thisCmd.Parameters.AddWithValue("@ControlPositionB", controlpositionb)
                    thisCmd.Parameters.AddWithValue("@TilterPositionB", tilterpositionb)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@DropB", dropb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthvalueb)
                    thisCmd.Parameters.AddWithValue("@WandLengthB", data.wandlengthb)
                    thisCmd.Parameters.AddWithValue("@WandLengthValueB", wandlengthvalueb)
                    thisCmd.Parameters.AddWithValue("@CutOut", data.cutout)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftWidth", cuttopleftwidth)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftHeight", cuttopleftheight)
                    thisCmd.Parameters.AddWithValue("@CutTopRightWidth", cuttoprightwidth)
                    thisCmd.Parameters.AddWithValue("@CutTopRightHeight", cuttoprightheight)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftWidth", cutbottomleftwidth)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftHeight", cutbottomleftheight)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightWidth", cutbottomrightwidth)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightHeight", cutbottomrightheight)
                    thisCmd.Parameters.AddWithValue("@CutOutB", data.cutoutb)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftWidthB", cuttopleftwidthb)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftHeightB", cuttopleftheightb)
                    thisCmd.Parameters.AddWithValue("@CutTopRightWidthB", cuttoprightwidthb)
                    thisCmd.Parameters.AddWithValue("@CutTopRightHeightB", cuttoprightheightb)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthB", cutbottomleftwidthb)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightB", cutbottomleftheightb)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightWidthB", cutbottomrightwidthb)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightHeightB", cutbottomrightheightb)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function CellularShadesProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim controlname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty
        Dim fabricgroup As String = String.Empty
        Dim fabricgroupb As String = String.Empty
        Dim factory As String = String.Empty
        Dim factoryb As String = String.Empty
        Dim priceproductgroup As String = String.Empty
        Dim priceproductgroupb As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)
        If Not String.IsNullOrEmpty(data.fabrictype) Then fabricgroup = orderClass.GetFabricGroup(data.fabrictype)
        If Not String.IsNullOrEmpty(data.fabrictypeb) Then fabricgroupb = orderClass.GetFabricGroup(data.fabrictypeb)
        If Not String.IsNullOrEmpty(data.fabriccolour) Then factory = orderClass.GetFabricFactory(data.fabriccolour)
        If Not String.IsNullOrEmpty(data.fabriccolourb) Then factoryb = orderClass.GetFabricFactory(data.fabriccolourb)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "CELLULAR TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If controlname = "DC Motor" Then
            If String.IsNullOrEmpty(data.remote) Then Return "MOTOR TYPE IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.fabrictype) Then
            If blindname = "Day & Night" Then Return "TOP FABRIC TYPE IS REQUIRED !"
            Return "FABRIC TYPE IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.fabriccolour) Then
            If blindname = "Day & Night" Then Return "TOP FABRIC COLOUR IS REQUIRED !"
            Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If controlname = "DC Motor" AndAlso factory = "Express" Then Return "MOTORISED CONTROL AND EXPRESS FABRIC CANNOT BE PROCESSED AT THIS TIME. PLEASE REPLACE THE FABRIC WITH A REGULAR OPTION !"
        If blindname = "Day & Night" Then
            If String.IsNullOrEmpty(data.fabrictypeb) Then Return "BOTTOM FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolourb) Then Return "BOTTOM FABRIC COLOUR IS REQUIRED !"
            If data.fabriccolour = data.fabriccolourb Then Return "PLEASE CHECK YOUR BOTH FABRIC COLOUR !"
            If factory <> factoryb Then Return "PLEASE SELECT FABRICS WITH THE SAME SERVICE TYPE: EXPRESS AND EXPRESS OR REGULAR AND REGULAR !"
        End If
        If data.mounting.Contains("Opening Size") AndAlso (factory = "Regular" OrElse factory = "Regular") Then Return "FOR REGULAR FABRIC, PLEASE USE MOUNTING WITH MAKE SIZE. !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If blindname = "Standard" Then
                If controlname = "Corded" Then
                    If width < 200 Then Return "MINIMUM WIDTH FOR STANDARD CORDED IS 200MM !"
                End If
                If controlname = "Cordless" Then
                    If width < 400 Then Return "MINIMUM WIDTH FOR STANDARD CORDLESS IS 400MM !"
                End If
            End If
            If blindname = "TDBU" Then
                If controlname = "Corded" Then
                    If width < 400 Then Return "MINIMUM WIDTH FOR TDBU CORDED IS 400MM !"
                End If
                If controlname = "Cordless" Then
                    If width < 700 Then Return "MINIMUM WIDTH FOR TDBU CORDLESS IS 700MM !"
                End If
            End If
            If blindname = "Day & Night" Then
                If controlname = "Corded" Then
                    If width < 450 Then Return "MINIMUM WIDTH FOR DAY & NIGHT CORDED IS 450MM !"
                End If
                If controlname = "Cordless" Then
                    If width < 700 Then Return "MINIMUM WIDTH FOR DAY & NIGHT CORDLESS IS 700MM !"
                End If
            End If
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If blindname = "Standard" Then
                If controlname = "Corded" Then
                    If width > 3000 Then Return "MAXIMUM WIDTH FOR STANDARD CORDED IS 3000MM !"
                End If
                If controlname = "Cordless" Then
                    If width > 2400 Then Return "MAXIMUM WIDTH FOR STANDARD CORDLESS IS 2400MM !"
                End If
            End If
            If blindname = "TDBU" Then
                If controlname = "Corded" Then
                    If width > 3000 Then Return "MAXIMUM WIDTH FOR TDBU CORDED IS 3000MM !"
                End If
                If controlname = "Cordless" Then
                    If width > 2400 Then Return "MAXIMUM WIDTH FOR TDBU CORDLESS IS 2400MM !"
                End If
            End If
            If blindname = "Day & Night" Then
                If controlname = "Corded" Then
                    If width > 3000 Then Return "MAXIMUM WIDTH FOR DAY & NIGHT CORDED IS 3000MM !"
                End If
                If controlname = "Cordless" Then
                    If width > 2400 Then Return "MAXIMUM WIDTH FOR DAY & NIGHT CORDLESS IS 2400MM !"
                End If
            End If
        End If
        If blindname = "Standard" Then
            If controlname = "Corded" Then
                If width < 200 Then Return "MINIMUM WIDTH FOR STANDARD CORDED IS 200MM !"
                If width > 3000 Then Return "MAXIMUM WIDTH FOR STANDARD CORDED IS 3000MM !"
            End If
            If controlname = "Cordless" Then
                If width < 400 Then Return "MINIMUM WIDTH FOR STANDARD CORDLESS IS 400MM !"
                If width > 2400 Then Return "MAXIMUM WIDTH FOR STANDARD CORDLESS IS 2400MM !"
            End If
        End If
        If blindname = "TDBU" Then
            If controlname = "Corded" Then
                If width < 400 Then Return "MINIMUM WIDTH FOR TDBU CORDED IS 400MM !"
                If width > 3000 Then Return "MAXIMUM WIDTH FOR TDBU CORDED IS 3000MM !"
            End If
            If controlname = "Cordless" Then
                If width < 700 Then Return "MINIMUM WIDTH FOR TDBU CORDLESS IS 700MM !"
                If width > 2400 Then Return "MAXIMUM WIDTH FOR TDBU CORDLESS IS 2400MM !"
            End If
        End If
        If blindname = "Day & Night" Then
            If controlname = "Corded" Then
                If width < 450 Then Return "MINIMUM WIDTH FOR DAY & NIGHT CORDED IS 450MM !"
                If width > 3000 Then Return "MAXIMUM WIDTH FOR DAY & NIGHT CORDED IS 3000MM !"
            End If
            If controlname = "Cordless" Then
                If width < 700 Then Return "MINIMUM WIDTH FOR DAY & NIGHT CORDLESS IS 700MM !"
                If width > 2400 Then Return "MAXIMUM WIDTH FOR DAY & NIGHT CORDLESS IS 2400MM !"
            End If
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If blindname = "Standard" Then
                If controlname = "Corded" Then
                    If drop < 300 Then Return "MINIMUM DROP FOR STANDARD CORDED IS 300MM !"
                End If
                If controlname = "Cordless" Then
                    If drop < 400 Then Return "MINIMUM DROP FOR STANDARD CORDLESS IS 400MM !"
                End If
            End If
            If blindname = "TDBU" Then
                If controlname = "Corded" Then
                    If drop < 400 Then Return "MINIMUM DROP FOR TDBU CORDED IS 400MM !"
                End If
                If controlname = "Cordless" Then
                    If drop < 450 Then Return "MINIMUM DROP FOR TDBU CORDLESS IS 450MM !"
                End If
            End If
            If blindname = "Day & Night" Then
                If controlname = "Corded" Then
                    If drop < 750 Then Return "MINIMUM DROP FOR DAY & NIGHT CORDED IS 750MM !"
                End If
                If controlname = "Cordless" Then
                    If drop < 750 Then Return "MINIMUM DROP FOR DAY & NIGHT CORDLESS IS 750MM !"
                End If
            End If
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If blindname = "Standard" Then
                If controlname = "Corded" Then
                    If drop > 3600 Then Return "MAXIMUM DROP FOR STANDARD CORDED IS 3600MM !"
                End If
                If controlname = "Cordless" Then
                    If drop > 2100 Then Return "MAXIMUM DROP FOR STANDARD CORDLESS IS 2100MM !"
                End If
            End If
            If blindname = "TDBU" Then
                If controlname = "Corded" Then
                    If drop > 3600 Then Return "MAXIMUM DROP FOR TDBU CORDED IS 3600MM !"
                End If
                If controlname = "Cordless" Then
                    If drop > 2100 Then Return "MAXIMUM DROP FOR TDBU CORDLESS IS 2100MM !"
                End If
            End If
            If blindname = "Day & Night" Then
                If controlname = "Corded" Then
                    If drop > 3600 Then Return "MAXIMUM DROP FOR DAY & NIGHT CORDED IS 3600MM !"
                End If
                If controlname = "Cordless" Then
                    If drop > 2100 Then Return "MAXIMUM DROP FOR DAY & NIGHT CORDLESS IS 2100MM !"
                End If
            End If
        End If
        If blindname = "Standard" AndAlso controlname = "Corded" Then
            If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
            If String.IsNullOrEmpty(data.controllength) Then Return "CONTROL LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CORD LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CONTROL LENGTH !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim totalitems As Integer = 1

        If blindname = "Standard" OrElse blindname = "TDBU" Then
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
        End If
        If blindname = "Day & Night" OrElse blindname = "TDBU" Then
            data.controlposition = "Both Sides"
        End If

        If controlname = "Corded" Then
            data.remote = String.Empty
            If data.controllength = "Standard" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
            End If
        End If
        If controlname = "Cordless" Then
            data.remote = String.Empty
            data.controlposition = String.Empty : data.controllength = String.Empty : controllengthvalue = 0
        End If
        If controlname = "DC Motor" Then
            data.controllength = String.Empty : controllengthvalue = 0
        End If

        Dim controlnamegroup As String = controlname
        If controlname = "DC Motor" Then controlnamegroup = "Corded"

        If data.companyid = "2" Then
            Dim groupname As String = String.Format("{0} - {1} - {2} - {3} - {4}", designname, blindname, controlnamegroup, fabricgroup, factory)
            priceproductgroup = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

            If blindname = "Day & Night" Then
                groupname = String.Format("{0} - {1} - {2} - {3}", designname, blindname, controlnamegroup, factory)
                priceproductgroup = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)
            End If
        End If

        If data.companyid = "3" Then
            Dim groupname As String = String.Format("Cellular Shades - Standard - {0} - {1} - {2}", controlnamegroup, fabricgroup, factory)
            priceproductgroup = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)
            priceproductgroupb = String.Empty

            If blindname = "Day & Night" Then
                Dim groupnameb As String = String.Format("Cellular Shades - Standard - {0} - {1} - {2}", controlnamegroup, fabricgroupb, factoryb)
                priceproductgroupb = orderClass.GetPriceProductGroupId(groupnameb, data.designid, pricegroupid)
            End If
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_CellularShades", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                        thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                        thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.remote), CType(DBNull.Value, Object), data.remote))
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_CellularShades", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                    thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                    thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.remote), CType(DBNull.Value, Object), data.remote))
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Regular" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function CurtainProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim factory As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then factory = orderClass.GetFabricFactory(data.fabriccolour)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim widthb As Integer
        Dim drop As Integer
        Dim dropb As Integer
        Dim cutlength As Integer
        Dim controllength As Integer
        Dim controllengthb As Integer
        Dim returnlengthvalue As Integer
        Dim returnlengthvalueb As Integer
        Dim returnlengthvaluec As Integer
        Dim returnlengthvalued As Integer

        Dim linearmetre As Decimal
        Dim linearmetreb As Decimal
        Dim squaremetre As Decimal
        Dim squaremetreb As Decimal

        Dim totalitems As Integer = 1

        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "CURTAIN TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY ORDER !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM / LOCATION IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Curtain Only" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.mounting) Then Return "FITTING IS REQUIRED !"
            If String.IsNullOrEmpty(data.heading) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST CURTAIN HEADING IS REQUIRED !"
                Return "CURTAIN HEADING IS REQUIRED !"
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Curtain Only" OrElse blindname = "Fabric Only" Then
            If String.IsNullOrEmpty(data.fabrictype) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST FABRIC TYPE IS REQUIRED !"
                Return "FABRIC TYPE IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.fabriccolour) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST FABRIC COLOUR IS REQUIRED !"
                Return "FABRIC COLOUR IS REQUIRED !"
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.tracktype) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST TRACK TYPE IS REQUIRED !"
                Return "TRACK TYPE IS REQUIRED !"
            End If
            If blindname = "Complete Set (Double)" AndAlso data.tracktypeb = "Express Track" Then
                Return "PLEASE CHECK YOUR FIRST TRACK TYPE. CURRENTLY, COMPLETE SET (DOUBLE) CANNOT USE THE EXPRESS TRACK TYPE. !"
            End If
            If data.companyid = "2" Then
                If factory = "Express" AndAlso data.tracktype = "Express Track" AndAlso Not data.heading = "S-Wave" Then
                    Return String.Format("AT PRESENT, {0} HEADING IS NOT AVAILABLE FOR EXPRESS FABRIC AND EXPRESS TRACK ORDERS. EXPRESS TRACK CAN ONLY BE USED WITH EXPRESS FABRIC AND THE S-WAVE HEADING STYLE.", data.heading.ToUpper())
                End If
            End If
            If String.IsNullOrEmpty(data.trackcolour) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST TRACK COLOUR IS REQUIRED !"
                Return "TRACK COLOUR IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.trackdraw) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST TRACK DRAW IS REQUIRED !"
                Return "TRACK DRAW IS REQUIRED !"
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Track Only" OrElse blindname = "Curtain Only" Then
            If String.IsNullOrEmpty(data.stackposition) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST STACK POSITION IS REQUIRED !"
                Return "STACK POSITION IS REQUIRED !"
            End If
        End If
        If String.IsNullOrEmpty(data.width) Then
            If blindname = "Complete Set (Double)" Then Return "FIRST WIDTH IS REQUIRED !"
            Return "WIDTH IS REQUIRED !"
        End If
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then
            If blindname = "Complete Set (Double)" Then Return "PLEASE CHECK YOUR FIRST WIDTH ORDER !"
            Return "PLEASE CHECK YOUR WIDTH ORDER !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width < 600 Then
                If blindname = "Complete Set (Double)" Then Return "MINIMUM FIRST WIDTH IS 600MM !"
                Return "MINIMUM WIDTH IS 600MM !"
            End If
            If width > 6000 Then
                If blindname = "Complete Set (Double)" Then Return "MAXIMUM FIRST WIDTH IS 6000MM !"
                Return "MAXIMUM WIDTH IS 6000MM !"
            End If
        End If
        If blindname = "Fabric Only" AndAlso width > 2800 Then Return "MAXIMUM WIDTH IS 2800MM !"
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Curtain Only" OrElse blindname = "Fabric Only" Then
            If String.IsNullOrEmpty(data.drop) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST DROP IS REQUIRED !"
                Return "DROP IS REQUIRED !"
            End If
            If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then
                If blindname = "Complete Set (Double)" Then Return "PLEASE CHECK YOUR FIRST DROP ORDER !"
                Return "PLEASE CHECK YOUR DROP ORDER !"
            End If
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If drop < 600 Then
                    If blindname = "Complete Set (Double)" Then Return "MINIMUM FIRST DROP IS 600MM !"
                    Return "MINIMUM DROP IS 600MM !"
                End If
                If drop > 4000 Then
                    If blindname = "Complete Set (Double)" Then Return "MAXIMUM FIRST DROP IS 4000MM !"
                    Return "MAXIMUM DROP IS 4000MM !"
                End If
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Curtain Only" Then
            If data.companydetailid = "5" OrElse data.companydetailid = "9" Then
                If String.IsNullOrEmpty(data.cutlength) Then Return "FABRIC CUT LENGTH IS REQUIRED !"
                If Not Integer.TryParse(data.cutlength, cutlength) OrElse cutlength <= 0 Then
                    Return "PLEASE CHECK YOUR FABRIC CUT LENGTH ORDER !"
                End If
                If cutlength < width Then Return "THE FABRIC CUT LENGTH CANNOT BE LESS THAN WIDTH !"
            End If
        End If
        If data.trackdraw = "Flick Stick" Then
            If String.IsNullOrEmpty(data.controlcolour) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST CONTROL COLOUR IS REQUIRED !"
                Return "CONTROL COLOUR IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.controllength) Then
                If blindname = "Complete Set (Double)" Then Return "FIRST CONTROL LENGTH IS REQUIRED !"
                Return "CONTROL LENGTH IS REQUIRED !"
            End If
            If Not Integer.TryParse(data.controllength, controllength) OrElse controllength <= 0 Then
                If blindname = "Complete Set (Double)" Then Return "PLEASE CHECK YOUR FIRST CONTROL LENGTH ORDER !"
                Return "PLEASE CHECK YOUR CONTROL LENGTH ORDER !"
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Track Only" Then
            If data.tracktype = "Styletrack" OrElse data.tracktype = "Commercial" Then
                If Not String.IsNullOrEmpty(data.returnlengthvalue) Then
                    If Not Integer.TryParse(data.returnlengthvalue, returnlengthvalue) OrElse returnlengthvalue <= 0 Then
                        If blindname = "Complete Set (Double)" Then Return "PLEASE CHECK YOUR FIRST LEFT RETURN LENGTH !"
                        Return "PLEASE CHECK YOUR LEFT RETURN LENGTH !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.returnlengthvalueb) Then
                    If Not Integer.TryParse(data.returnlengthvalueb, returnlengthvalueb) OrElse returnlengthvalueb <= 0 Then
                        If blindname = "Complete Set (Double)" Then Return "PLEASE CHECK YOUR FIRST RIGHT RETURN LENGTH !"
                        Return "PLEASE CHECK YOUR RIGHT RETURN LENGTH !"
                    End If
                End If
            End If
        End If
        If blindname = "Complete Set (Double)" Then
            If String.IsNullOrEmpty(data.headingb) Then Return "SECOND CURTAIN HEADING IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabrictypeb) Then Return "SECOND FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolourb) Then Return "SECOND FABRIC COLOUR IS REQUIRED !"
            If String.IsNullOrEmpty(data.tracktypeb) Then Return "SECOND TRACK TYPE IS REQUIRED !"
            If data.tracktypeb = "Express Track" Then Return "PLEASE CHECK YOUR SECOND TRACK TYPE. CURRENTLY, COMPLETE SET (DOUBLE) CANNOT USE THE EXPRESS TRACK TYPE. !"
            If String.IsNullOrEmpty(data.trackcolourb) Then Return "SECOND TRACK COLOUR IS REQUIRED !"
            If String.IsNullOrEmpty(data.trackdrawb) Then Return "SECOND TRACK DRAW IS REQUIRED !"
            If String.IsNullOrEmpty(data.stackpositionb) Then Return "SECOND STACK POSITION IS REQUIRED !"
            If String.IsNullOrEmpty(data.widthb) Then Return "SECOND WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR SECOND WIDTH ORDER !"
            If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
                If widthb < 600 Then Return "MINIMUM SECOND WIDTH IS 600MM !"
                If widthb > 6000 Then Return "MAXIMUM SECOND WIDTH IS 6000MM !"
            End If
            If String.IsNullOrEmpty(data.dropb) Then Return "SECOND DROP IS REQUIRED !"
            If Not Integer.TryParse(data.dropb, dropb) OrElse dropb <= 0 Then Return "PLEASE CHECK YOUR SECOND DROP ORDER !"
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If dropb < 600 Then Return "MINIMUM SECOND DROP IS 600MM !"
                If dropb > 4000 Then Return "MAXIMUM SECOND DROP IS 4000MM !"
            End If
            If data.trackdrawb = "Flick Stick" Then
                If String.IsNullOrEmpty(data.controlcolourb) Then Return "SECOND CONTROL COLOUR IS REQUIRED !"
                If String.IsNullOrEmpty(data.controllengthb) Then Return "SECOND CONTROL LENGTH IS REQUIRED !"
                If Not Integer.TryParse(data.controllengthb, controllengthb) OrElse controllengthb <= 0 Then Return "PLEASE CHECK YOUR SECOND CONTROL LENGTH ORDER !"
                If data.tracktypeb = "Styletrack" OrElse data.tracktypeb = "Commercial" Then
                    If Not String.IsNullOrEmpty(data.returnlengthvaluec) Then
                        If Not Integer.TryParse(data.returnlengthvaluec, returnlengthvaluec) OrElse returnlengthvaluec <= 0 Then Return "PLEASE CHECK YOUR SECOND LEFT RETURN LENGTH !"
                    End If
                    If Not String.IsNullOrEmpty(data.returnlengthvalued) Then
                        If Not Integer.TryParse(data.returnlengthvalued, returnlengthvalued) OrElse returnlengthvalued <= 0 Then Return "PLEASE CHECK YOUR SECOND RIGHT RETURN LENGTH !"
                    End If
                End If
            End If
        End If
        If blindname = "Complete Set (Single)" OrElse blindname = "Complete Set (Double)" OrElse blindname = "Curtain Only" Then
            If String.IsNullOrEmpty(data.bottomhem) Then Return "BOTTOM HEM IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP ORDER !"
        End If
        If blindname = "Complete Set (Single)" Then
            If Not data.trackdraw = "Flick Stick" Then data.controlcolour = String.Empty : controllength = 0
            If data.tracktype = "Express Track" Then returnlengthvalue = 0 : returnlengthvalueb = 0

            widthb = 0 : dropb = 0
            data.headingb = String.Empty
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.tracktypeb = String.Empty : data.trackcolourb = String.Empty : data.trackdrawb = String.Empty
            data.stackpositionb = String.Empty
            data.controlcolourb = String.Empty : controllengthb = 0
            returnlengthvaluec = 0 : returnlengthvalued = 0

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000
        End If
        If blindname = "Complete Set (Double)" Then
            If Not data.trackdrawb = "Flick Stick" Then data.controlcolourb = String.Empty : controllengthb = 0
            If data.tracktypeb = "Express Track" Then returnlengthvaluec = 0 : returnlengthvalued = 0

            totalitems = 2

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
        End If
        If blindname = "Fabric Only" Then
            data.heading = String.Empty
            data.tracktype = String.Empty : data.trackcolour = String.Empty
            data.trackdraw = String.Empty
            data.controlcolour = String.Empty : controllength = 0
            data.stackposition = String.Empty
            data.fullness = String.Empty

            returnlengthvalue = 0
            returnlengthvalueb = 0

            If data.companydetailid = "9" Then cutlength = drop

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000

            widthb = 0 : dropb = 0
            data.headingb = String.Empty
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.tracktypeb = String.Empty : data.trackcolourb = String.Empty : data.trackdrawb = String.Empty
            data.stackpositionb = String.Empty
            data.controlcolourb = String.Empty : controllengthb = 0
            returnlengthvaluec = 0 : returnlengthvalued = 0
        End If
        If blindname = "Curtain Only" Then
            data.tracktype = String.Empty : data.trackcolour = String.Empty
            data.trackdraw = String.Empty
            data.controlcolour = String.Empty : controllength = 0

            returnlengthvalue = 0
            returnlengthvalueb = 0

            widthb = 0 : dropb = 0
            data.headingb = String.Empty
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.tracktypeb = String.Empty : data.trackcolourb = String.Empty : data.trackdrawb = String.Empty
            data.stackpositionb = String.Empty
            data.controlcolourb = String.Empty : controllengthb = 0
            returnlengthvaluec = 0 : returnlengthvalued = 0

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000
        End If
        If blindname = "Track Only" Then
            data.fabrictype = String.Empty : data.fabriccolour = String.Empty
            If Not data.trackdraw = "Flick Stick" Then
                data.controlcolour = String.Empty : controllength = 0
            End If
            drop = 0

            If data.tracktype = "Express Track" Then
                returnlengthvalue = 0 : returnlengthvalueb = 0
            End If

            widthb = 0 : dropb = 0
            data.headingb = String.Empty
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.tracktypeb = String.Empty : data.trackcolourb = String.Empty : data.trackdrawb = String.Empty
            data.stackpositionb = String.Empty
            data.controlcolourb = String.Empty : controllengthb = 0
            data.fullness = String.Empty

            returnlengthvaluec = 0 : returnlengthvalued = 0

            linearmetre = width / 1000
        End If

        Dim priceproductgroup As String = String.Empty
        Dim priceproductgroupb As String = String.Empty
        Dim priceadditional As String = String.Empty
        Dim priceadditionalb As String = String.Empty

        Dim groupfabric As String = String.Empty
        Dim groupfabricb As String = String.Empty

        If data.companyid = "2" Then
            groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            groupfabricb = String.Empty
        End If
        If data.companyid = "3" Then
            groupfabric = orderClass.GetFabricGroupLocal("Curtain", data.fabrictype)
            If data.companydetailid = "8" Then
                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If
            groupfabricb = String.Empty
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, groupfabric)
        Dim groupnameb As String = String.Empty
        Dim trackgroupname As String = String.Format("{0} - {1}", designname, data.tracktype)
        Dim trackgroupnameb As String = String.Empty

        If blindname = "Complete Set (Double)" Then
            groupfabricb = orderClass.GetFabricGroup(data.fabrictypeb)
            groupnameb = String.Format("{0} - {1}", designname, groupfabricb)
            trackgroupnameb = String.Format("{0} - {1}", designname, data.tracktypeb)
        End If
        If blindname = "Curtain Only" OrElse blindname = "Fabric Only" Then
            trackgroupname = String.Empty
        End If
        If blindname = "Track Only" Then
            groupname = String.Format("{0} - {1}", designname, data.tracktype)
            trackgroupname = String.Empty
        End If

        priceproductgroup = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)
        priceadditional = orderClass.GetPriceProductGroupId(trackgroupname, data.designid, pricegroupid)
        If data.companyid = "3" Then
            priceadditional = String.Empty
        End If
        If blindname = "Complete Set (Double)" Then
            priceproductgroupb = orderClass.GetPriceProductGroupId(groupnameb, data.designid, pricegroupid)
            priceadditionalb = orderClass.GetPriceProductGroupId(trackgroupnameb, data.designid, pricegroupid)
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Curtain", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@PriceAdditional", If(String.IsNullOrEmpty(priceadditional), CType(DBNull.Value, Object), priceadditional))
                        thisCmd.Parameters.AddWithValue("@PriceAdditionalB", If(String.IsNullOrEmpty(priceadditionalb), CType(DBNull.Value, Object), priceadditionalb))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@DropB", dropb)
                        thisCmd.Parameters.AddWithValue("@LouvreSize", cutlength)
                        thisCmd.Parameters.AddWithValue("@Heading", data.heading)
                        thisCmd.Parameters.AddWithValue("@HeadingB", data.headingb)
                        thisCmd.Parameters.AddWithValue("@TrackType", data.tracktype)
                        thisCmd.Parameters.AddWithValue("@TrackTypeB", data.tracktypeb)
                        thisCmd.Parameters.AddWithValue("@TrackColour", data.trackcolour)
                        thisCmd.Parameters.AddWithValue("@TrackColourB", data.trackcolourb)
                        thisCmd.Parameters.AddWithValue("@TrackDraw", data.trackdraw)
                        thisCmd.Parameters.AddWithValue("@TrackDrawB", data.trackdrawb)
                        thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                        thisCmd.Parameters.AddWithValue("@StackPositionB", data.stackpositionb)
                        thisCmd.Parameters.AddWithValue("@ControlColour", data.controlcolour)
                        thisCmd.Parameters.AddWithValue("@ControlColourB", data.controlcolourb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthb)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValueB", returnlengthvalueb)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValueC", returnlengthvaluec)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValueD", returnlengthvalued)
                        thisCmd.Parameters.AddWithValue("@Fullness", data.fullness)
                        thisCmd.Parameters.AddWithValue("@BottomHem", data.bottomhem)
                        thisCmd.Parameters.AddWithValue("@Supply", data.tieback)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Curtain", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@PriceAdditional", If(String.IsNullOrEmpty(priceadditional), CType(DBNull.Value, Object), priceadditional))
                    thisCmd.Parameters.AddWithValue("@PriceAdditionalB", If(String.IsNullOrEmpty(priceadditionalb), CType(DBNull.Value, Object), priceadditionalb))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@DropB", dropb)
                    thisCmd.Parameters.AddWithValue("@LouvreSize", cutlength)
                    thisCmd.Parameters.AddWithValue("@Heading", data.heading)
                    thisCmd.Parameters.AddWithValue("@HeadingB", data.headingb)
                    thisCmd.Parameters.AddWithValue("@TrackType", data.tracktype)
                    thisCmd.Parameters.AddWithValue("@TrackTypeB", data.tracktypeb)
                    thisCmd.Parameters.AddWithValue("@TrackColour", data.trackcolour)
                    thisCmd.Parameters.AddWithValue("@TrackColourB", data.trackcolourb)
                    thisCmd.Parameters.AddWithValue("@TrackDraw", data.trackdraw)
                    thisCmd.Parameters.AddWithValue("@TrackDrawB", data.trackdrawb)
                    thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                    thisCmd.Parameters.AddWithValue("@StackPositionB", data.stackpositionb)
                    thisCmd.Parameters.AddWithValue("@ControlColour", data.controlcolour)
                    thisCmd.Parameters.AddWithValue("@ControlColourB", data.controlcolourb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthb)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValueB", returnlengthvalueb)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValueC", returnlengthvaluec)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValueD", returnlengthvalued)
                    thisCmd.Parameters.AddWithValue("@Fullness", data.fullness)
                    thisCmd.Parameters.AddWithValue("@BottomHem", data.bottomhem)
                    thisCmd.Parameters.AddWithValue("@Supply", data.tieback)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function DesignShadesProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim controlname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "BLIND TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "TRACK COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 500 Then Return "MINIMUM WIDTH IS 500MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 2910 Then Return "MAXIMUM WIDTH IS 2910MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If drop < 600 Then Return "MINIMUM DROP IS 600MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop > 2700 Then Return "MAXIMUM DROP IS 2700MM !"
        End If
        If String.IsNullOrEmpty(data.stackposition) Then Return "STACK POSITION IS REQUIRED !"
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If controlname = "Chain" Then
            If String.IsNullOrEmpty(data.chaincolour) Then Return "CHAIN CONTROL IS REQUIRED !"
        End If
        If controlname = "Wand" Then
            If String.IsNullOrEmpty(data.wandcolour) Then Return "WAND CONTROL IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.controllength) Then
            If controlname = "Chain" Then Return "CHAIN LENGTH IS REQUIRED !"
            If controlname = "Chain" Then Return "WAND LENGTH IS REQUIRED !"
            Return "CONTROL LENGTH IS REQUIRED !"
        End If
        If data.controllength = "Custom" Then
            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chainlengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.chainlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
            End If
            If controlname = "Wand" Then
                If String.IsNullOrEmpty(data.wandlengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.wandlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR WAND LENGTH VALUE !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        If controlname = "Chain" Then
            data.wandcolour = String.Empty

            If data.controllength = "Standard" Then
                controllengthvalue = 550
                Dim thisFormula As Integer = Math.Ceiling(drop * 2 / 3)
                If thisFormula > 500 Then controllengthvalue = 750
                If thisFormula > 750 Then controllengthvalue = 1000
                If thisFormula > 1000 Then controllengthvalue = 1200
                If thisFormula > 1200 Then controllengthvalue = 1500
            End If
        End If
        If controlname = "Wand" Then
            data.chaincolour = String.Empty
            If data.controllength = "Standard" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
                If controllengthvalue > 1000 Then controllengthvalue = 1000
            End If

            If data.stackposition = "Right" Then data.controlposition = "Left"
            If data.stackposition = "Left" Then data.controlposition = "Right"
            If data.stackposition = "Split" Then data.controlposition = "Middle"
            If data.stackposition = "Centre" Then data.controlposition = "Left and Right"
        End If

        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(designname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_DesignShades", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                        thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_DesignShades", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                    thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function DoorProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty
        Dim doorpricegroupid As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then doorpricegroupid = orderClass.GetDoorPriceGroupByOrder(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim widthb As Integer
        Dim widthc As Integer
        Dim drop As Integer
        Dim handlelength As Integer
        Dim anglelength As Integer
        Dim toptracklength As Integer
        Dim bottomtracklength As Integer
        Dim receiverlength As Integer

        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderStatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "DOOR TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "MECHANISM TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "TOP WIDTH IS REQUIRED !"
        If String.IsNullOrEmpty(data.widthb) Then Return "MIDDLE WIDTH IS REQUIRED !"
        If String.IsNullOrEmpty(data.widthc) Then Return "BOTTOM WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR TOP WIDTH !"
        If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR MIDDLE WIDTH !"
        If Not Integer.TryParse(data.widthc, widthc) OrElse widthc <= 0 Then Return "PLEASE CHECK YOUR BOTTOM WIDTH !"
        If String.IsNullOrEmpty(data.drop) Then Return "HEIGHT IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR HEIGHT !"
        If blindname = "Flyscreen" AndAlso drop > 2100 Then Return "MAXIMUM DROP IS 2100MM !"
        If blindname = "Flyscreen" AndAlso String.IsNullOrEmpty(data.meshtype) Then Return "MESH TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.framecolour) Then Return "FRAME COLOUR IS REQUIRED !"
        If tubename.Contains("Hinged") OrElse tubename.Contains("Sliding") Then
            If String.IsNullOrEmpty(data.layoutcode) Then Return "LAYOUT CODE IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.handlelength) Then
            If Not Integer.TryParse(data.handlelength, handlelength) OrElse handlelength <= 0 Then Return "PLEASE CHECK YOUR HANDLE HEIGHT !"
        End If
        If tubename.Contains("Hinged") OrElse tubename.Contains("Sliding") Then
            If Not String.IsNullOrEmpty(data.pettype) Then
                If String.IsNullOrEmpty(data.petposition) Then Return "PET DOOR POSITION IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.petposition) Then
                If String.IsNullOrEmpty(data.pettype) Then Return "PET DOOR TYPE IS REQUIRED OR CLEAR THE PET DOOR POSITION SELECTION"
            End If
            If Not String.IsNullOrEmpty(data.angletype) Then
                If String.IsNullOrEmpty(data.anglelength) Then Return "ANGLE LENGTH IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.anglelength) Then
                If String.IsNullOrEmpty(data.angletype) Then Return "ANGLE TYPE IS REQUIRED OR PLEASE REMOVE THE ANGLE LENGTH DATA !"
                If Not Integer.TryParse(data.anglelength, anglelength) OrElse anglelength <= 0 Then Return "PLEASE CHECK YOUR ANGLE LENGTH !"
                If anglelength > 5000 Then Return "MAXIMUM ANGLE LENGTH IS 5000MM !"
            End If
            If Not String.IsNullOrEmpty(data.jambtype) Then
                If String.IsNullOrEmpty(data.jambposition) Then Return "JAMB ADAPTOR POSITION IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.jambposition) Then
                If String.IsNullOrEmpty(data.jambtype) Then Return "JAMB ADAPTOR TYPE IS REQUIRED !"
            End If
        End If
        If tubename.Contains("Sliding") Then
            If Not String.IsNullOrEmpty(data.toptrack) Then
                If String.IsNullOrEmpty(data.toptracklength) Then Return "TOP TRACK LENGTH IS REQUIRED !"
                If Not Integer.TryParse(data.toptracklength, toptracklength) OrElse toptracklength <= 0 Then Return "PLEASE CHECK YOUR TOP TRACK LENGTH !"
            End If
            If Not String.IsNullOrEmpty(data.toptracklength) Then
                If String.IsNullOrEmpty(data.toptrack) Then Return "TOP TRACK IS REQUIRED OR PLEASE REMOVE THE TOP TRACK LENGTH DATA !"
            End If
            If Not String.IsNullOrEmpty(data.bottomtrack) Then
                If String.IsNullOrEmpty(data.bottomtracklength) Then Return "BOTTOM TRACK LENGTH IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.bottomtracklength) Then
                If String.IsNullOrEmpty(data.bottomtrack) Then Return "BOTTOM TRACK IS REQUIRED OR REMOVE THE BOTTOM TRACK LENGTH DATA !"
                If Not Integer.TryParse(data.bottomtracklength, bottomtracklength) OrElse bottomtracklength <= 0 Then Return "PLEASE CHECK YOUR BOTTOM TRACK LENGTH !"
            End If
            If Not String.IsNullOrEmpty(data.receivertype) Then
                If String.IsNullOrEmpty(data.receiverlength) Then Return "RECEIVER CHANNEL LENGTH IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.receiverlength) Then
                If String.IsNullOrEmpty(data.receivertype) Then
                    Return "RECEIVER CHANNEL IS REQUIRED OR REMOVE THE RECEIVER CHANNEL LENGTH DATA !"
                End If
                If Not Integer.TryParse(data.receiverlength, receiverlength) OrElse receiverlength <= 0 Then Return "PLEASE CHECK YOUR RECEIVER CHANNEL LENGTH !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Screen Only" Then
            data.midrailposition = String.Empty
            data.handletype = String.Empty : handlelength = 0
            data.bugseal = String.Empty
            data.pettype = String.Empty : data.petposition = String.Empty
            data.doorcloser = String.Empty
            data.angletype = String.Empty : anglelength = String.Empty
            data.beading = String.Empty
            data.jambtype = String.Empty : data.jambposition = String.Empty
            data.interlocktype = String.Empty
            data.toptrack = String.Empty : toptracklength = 0
            data.bottomtrack = String.Empty : bottomtracklength = 0
            data.receivertype = String.Empty : receiverlength = 0
            data.slidingqty = String.Empty
            data.flushbold = String.Empty
        End If

        If Not tubename = "Hinged Double" Then data.flushbold = String.Empty
        If blindname = "Diamond Grille" OrElse blindname = "Safety" OrElse blindname = "Security" Then
            data.handletype = String.Empty
        End If
        If blindname = "Flyscreen" AndAlso (tubename = "Hinged Single" OrElse tubename = "" OrElse tubename = "Screen Only") Then
            data.handletype = String.Empty
        End If
        If tubename.Contains("Sliding") Then
            data.beading = String.Empty
        End If

        If String.IsNullOrEmpty(data.toptrack) Then toptracklength = 0
        If String.IsNullOrEmpty(data.bottomtrack) Then bottomtracklength = 0
        If String.IsNullOrEmpty(data.receivertype) Then receiverlength = 0

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000
        Dim squaremetreb As Decimal = widthb * drop / 1000000
        Dim squaremetrec As Decimal = widthc * drop / 1000000

        Dim factory As String = String.Empty
        If data.framecolour.Contains("Express") Then factory = "Express"
        If data.framecolour.Contains("Regular") Then factory = "Regular"

        Dim mechanism As String = String.Empty
        If tubename.Contains("Hinged") Then mechanism = "Hinged"
        If tubename.Contains("Sliding") Then mechanism = "Sliding"

        Dim typedoor As String = blindname
        If blindname = "Diamond Grille" Then typedoor = "Standard"

        Dim groupname As String = String.Format("{0} - {1} - {2} - {3}", designname, typedoor, mechanism, factory)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, doorpricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Door", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@MeshType", data.meshtype)
                        thisCmd.Parameters.AddWithValue("@FrameColour", data.framecolour)
                        thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                        thisCmd.Parameters.AddWithValue("@MidrailPosition", data.midrailposition)
                        thisCmd.Parameters.AddWithValue("@HandleType", data.handletype)
                        thisCmd.Parameters.AddWithValue("@HandleLength", handlelength)
                        thisCmd.Parameters.AddWithValue("@TripleLock", data.triplelock)
                        thisCmd.Parameters.AddWithValue("@BugSeal", data.bugseal)
                        thisCmd.Parameters.AddWithValue("@PetType", data.pettype)
                        thisCmd.Parameters.AddWithValue("@PetPosition", data.petposition)
                        thisCmd.Parameters.AddWithValue("@DoorCloser", data.doorcloser)
                        thisCmd.Parameters.AddWithValue("@AngleType", data.angletype)
                        thisCmd.Parameters.AddWithValue("@AngleLength", anglelength)
                        thisCmd.Parameters.AddWithValue("@Beading", data.beading)
                        thisCmd.Parameters.AddWithValue("@JambType", data.jambtype)
                        thisCmd.Parameters.AddWithValue("@JambPosition", data.jambposition)
                        thisCmd.Parameters.AddWithValue("@FlushBold", data.flushbold)
                        thisCmd.Parameters.AddWithValue("@InterlockType", data.interlocktype)
                        thisCmd.Parameters.AddWithValue("@TopTrack", data.toptrack)
                        thisCmd.Parameters.AddWithValue("@TopTrackLength", toptracklength)
                        thisCmd.Parameters.AddWithValue("@BottomTrack", data.bottomtrack)
                        thisCmd.Parameters.AddWithValue("@BottomTrackLength", bottomtracklength)
                        thisCmd.Parameters.AddWithValue("@Receiver", data.receivertype)
                        thisCmd.Parameters.AddWithValue("@ReceiverLength", receiverlength)
                        thisCmd.Parameters.AddWithValue("@SlidingQty", data.slidingqty)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                        thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                        thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Door", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", "1")
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@MeshType", data.meshtype)
                    thisCmd.Parameters.AddWithValue("@FrameColour", data.framecolour)
                    thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                    thisCmd.Parameters.AddWithValue("@MidrailPosition", data.midrailposition)
                    thisCmd.Parameters.AddWithValue("@HandleType", data.handletype)
                    thisCmd.Parameters.AddWithValue("@HandleLength", handlelength)
                    thisCmd.Parameters.AddWithValue("@TripleLock", data.triplelock)
                    thisCmd.Parameters.AddWithValue("@BugSeal", data.bugseal)
                    thisCmd.Parameters.AddWithValue("@PetType", data.pettype)
                    thisCmd.Parameters.AddWithValue("@PetPosition", data.petposition)
                    thisCmd.Parameters.AddWithValue("@DoorCloser", data.doorcloser)
                    thisCmd.Parameters.AddWithValue("@AngleType", data.angletype)
                    thisCmd.Parameters.AddWithValue("@AngleLength", anglelength)
                    thisCmd.Parameters.AddWithValue("@Beading", data.beading)
                    thisCmd.Parameters.AddWithValue("@JambType", data.jambtype)
                    thisCmd.Parameters.AddWithValue("@JambPosition", data.jambposition)
                    thisCmd.Parameters.AddWithValue("@FlushBold", data.flushbold)
                    thisCmd.Parameters.AddWithValue("@InterlockType", data.interlocktype)
                    thisCmd.Parameters.AddWithValue("@TopTrack", data.toptrack)
                    thisCmd.Parameters.AddWithValue("@TopTrackLength", toptracklength)
                    thisCmd.Parameters.AddWithValue("@BottomTrack", data.bottomtrack)
                    thisCmd.Parameters.AddWithValue("@BottomTrackLength", bottomtracklength)
                    thisCmd.Parameters.AddWithValue("@Receiver", data.receivertype)
                    thisCmd.Parameters.AddWithValue("@ReceiverLength", receiverlength)
                    thisCmd.Parameters.AddWithValue("@SlidingQty", data.slidingqty)
                    thisCmd.Parameters.AddWithValue("@TotalItems", "1")
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                    thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If orderType = "Regular" OrElse orderType = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If orderType = "Builder" AndAlso orderStatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function EvolveProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim shutterpricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        Dim qty As Integer

        Dim width As Integer = 0
        Dim drop As Integer = 0
        Dim midrailheight1 As Integer = 0
        Dim midrailheight2 As Integer = 0
        Dim headerlength As Integer = 0
        Dim horizontalheight As Integer = 0

        Dim splitheight1 As Integer = 0
        Dim splitheight2 As Integer = 0

        Dim gap1 As Integer = 0
        Dim gap2 As Integer = 0
        Dim gap3 As Integer = 0
        Dim gap4 As Integer = 0
        Dim gap5 As Integer = 0

        Dim panelqty As Integer = 0
        Dim trackqty As Integer = 0
        Dim tracklength As Integer = 0
        Dim hingeqtyperpanel As Integer = 0
        Dim panelqtywithhinge As Integer = 0

        Dim markup As Integer

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.designid) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then shutterpricegroupid = orderClass.GetShutterPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "SHUTTER TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If String.IsNullOrEmpty(data.drop) Then Return "HEIGHT IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR HEIGHT !"
        If String.IsNullOrEmpty(data.louvresize) Then Return "LOUVRE SIZE IS REQUIRED !"
        If blindname = "Track Sliding" Then
            If String.IsNullOrEmpty(data.louvreposition) Then Return "SLIDING LOUVRE POSITION IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.midrailheight1) Then
            If Not Integer.TryParse(data.midrailheight1, midrailheight1) OrElse midrailheight1 < 0 Then Return "PLEASE CHECK YOUR MIDRAIL HEIGHT 1 !"
        End If
        If Not String.IsNullOrEmpty(data.midrailheight2) Then
            If Not Integer.TryParse(data.midrailheight2, midrailheight2) OrElse midrailheight2 < 0 Then Return "PLEASE CHECK YOUR MIDRAIL HEIGHT 2 !"
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" OrElse blindname = "Track Bi-fold" Then
            If String.IsNullOrEmpty(data.hingecolour) Then Return "HINGE COLOUR IS REQUIRED !"
        End If
        If blindname = "Track Sliding" OrElse blindname = "Track Sliding Single Track" Then
            If data.joinedpanels = "Yes" AndAlso String.IsNullOrEmpty(data.hingecolour) Then
                Return "HINGE COLOUR IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.customheaderlength) Then
                If Not Integer.TryParse(data.customheaderlength, headerlength) OrElse headerlength < 0 Then Return "PLEASE CHECK YOUR CUSTOM HEADER LENGTH !"
                If headerlength > 0 AndAlso headerlength > width * 2 Then
                    Return "MINIMUM CUSTOM HEADER LENGTH IS 2x FROM YOUR WIDTH !"
                End If
            End If
        End If
        Dim layoutcode As String = data.layoutcode
        If data.layoutcode = "Other" Then layoutcode = data.layoutcodecustom
        If Not blindname = "Panel Only" Then
            If String.IsNullOrEmpty(data.layoutcode) Then Return "LAYOUT CODE IS REQUIRED !"
            If data.layoutcode = "Other" AndAlso String.IsNullOrEmpty(data.layoutcodecustom) Then Return "CUSTOM LAYOUT CODE IS REQUIRED !"
            If blindname = "Hinged" Then
                If layoutcode.Contains("LL") OrElse layoutcode.Contains("RR") Then Return "YOUR LAYOUT CODE CANNOT BE USED !"
            End If
            If blindname = "Hinged Bi-fold" Then
                If layoutcode.Contains("LLL") OrElse layoutcode.Contains("RRR") Then Return "YOUR LAYOUT CODE CANNOT BE USED !"
            End If
            If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
                If layoutcode.Contains("RL") Then Return "RL LAYOUT CODE CANNOT BE USED. YOU MUST PUT T BETWEEN RL, THAT IS TO BECOME RTL !"

                Dim checkLayoutD As Boolean = orderClass.CheckStringLayoutD(layoutcode)
                If checkLayoutD = False Then Return "A DASH (-) IS REQUIRED BEFORE OR AFTER THE LATTER D !"
            End If
            If blindname = "Track Bi-fold" Then
                Dim stringL As Integer = layoutcode.Split("L").Length - 1
                Dim stringR As Integer = layoutcode.Split("R").Length - 1
                If Not stringL Mod 2 = 0 Then Return "LAYOUT CODE L SHOULD NOT BE ODD !"
                If Not stringR Mod 2 = 0 Then Return "LAYOUT CODE R SHOULD NOT BE ODD !"
            End If
            If blindname = "Track Sliding" Then
                If InStr(layoutcode, "M") > 0 AndAlso Not data.louvreposition = "Closed" Then Return "LOUVRE POSITION SHOULD BE CLOSED !"
            End If
            If String.IsNullOrEmpty(data.frametype) Then Return "FRAME TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.frameleft) Then Return "LEFT FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.frameright) Then Return "RIGHT FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.frametop) Then Return "TOP FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.framebottom) Then Return "BOTTOM FRAME IS REQUIRED !"
        End If
        If blindname = "Track Bi-fold" OrElse blindname = "Track Sliding" OrElse blindname = "Track Sliding Single Track" Then
            If data.framebottom = "No" AndAlso String.IsNullOrEmpty(data.bottomtracktype) Then
                Return "BOTTOM TRACK TYPE IS REQUIRED !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.gap1) Then
            If Not Integer.TryParse(data.gap1, gap1) OrElse gap1 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 1 !"
        End If
        If Not String.IsNullOrEmpty(data.gap2) Then
            If Not Integer.TryParse(data.gap2, gap2) OrElse gap2 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 2 !"
        End If
        If Not String.IsNullOrEmpty(data.gap3) Then
            If Not Integer.TryParse(data.gap3, gap3) OrElse gap3 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 3 !"
        End If
        If Not String.IsNullOrEmpty(data.gap4) Then
            If Not Integer.TryParse(data.gap4, gap4) OrElse gap4 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 4 !"
        End If
        If Not String.IsNullOrEmpty(data.gap5) Then
            If Not Integer.TryParse(data.gap5, gap5) OrElse gap5 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 5 !"
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
            If Not String.IsNullOrEmpty(data.horizontaltpostheight) Then
                If Not Integer.TryParse(data.horizontaltpostheight, horizontalheight) OrElse horizontalheight < 0 Then Return "PLEASE CHECK YOUR HORIZONTAL T-POST HEIGHT !"
                If horizontalheight > 0 AndAlso String.IsNullOrEmpty(data.horizontaltpost) Then
                    Return "HORIZONTAL T-POST (YES / NO POST) IS REQUIRED !"
                End If
            End If
        End If
        If String.IsNullOrEmpty(data.tiltrodtype) Then Return "TILTROD TYPE IS REQUIRED !"
        If data.tiltrodsplit = "Other" Then
            If Not String.IsNullOrEmpty(data.splitheight1) Then
                If Not Integer.TryParse(data.splitheight1, splitheight1) OrElse splitheight1 <= 0 Then Return "PLEASE CHECK YOUR SPLIT HEIGHT 1 !"
            End If
            If Not String.IsNullOrEmpty(data.splitheight2) Then
                If Not Integer.TryParse(data.splitheight2, splitheight2) OrElse splitheight2 <= 0 Then Return "PLEASE CHECK YOUR SPLIT HEIGHT 21 !"
            End If
        End If
        Dim datacheckpanelqty As String() = {blindname, data.panelqty, layoutcode, horizontalheight}
        panelqty = orderClass.GetPanelQty(datacheckpanelqty)

        'DEDUCTIONS
        If designname = "Evolve Shutter Ocean" AndAlso data.rolename = "Customer" Then
            Dim dataWidthDeductions As Object() = {blindname, "All", width, data.mounting, layoutcode, data.frametype, data.frameleft, data.frameright, panelqty}
            Dim dataHeightDeductions As String() = {blindname, drop, data.mounting, data.frametype, data.frametop, data.framebottom, data.bottomtracktype, data.horizontaltpost}

            Dim widthDeductions As Decimal = orderClass.WidthDeductShutter(dataWidthDeductions)
            Dim panelWidth As Decimal = widthDeductions / panelqty

            Dim heightDeduct As Decimal = orderClass.HeightDeductShutter(dataHeightDeductions)
            Dim panelHeight As Integer = heightDeduct

            If blindname = "Panel Only" Then
                If width < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If width > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"

                If drop < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If drop < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If drop < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If drop > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Hinged" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"

                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If panelHeight > 1900 AndAlso blindname = "Hinged Bi-fold" AndAlso (data.framebottom = "No" OrElse data.framebottom = "Light Block" OrElse data.framebottom = "L Striker Plate") Then
                    Return "MAXIMUM PANEL HEIGHT IS 1900MM !"
                End If

                If panelHeight > 2500 Then
                    Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
                End If
            End If

            If blindname = "Hinged Bi-fold" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If panelHeight > 1900 AndAlso data.framebottom = "No" Then Return "MAXIMUM PANEL HEIGHT IS 1900MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Bi-fold" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 600 Then Return "MAXIMUM PANEL WIDTH IS 600MM !"

                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Sliding" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MINIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Sliding Single Track" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MINIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Fixed" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If blindname = "Fixed" AndAlso data.frametype = "U Channel" AndAlso panelHeight > 2527 Then Return "MAXIMUM PANEL HEIGHT IS 2527MM !"
                If blindname = "Fixed" AndAlso data.frametype = "19x19 Light Block" AndAlso panelHeight > 2506 Then Return "MAXIMUM PANEL HEIGHT IS 2506MM !"
            End If
        End If

        'GAP POSITION
        If String.IsNullOrEmpty(data.samesizepanel) AndAlso designname = "Evolve Shutter Ocean" AndAlso data.rolename = "Customer" Then
            If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
                Dim pemisah As Char() = {"T"c, "C"c, "B"c, "G"c}

                Dim gaps As Integer() = {gap1, gap2, gap3, gap4, gap5}
                Dim totalWidth As Integer = width

                Dim sections As New List(Of String)
                Dim startIndex As Integer = 0
                Dim totalPemisah As Integer = 0

                For i As Integer = 1 To layoutcode.Length - 1
                    If pemisah.Contains(layoutcode(i)) Then
                        totalPemisah += 1
                        sections.Add(layoutcode.Substring(startIndex, i - startIndex + 1))
                        startIndex = i
                    End If
                Next

                If startIndex < layoutcode.Length Then
                    sections.Add(layoutcode.Substring(startIndex))
                End If

                Dim sumGapUsed As Integer = 0

                For idx As Integer = 0 To sections.Count - 1
                    Dim section As String = sections(idx)
                    Dim panelCount As Integer = section.Count(Function(ch) "LRFM".Contains(ch))

                    Dim currentGap As Integer

                    If idx = sections.Count - 1 Then
                        currentGap = totalWidth - sumGapUsed
                    Else
                        currentGap = If(idx < gaps.Length, gaps(idx), 0)
                        sumGapUsed += currentGap
                    End If

                    If currentGap <= 0 Then
                        Return String.Format("GAP 1 IS REQUIRED !", idx + 1)
                        Exit For
                    End If

                    Dim dataGap As Object() = {blindname, "Gap", currentGap, data.mounting, section, data.frametype, data.frameleft, data.frameright, panelCount}

                    Dim widthDeduct As Decimal = orderClass.WidthDeductShutter(dataGap)

                    If widthDeduct / panelCount < 200 Then
                        Return String.Format("MINIMUM PANEL WIDTH IS 200MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1} !", idx + 1, widthDeduct)
                        Exit For
                    End If
                    If blindname = "Hinged Bi-fold" AndAlso widthDeduct / panelCount > 650 Then
                        Return String.Format("MAXIMUM PANEL WIDTH FOR HINGED BI-FOLD IS 650MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1} !", idx + 1, widthDeduct)
                        Exit For
                    End If
                    If widthDeduct / panelCount > 900 Then
                        Return String.Format("MAXIMUM PANEL WIDTH IS 900MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1} !", idx + 1, widthDeduct)
                        Exit For
                    End If
                Next
            End If
        End If

        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Panel Only" Then
            data.louvreposition = String.Empty
            data.joinedpanels = String.Empty
            data.hingecolour = String.Empty
            data.semiinside = String.Empty
            data.layoutcode = String.Empty
            data.layoutcodecustom = String.Empty
            data.frametype = String.Empty
            data.frameleft = String.Empty : data.frameright = String.Empty
            data.frametop = String.Empty : data.framebottom = String.Empty
            data.bottomtracktype = String.Empty
            data.buildout = String.Empty
            data.buildoutposition = String.Empty
            data.samesizepanel = String.Empty
            data.horizontaltpost = String.Empty

            data.reversehinged = String.Empty
            data.pelmetflat = String.Empty
            data.extrafascia = String.Empty
            data.hingesloose = String.Empty

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            horizontalheight = 0
            gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            headerlength = 0
            panelqty = 1
            trackqty = 0
            tracklength = 0
            hingeqtyperpanel = 0
            panelqtywithhinge = 0
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
            data.louvreposition = String.Empty
            data.joinedpanels = String.Empty
            data.semiinside = String.Empty

            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = String.Empty
            End If

            data.bottomtracktype = String.Empty

            If Not data.frametype = "Insert L 49mm" Then data.buildout = ""

            If Not layoutcode.Contains("T") AndAlso Not layoutcode.Contains("B") AndAlso layoutcode.Contains("C") AndAlso layoutcode.Contains("G") Then
                data.samesizepanel = String.Empty
                gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            End If

            If data.samesizepanel = "Yes" Then
                gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            End If

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            If horizontalheight = 0 Then data.horizontaltpost = String.Empty
            data.reversehinged = String.Empty
            data.pelmetflat = String.Empty
            data.extrafascia = String.Empty

            headerlength = 0

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5

            Dim countL As Integer = 0
            Dim countR As Integer = 0
            countL = layoutcode.Split("L").Length - 1
            countR = layoutcode.Split("R").Length - 1

            panelqtywithhinge = countL + countR
        End If
        If blindname = "Track Bi-fold" Then
            data.louvreposition = ""
            data.joinedpanels = ""
            data.horizontaltpost = ""
            data.horizontaltpostheight = "0"
            data.buildout = ""
            If data.mounting = "Outside" Then data.semiinside = ""

            data.customheaderlength = 0
            tracklength = width
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = String.Empty
            End If
            data.buildout = ""
            data.samesizepanel = String.Empty

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            Dim result1 As Integer = 0
            Dim parts As String() = layoutcode.Split("/"c)
            If parts.Length > 0 Then
                result1 = orderClass.CountMultiLayout(parts(0), New String() {"L", "R", "F"}) - 1
            End If

            Dim result2 As Integer = 0
            If layoutcode.Contains("/") Then
                Dim partss As String() = layoutcode.Split("/"c)
                If partss.Length > 1 Then
                    result2 = orderClass.CountMultiLayout(partss(1), New String() {"L", "R", "F"}) - 1
                End If
            End If

            panelqtywithhinge = result1 + result2

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Track Sliding" Then
            If data.mounting = "Outside" Then data.semiinside = ""
            If data.joinedpanels = "" Then
                data.hingecolour = ""
                data.hingesloose = ""
            End If

            If Not data.layoutcode = "Other" Then data.layoutcodecustom = ""

            data.buildout = ""
            data.samesizepanel = ""

            data.horizontaltpost = "" : data.horizontaltpostheight = 0
            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight1 = 0
            End If
            data.reversehinged = ""

            Dim countM As Integer = 0
            countM = layoutcode.Split("M").Length - 1

            trackqty = 2
            If countM > 0 Then trackqty = 3

            Dim countFF As Integer = 0
            Dim countMM As Integer = 0
            Dim countBB As Integer = 0
            countFF = layoutcode.Split("FF").Length - 1
            countMM = layoutcode.Split("MM").Length - 1
            countBB = layoutcode.Split("BB").Length - 1

            panelqtywithhinge = countFF + countMM + countBB

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Track Sliding Single Track" Then
            If data.mounting = "Outside" Then
                data.semiinside = ""
            End If
            data.louvreposition = ""
            If data.joinedpanels = "" Then
                data.hingecolour = ""
                data.hingesloose = ""
            End If
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = ""
            End If

            data.buildout = ""
            data.samesizepanel = ""

            data.horizontaltpostheight = 0 : data.horizontaltpost = ""
            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If
            data.reversehinged = ""
            trackqty = 1

            Dim countFF As Integer = 0
            Dim countMM As Integer = 0
            Dim countBB As Integer = 0
            countFF = layoutcode.Split("FF").Length - 1
            countMM = layoutcode.Split("MM").Length - 1
            countBB = layoutcode.Split("BB").Length - 1

            panelqtywithhinge = countFF + countMM + countBB

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Fixed" Then
            data.louvreposition = ""
            data.joinedpanels = ""
            data.hingecolour = ""

            data.semiinside = ""
            data.customheaderlength = ""
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = ""
            End If
            data.bottomtracktype = ""
            data.buildout = ""
            data.samesizepanel = ""

            data.horizontaltpostheight = 0 : data.horizontaltpost = ""

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            data.reversehinged = ""
            data.pelmetflat = ""
            data.extrafascia = ""
            data.hingesloose = ""
        End If

        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(designname, data.designid, data.companydetailid)
        Dim squaremetre As Decimal = width * drop / 1000000
        Dim linearmetre As Decimal = width / 1000

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Evolve", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@SemiInsideMount", data.semiinside)
                        thisCmd.Parameters.AddWithValue("@LouvreSize", data.louvresize)
                        thisCmd.Parameters.AddWithValue("@LouvrePosition", data.louvreposition)
                        thisCmd.Parameters.AddWithValue("@HingeColour", data.hingecolour)
                        thisCmd.Parameters.AddWithValue("@MidrailHeight1", midrailheight1)
                        thisCmd.Parameters.AddWithValue("@MidrailHeight2", midrailheight2)
                        thisCmd.Parameters.AddWithValue("@MidrailCritical", data.midrailcritical)
                        thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                        thisCmd.Parameters.AddWithValue("@LayoutCodeCustom", data.layoutcodecustom)
                        thisCmd.Parameters.AddWithValue("@CustomHeaderLength", headerlength)
                        thisCmd.Parameters.AddWithValue("@FrameType", data.frametype)
                        thisCmd.Parameters.AddWithValue("@FrameLeft", data.frameleft)
                        thisCmd.Parameters.AddWithValue("@FrameRight", data.frameright)
                        thisCmd.Parameters.AddWithValue("@FrameTop", data.frametop)
                        thisCmd.Parameters.AddWithValue("@FrameBottom", data.framebottom)
                        thisCmd.Parameters.AddWithValue("@BottomTrackType", data.bottomtracktype)
                        thisCmd.Parameters.AddWithValue("@Buildout", data.buildout)
                        thisCmd.Parameters.AddWithValue("@PanelQty", panelqty)
                        thisCmd.Parameters.AddWithValue("@TrackQty", trackqty)
                        thisCmd.Parameters.AddWithValue("@TrackLength", tracklength)
                        thisCmd.Parameters.AddWithValue("@SameSizePanel", data.samesizepanel)
                        thisCmd.Parameters.AddWithValue("@HingeQtyPerPanel", hingeqtyperpanel)
                        thisCmd.Parameters.AddWithValue("@PanelQtyWithHinge", panelqtywithhinge)
                        thisCmd.Parameters.AddWithValue("@Gap1", gap1)
                        thisCmd.Parameters.AddWithValue("@Gap2", gap2)
                        thisCmd.Parameters.AddWithValue("@Gap3", gap3)
                        thisCmd.Parameters.AddWithValue("@Gap4", gap4)
                        thisCmd.Parameters.AddWithValue("@Gap5", gap5)
                        thisCmd.Parameters.AddWithValue("@HorizontalTPost", data.horizontaltpost)
                        thisCmd.Parameters.AddWithValue("@HorizontalTPostHeight", horizontalheight)
                        thisCmd.Parameters.AddWithValue("@JoinedPanels", data.joinedpanels)
                        thisCmd.Parameters.AddWithValue("@ReverseHinged", data.reversehinged)
                        thisCmd.Parameters.AddWithValue("@PelmetFlat", data.pelmetflat)
                        thisCmd.Parameters.AddWithValue("@ExtraFascia", data.extrafascia)
                        thisCmd.Parameters.AddWithValue("@HingesLoose", data.hingesloose)
                        thisCmd.Parameters.AddWithValue("@TiltrodType", data.tiltrodtype)
                        thisCmd.Parameters.AddWithValue("@TiltrodSplit", data.tiltrodsplit)
                        thisCmd.Parameters.AddWithValue("@SplitHeight1", splitheight1)
                        thisCmd.Parameters.AddWithValue("@SplitHeight2", splitheight2)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If

        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As SqlConnection = New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Evolve", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@SemiInsideMount", data.semiinside)
                    thisCmd.Parameters.AddWithValue("@LouvreSize", data.louvresize)
                    thisCmd.Parameters.AddWithValue("@LouvrePosition", data.louvreposition)
                    thisCmd.Parameters.AddWithValue("@HingeColour", data.hingecolour)
                    thisCmd.Parameters.AddWithValue("@MidrailHeight1", midrailheight1)
                    thisCmd.Parameters.AddWithValue("@MidrailHeight2", midrailheight2)
                    thisCmd.Parameters.AddWithValue("@MidrailCritical", data.midrailcritical)
                    thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                    thisCmd.Parameters.AddWithValue("@LayoutCodeCustom", data.layoutcodecustom)
                    thisCmd.Parameters.AddWithValue("@CustomHeaderLength", headerlength)
                    thisCmd.Parameters.AddWithValue("@FrameType", data.frametype)
                    thisCmd.Parameters.AddWithValue("@FrameLeft", data.frameleft)
                    thisCmd.Parameters.AddWithValue("@FrameRight", data.frameright)
                    thisCmd.Parameters.AddWithValue("@FrameTop", data.frametop)
                    thisCmd.Parameters.AddWithValue("@FrameBottom", data.framebottom)
                    thisCmd.Parameters.AddWithValue("@BottomTrackType", data.bottomtracktype)
                    thisCmd.Parameters.AddWithValue("@Buildout", data.buildout)
                    thisCmd.Parameters.AddWithValue("@PanelQty", panelqty)
                    thisCmd.Parameters.AddWithValue("@TrackQty", trackqty)
                    thisCmd.Parameters.AddWithValue("@TrackLength", tracklength)
                    thisCmd.Parameters.AddWithValue("@SameSizePanel", data.samesizepanel)
                    thisCmd.Parameters.AddWithValue("@HingeQtyPerPanel", hingeqtyperpanel)
                    thisCmd.Parameters.AddWithValue("@PanelQtyWithHinge", panelqtywithhinge)
                    thisCmd.Parameters.AddWithValue("@Gap1", gap1)
                    thisCmd.Parameters.AddWithValue("@Gap2", gap2)
                    thisCmd.Parameters.AddWithValue("@Gap3", gap3)
                    thisCmd.Parameters.AddWithValue("@Gap4", gap4)
                    thisCmd.Parameters.AddWithValue("@Gap5", gap5)
                    thisCmd.Parameters.AddWithValue("@HorizontalTPost", data.horizontaltpost)
                    thisCmd.Parameters.AddWithValue("@HorizontalTPostHeight", horizontalheight)
                    thisCmd.Parameters.AddWithValue("@JoinedPanels", data.joinedpanels)
                    thisCmd.Parameters.AddWithValue("@ReverseHinged", data.reversehinged)
                    thisCmd.Parameters.AddWithValue("@PelmetFlat", data.pelmetflat)
                    thisCmd.Parameters.AddWithValue("@ExtraFascia", data.extrafascia)
                    thisCmd.Parameters.AddWithValue("@HingesLoose", data.hingesloose)
                    thisCmd.Parameters.AddWithValue("@TiltrodType", data.tiltrodtype)
                    thisCmd.Parameters.AddWithValue("@TiltrodSplit", data.tiltrodsplit)
                    thisCmd.Parameters.AddWithValue("@SplitHeight1", splitheight1)
                    thisCmd.Parameters.AddWithValue("@SplitHeight2", splitheight2)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function LineaValanceProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0
        Dim returnlengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "VALANCE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "COLOUR TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If data.fabricinsert = "Yes" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 600 Then Return "MINIMUM WIDTH IS 600MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 2910 Then Return "MAXIMUM WIDTH IS 2910MM !"
        End If
        If String.IsNullOrEmpty(data.brackettype) Then Return "BRACKET TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.isblindin) Then Return "IS BLIND IN IS REQUIRED !"
        If data.mounting = "Face Fit" Then
            If String.IsNullOrEmpty(data.returnposition) Then Return "RETURN POSITION IS REQUIRED FOR FACE FIT MOUNTING !"
        End If
        If Not String.IsNullOrEmpty(data.returnposition) Then
            If String.IsNullOrEmpty(data.returnlength) Then Return "RETURN LENGTH IS REQUIRED !"
            If data.returnlength = "Custom" Then
                If String.IsNullOrEmpty(data.returnlengthvalue) Then
                    If data.subtype.Contains("2 on 1") Then Return "FIRST CORD LENGTH VALUE IS REQUIRED !"
                    Return "CORD RETURN VALUE IS REQUIRED !"
                End If
                If Not Integer.TryParse(data.returnlengthvalue, returnlengthvalue) OrElse returnlengthvalue <= 0 Then Return "PLEASE CHECK YOUR RETURN LENGTH VALUE !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If
        If blindname = "Valance 140mm" Then drop = 140
        If blindname = "Valance 100mm" Then drop = 100

        Dim linearmetre As Decimal = width / 1000

        If String.IsNullOrEmpty(data.fabricinsert) Then
            data.fabrictype = String.Empty : data.fabriccolour = String.Empty
        End If

        If data.returnlength = "Standard" Then
            If data.brackettype = "Single Roller" Then returnlengthvalue = 120
            If data.brackettype = "Dual Roller" Then
                returnlengthvalue = 145
                If width > 2410 Then returnlengthvalue = 180
            End If
            If data.brackettype = "Panel Screen - 3 Tracks" OrElse data.brackettype = "Panel Screen - 4 Tracks" Then returnlengthvalue = 160
            If data.brackettype = "Panel Screen - 5 Tracks" Then returnlengthvalue = 170
            If data.brackettype = "Vertical" Then returnlengthvalue = 120
            If data.brackettype = "Vertical with Extention" Then returnlengthvalue = 190
        End If

        Dim priceproductgroupname As String = designname
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(priceproductgroupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Linea", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@FabricInsert", data.fabricinsert)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@BracketType", data.brackettype)
                        thisCmd.Parameters.AddWithValue("@IsBlindIn", data.isblindin)
                        thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                        thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Linea", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@FabricInsert", data.fabricinsert)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@BracketType", data.brackettype)
                    thisCmd.Parameters.AddWithValue("@IsBlindIn", data.isblindin)
                    thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                    thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function OutdoorProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim controlname As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty
        Dim pricegroupid As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "OUTDOOR TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT IT SUPPORT AT REZA@BIGBLINDS.CO.ID !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If blindname = "Wire Guide" Then
            If String.IsNullOrEmpty(data.brackettype) Then Return "BRACKET TYPE IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" Then
            If blindName = "Wire Guide" AndAlso width > 4800 Then Return "MAXIMUM WIDTH IS 4800MM !"
            If blindName = "Zipper" AndAlso width > 6000 Then Return "MAXIMUM WIDTH IS 6000MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.rolename = "Customer" Then
            If blindName = "Wire Guide" AndAlso drop > 3500 Then Return "MAXIMUM DROP IS 3500MM !"
            If blindName = "Zipper" AndAlso drop > 4500 Then Return "MAXIMUM DROP IS 4500MM !"
        End If
        If controlname = "Aok" OrElse controlname = "Somfy Altus 50 RTS 40/17" Then
            If String.IsNullOrEmpty(data.remote) Then Return "REMOTE TYPE IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If controlname = "Crank" Then
            If String.IsNullOrEmpty(data.controllength) Then Return "CONTROL LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CONTROL LENGTH !"
                If controllengthvalue > 2000 Then Return "MAXIMUM CONTROL LENGTH IS 2000MM !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Zipper" Then data.brackettype = String.Empty

        If controlname = "Crank" Then
            data.remote = String.Empty
            If data.controllength = "Standard" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
            End If
        End If
        If controlname = "Aok" OrElse controlname = "Somfy Altus 50 RTS 40/17" Then
            data.controllength = String.Empty : controllengthvalue = 0
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim priceproductgroupname As String = String.Format("{0} - {1}", designname, blindname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(priceproductgroupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Outdoor", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.remote), CType(DBNull.Value, Object), data.remote))
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@BracketType", data.brackettype)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Outdoor", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.remote), CType(DBNull.Value, Object), data.remote))
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@BracketType", data.brackettype)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso ordertype = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function PanelGlideProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim wandcolour As String = String.Empty
        Dim wandlengthvalue As Integer
        Dim markup As Integer

        Dim linearmetre As Decimal
        Dim squaremetre As Decimal

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PANEL SYSTEM IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "PANEL STYLE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "TRACK COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY ORDER !"
        If qty > 5 Then Return "MAXIMUM QTY ORDER IS 5 !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Panel Only" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 610 Then Return "MINIMUM WIDTH IS 610MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 5410 Then Return "MAXIMUM WIDTH IS 5410MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Panel Only" Then
            If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
            If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP ORDER !"
            If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
                If drop < 600 Then Return "MINIMUM DROP IS 600MM !"
            End If
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If drop > 3200 Then Return "MAXIMUM DROP IS 3200MM !"
            End If
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.stackposition) Then Return "STACK POSITION IS REQUIRED !"
            If String.IsNullOrEmpty(data.wandlength) Then Return "WAND LENGTH IS REQUIRED !"
        End If
        If blindname = "Track Only" AndAlso Not data.wandlength = "Custom" Then Return "THE WAND LENGTH IS REQUIRED. PLEASE SELECT <b>CUSTOM</b> AND ENTER THE WAND LENGTH VALUE. !"
        If blindname = "Complete Set" AndAlso data.wandlength = "Custom" Then
            If String.IsNullOrEmpty(data.wandlengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.wandlengthvalue, wandlengthvalue) OrElse wandlengthvalue <= 0 Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If wandlengthvalue > 1000 Then Return "MAXIMUM WAND LENGTH IS 1000MM !"
        End If
        If blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.wandlengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.wandlengthvalue, wandlengthvalue) OrElse wandlengthvalue <= 0 Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If wandlengthvalue > 1000 Then Return "MAXIMUM WAND LENGTH IS 1000MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.tracktype) Then Return "TRACK IS REQUIRED !"
            If String.IsNullOrEmpty(data.panelqty) Then Return "PANEL IS REQUIRED !"
            If String.IsNullOrEmpty(data.layoutcode) Then Return "LAYOUT CODE IS REQUIRED !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Panel Only" Then
            If tubename = "Plantation" Then
                If String.IsNullOrEmpty(data.batten) Then Return "FRONT BATTEN COLOUR IS REQUIRED !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP ORDER !"
        End If

        If blindname = "Complete Set" Then
            If data.wandlength = "Standard" Then
                wandlengthvalue = Math.Ceiling(drop * 2 / 3)
                If wandlengthvalue > 1000 Then wandlengthvalue = 1000
            End If

            wandcolour = orderClass.GetItemData("SELECT ProductColours.Name FROM ProductColours LEFT JOIN Products ON ProductColours.Id=Products.ColourType WHERE Products.Id='" & data.colourtype & "'")

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000
        End If
        If blindname = "Track Only" Then
            drop = 0
            data.fabrictype = String.Empty : data.fabriccolour = String.Empty

            wandcolour = orderClass.GetItemData("SELECT ProductColours.Name FROM ProductColours LEFT JOIN Products ON ProductColours.Id=Products.ColourType WHERE Products.Id='" & data.colourtype & "'")

            linearmetre = width / 1000
            squaremetre = 0
        End If
        If blindname = "Panel Only" Then
            data.mounting = String.Empty
            data.wandlength = String.Empty : wandlengthvalue = 0
            data.tracktype = String.Empty
            data.layoutcode = String.Empty
            data.panelqty = String.Empty
            data.stackposition = String.Empty

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000
        End If
        If tubename = "Plain" OrElse tubename = "Sewless" Then
            data.batten = String.Empty
        End If

        ' FOR PRICING
        Dim groupfabric As String = orderClass.GetFabricGroup(data.fabrictype)
        If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
            groupfabric = orderClass.GetFabricGroupLocal("Panel", data.fabrictype)
        End If
        Dim groupname As String = String.Format("{0} - {1} - {2}", designname, tubename, groupfabric)
        If blindname = "Track Only" Then groupname = String.Format("{0} - {1}", designname, blindname)

        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_PanelGlide", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                        thisCmd.Parameters.AddWithValue("@WandColour", wandcolour)
                        thisCmd.Parameters.AddWithValue("@WandLength", data.wandlength)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                        thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                        thisCmd.Parameters.AddWithValue("@TrackType", data.tracktype)
                        thisCmd.Parameters.AddWithValue("@PanelQty", If(String.IsNullOrEmpty(data.panelqty), CType(DBNull.Value, Object), data.panelqty))
                        thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" Or data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_PanelGlide", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                    thisCmd.Parameters.AddWithValue("@WandColour", wandcolour)
                    thisCmd.Parameters.AddWithValue("@WandLength", data.wandlength)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                    thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                    thisCmd.Parameters.AddWithValue("@TrackType", data.tracktype)
                    thisCmd.Parameters.AddWithValue("@PanelQty", If(String.IsNullOrEmpty(data.panelqty), CType(DBNull.Value, Object), data.panelqty))
                    thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function PelmetProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim widthb As Integer
        Dim widthc As Integer
        Dim drop As Integer
        Dim dropb As Integer
        Dim dropc As Integer
        Dim returnlengthvalue As Integer
        Dim returnlengthvalueb As Integer
        Dim markup As Integer

        Dim linearmetre As Decimal
        Dim linearmetreb As Decimal
        Dim linearmetrec As Decimal

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "BLIND TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "PELMET TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.layoutcode) Then Return "PELMET LAYOUT IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        End If
        If width > 9999 Then Return "MAXIMUM WIDTH IS 9999MM !"
        If data.layoutcode = "B" OrElse data.layoutcode = "C" OrElse data.layoutcode = "D" Then
            If String.IsNullOrEmpty(data.widthb) Then Return "SECOND WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR SECOND WIDTH !"
            If width + widthb > 9999 Then Return "MAXIMUM TOTAL WIDTH IS 9999MM !"
        End If
        If data.layoutcode = "D" Then
            If String.IsNullOrEmpty(data.widthc) Then Return "THIRD WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthc, widthc) OrElse widthc <= 0 Then Return "PLEASE CHECK YOUR THIRD WIDTH !"
            If width + widthb + widthc > 9999 Then Return "MAXIMUM TOTAL WIDTH IS 9999MM !"
        End If
        If data.mounting = "Face Fit" Then
            If String.IsNullOrEmpty(data.returnposition) Then Return "RETURN POSITION IS REQUIRED !"
        End If
        If data.returnposition = "Left" OrElse data.returnposition = "Both Sides" Then
            If String.IsNullOrEmpty(data.returnlengthvalue) Then Return "RETURN LENGTH (LEFT) IS REQUIRED !"
            If Not Integer.TryParse(data.returnlengthvalue, returnlengthvalue) OrElse returnlengthvalue <= 0 Then Return "PLEASE CHECK YOUR RETURN LENGTH (LEFT) !"
        End If
        If data.returnposition = "Right" OrElse data.returnposition = "Both Sides" Then
            If String.IsNullOrEmpty(data.returnlengthvalueb) Then Return "RETURN LENGTH (RIGHT) IS REQUIRED !"
            If Not Integer.TryParse(data.returnlengthvalueb, returnlengthvalueb) OrElse returnlengthvalueb <= 0 Then Return "PLEASE CHECK YOUR RETURN LENGTH (RIGHT) !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        linearmetre = width / 1000

        If blindname = "Pelmet 140mm" Then drop = 140
        If blindname = "Pelmet 200mm" Then drop = 200

        If data.layoutcode = "A" Then
            widthb = 0 : widthc = 0
        End If
        If data.layoutcode = "B" OrElse data.layoutcode = "C" Then
            dropb = drop
            widthc = 0
            linearmetreb = widthb / 1000
            totalitems = 2
        End If
        If data.layoutcode = "D" Then
            dropb = drop
            dropc = drop
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            totalitems = 3
        End If

        If data.returnposition = "Left" Then returnlengthvalueb = 0
        If data.returnposition = "Right" Then returnlengthvalue = 0

        Dim priceproductgroupname As String = String.Format("{0} - Without Battens", designname)
        If Not String.IsNullOrEmpty(data.batten) Then
            priceproductgroupname = String.Format("{0} - With 2 Battens", designname)
        End If
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(priceproductgroupname, data.designid, pricegroupid)
        Dim priceproductgroupb As String = String.Empty
        Dim priceproductgroupc As String = String.Empty

        If data.layoutcode = "B" OrElse data.layoutcode = "C" Then
            priceproductgroupb = priceproductgroup
        End If
        If data.layoutcode = "D" Then
            priceproductgroupb = priceproductgroup
            priceproductgroupc = priceproductgroup
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Pelmet", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@DropB", dropb)
                        thisCmd.Parameters.AddWithValue("@DropC", dropc)
                        thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                        thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValueB", returnlengthvalueb)
                        thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                        thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemId, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If

        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Pelmet", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@DropB", dropb)
                    thisCmd.Parameters.AddWithValue("@DropC", dropc)
                    thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                    thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValueB", returnlengthvalueb)
                    thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                    thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If orderType = "Builder" AndAlso orderStatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function PrivacyProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PRIVACY TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRIVACY COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If String.IsNullOrEmpty(data.tilterposition) Then Return "TILTER POSITION IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 450 Then Return "MINIMUM WIDTH IS 450MM !"
        End If
        If data.companyid = "2" OrElse (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 2400 Then Return "MAXIMUM WIDTH IS 2400MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If drop < 200 Then Return "MINIMUM DROP IS 200MM !"
        End If
        If data.companyid = "2" OrElse (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop > 2400 Then Return "MAXIMUM DROP IS 2400MM !"
        End If
        If String.IsNullOrEmpty(data.controllength) Then Return "CORD LENGTH IS REQUIRED !"
        If data.controllength = "Custom" Then
            If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CORD LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CORD LENGTH !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If data.controllength = "Standard" Then
            controllengthvalue = Math.Ceiling(drop * 2 / 3)
            If controllengthvalue < 550 Then controllengthvalue = 550
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim priceproductgroupname As String = String.Format("{0} - {1}", designname, blindname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(priceproductgroupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Privacy", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Privacy", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If orderType = "Builder" AndAlso orderStatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function RollerProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim controlname As String = String.Empty
        Dim controltype As String = String.Empty
        Dim colourid As String = String.Empty
        Dim colourname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.controltype) Then controltype = orderClass.GetControlType(data.controltype)
        If Not String.IsNullOrEmpty(data.colourtype) Then colourid = orderClass.GetItemData("SELECT ColourType FROM Products WHERE Id='" & data.colourtype & "'")
        If Not String.IsNullOrEmpty(colourid) Then colourname = orderClass.GetColourName(colourid)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim widthb As Integer
        Dim widthc As Integer
        Dim widthd As Integer
        Dim widthe As Integer
        Dim widthf As Integer
        Dim drop As Integer
        Dim dropb As Integer
        Dim dropc As Integer
        Dim dropd As Integer
        Dim drope As Integer
        Dim dropf As Integer

        Dim controllength As Integer
        Dim controllengthb As Integer
        Dim controllengthc As Integer
        Dim controllengthd As Integer
        Dim controllengthe As Integer
        Dim controllengthf As Integer

        Dim linearmetre As Decimal
        Dim linearmetreb As Decimal
        Dim linearmetrec As Decimal
        Dim linearmetred As Decimal
        Dim linearmetree As Decimal
        Dim linearmetref As Decimal

        Dim squaremetre As Decimal
        Dim squaremetreb As Decimal
        Dim squaremetrec As Decimal
        Dim squaremetred As Decimal
        Dim squaremetree As Decimal
        Dim squaremetref As Decimal

        Dim printing As String = String.Empty
        Dim printingb As String = String.Empty
        Dim printingc As String = String.Empty
        Dim printingd As String = String.Empty
        Dim printinge As String = String.Empty
        Dim printingf As String = String.Empty
        Dim printingg As String = String.Empty
        Dim printingh As String = String.Empty

        Dim totalitems As Integer = 1

        Dim markup As Integer

        Dim chainlength As String = String.Empty
        Dim chainlengthb As String = String.Empty
        Dim chainlengthc As String = String.Empty
        Dim chainlengthd As String = String.Empty
        Dim chainlengthe As String = String.Empty
        Dim chainlengthf As String = String.Empty

        Dim chaintype As String = String.Empty
        Dim chaintypeb As String = String.Empty
        Dim chaintypec As String = String.Empty
        Dim chaintyped As String = String.Empty
        Dim chaintypee As String = String.Empty
        Dim chaintypef As String = String.Empty
        Dim chaintypeg As String = String.Empty
        Dim chaintypeh As String = String.Empty

        Dim bottomname As String = String.Empty
        Dim bottomnameb As String = String.Empty
        Dim bottomnamec As String = String.Empty
        Dim bottomnamed As String = String.Empty
        Dim bottomnamee As String = String.Empty
        Dim bottomnamef As String = String.Empty

        If Not String.IsNullOrEmpty(data.chaincolour) Then
            chaintype = orderClass.GetChainType(data.chaincolour)
            chainlength = orderClass.GetChainLength(data.chaincolour)
        End If
        If Not String.IsNullOrEmpty(data.chaincolourb) Then
            chaintypeb = orderClass.GetChainType(data.chaincolourb)
            chainlengthb = orderClass.GetChainLength(data.chaincolourb)
        End If
        If Not String.IsNullOrEmpty(data.chaincolourc) Then
            chaintypec = orderClass.GetChainType(data.chaincolourc)
            chainlengthc = orderClass.GetChainLength(data.chaincolourc)
        End If
        If Not String.IsNullOrEmpty(data.chaincolourd) Then
            chaintyped = orderClass.GetChainType(data.chaincolourd)
            chainlengthd = orderClass.GetChainLength(data.chaincolourd)
        End If
        If Not String.IsNullOrEmpty(data.chaincoloure) Then
            chaintypee = orderClass.GetChainType(data.chaincoloure)
            chainlengthe = orderClass.GetChainLength(data.chaincoloure)
        End If
        If Not String.IsNullOrEmpty(data.chaincolourf) Then
            chaintypef = orderClass.GetChainType(data.chaincolourf)
            chainlengthf = orderClass.GetChainLength(data.chaincolourf)
        End If

        If Not String.IsNullOrEmpty(data.bottomtype) Then bottomname = orderClass.GetBottomName(data.bottomtype)
        If Not String.IsNullOrEmpty(data.bottomtypeb) Then bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
        If Not String.IsNullOrEmpty(data.bottomtypec) Then bottomnamec = orderClass.GetBottomName(data.bottomtypec)
        If Not String.IsNullOrEmpty(data.bottomtyped) Then bottomnamed = orderClass.GetBottomName(data.bottomtyped)
        If Not String.IsNullOrEmpty(data.bottomtypee) Then bottomnamee = orderClass.GetBottomName(data.bottomtypee)
        If Not String.IsNullOrEmpty(data.bottomtypef) Then bottomnamef = orderClass.GetBottomName(data.bottomtypef)

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "ROLLER TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "TUBE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "BRACKET COLOUR IS REQUIRED !"

        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"

        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If

        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If controltype = "Motorised" AndAlso String.IsNullOrEmpty(data.remote) Then Return "REMOTE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.roll) Then Return "ROLL DIRECTION IS REQUIRED !"
        If blindname = "Single Blind" OrElse blindname = "Wire Guide" OrElse blindname = "Cassette" OrElse blindname = "Dual Blinds" OrElse blindname = "Link 2 Blinds Dependent" OrElse blindname = "Link 3 Blinds Dependent" OrElse blindname = "Link 3 Blinds Independent with Dependent" OrElse blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If String.IsNullOrEmpty(data.controlposition) Then
                If blindname = "Link 3 Blinds Independent with Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then Return "INDEPENDENT POSITION IS REQUIRED !"
                Return "CONTROL POSITION IS REQUIRED !"
            End If
        End If

        If controlname = "Chain" Then
            If String.IsNullOrEmpty(data.chaincolour) Then Return "CHAIN COLOUR IS REQUIRED !"
            If String.IsNullOrEmpty(data.chainstopper) Then Return "CHAIN STOPPER IS REQUIRED !"
            If String.IsNullOrEmpty(data.controllength) Then Return "CHAIN LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If chainlength = "Static" Then
                    If String.IsNullOrEmpty(data.controllengthvalue2) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.controllengthvalue2, controllength) OrElse controllength <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
                End If
                If chainlength = "Flexible" Then
                    If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.controllengthvalue, controllength) OrElse controllength <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
                End If
            End If
        End If
        If Not blindname = "Cassette" Then
            If String.IsNullOrEmpty(data.bottomtype) Then Return "BOTTOM RAIL TYPE IS REQUIRED !"
            If blindname = "Wire Guide" Then
                If bottomname <> "Flat" AndAlso bottomname <> "Flat Mohair" Then
                    Return "BOTTOM TYPE MUST BE FLAT OR FLAT MOHAIR !"
                End If
            End If
            If String.IsNullOrEmpty(data.bottomcolour) Then
                If bottomname = "Trim" Then Return "BOTTOM TRIM STYLE IS REQUIRED !"
                Return "BOTTOM RAIL COLOUR IS REQUIRED !"
            End If
            If bottomname = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoption) Then Return "BOTTOM OPTION FOR BOTTOM FLAT IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 200 Then Return "MINIMUM WIDTH IS 200MM !"
            If controltype = "Motorised" AndAlso width < 700 Then Return "MINIMUM WIDTH FOR MOTORISED IS 700MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 2400 AndAlso blindname = "Cassette" Then Return "MAXIMUM WIDTH IS 2400MM !"
            If width > 2910 Then Return "MAXIMUM WIDTH IS 2910MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If drop < 200 Then Return "MINIMUM DROP IS 200MM !"
        End If
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop > 2200 AndAlso blindname = "Cassette" Then Return "MAXIMUM DROP IS 2200MM !"
            If drop > 3200 Then Return "MAXIMUM DROP IS 3200MM !"
        End If
        If data.companyid = "2" AndAlso data.rolename = "Customer" Then
            squaremetre = width * drop / 1000000
            If tubename.Contains("Gear Reduction") Then
                If width > 1810 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction Hybrid 43mm") Then Return "MAXIMUM WIDTH BLIND FOR GEAR REDUCTION 38MM IS 1810MM !"
                If tubename = "Gear Reduction 38mm" AndAlso width > 1810 Then Return "MAXIMUM WIDTH BLIND FOR GEAR REDUCTION 38MM IS 1810MM !"
                If squaremetre >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm" OrElse tubename = "Gear Reduction Hybrid 43mm" OrElse tubename = "Gear Reduction Hybrid 45mm") Then
                    Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                End If
            End If
            If tubename = "Acmeda 43mm" AndAlso width > 1810 Then Return "MAXIMUM WIDTH FOR ACMEDA 43MM IS 1810MM !"
        End If

        ' START SECOND BLIND
        If blindname = "Dual Blinds" Then
            If String.IsNullOrEmpty(data.fabrictypeb) Then Return "FABRIC TYPE FOR SECOND BLIND IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolourb) Then Return "FABRIC COLOUR FOR SECOND BLIND IS REQUIRED !"
            If String.IsNullOrEmpty(data.rollb) Then Return "ROLL DIRECTION FOR SECOND BLIND IS REQUIRED !"
            If data.roll = "Standard" AndAlso data.rollb = "Standard" Then Return "STANDARD - STANDARD ROLL DIRECTION CANNOT BE USED !"
            If String.IsNullOrEmpty(data.controlpositionb) Then Return "CONTROL POSITION FOR SECOND BLIND IS REQUIRED !"
            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") Then
                If Not data.controlposition = data.controlpositionb Then
                    Return "PLEASE CHECK YOUR CONTROL POSITION. THE CONTROL POSITION MUST BE THE SAME. !"
                End If
            End If
        End If
        If blindname = "Dual Blinds" OrElse blindname = "Link 2 Blinds Independent" OrElse blindname = "DB Link 2 Blinds Independent" Then
            If controltype = "Chain" Then
                If Not String.IsNullOrEmpty(data.chaincolourb) Then
                    If String.IsNullOrEmpty(data.chainstopperb) Then Return "CHAIN STOPPER FOR SECOND BLIND IS REQUIRED !"
                    If String.IsNullOrEmpty(data.controllengthb) Then Return "CHAIN LENGTH FOR SECOND BLIND IS REQUIRED !"
                    If data.controllengthb = "Custom" Then
                        If chainlengthb = "Static" Then
                            If String.IsNullOrEmpty(data.controllengthvalueb2) Then Return "CHAIN LENGTH VALUE FOR SECOND BLIND IS REQUIRED !"
                            If Not Integer.TryParse(data.controllengthvalueb2, controllengthb) OrElse controllengthb <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR SECOND BLIND !"
                        End If
                        If chainlengthb = "Flexible" Then
                            If String.IsNullOrEmpty(data.controllengthvalueb) Then Return "CHAIN LENGTH VALUE FOR SECOND BLIND IS REQUIRED !"
                            If Not Integer.TryParse(data.controllengthvalueb, controllengthb) OrElse controllengthb <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR SECOND BLIND !"
                        End If
                    End If
                End If
                If Not String.IsNullOrEmpty(data.controllengthb) AndAlso String.IsNullOrEmpty(data.chaincolourb) Then
                    Return "CHAIN COLOUR FOR SECOND BLIND IS REQUIRED !"
                End If
            End If
        End If
        If blindname = "Dual Blinds" OrElse blindname = "Link 2 Blinds Dependent" OrElse blindname = "Link 2 Blinds Independent" OrElse blindname = "Link 3 Blinds Dependent" OrElse blindname = "Link 3 Blinds Independent with Dependent" OrElse blindname = "Link 4 Blinds Independent with Dependent" OrElse blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 2 Blinds Independent" OrElse blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If Not String.IsNullOrEmpty(data.bottomtypeb) Then
                If String.IsNullOrEmpty(data.bottomcolourb) Then
                    If bottomnameb = "Trim" Then Return "BOTTOM TRIM STYLE FOR SECOND BLIND IS REQUIRED !"
                    Return "BOTTOM COLOUR FOR SECOND BLIND IS REQUIRED !"
                End If
                If bottomnameb = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoptionb) Then Return "FLAT BOTTOM FOR SECOND BLIND IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.widthb) Then Return "WIDTH FOR SECOND BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR WIDTH FOR SECOND BLIND !"
            If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
                If widthb < 200 Then Return "MINIMUM SECOND WIDTH IS 200MM !"
                If controltype = "Motorised" AndAlso widthb < 700 Then Return "MINIMUM SECOND WIDTH FOR MOTORISED IS 700MM !"
            End If
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If widthb > 2910 Then Return "MAXIMUM SECOND WIDTH IS 2910MM !"
            End If
            If String.IsNullOrEmpty(data.dropb) Then Return "DROP FOR SECOND BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.dropb, dropb) OrElse dropb <= 0 Then Return "PLEASE CHECK YOUR DROP FOR SECOND BLIND !"
            If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
                If dropb < 500 Then Return "MINIMUM SECOND DROP IS 500MM !"
            End If
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If dropb > 3200 Then Return "MAXIMUM SECOND DROP IS 3200MM !"
            End If
            If data.companyid = "2" AndAlso data.rolename = "Customer" Then
                squaremetreb = widthb * dropb / 1000000
                If tubename.Contains("Gear Reduction") Then
                    If widthb > 1810 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction Hybrid 43mm") Then Return "MAXIMUM WIDTH FOR SECOND BLIND GEAR REDUCTION 38MM IS 1810MM !"
                    If squaremetreb >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm") Then
                        Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                    End If
                End If
                If tubename = "Acmeda 43mm" AndAlso widthb > 1810 Then Return "MAXIMUM WIDTH FOR SECOND BLIND ACMEDA 43MM IS 1810MM !"
            End If
        End If
        ' END SECOND BLIND

        ' START THIRD BLIND
        If blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 2 Blinds Independent" Then
            If String.IsNullOrEmpty(data.fabrictypec) Then Return "FABRIC TYPE FOR THRID BLIND IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolourc) Then Return "FABRIC COLOUR FOR THRID BLIND IS REQUIRED !"
            If String.IsNullOrEmpty(data.rollc) Then Return "ROLL DIRECTION FOR THRID BLIND IS REQUIRED !"
        End If
        If blindname = "DB Link 2 Blinds Dependent" Then
            If String.IsNullOrEmpty(data.controlpositionc) Then Return "CONTROL POSITION FOR THRID BLIND IS REQUIRED !"
        End If
        If blindname = "Link 3 Blinds Independent with Dependent" OrElse blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 2 Blinds Independent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If controlname = "Chain" Then
                If Not String.IsNullOrEmpty(data.chaincolourc) Then
                    If String.IsNullOrEmpty(data.chainstopperc) Then Return "CHAIN STOPPER FOR THIRD BLIND IS REQUIRED !"
                    If String.IsNullOrEmpty(data.controllengthc) Then Return "CHAIN LENGTH FOR THIRD BLIND IS REQUIRED !"
                    If data.controllengthc = "Custom" Then
                        If chainlengthc = "Static" Then
                            If String.IsNullOrEmpty(data.controllengthvaluec2) Then Return "CHAIN LENGTH VALUE FOR THIRD BLIND IS REQUIRED !"
                            If Not Integer.TryParse(data.controllengthvaluec2, controllengthc) OrElse controllengthc <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR THIRD BLIND !"
                        End If
                        If chainlengthc = "Flexible" Then
                            If String.IsNullOrEmpty(data.controllengthvaluec) Then Return "CHAIN LENGTH VALUE FOR THIRD BLIND IS REQUIRED !"
                            If Not Integer.TryParse(data.controllengthvaluec, controllengthc) OrElse controllengthc <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR THIRD BLIND !"
                        End If
                    End If
                End If
                If Not String.IsNullOrEmpty(data.controllengthc) AndAlso String.IsNullOrEmpty(data.chaincolourc) Then
                    Return "CHAIN COLOUR FOR THIRD BLIND IS REQUIRED !"
                End If
            End If
        End If

        If blindname = "Link 3 Blinds Dependent" OrElse blindname = "Link 3 Blinds Independent with Dependent" OrElse blindname = "Link 4 Blinds Independent with Dependent" OrElse blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 2 Blinds Independent" OrElse blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If Not String.IsNullOrEmpty(data.bottomtypec) Then
                If String.IsNullOrEmpty(data.bottomcolourc) Then
                    If bottomnamec = "Trim" Then Return "BOTTOM TRIM STYLE FOR THIRD BLIND IS REQUIRED !"
                    Return "BOTTOM COLOUR FOR THIRD BLIND IS REQUIRED !"
                End If
                If bottomnamec = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoptionc) Then Return "FLAT BOTTOM FOR THIRD BLIND IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.widthc) Then Return "WIDTH FOR THIRD BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.widthc, widthc) OrElse widthc <= 0 Then Return "PLEASE CHECK YOUR WIDTH FOR THIRD BLIND !"
            If widthc < 200 Then Return "MINIMUM WIDTH FOR THIRD BLIND IS 200MM !"
            If width > 1810 AndAlso tubename = "Standard" Then Return "FOR NOW, WIDTHS GREATER THAN 1810 CANNOT BE USED WITH THE STANDARD TUBE TYPE !"
            If String.IsNullOrEmpty(data.dropc) Then Return "DROP FOR THIRD BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.dropc, dropc) OrElse dropc <= 0 Then Return "PLEASE CHECK YOUR DROP FOR THIRD BLIND !"
            squaremetrec = widthc * dropc / 1000000
            If tubename.Contains("Gear Reduction") Then
                If data.companyid = "2" Then
                    If tubename = "Gear Reduction 38mm" And widthc > 1810 Then Return "MAXIMUM WIDTH FOR SECOND BLIND GEAR REDUCTION 38MM IS 1810MM !"
                    If squaremetrec >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm") Then
                        Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                    End If
                End If
            End If
        End If
        ' END THIRD BLIND

        ' START FOURTH BLIND
        If blindname = "DB Link 3 Blinds Dependent" Or blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If String.IsNullOrEmpty(data.fabrictyped) Then Return "FABRIC TYPE FOR SECOND ROLLER IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolourd) Then Return "FABRIC COLOUR FOR SECOND ROLLER IS REQUIRED !"
            If String.IsNullOrEmpty(data.rolld) Then Return "ROLL DIRECTION FOR SECOND ROLLER IS REQUIRED !"
        End If
        If blindname = "DB Link 3 Blinds Dependent" Then
            If String.IsNullOrEmpty(data.controlpositiond) Then Return "CONTROL POSITION FOR SECOND ROLLER IS REQUIRED !"
        End If
        If blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If String.IsNullOrEmpty(data.controlpositiond) Then Return "CONTROL POSITION FOR SECOND ROLLER IS REQUIRED !"
            If Not String.IsNullOrEmpty(data.controlpositiond) Then
                If Not data.controlpositiond = data.controlposition Then Return "THE INDEPENDENT POSITION MUST BE THE SAME ON BOTH SIDES OF THE ROLLER !"
            End If
        End If
        If blindname = "DB Link 2 Blinds Independent" OrElse blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If controlname = "Chain" AndAlso Not String.IsNullOrEmpty(data.chaincolourd) Then
                If String.IsNullOrEmpty(data.chainstopperd) Then Return "CHAIN STOPPER FOR FOURTH BLIND IS REQUIRED !"
                If String.IsNullOrEmpty(data.controllengthd) Then Return "CHAIN LENGTH FOR FOURTH BLIND IS REQUIRED !"
                If data.controllengthd = "Custom" Then
                    If chainlengthd = "Static" Then
                        If String.IsNullOrEmpty(data.controllengthvalued2) Then Return "CHAIN LENGTH VALUE FOR FOURTH BLIND IS REQUIRED !"
                        If Not Integer.TryParse(data.controllengthvalued2, controllengthd) OrElse controllengthd <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR FOURTH BLIND !"
                    End If
                    If chainlengthd = "Flexible" Then
                        If String.IsNullOrEmpty(data.controllengthvalued) Then Return "CHAIN LENGTH VALUE FOR FOURTH BLIND IS REQUIRED !"
                        If Not Integer.TryParse(data.controllengthvalued, controllengthd) OrElse controllengthd <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE FOR FOURTH BLIND !"
                    End If
                End If
            End If
        End If
        If blindname = "DB Link 2 Blinds Dependent" OrElse blindname = "DB Link 2 Blinds Independent" OrElse blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If Not String.IsNullOrEmpty(data.bottomtyped) Then
                If String.IsNullOrEmpty(data.bottomcolourd) Then
                    If bottomnamed = "Trim" Then Return "BOTTOM TRIM STYLE FOR FOURTH BLIND IS REQUIRED !"
                    Return "BOTTOM COLOUR FOR FOURTH BLIND IS REQUIRED !"
                End If
                If bottomnamed = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoptiond) Then Return "FLAT BOTTOM FOR FOURTH BLIND IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.widthd) Then Return "WIDTH FOR FOURTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.widthd, widthd) OrElse widthd <= 0 Then Return "PLEASE CHECK YOUR WIDTH FOR FOURTH BLIND !"
            If String.IsNullOrEmpty(data.dropd) Then Return "DROP FOR FOURTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.dropd, dropd) OrElse dropd <= 0 Then Return "PLEASE CHECK YOUR DROP FOR FOURTH BLIND !"
            squaremetred = widthd * dropd / 1000000
            If tubename.Contains("Gear Reduction") Then
                If data.companyid = "2" Then
                    If tubename = "Gear Reduction 38mm" And widthd > 1810 Then Return "MAXIMUM WIDTH FOR SECOND BLIND GEAR REDUCTION 38MM IS 1810MM !"
                    If squaremetred >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm") Then
                        Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                    End If
                End If
            End If
        End If
        ' END FOURTH BLIND

        ' START FIFTH BLIND
        If blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If Not String.IsNullOrEmpty(data.bottomtypee) Then
                If String.IsNullOrEmpty(data.bottomcoloure) Then Return "BOTTOM COLOUR FOR FIFTH BLIND IS REQUIRED !"
                If bottomnamee = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoptione) Then Return "FLAT BOTTOM FOR FIFTH BLIND IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.widthe) Then Return "WIDTH FOR FIFTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.widthe, widthe) OrElse widthe <= 0 Then Return "PLEASE CHECK YOUR WIDTH FOR FIFTH BLIND !"
            If String.IsNullOrEmpty(data.drope) Then Return "DROP FOR FIFTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.drope, drope) OrElse drope <= 0 Then Return "PLEASE CHECK YOUR DROP FOR FIFTH BLIND !"
            squaremetree = widthe * drope / 1000000
            If tubename.Contains("Gear Reduction") Then
                If tubename = "Gear Reduction 38mm" And widthe > 1810 Then Return "MINIMUM WIDTH FOR SECOND BLIND GEAR REDUCTION 38MM IS 1810MM !"
                If squaremetree >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm") Then
                    Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                End If
            End If
        End If
        ' END FIFTH BLIND

        ' START SIXTH BLIND
        If blindname = "DB Link 3 Blinds Dependent" OrElse blindname = "DB Link 3 Blinds Independent with Dependent" Then
            If Not String.IsNullOrEmpty(data.bottomtypef) Then
                If String.IsNullOrEmpty(data.bottomcolourf) Then Return "BOTTOM COLOUR FOR SIXTH BLIND IS REQUIRED !"
                If bottomnamef = "Flat" AndAlso String.IsNullOrEmpty(data.bottomoptionf) Then Return "FLAT BOTTOM FOR SIXTH BLIND IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.widthf) Then Return "WIDTH FOR SIXTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.widthf, widthf) OrElse widthf <= 0 Then Return "PLEASE CHECK YOUR WIDTH FOR SIXTH BLIND !"
            If String.IsNullOrEmpty(data.dropf) Then Return "DROP FOR SIXTH BLIND IS REQUIRED !"
            If Not Integer.TryParse(data.dropf, dropf) OrElse dropf <= 0 Then Return "PLEASE CHECK YOUR DROP FOR SIXTH BLIND !"
            squaremetref = widthf * dropf / 1000000
            If tubename.Contains("Gear Reduction") Then
                If tubename = "Gear Reduction 38mm" And widthe > 1810 Then Return "MINIMUM WIDTH FOR SECOND BLIND GEAR REDUCTION 38MM IS 1810MM !"
                If squaremetree >= 6 AndAlso (tubename = "Gear Reduction 38mm" OrElse tubename = "Gear Reduction 45mm") Then
                    Return "YOUR BLIND AREA EXCEEDS 6 SQM.<br />PLEASE USE <b>GEAR REDUCTION 49MM</b> IF YOU WISH TO CONTINUE USING THE GEAR REDUCTION SYSTEM.<br />OUR ALTERNATIVE RECOMMENDATION:<br />ACMEDA SYSTEM: <b>ACMEDA 49MM</b><br />SUNBOSS SYSTEM: <b>SUNBOSS 43MM</b> OR <b>SUNBOSS 50MM</b>"
                End If
            End If
        End If
        ' END SIXTH BLIND

        If blindname = "Single Blind" AndAlso tubename.Contains("Sunboss") Then
            If String.IsNullOrEmpty(data.bracketsize) Then Return "SUNBOSS BRACKET SIZE IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim priceproductgroup As String = String.Empty
        Dim priceproductgroupb As String = String.Empty
        Dim priceproductgroupc As String = String.Empty
        Dim priceproductgroupd As String = String.Empty
        Dim priceproductgroupe As String = String.Empty
        Dim priceproductgroupf As String = String.Empty

        Dim groupfabric As String = String.Empty
        Dim groupfabricdb As String = String.Empty

        ' CASSETTE CRUD
        If blindname = "Cassette" Then
            data.roll = "Standard"
            data.bottomtype = String.Empty : data.bottomcolour = String.Empty
            data.bottomoption = String.Empty

            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.rollb = String.Empty : data.controlpositionb = String.Empty
            data.bottomtypeb = String.Empty : data.bottomcolourb = String.Empty
            data.bottomoptionb = String.Empty
            widthb = 0 : dropb = 0

            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.printingb = String.Empty
            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If

            data.adjusting = String.Empty
            data.bracketextension = String.Empty

            If controlname = "Chain" Then
                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If

                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                        End If
                    End If
                End If
            End If

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000

            groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            If data.companydetailid = "5" AndAlso data.companydetailid = "6" Then
                groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
            End If

            Dim tubeIstilah As String = "Standard"

            Dim groupName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)
        End If

        ' WIRE GUIDE CRUD
        If blindname = "Wire Guide" Then
            data.roll = "Standard"

            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.rollb = String.Empty : data.controlpositionb = String.Empty
            data.bottomtypeb = String.Empty : data.bottomcolourb = String.Empty
            data.bottomoptionb = String.Empty
            widthb = 0 : dropb = 0

            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.sidechannel = String.Empty

            data.printingb = String.Empty
            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If

            data.adjusting = String.Empty
            data.bracketextension = String.Empty

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty
                data.controllength = String.Empty
                controllength = 0
                data.springassist = String.Empty
            End If

            If controlname = "Chain" Then
                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If

                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                        End If
                    End If
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = String.Empty
            End If
            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000

            groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            If data.companydetailid = "5" AndAlso data.companydetailid = "6" Then
                groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
            End If

            Dim tubeIstilah As String = "Standard"
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"
                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim groupName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)
        End If

        ' REGULAR CRUD
        If blindname = "Single Blind" Then
            data.fabrictypeb = String.Empty : data.fabriccolourb = String.Empty
            data.rollb = String.Empty : data.controlpositionb = String.Empty
            data.bottomtypeb = String.Empty : data.bottomcolourb = String.Empty
            data.bottomoptionb = String.Empty
            widthb = 0 : dropb = 0

            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.printingb = String.Empty
            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If

            data.adjusting = String.Empty
            If Not tubename.Contains("Sunboss") Then
                data.bracketsize = String.Empty
            End If
            If Not tubename.Contains("Gear Reduction") Then
                data.bracketextension = String.Empty
            End If
            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty
                data.controllength = String.Empty
                controllength = 0
                data.springassist = String.Empty
            End If

            If controlname = "Chain" Then
                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)

                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If

                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then
                data.drycontact = String.Empty
                data.sidechannel = String.Empty
            End If
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = String.Empty
            End If
            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"

            linearmetre = width / 1000
            squaremetre = width * drop / 1000000

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If

            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"
                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
        End If

        ' DUAL BLINDS CRUD
        If blindname = "Dual Blinds" Then
            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.bracketsize = String.Empty
            data.toptrack = String.Empty
            data.sidechannel = String.Empty
            data.adjusting = String.Empty
            data.bracketextension = String.Empty

            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)

                data.printing = String.Empty
                data.printingb = String.Empty
            End If

            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If
            If Not tubename.Contains("Sunboss") Then
                data.bracketsize = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty : data.chainstopperb = String.Empty
                data.controllength = String.Empty : data.controllengthb = String.Empty
                controllength = 0 : controllengthb = 0
                data.springassist = String.Empty
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourb) Then
                    data.chaincolourb = data.chaincolour
                    data.controllengthb = data.controllength
                    If data.controllength = "Custom" Then
                        controllengthb = controllength
                    End If
                    data.controllengthvalueb = data.controllengthvalue
                    chaintypeb = orderClass.GetChainType(data.chaincolourb)
                    chainlengthb = orderClass.GetChainLength(data.chaincolourb)
                End If
                If String.IsNullOrEmpty(data.chainstopperb) Then
                    data.chainstopperb = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthb = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropb * 2 / 3)
                    If chainlengthb = "Static" Then
                        controllengthb = 500
                        If stdControlLength > 500 Then controllengthb = 750
                        If stdControlLength > 750 Then controllengthb = 1000
                        If stdControlLength > 1000 Then controllengthb = 1200
                        If stdControlLength > 1200 Then controllengthb = 1500
                    End If
                    If chainlengthb = "Flexible" Then
                        controllengthb = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthb = Math.Ceiling((dropb * 3 / 4) + 80)
                            If chaintypeb = "Continuous" AndAlso data.chainstopperb = "With Stopper" Then
                                controllengthb = Math.Ceiling(dropb * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthb = "Custom" Then
                    controllengthb = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000

            totalitems = 2

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                groupfabricdb = orderClass.GetFabricGroup(data.fabrictypeb)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroupLocal("Roller", data.fabrictypeb)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroup(data.fabrictypeb)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            Dim priceNameDB As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabricdb)

            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
        End If

        If blindname = "Link 2 Blinds Dependent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            data.controlpositionb = String.Empty
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0

            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.bracketsize = String.Empty
            data.toptrack = String.Empty

            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If

            If Not tubename.Contains("Gear Reduction") Then
                data.bracketextension = String.Empty
            End If
            If Not tubename.Contains("Sunboss") Then
                data.adjusting = String.Empty
            End If
            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty
                data.controllength = String.Empty
                controllength = 0
            End If

            If controlname = "Chain" Then
                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then
                data.drycontact = String.Empty
                data.sidechannel = String.Empty
            End If
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000

            totalitems = 2

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
        End If

        If blindname = "Link 2 Blinds Independent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            data.controlposition = "Left" : data.controlpositionb = "Right"

            data.fabrictypec = String.Empty : data.fabriccolourc = String.Empty
            data.rollc = String.Empty : data.controlpositionc = String.Empty
            data.bottomtypec = String.Empty : data.bottomcolourc = String.Empty
            data.bottomoptionc = String.Empty
            widthc = 0 : dropc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.bracketsize = String.Empty
            data.toptrack = String.Empty

            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If

            If Not tubename.Contains("Gear Reduction") Then
                data.bracketextension = String.Empty
            End If
            If Not tubename.Contains("Sunboss") Then
                data.adjusting = String.Empty
            End If
            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chaincolourb = String.Empty
                data.chainstopper = String.Empty : data.chainstopperb = String.Empty
                data.controllength = String.Empty : data.controllengthb = String.Empty
                controllength = 0 : controllengthb = 0
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourb) Then
                    data.chaincolourb = data.chaincolour
                    data.controllengthb = data.controllength
                    data.controllengthvalueb = data.controllengthvalue
                    chaintypeb = orderClass.GetChainType(data.chaincolourb)
                    chainlengthb = orderClass.GetChainLength(data.chaincolourb)
                End If
                If String.IsNullOrEmpty(data.chainstopperb) Then
                    data.chainstopperb = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If tubename.Contains("Gear Reduction") Then
                        stdControlLength = Math.Ceiling(drop * 0.9)
                    End If
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthb = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropb * 2 / 3)
                    If chainlengthb = "Static" Then
                        controllengthb = 500
                        If stdControlLength > 500 Then controllengthb = 750
                        If stdControlLength > 750 Then controllengthb = 1000
                        If stdControlLength > 1000 Then controllengthb = 1200
                        If stdControlLength > 1200 Then controllengthb = 1500
                    End If
                    If chainlengthb = "Flexible" Then
                        controllengthb = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthb = Math.Ceiling((dropb * 3 / 4) + 80)
                            If chaintypeb = "Continuous" AndAlso data.chainstopperb = "With Stopper" Then
                                controllengthb = Math.Ceiling(dropb * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthb = "Custom" Then
                    controllengthb = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty : data.sidechannel = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000

            totalitems = 2

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If

                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
        End If

        If blindname = "Link 3 Blinds Dependent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            data.controlpositionb = String.Empty
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0

            data.fabrictypec = data.fabrictype
            data.fabriccolourc = data.fabriccolour
            data.rollc = data.roll
            data.controlpositionc = String.Empty
            data.chaincolourc = String.Empty
            data.chainstopperc = String.Empty
            data.controllengthc = String.Empty
            controllengthc = 0

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.bracketsize = String.Empty
            data.toptrack = String.Empty

            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If
            If widthc > 1510 OrElse dropc > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingc)
                data.printingc = String.Empty
            End If

            If Not tubename.Contains("Gear Reduction") Then
                data.bracketextension = String.Empty
            End If
            If Not tubename.Contains("Sunboss") Then
                data.adjusting = String.Empty
            End If
            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty
                data.controllength = String.Empty
                controllength = 0
            End If

            If controlname = "Chain" Then
                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty : data.sidechannel = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If
            If String.IsNullOrEmpty(data.bottomtypec) Then
                data.bottomtypec = data.bottomtype
                data.bottomcolourc = data.bottomcolour
                data.bottomoptionc = data.bottomoption
                bottomnamec = orderClass.GetBottomName(data.bottomtypec)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If
            If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                data.bottomoptionc = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
            If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000

            totalitems = 3

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
        End If

        If blindname = "Link 3 Blinds Independent with Dependent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            If data.controlposition = "Left" Then
                data.controlpositionb = String.Empty
                data.controlpositionc = "Right"
            End If
            If data.controlposition = "Right" Then
                data.controlpositionb = String.Empty
                data.controlpositionc = "Left"
            End If
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0

            data.fabrictypec = data.fabrictype
            data.fabriccolourc = data.fabriccolour
            data.rollc = data.roll

            data.fabrictyped = String.Empty : data.fabriccolourd = String.Empty
            data.rolld = String.Empty : data.controlpositiond = String.Empty
            data.bottomtyped = String.Empty : data.bottomcolourd = String.Empty
            data.bottomoptiond = String.Empty
            widthd = 0 : dropd = 0

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.bracketsize = String.Empty
            data.toptrack = String.Empty

            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If
            If widthc > 1510 OrElse dropc > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingc)
                data.printingc = String.Empty
            End If

            If Not tubename.Contains("Gear Reduction") Then
                data.bracketextension = String.Empty
            End If
            If Not tubename.Contains("Sunboss") Then
                data.adjusting = String.Empty
            End If
            If Not tubename.Contains("Acmeda") Then
                data.springassist = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chainstopper = String.Empty : data.chainstopperc = String.Empty
                data.controllength = String.Empty : data.controllengthc = String.Empty
                controllength = 0 : controllengthc = 0
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourc) Then
                    data.chaincolourc = data.chaincolour
                    data.controllengthc = data.controllength
                    chaintypec = orderClass.GetChainType(data.chaincolourc)
                    chainlengthc = orderClass.GetChainLength(data.chaincolourc)
                End If
                If String.IsNullOrEmpty(data.chainstopperc) Then
                    data.chainstopperc = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthc = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropc * 2 / 3)
                    If chainlengthc = "Static" Then
                        controllengthc = 500
                        If stdControlLength > 500 Then controllengthc = 750
                        If stdControlLength > 750 Then controllengthc = 1000
                        If stdControlLength > 1000 Then controllengthc = 1200
                        If stdControlLength > 1200 Then controllengthc = 1500
                    End If
                    If chainlengthc = "Flexible" Then
                        controllengthc = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthc = Math.Ceiling((dropc * 3 / 4) + 80)
                            If chaintypec = "Continuous" AndAlso data.chainstopperc = "With Stopper" Then
                                controllengthc = Math.Ceiling(dropc * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthc = "Custom" Then
                    controllengthc = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty : data.sidechannel = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If String.IsNullOrEmpty(data.bottomtypec) Then
                data.bottomtypec = data.bottomtype
                data.bottomcolourc = data.bottomcolour
                data.bottomoptionc = data.bottomoption
                bottomnamec = orderClass.GetBottomName(data.bottomtypec)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If
            If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                data.bottomoptionc = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
            If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000

            totalitems = 3

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                End If

                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
        End If

        If blindname = "DB Link 2 Blinds Dependent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            data.controlpositionb = String.Empty
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0

            data.fabrictyped = data.fabrictypec
            data.fabriccolourd = data.fabriccolourc
            data.rolld = data.roll : data.controlpositiond = String.Empty

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.toptrack = String.Empty
            data.sidechannel = String.Empty
            data.bracketextension = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If
            If widthc > 1510 OrElse dropc > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingc)
                data.printingc = String.Empty
            End If
            If widthd > 1510 OrElse dropd > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingd)
                data.printingd = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chaincolourc = String.Empty
                data.chainstopper = String.Empty : data.chainstopperc = String.Empty
                data.controllength = String.Empty : data.controllengthc = String.Empty
                controllength = 0 : controllengthc = 0
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourc) Then
                    data.chaincolourc = data.chaincolour
                    data.chainstopperc = data.chainstopper
                    data.controllengthc = data.controllength
                    chaintypec = orderClass.GetChainType(data.chaincolourc)
                    chainlengthc = orderClass.GetChainLength(data.chaincolourc)
                End If
                If String.IsNullOrEmpty(data.chainstopperc) Then
                    data.chainstopperc = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthc = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropc * 2 / 3)
                    If chainlengthc = "Static" Then
                        controllengthc = 500
                        If stdControlLength > 500 Then controllengthc = 750
                        If stdControlLength > 750 Then controllengthc = 1000
                        If stdControlLength > 1000 Then controllengthc = 1200
                        If stdControlLength > 1200 Then controllengthc = 1500
                    End If
                    If chainlengthc = "Flexible" Then
                        controllengthc = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthc = Math.Ceiling((dropc * 3 / 4) + 80)
                            If chaintypec = "Continuous" AndAlso data.chainstopperc = "With Stopper" Then
                                controllengthc = Math.Ceiling(dropc * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthc = "Custom" Then
                    controllengthc = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" OrElse controlname = "Chain" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If String.IsNullOrEmpty(data.bottomtypec) Then
                data.bottomtypec = data.bottomtype
                data.bottomcolourc = data.bottomcolour
                data.bottomoptionc = data.bottomoption
                bottomnamec = orderClass.GetBottomName(data.bottomtypec)
            End If

            If String.IsNullOrEmpty(data.bottomtyped) Then
                data.bottomtyped = data.bottomtype
                data.bottomcolourd = data.bottomcolour
                data.bottomoptiond = data.bottomoption
                bottomnamed = orderClass.GetBottomName(data.bottomtyped)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If
            If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                data.bottomoptionc = ""
            End If
            If Not (bottomnamed = "Flat" OrElse bottomnamed = "Flat Mohair") Then
                data.bottomoptiond = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
            If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"
            If bottomnamed = "Flat Mohair" Then data.bottomoptiond = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            linearmetrec = widthd / 1000
            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000
            squaremetred = widthd * dropd / 1000000

            totalitems = 4

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                groupfabricdb = orderClass.GetFabricGroup(data.fabrictypec)
            End If

            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroupLocal("Roller", data.fabrictypec)
                End If
                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroup(data.fabrictypec)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            Dim priceNameDB As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabricdb)

            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
            priceproductgroupd = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
        End If

        If blindname = "DB Link 2 Blinds Independent" Then
            data.fabrictypeb = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll
            data.controlposition = "Left" : data.controlpositionb = "Right"

            data.controlpositionc = "Left" : data.controlpositiond = "Right"

            data.fabrictyped = data.fabrictypec : data.fabriccolourd = data.fabriccolourc
            data.rolld = data.rollc

            data.fabrictypee = String.Empty : data.fabriccoloure = String.Empty
            data.rolle = String.Empty : data.controlpositione = String.Empty
            data.bottomtypee = String.Empty : data.bottomcoloure = String.Empty
            data.bottomoptione = String.Empty
            widthe = 0 : drope = 0

            data.fabrictypef = String.Empty : data.fabriccolourf = String.Empty
            data.rollf = String.Empty : data.controlpositionf = String.Empty
            data.bottomtypef = String.Empty : data.bottomcolourf = String.Empty
            data.bottomoptionf = String.Empty
            widthf = 0 : dropf = 0

            data.toptrack = String.Empty
            data.sidechannel = String.Empty
            data.bracketextension = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If
            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If
            If widthc > 1510 OrElse dropc > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingc)
                data.printingc = String.Empty
            End If
            If widthd > 1510 OrElse dropd > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingd)
                data.printingd = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote : data.chaincolourb = String.Empty
                data.chaincolourc = String.Empty : data.chaincolourd = String.Empty

                data.chainstopper = String.Empty : data.chainstopperb = String.Empty
                data.chainstopperc = String.Empty : data.chainstopperd = String.Empty

                data.controllength = String.Empty : data.controllengthb = String.Empty
                data.controllengthc = String.Empty : data.controllengthd = String.Empty

                controllength = 0 : controllengthb = 0
                controllengthc = 0 : controllengthd = 0
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourb) Then
                    data.chaincolourb = data.chaincolour
                    data.controllengthb = data.controllength
                    chaintypeb = orderClass.GetChainType(data.chaincolourb)
                    chainlengthb = orderClass.GetChainLength(data.chaincolourb)
                End If
                If String.IsNullOrEmpty(data.chainstopperb) Then
                    data.chainstopperb = data.chainstopper
                End If

                If String.IsNullOrEmpty(data.chaincolourc) Then
                    data.chaincolourc = data.chaincolour
                    data.controllengthc = data.controllength
                    chaintypec = orderClass.GetChainType(data.chaincolourc)
                    chainlengthc = orderClass.GetChainLength(data.chaincolourc)
                End If
                If String.IsNullOrEmpty(data.chainstopperc) Then
                    data.chainstopperc = data.chainstopper
                End If

                If String.IsNullOrEmpty(data.chaincolourd) Then
                    data.chaincolourd = data.chaincolour
                    data.controllengthd = data.controllength
                    chaintyped = orderClass.GetChainType(data.chaincolourd)
                    chainlengthd = orderClass.GetChainLength(data.chaincolourd)
                End If
                If String.IsNullOrEmpty(data.chainstopperd) Then
                    data.chainstopperd = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthb = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropb * 2 / 3)
                    If chainlengthb = "Static" Then
                        controllengthb = 500
                        If stdControlLength > 500 Then controllengthb = 750
                        If stdControlLength > 750 Then controllengthb = 1000
                        If stdControlLength > 1000 Then controllengthb = 1200
                        If stdControlLength > 1200 Then controllengthb = 1500
                    End If
                    If chainlengthb = "Flexible" Then
                        controllengthb = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthb = Math.Ceiling((dropb * 3 / 4) + 80)
                            If chaintypeb = "Continuous" AndAlso data.chainstopperb = "With Stopper" Then
                                controllengthb = Math.Ceiling(dropb * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthc = "Standard" Then
                    Dim stdControlLengthC As Integer = Math.Ceiling(dropc * 2 / 3)
                    If chainlengthc = "Static" Then
                        controllengthc = 500
                        If stdControlLengthC > 500 Then controllengthc = 750
                        If stdControlLengthC > 750 Then controllengthc = 1000
                        If stdControlLengthC > 1000 Then controllengthc = 1200
                        If stdControlLengthC > 1200 Then controllengthc = 1500
                    End If
                    If chainlengthc = "Flexible" Then
                        controllengthc = stdControlLengthC
                        If tubename.Contains("Gear Reduction") Then
                            controllengthc = Math.Ceiling((dropc * 3 / 4) + 80)
                            If chaintypec = "Continuous" AndAlso data.chainstopperc = "With Stopper" Then
                                controllengthc = Math.Ceiling(dropc * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthd = "Standard" Then
                    Dim stdControlLengthD As Integer = Math.Ceiling(dropd * 2 / 3)
                    If chainlengthd = "Static" Then
                        controllengthd = 500
                        If stdControlLengthD > 500 Then controllengthd = 750
                        If stdControlLengthD > 750 Then controllengthd = 1000
                        If stdControlLengthD > 1000 Then controllengthd = 1200
                        If stdControlLengthD > 1200 Then controllengthd = 1500
                    End If
                    If chainlengthd = "Flexible" Then
                        controllengthd = stdControlLengthD
                        If tubename.Contains("Gear Reduction") Then
                            controllengthd = Math.Ceiling((dropd * 3 / 4) + 80)
                            If chaintyped = "Continuous" AndAlso data.chainstopperd = "With Stopper" Then
                                controllengthd = Math.Ceiling(dropd * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthb = "custom" Then
                    controllengthb = controllength
                End If
                If data.controllengthc = "custom" Then
                    controllengthc = controllength
                End If
                If data.controllengthd = "custom" Then
                    controllengthd = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If String.IsNullOrEmpty(data.bottomtypec) Then
                data.bottomtypec = data.bottomtype
                data.bottomcolourc = data.bottomcolour
                data.bottomoptionc = data.bottomoption
                bottomnamec = orderClass.GetBottomName(data.bottomtypec)
            End If

            If String.IsNullOrEmpty(data.bottomtyped) Then
                data.bottomtyped = data.bottomtype
                data.bottomcolourd = data.bottomcolour
                data.bottomoptiond = data.bottomoption
                bottomnamed = orderClass.GetBottomName(data.bottomtyped)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If
            If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                data.bottomoptionc = ""
            End If
            If Not (bottomnamed = "Flat" OrElse bottomnamed = "Flat Mohair") Then
                data.bottomoptiond = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
            If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"
            If bottomnamed = "Flat Mohair" Then data.bottomoptiond = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            linearmetred = widthd / 1000

            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000
            squaremetred = widthd * dropd / 1000000

            totalitems = 4

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                groupfabricdb = orderClass.GetFabricGroup(data.fabrictypec)
            End If
            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroupLocal("Roller", data.fabrictypec)
                End If

                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroup(data.fabrictypec)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            Dim priceNameDB As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabricdb)

            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
            priceproductgroupd = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
        End If

        If blindname = "DB Link 3 Blinds Dependent" Then
            data.fabrictypeb = data.fabrictype
            data.fabrictypec = data.fabrictype
            data.fabriccolourb = data.fabriccolour
            data.fabriccolourc = data.fabriccolour
            data.rollb = data.roll
            data.rollc = data.roll
            data.controlpositionb = String.Empty
            data.controlpositionc = String.Empty
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.chaincolourc = String.Empty : data.chainstopperc = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0
            data.controllengthc = String.Empty : controllengthc = 0

            data.fabrictypee = data.fabrictyped
            data.fabrictypef = data.fabrictyped
            data.fabriccoloure = data.fabriccolourd
            data.fabriccolourf = data.fabriccolourd
            data.chaincoloure = String.Empty : data.chainstoppere = String.Empty
            data.chaincolourf = String.Empty : data.chainstopperf = String.Empty
            data.controllengthe = String.Empty : controllengthe = 0
            data.controllengthf = String.Empty : controllengthf = 0
            data.rolle = data.rolld
            data.rollf = data.rolld
            data.controlpositione = String.Empty
            data.controlpositionf = String.Empty

            data.toptrack = String.Empty
            data.sidechannel = String.Empty
            data.bracketextension = String.Empty

            If width > 1510 AndAlso drop > 1510 Then
                data.printing = String.Empty
            End If
            If widthb > 1510 AndAlso dropb > 1510 Then
                data.printingb = String.Empty
            End If
            If widthc > 1510 AndAlso dropc > 1510 Then
                data.printingc = String.Empty
            End If
            If widthd > 1510 AndAlso dropd > 1510 Then
                data.printingd = String.Empty
            End If
            If widthe > 1510 AndAlso drope > 1510 Then
                data.printinge = String.Empty
            End If
            If widthf > 1510 AndAlso dropf > 1510 Then
                data.printingf = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote
                data.chaincolourd = String.Empty
                data.chainstopper = String.Empty : data.chainstopperd = String.Empty
                data.controllength = String.Empty : data.controllengthd = String.Empty
                controllength = 0 : controllengthd = 0
            End If

            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourd) Then
                    data.chaincolourd = data.chaincolour
                    data.chainstopperd = data.chainstopper
                    data.controllengthd = data.controllength
                    chaintyped = orderClass.GetChainType(data.chaincolourd)
                    chainlengthd = orderClass.GetChainLength(data.chaincolourd)
                End If
                If String.IsNullOrEmpty(data.chainstopperd) Then
                    data.chainstopperd = data.chainstopper
                End If

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthd = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropd * 2 / 3)
                    If chainlengthd = "Static" Then
                        controllengthd = 500
                        If stdControlLength > 500 Then controllengthd = 750
                        If stdControlLength > 750 Then controllengthd = 1000
                        If stdControlLength > 1000 Then controllengthd = 1200
                        If stdControlLength > 1200 Then controllengthd = 1500
                    End If
                    If chainlengthd = "Flexible" Then
                        controllengthd = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthd = Math.Ceiling((dropd * 3 / 4) + 80)
                            If chaintyped = "Continuous" AndAlso data.chainstopperd = "With Stopper" Then
                                controllengthd = Math.Ceiling(dropd * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthd = "Custom" Then
                    controllengthd = controllength
                End If
            End If

            If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" Then
                data.charger = String.Empty
            End If

            If Not controlname.Contains("Alpha") Then
                data.extensioncable = String.Empty
                data.supply = String.Empty
            End If

            If data.companyid = "2" Then data.drycontact = String.Empty
            If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                data.drycontact = String.Empty
            End If

            If String.IsNullOrEmpty(data.bottomtypeb) Then
                data.bottomtypeb = data.bottomtype
                data.bottomcolourb = data.bottomcolour
                data.bottomoptionb = data.bottomoption
                bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
            End If

            If String.IsNullOrEmpty(data.bottomtypec) Then
                data.bottomtypec = data.bottomtype
                data.bottomcolourc = data.bottomcolour
                data.bottomoptionc = data.bottomoption
                bottomnamec = orderClass.GetBottomName(data.bottomtypec)
            End If

            If String.IsNullOrEmpty(data.bottomtyped) Then
                data.bottomtyped = data.bottomtype
                data.bottomcolourd = data.bottomcolour
                data.bottomoptiond = data.bottomoption
                bottomnamed = orderClass.GetBottomName(data.bottomtyped)
            End If

            If String.IsNullOrEmpty(data.bottomtypee) Then
                data.bottomtypee = data.bottomtype
                data.bottomcoloure = data.bottomcolour
                data.bottomoptione = data.bottomoption
                bottomnamee = orderClass.GetBottomName(data.bottomtypee)
            End If

            If String.IsNullOrEmpty(data.bottomtypef) Then
                data.bottomtypef = data.bottomtype
                data.bottomcolourf = data.bottomcolour
                data.bottomoptionf = data.bottomoption
                bottomnamef = orderClass.GetBottomName(data.bottomtypef)
            End If

            If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                data.bottomoption = ""
            End If
            If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                data.bottomoptionb = ""
            End If
            If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                data.bottomoptionc = ""
            End If
            If Not (bottomnamed = "Flat" OrElse bottomnamed = "Flat Mohair") Then
                data.bottomoptiond = ""
            End If
            If Not (bottomnamee = "Flat" OrElse bottomnamee = "Flat Mohair") Then
                data.bottomoptione = ""
            End If
            If Not (bottomnamef = "Flat" OrElse bottomnamef = "Flat Mohair") Then
                data.bottomoptionf = ""
            End If

            If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
            If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
            If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"
            If bottomnamed = "Flat Mohair" Then data.bottomoptiond = "Fabric on Front"
            If bottomnamee = "Flat Mohair" Then data.bottomoptione = "Fabric on Front"
            If bottomnamef = "Flat Mohair" Then data.bottomoptionf = "Fabric on Front"

            If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                data.adjusting = String.Empty
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            linearmetrec = widthd / 1000
            linearmetree = widthe / 1000
            linearmetref = widthf / 1000

            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000
            squaremetred = widthd * dropd / 1000000
            squaremetree = widthe * drope / 1000000
            squaremetref = widthf * dropf / 1000000

            totalitems = 6

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                groupfabricdb = orderClass.GetFabricGroup(data.fabrictyped)
            End If

            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroupLocal("Roller", data.fabrictyped)
                End If

                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictyped)
                    groupfabricdb = orderClass.GetFabricGroup(data.fabrictyped)
                End If
            End If

            Dim priceName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            Dim priceNameDB As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabricdb)

            priceproductgroup = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(priceName, data.designid, pricegroupid)
            priceproductgroupd = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
            priceproductgroupe = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
            priceproductgroupf = orderClass.GetPriceProductGroupId(priceNameDB, data.designid, pricegroupid)
        End If

        If blindname = "DB Link 3 Blinds Independent with Dependent" Then
            data.fabrictypeb = data.fabrictype : data.fabriccolourb = data.fabriccolour
            data.rollb = data.roll : data.controlpositionb = String.Empty
            data.chaincolourb = String.Empty : data.chainstopperb = String.Empty
            data.controllengthb = String.Empty : controllengthb = 0

            data.fabrictypec = data.fabrictype : data.fabriccolourc = data.fabriccolour
            data.rollc = data.roll
            data.controlpositionc = "Right"
            If data.controlposition = "Right" Then data.controlpositionc = "Left"

            data.fabrictypee = data.fabrictyped : data.fabriccoloure = data.fabriccolourd
            data.rolle = data.rolld : data.controlpositione = String.Empty
            data.chaincoloure = String.Empty : data.chainstoppere = String.Empty
            data.controllengthe = String.Empty : controllengthe = 0

            data.fabrictypef = data.fabrictyped : data.fabriccolourf = data.fabriccolourd
            data.rollf = data.rolld
            data.controlpositionf = "Right"
            If data.controlpositiond = "Right" Then data.controlpositionf = "Left"

            data.sidechannel = String.Empty

            data.printingb = String.Empty
            data.printingc = String.Empty
            data.printingd = String.Empty
            data.printinge = String.Empty
            data.printingf = String.Empty
            data.printingg = String.Empty
            data.printingh = String.Empty

            If width > 1510 OrElse drop > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printing)
                data.printing = String.Empty
            End If

            If widthb > 1510 OrElse dropb > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingb)
                data.printingb = String.Empty
            End If

            If widthc > 1510 OrElse dropc > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingc)
                data.printingc = String.Empty
            End If

            If widthd > 1510 OrElse dropd > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingd)
                data.printingd = String.Empty
            End If

            If widthe > 1510 OrElse drope > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printinge)
                data.printinge = String.Empty
            End If

            If widthf > 1510 OrElse dropf > 1510 Then
                orderClass.DeleteFilePrinting(data.orderid, data.printingf)
                data.printingf = String.Empty
            End If

            If controltype = "Motorised" Then
                data.chaincolour = data.remote : data.chaincolourc = String.Empty
                data.chaincolourd = String.Empty : data.chaincolourf = String.Empty
                data.chainstopper = String.Empty : data.chainstopperc = String.Empty
                data.chainstopperd = String.Empty : data.chainstopperf = String.Empty
                data.controllength = String.Empty : data.controllengthc = String.Empty
                data.controllengthd = String.Empty : data.controllengthf = String.Empty
                controllength = 0 : controllengthc = 0 : controllengthd = 0 : controllengthe = 0 : controllengthf = 0
                data.springassist = String.Empty
            End If

            If controltype = "Chain" Then
                If String.IsNullOrEmpty(data.chaincolourc) Then
                    data.chaincolourc = data.chaincolour
                    data.chainstopperc = data.chainstopper
                    data.controllengthc = data.controllength
                    chaintypec = orderClass.GetChainType(data.chaincolourc)
                    chainlengthc = orderClass.GetChainLength(data.chaincolourc)
                End If
                If String.IsNullOrEmpty(data.chainstopperc) Then
                    data.chainstopperc = data.chainstopper
                End If

                If String.IsNullOrEmpty(data.chaincolourd) Then
                    data.chaincolourd = data.chaincolour
                    data.chainstopperd = data.chainstopper
                    data.controllengthd = data.controllength
                    chaintyped = orderClass.GetChainType(data.chaincolourd)
                    chainlengthd = orderClass.GetChainLength(data.chaincolourd)
                End If
                If String.IsNullOrEmpty(data.chainstopperd) Then
                    data.chainstopperd = data.chainstopper
                End If

                If String.IsNullOrEmpty(data.chaincolourf) Then
                    data.chaincolourf = data.chaincolour
                    data.chainstopperf = data.chainstopper
                    data.controllengthf = data.controllength
                    chaintypef = orderClass.GetChainType(data.chaincolourf)
                    chainlengthf = orderClass.GetChainLength(data.chaincolourf)
                End If
                If String.IsNullOrEmpty(data.chainstopperd) Then
                    data.chainstopperd = data.chainstopper
                End If

                If Not tubename = "Acmeda 49mm" Then data.springassist = String.Empty

                If data.controllength = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                    If chainlength = "Static" Then
                        controllength = 500
                        If stdControlLength > 500 Then controllength = 750
                        If stdControlLength > 750 Then controllength = 1000
                        If stdControlLength > 1000 Then controllength = 1200
                        If stdControlLength > 1200 Then controllength = 1500
                    End If
                    If chainlength = "Flexible" Then
                        controllength = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllength = Math.Ceiling((drop * 3 / 4) + 80)
                            If chaintype = "Continuous" AndAlso data.chainstopper = "With Stopper" Then
                                controllength = Math.Ceiling(drop * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthc = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropc * 2 / 3)
                    If chainlengthc = "Static" Then
                        controllengthc = 500
                        If stdControlLength > 500 Then controllengthc = 750
                        If stdControlLength > 750 Then controllengthc = 1000
                        If stdControlLength > 1000 Then controllengthc = 1200
                        If stdControlLength > 1200 Then controllengthc = 1500
                    End If
                    If chainlengthc = "Flexible" Then
                        controllengthc = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthc = Math.Ceiling((dropc * 3 / 4) + 80)
                            If chaintypec = "Continuous" AndAlso data.chainstopperc = "With Stopper" Then
                                controllengthc = Math.Ceiling(dropc * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthd = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropd * 2 / 3)
                    If chainlengthd = "Static" Then
                        controllengthd = 500
                        If stdControlLength > 500 Then controllengthd = 750
                        If stdControlLength > 750 Then controllengthd = 1000
                        If stdControlLength > 1000 Then controllengthd = 1200
                        If stdControlLength > 1200 Then controllengthd = 1500
                    End If
                    If chainlengthd = "Flexible" Then
                        controllengthd = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthd = Math.Ceiling((dropd * 3 / 4) + 80)
                            If chaintyped = "Continuous" AndAlso data.chainstopperd = "With Stopper" Then
                                controllengthd = Math.Ceiling(dropd * 0.9)
                            End If
                        End If
                    End If
                End If
                If data.controllengthf = "Standard" Then
                    Dim stdControlLength As Integer = Math.Ceiling(dropf * 2 / 3)
                    If chainlengthf = "Static" Then
                        controllengthf = 500
                        If stdControlLength > 500 Then controllengthf = 750
                        If stdControlLength > 750 Then controllengthf = 1000
                        If stdControlLength > 1000 Then controllengthf = 1200
                        If stdControlLength > 1200 Then controllengthf = 1500
                    End If
                    If chainlengthf = "Flexible" Then
                        controllengthf = stdControlLength
                        If tubename.Contains("Gear Reduction") Then
                            controllengthf = Math.Ceiling((dropf * 3 / 4) + 80)
                            If chaintypef = "Continuous" AndAlso data.chainstopperf = "With Stopper" Then
                                controllengthf = Math.Ceiling(dropf * 0.9)
                            End If
                        End If
                    End If
                End If

                If data.controllengthc = "Custom" Then
                    controllengthc = controllength
                End If
                If data.controllengthd = "Custom" Then
                    controllengthd = controllength
                End If
                If data.controllengthf = "Custom" Then
                    controllengthf = controllength
                End If

                If controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "LSN40" OrElse controlname = "Battery Remote" OrElse controlname = "240V (Hardwired) Remote" Then
                    data.charger = String.Empty
                End If

                If Not controlname.Contains("Alpha") Then
                    data.extensioncable = String.Empty
                    data.supply = String.Empty
                End If

                If data.companyid = "2" Then data.drycontact = String.Empty
                If controlname.Contains("Alpha") OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Chain" Then
                    data.drycontact = String.Empty
                End If

                If String.IsNullOrEmpty(data.bottomtypeb) Then
                    data.bottomtypeb = data.bottomtype
                    data.bottomcolourb = data.bottomcolour
                    data.bottomoptionb = data.bottomoption
                    bottomnameb = orderClass.GetBottomName(data.bottomtypeb)
                End If

                If String.IsNullOrEmpty(data.bottomtypec) Then
                    data.bottomtypec = data.bottomtype
                    data.bottomcolourc = data.bottomcolour
                    data.bottomoptionc = data.bottomoption
                    bottomnamec = orderClass.GetBottomName(data.bottomtypec)
                End If

                If String.IsNullOrEmpty(data.bottomtyped) Then
                    data.bottomtyped = data.bottomtype
                    data.bottomcolourd = data.bottomcolour
                    data.bottomoptiond = data.bottomoption
                    bottomnamed = orderClass.GetBottomName(data.bottomtyped)
                End If

                If String.IsNullOrEmpty(data.bottomtypee) Then
                    data.bottomtypee = data.bottomtype
                    data.bottomcoloure = data.bottomcolour
                    data.bottomoptione = data.bottomoption
                    bottomnamee = orderClass.GetBottomName(data.bottomtypee)
                End If

                If String.IsNullOrEmpty(data.bottomtypef) Then
                    data.bottomtypef = data.bottomtype
                    data.bottomcolourf = data.bottomcolour
                    data.bottomoptionf = data.bottomoption
                    bottomnamef = orderClass.GetBottomName(data.bottomtypef)
                End If

                If Not (bottomname = "Flat" OrElse bottomname = "Flat Mohair") Then
                    data.bottomoption = ""
                End If
                If Not (bottomnameb = "Flat" OrElse bottomnameb = "Flat Mohair") Then
                    data.bottomoptionb = ""
                End If
                If Not (bottomnamec = "Flat" OrElse bottomnamec = "Flat Mohair") Then
                    data.bottomoptionc = ""
                End If
                If Not (bottomnamed = "Flat" OrElse bottomnamed = "Flat Mohair") Then
                    data.bottomoptiond = ""
                End If
                If Not (bottomnamee = "Flat" OrElse bottomnamee = "Flat Mohair") Then
                    data.bottomoptione = ""
                End If
                If Not (bottomnamef = "Flat" OrElse bottomnamef = "Flat Mohair") Then
                    data.bottomoptionf = ""
                End If

                If bottomname = "Flat Mohair" Then data.bottomoption = "Fabric on Front"
                If bottomnameb = "Flat Mohair" Then data.bottomoptionb = "Fabric on Front"
                If bottomnamec = "Flat Mohair" Then data.bottomoptionc = "Fabric on Front"
                If bottomnamed = "Flat Mohair" Then data.bottomoptiond = "Fabric on Front"
                If bottomnamee = "Flat Mohair" Then data.bottomoptione = "Fabric on Front"
                If bottomnamef = "Flat Mohair" Then data.bottomoptionf = "Fabric on Front"

                If tubename.Contains("Gear Reduction") OrElse tubename.Contains("Acmeda") OrElse tubename = "Standard" Then
                    data.adjusting = String.Empty
                End If
            End If

            linearmetre = width / 1000
            linearmetreb = widthb / 1000
            linearmetrec = widthc / 1000
            linearmetrec = widthd / 1000
            linearmetree = widthe / 1000
            linearmetref = widthf / 1000

            squaremetre = width * drop / 1000000
            squaremetreb = widthb * dropb / 1000000
            squaremetrec = widthc * dropc / 1000000
            squaremetred = widthd * dropd / 1000000
            squaremetree = widthe * drope / 1000000
            squaremetref = widthf * dropf / 1000000

            totalitems = 6

            Dim tubeIstilah As String = String.Empty
            If data.companyid = "2" Then
                tubeIstilah = String.Empty

                If tubename = "Standard" Then tubeIstilah = "Standard"
                If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                groupfabric = orderClass.GetFabricGroup(data.fabrictype)
                groupfabricdb = orderClass.GetFabricGroup(data.fabrictyped)
            End If

            If data.companyid = "3" Then
                If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
                    tubeIstilah = String.Empty
                    If tubename = "Gear Reduction 38mm" Then tubeIstilah = "Light"
                    If tubename = "Gear Reduction 45mm" Then tubeIstilah = "Standard"
                    If tubename = "Gear Reduction 49mm" Then tubeIstilah = "Heavy Duty"

                    If data.customerid = "902" OrElse data.customerid = "953" Then tubeIstilah = "Light"

                    groupfabric = orderClass.GetFabricGroupLocal("Roller", data.fabrictype)
                    groupfabricdb = orderClass.GetFabricGroupLocal("Roller", data.fabrictyped)
                End If

                If data.companydetailid = "8" Then
                    tubeIstilah = String.Empty

                    If tubename = "Standard" Then tubeIstilah = "Standard"
                    If tubename.Contains("Gear Reduction") Then tubeIstilah = "Gear Reduction"
                    If tubename.Contains("Sunboss") Then tubeIstilah = "Sunboss"
                    If tubename.Contains("Acmeda") Then tubeIstilah = "Acmeda"

                    groupfabric = orderClass.GetFabricGroup(data.fabrictyped)
                    groupfabricdb = orderClass.GetFabricGroup(data.fabrictyped)
                End If
            End If

            Dim groupName As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabric)
            Dim groupNameDB As String = String.Format("{0} - {1} - {2}", designname, tubeIstilah, groupfabricdb)

            priceproductgroup = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)
            priceproductgroupb = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)
            priceproductgroupc = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)
            priceproductgroupd = orderClass.GetPriceProductGroupId(groupNameDB, data.designid, pricegroupid)
            priceproductgroupe = orderClass.GetPriceProductGroupId(groupNameDB, data.designid, pricegroupid)
            priceproductgroupf = orderClass.GetPriceProductGroupId(groupNameDB, data.designid, pricegroupid)
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Roller", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                        thisCmd.Parameters.AddWithValue("@FabricIdC", If(String.IsNullOrEmpty(data.fabrictypec), CType(DBNull.Value, Object), data.fabrictypec))
                        thisCmd.Parameters.AddWithValue("@FabricIdD", If(String.IsNullOrEmpty(data.fabrictyped), CType(DBNull.Value, Object), data.fabrictyped))
                        thisCmd.Parameters.AddWithValue("@FabricIdE", If(String.IsNullOrEmpty(data.fabrictypee), CType(DBNull.Value, Object), data.fabrictypee))
                        thisCmd.Parameters.AddWithValue("@FabricIdF", If(String.IsNullOrEmpty(data.fabrictypef), CType(DBNull.Value, Object), data.fabrictypef))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdC", If(String.IsNullOrEmpty(data.fabriccolourc), CType(DBNull.Value, Object), data.fabriccolourc))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdD", If(String.IsNullOrEmpty(data.fabriccolourd), CType(DBNull.Value, Object), data.fabriccolourd))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdE", If(String.IsNullOrEmpty(data.fabriccoloure), CType(DBNull.Value, Object), data.fabriccoloure))
                        thisCmd.Parameters.AddWithValue("@FabricColourIdF", If(String.IsNullOrEmpty(data.fabriccolourf), CType(DBNull.Value, Object), data.fabriccolourf))
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@ChainIdB", If(String.IsNullOrEmpty(data.chaincolourb), CType(DBNull.Value, Object), data.chaincolourb))
                        thisCmd.Parameters.AddWithValue("@ChainIdC", If(String.IsNullOrEmpty(data.chaincolourc), CType(DBNull.Value, Object), data.chaincolourc))
                        thisCmd.Parameters.AddWithValue("@ChainIdD", If(String.IsNullOrEmpty(data.chaincolourd), CType(DBNull.Value, Object), data.chaincolourd))
                        thisCmd.Parameters.AddWithValue("@ChainIdE", If(String.IsNullOrEmpty(data.chaincoloure), CType(DBNull.Value, Object), data.chaincoloure))
                        thisCmd.Parameters.AddWithValue("@ChainIdF", If(String.IsNullOrEmpty(data.chaincolourf), CType(DBNull.Value, Object), data.chaincolourf))
                        thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                        thisCmd.Parameters.AddWithValue("@BottomIdB", If(String.IsNullOrEmpty(data.bottomtypeb), CType(DBNull.Value, Object), data.bottomtypeb))
                        thisCmd.Parameters.AddWithValue("@BottomIdC", If(String.IsNullOrEmpty(data.bottomtypec), CType(DBNull.Value, Object), data.bottomtypec))
                        thisCmd.Parameters.AddWithValue("@BottomIdD", If(String.IsNullOrEmpty(data.bottomtyped), CType(DBNull.Value, Object), data.bottomtyped))
                        thisCmd.Parameters.AddWithValue("@BottomIdE", If(String.IsNullOrEmpty(data.bottomtypee), CType(DBNull.Value, Object), data.bottomtypee))
                        thisCmd.Parameters.AddWithValue("@BottomIdF", If(String.IsNullOrEmpty(data.bottomtypef), CType(DBNull.Value, Object), data.bottomtypef))
                        thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                        thisCmd.Parameters.AddWithValue("@BottomColourIdB", If(String.IsNullOrEmpty(data.bottomcolourb), CType(DBNull.Value, Object), data.bottomcolourb))
                        thisCmd.Parameters.AddWithValue("@BottomColourIdC", If(String.IsNullOrEmpty(data.bottomcolourc), CType(DBNull.Value, Object), data.bottomcolourc))
                        thisCmd.Parameters.AddWithValue("@BottomColourIdD", If(String.IsNullOrEmpty(data.bottomcolourd), CType(DBNull.Value, Object), data.bottomcolourd))
                        thisCmd.Parameters.AddWithValue("@BottomColourIdE", If(String.IsNullOrEmpty(data.bottomcoloure), CType(DBNull.Value, Object), data.bottomcoloure))
                        thisCmd.Parameters.AddWithValue("@BottomColourIdF", If(String.IsNullOrEmpty(data.bottomcolourf), CType(DBNull.Value, Object), data.bottomcolourf))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdD", If(String.IsNullOrEmpty(priceproductgroupd), CType(DBNull.Value, Object), priceproductgroupd))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdE", If(String.IsNullOrEmpty(priceproductgroupe), CType(DBNull.Value, Object), priceproductgroupe))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdF", If(String.IsNullOrEmpty(priceproductgroupf), CType(DBNull.Value, Object), priceproductgroupf))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                        thisCmd.Parameters.AddWithValue("@WidthD", widthd)
                        thisCmd.Parameters.AddWithValue("@WidthE", widthe)
                        thisCmd.Parameters.AddWithValue("@WidthF", widthf)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@DropB", dropb)
                        thisCmd.Parameters.AddWithValue("@DropC", dropc)
                        thisCmd.Parameters.AddWithValue("@DropD", dropd)
                        thisCmd.Parameters.AddWithValue("@DropE", drope)
                        thisCmd.Parameters.AddWithValue("@DropF", dropf)
                        thisCmd.Parameters.AddWithValue("@Roll", data.roll)
                        thisCmd.Parameters.AddWithValue("@RollB", data.rollb)
                        thisCmd.Parameters.AddWithValue("@RollC", data.rollc)
                        thisCmd.Parameters.AddWithValue("@RollD", data.rolld)
                        thisCmd.Parameters.AddWithValue("@RollE", data.rolle)
                        thisCmd.Parameters.AddWithValue("@RollF", data.rollf)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlPositionB", data.controlpositionb)
                        thisCmd.Parameters.AddWithValue("@ControlPositionC", data.controlpositionc)
                        thisCmd.Parameters.AddWithValue("@ControlPositionD", data.controlpositiond)
                        thisCmd.Parameters.AddWithValue("@ControlPositionE", data.controlpositione)
                        thisCmd.Parameters.AddWithValue("@ControlPositionF", data.controlpositionf)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthC", data.controllengthc)
                        thisCmd.Parameters.AddWithValue("@ControlLengthD", data.controllengthd)
                        thisCmd.Parameters.AddWithValue("@ControlLengthE", data.controllengthe)
                        thisCmd.Parameters.AddWithValue("@ControlLengthF", data.controllengthf)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueC", controllengthc)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueD", controllengthd)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueE", controllengthe)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueF", controllengthf)
                        thisCmd.Parameters.AddWithValue("@ChainStopper", data.chainstopper)
                        thisCmd.Parameters.AddWithValue("@ChainStopperB", data.chainstopperb)
                        thisCmd.Parameters.AddWithValue("@ChainStopperC", data.chainstopperc)
                        thisCmd.Parameters.AddWithValue("@ChainStopperD", data.chainstopperd)
                        thisCmd.Parameters.AddWithValue("@ChainStopperE", data.chainstoppere)
                        thisCmd.Parameters.AddWithValue("@ChainStopperF", data.chainstopperf)
                        thisCmd.Parameters.AddWithValue("@FlatOption", data.bottomoption)
                        thisCmd.Parameters.AddWithValue("@FlatOptionB", data.bottomoptionb)
                        thisCmd.Parameters.AddWithValue("@FlatOptionC", data.bottomoptionc)
                        thisCmd.Parameters.AddWithValue("@FlatOptionD", data.bottomoptiond)
                        thisCmd.Parameters.AddWithValue("@FlatOptionE", data.bottomoptione)
                        thisCmd.Parameters.AddWithValue("@FlatOptionF", data.bottomoptionf)
                        thisCmd.Parameters.AddWithValue("@TopTrack", data.toptrack)
                        thisCmd.Parameters.AddWithValue("@SideChannel", data.sidechannel)
                        thisCmd.Parameters.AddWithValue("@BracketSize", If(String.IsNullOrEmpty(data.bracketsize), CType(DBNull.Value, Object), data.bracketsize))
                        thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                        thisCmd.Parameters.AddWithValue("@SpringAssist", data.springassist)
                        thisCmd.Parameters.AddWithValue("@Adjusting", data.adjusting)
                        thisCmd.Parameters.AddWithValue("@DryContact", data.drycontact)
                        thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                        thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                        thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                        thisCmd.Parameters.AddWithValue("@LinearMetreD", linearmetred)
                        thisCmd.Parameters.AddWithValue("@LinearMetreE", linearmetree)
                        thisCmd.Parameters.AddWithValue("@LinearMetreF", linearmetref)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                        thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                        thisCmd.Parameters.AddWithValue("@SquareMetreD", squaremetred)
                        thisCmd.Parameters.AddWithValue("@SquareMetreE", squaremetree)
                        thisCmd.Parameters.AddWithValue("@SquareMetreF", squaremetref)
                        thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                        thisCmd.Parameters.AddWithValue("@PrintingB", data.printingb)
                        thisCmd.Parameters.AddWithValue("@PrintingC", data.printingc)
                        thisCmd.Parameters.AddWithValue("@PrintingD", data.printingd)
                        thisCmd.Parameters.AddWithValue("@PrintingE", data.printinge)
                        thisCmd.Parameters.AddWithValue("@PrintingF", data.printingf)
                        thisCmd.Parameters.AddWithValue("@PrintingG", data.printingg)
                        thisCmd.Parameters.AddWithValue("@PrintingH", data.printingh)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As SqlConnection = New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Roller", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricIdB", If(String.IsNullOrEmpty(data.fabrictypeb), CType(DBNull.Value, Object), data.fabrictypeb))
                    thisCmd.Parameters.AddWithValue("@FabricIdC", If(String.IsNullOrEmpty(data.fabrictypec), CType(DBNull.Value, Object), data.fabrictypec))
                    thisCmd.Parameters.AddWithValue("@FabricIdD", If(String.IsNullOrEmpty(data.fabrictyped), CType(DBNull.Value, Object), data.fabrictyped))
                    thisCmd.Parameters.AddWithValue("@FabricIdE", If(String.IsNullOrEmpty(data.fabrictypee), CType(DBNull.Value, Object), data.fabrictypee))
                    thisCmd.Parameters.AddWithValue("@FabricIdF", If(String.IsNullOrEmpty(data.fabrictypef), CType(DBNull.Value, Object), data.fabrictypef))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdB", If(String.IsNullOrEmpty(data.fabriccolourb), CType(DBNull.Value, Object), data.fabriccolourb))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdC", If(String.IsNullOrEmpty(data.fabriccolourc), CType(DBNull.Value, Object), data.fabriccolourc))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdD", If(String.IsNullOrEmpty(data.fabriccolourd), CType(DBNull.Value, Object), data.fabriccolourd))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdE", If(String.IsNullOrEmpty(data.fabriccoloure), CType(DBNull.Value, Object), data.fabriccoloure))
                    thisCmd.Parameters.AddWithValue("@FabricColourIdF", If(String.IsNullOrEmpty(data.fabriccolourf), CType(DBNull.Value, Object), data.fabriccolourf))
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@ChainIdB", If(String.IsNullOrEmpty(data.chaincolourb), CType(DBNull.Value, Object), data.chaincolourb))
                    thisCmd.Parameters.AddWithValue("@ChainIdC", If(String.IsNullOrEmpty(data.chaincolourc), CType(DBNull.Value, Object), data.chaincolourc))
                    thisCmd.Parameters.AddWithValue("@ChainIdD", If(String.IsNullOrEmpty(data.chaincolourd), CType(DBNull.Value, Object), data.chaincolourd))
                    thisCmd.Parameters.AddWithValue("@ChainIdE", If(String.IsNullOrEmpty(data.chaincoloure), CType(DBNull.Value, Object), data.chaincoloure))
                    thisCmd.Parameters.AddWithValue("@ChainIdF", If(String.IsNullOrEmpty(data.chaincolourf), CType(DBNull.Value, Object), data.chaincolourf))
                    thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                    thisCmd.Parameters.AddWithValue("@BottomIdB", If(String.IsNullOrEmpty(data.bottomtypeb), CType(DBNull.Value, Object), data.bottomtypeb))
                    thisCmd.Parameters.AddWithValue("@BottomIdC", If(String.IsNullOrEmpty(data.bottomtypec), CType(DBNull.Value, Object), data.bottomtypec))
                    thisCmd.Parameters.AddWithValue("@BottomIdD", If(String.IsNullOrEmpty(data.bottomtyped), CType(DBNull.Value, Object), data.bottomtyped))
                    thisCmd.Parameters.AddWithValue("@BottomIdE", If(String.IsNullOrEmpty(data.bottomtypee), CType(DBNull.Value, Object), data.bottomtypee))
                    thisCmd.Parameters.AddWithValue("@BottomIdF", If(String.IsNullOrEmpty(data.bottomtypef), CType(DBNull.Value, Object), data.bottomtypef))
                    thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                    thisCmd.Parameters.AddWithValue("@BottomColourIdB", If(String.IsNullOrEmpty(data.bottomcolourb), CType(DBNull.Value, Object), data.bottomcolourb))
                    thisCmd.Parameters.AddWithValue("@BottomColourIdC", If(String.IsNullOrEmpty(data.bottomcolourc), CType(DBNull.Value, Object), data.bottomcolourc))
                    thisCmd.Parameters.AddWithValue("@BottomColourIdD", If(String.IsNullOrEmpty(data.bottomcolourd), CType(DBNull.Value, Object), data.bottomcolourd))
                    thisCmd.Parameters.AddWithValue("@BottomColourIdE", If(String.IsNullOrEmpty(data.bottomcoloure), CType(DBNull.Value, Object), data.bottomcoloure))
                    thisCmd.Parameters.AddWithValue("@BottomColourIdF", If(String.IsNullOrEmpty(data.bottomcolourf), CType(DBNull.Value, Object), data.bottomcolourf))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdD", If(String.IsNullOrEmpty(priceproductgroupd), CType(DBNull.Value, Object), priceproductgroupd))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdE", If(String.IsNullOrEmpty(priceproductgroupe), CType(DBNull.Value, Object), priceproductgroupe))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdF", If(String.IsNullOrEmpty(priceproductgroupf), CType(DBNull.Value, Object), priceproductgroupf))
                    thisCmd.Parameters.AddWithValue("@Qty", "1")
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                    thisCmd.Parameters.AddWithValue("@WidthD", widthd)
                    thisCmd.Parameters.AddWithValue("@WidthE", widthe)
                    thisCmd.Parameters.AddWithValue("@WidthF", widthf)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@DropB", dropb)
                    thisCmd.Parameters.AddWithValue("@DropC", dropc)
                    thisCmd.Parameters.AddWithValue("@DropD", dropd)
                    thisCmd.Parameters.AddWithValue("@DropE", drope)
                    thisCmd.Parameters.AddWithValue("@DropF", dropf)
                    thisCmd.Parameters.AddWithValue("@Roll", data.roll)
                    thisCmd.Parameters.AddWithValue("@RollB", data.rollb)
                    thisCmd.Parameters.AddWithValue("@RollC", data.rollc)
                    thisCmd.Parameters.AddWithValue("@RollD", data.rolld)
                    thisCmd.Parameters.AddWithValue("@RollE", data.rolle)
                    thisCmd.Parameters.AddWithValue("@RollF", data.rollf)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlPositionB", data.controlpositionb)
                    thisCmd.Parameters.AddWithValue("@ControlPositionC", data.controlpositionc)
                    thisCmd.Parameters.AddWithValue("@ControlPositionD", data.controlpositiond)
                    thisCmd.Parameters.AddWithValue("@ControlPositionE", data.controlpositione)
                    thisCmd.Parameters.AddWithValue("@ControlPositionF", data.controlpositionf)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthC", data.controllengthc)
                    thisCmd.Parameters.AddWithValue("@ControlLengthD", data.controllengthd)
                    thisCmd.Parameters.AddWithValue("@ControlLengthE", data.controllengthe)
                    thisCmd.Parameters.AddWithValue("@ControlLengthF", data.controllengthf)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueC", controllengthc)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueD", controllengthd)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueE", controllengthe)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueF", controllengthf)
                    thisCmd.Parameters.AddWithValue("@ChainStopper", data.chainstopper)
                    thisCmd.Parameters.AddWithValue("@ChainStopperB", data.chainstopperb)
                    thisCmd.Parameters.AddWithValue("@ChainStopperC", data.chainstopperc)
                    thisCmd.Parameters.AddWithValue("@ChainStopperD", data.chainstopperd)
                    thisCmd.Parameters.AddWithValue("@ChainStopperE", data.chainstoppere)
                    thisCmd.Parameters.AddWithValue("@ChainStopperF", data.chainstopperf)
                    thisCmd.Parameters.AddWithValue("@FlatOption", data.bottomoption)
                    thisCmd.Parameters.AddWithValue("@FlatOptionB", data.bottomoptionb)
                    thisCmd.Parameters.AddWithValue("@FlatOptionC", data.bottomoptionc)
                    thisCmd.Parameters.AddWithValue("@FlatOptionD", data.bottomoptiond)
                    thisCmd.Parameters.AddWithValue("@FlatOptionE", data.bottomoptione)
                    thisCmd.Parameters.AddWithValue("@FlatOptionF", data.bottomoptionf)
                    thisCmd.Parameters.AddWithValue("@TopTrack", data.toptrack)
                    thisCmd.Parameters.AddWithValue("@SideChannel", data.sidechannel)
                    thisCmd.Parameters.AddWithValue("@BracketSize", If(String.IsNullOrEmpty(data.bracketsize), CType(DBNull.Value, Object), data.bracketsize))
                    thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                    thisCmd.Parameters.AddWithValue("@SpringAssist", data.springassist)
                    thisCmd.Parameters.AddWithValue("@Adjusting", data.adjusting)
                    thisCmd.Parameters.AddWithValue("@DryContact", data.drycontact)
                    thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                    thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                    thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                    thisCmd.Parameters.AddWithValue("@LinearMetreD", linearmetred)
                    thisCmd.Parameters.AddWithValue("@LinearMetreE", linearmetree)
                    thisCmd.Parameters.AddWithValue("@LinearMetreF", linearmetref)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                    thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                    thisCmd.Parameters.AddWithValue("@SquareMetreD", squaremetred)
                    thisCmd.Parameters.AddWithValue("@SquareMetreE", squaremetree)
                    thisCmd.Parameters.AddWithValue("@SquareMetreF", squaremetref)
                    thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                    thisCmd.Parameters.AddWithValue("@PrintingB", data.printingb)
                    thisCmd.Parameters.AddWithValue("@PrintingC", data.printingc)
                    thisCmd.Parameters.AddWithValue("@PrintingD", data.printingd)
                    thisCmd.Parameters.AddWithValue("@PrintingE", data.printinge)
                    thisCmd.Parameters.AddWithValue("@PrintingF", data.printingf)
                    thisCmd.Parameters.AddWithValue("@PrintingG", data.printingg)
                    thisCmd.Parameters.AddWithValue("@PrintingH", data.printingh)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function RollerHorizonProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim controlname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer

        Dim controllength As Integer

        Dim linearmetre As Decimal
        Dim squaremetre As Decimal

        Dim printing As String = String.Empty

        Dim totalitems As Integer = 1

        Dim markup As Integer

        Dim chaintype As String = String.Empty

        If Not String.IsNullOrEmpty(data.chaincolour) Then chaintype = orderClass.GetChainType(data.chaincolour)

        If String.IsNullOrEmpty(data.blindtype) Then Return "ROLLER TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "TUBE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "BRACKET COLOUR IS REQUIRED !"

        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"

        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.roll) Then Return "ROLL DIRECTION IS REQUIRED !"
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If controlname = "Chain" Then
            If String.IsNullOrEmpty(data.chaincolour) Then Return "CHAIN COLOUR IS REQUIRED !"
            If String.IsNullOrEmpty(data.chainstopper) Then Return "CHAIN STOPPER IS REQUIRED !"
            If String.IsNullOrEmpty(data.controllength) Then Return "CHAIN LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If chaintype = "Non Continuous" Then
                    If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.controllengthvalue, controllength) OrElse controllength <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE ORDER !"
                End If
            End If
        End If
        If String.IsNullOrEmpty(data.bottomtype) Then Return "BOTTOM RAIL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.bottomcolour) Then Return "BOTTOM RAIL COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.companyid = "2" AndAlso data.rolename = "Customer" Then
            If width < 200 Then Return "MINIMUM WIDTH IS 200MM !"
            If width > 2410 Then Return "MAXIMUM WIDTH IS 2410MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.companyid = "2" AndAlso data.rolename = "Customer" Then
            If drop < 600 Then Return "MINIUM DROP IS 600MM !"
            If drop > 2500 Then Return "MAXIMUM DROP IS 2500MM !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim priceproductgroup As String = String.Empty
        Dim groupfabric As String = String.Empty

        If width > 1510 OrElse drop > 1510 Then
            orderClass.DeleteFilePrinting(data.orderid, data.printing)
            data.printing = String.Empty
        End If

        If controlname = "Chain" Then
            If data.controllength = "Standard" Then
                Dim stdControlLength As Integer = Math.Ceiling(drop * 2 / 3)
                If chaintype = "Non Continuous" Then
                    controllength = stdControlLength
                    If tubename.Contains("Gear Reduction") Then
                        controllength = Math.Ceiling((drop * 3 / 4) + 80)
                    End If
                End If
            End If
        End If

        linearmetre = width / 1000
        squaremetre = width * drop / 1000000

        groupfabric = orderClass.GetFabricGroup(data.fabrictype)
        Dim pricename As String = String.Format("{0} - {1}", designname, groupfabric)
        priceproductgroup = orderClass.GetPriceProductGroupId(pricename, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_RollerHorizon", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                        thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@Roll", data.roll)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                        thisCmd.Parameters.AddWithValue("@ChainStopper", data.chainstopper)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_RollerHorizon", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure

                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                    thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@Roll", data.roll)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                    thisCmd.Parameters.AddWithValue("@ChainStopper", data.chainstopper)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function RomanProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim controlname As String = String.Empty
        Dim controltype As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty
        Dim chainlength As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.controltype) Then controltype = orderClass.GetControlType(data.controltype)
        If Not String.IsNullOrEmpty(data.chaincolour) Then chainlength = orderClass.GetChainLength(data.chaincolour)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "BLIND TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "ROMAN STYLE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If controltype = "Motorised" AndAlso width < 700 Then Return "MINIMUM WIDTH FOR MOTORISED IS 700MM !"
            If width < 360 Then Return "MINIMUM WIDTH IS 360MM !"
            If controlname = "Reg Cord Lock" Then
                If width > 2110 Then Return "MAXIMUM WIDTH FOR REG CORD LOCK IS 2110MM. PLEASE USE CHAIN OR MOTORISED !"
            End If
            If width > 2910 Then Return "MAXIMUM WIDTH IS 2910MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop < 600 Then Return "MINIMUM DROP IS 600MM !"
            If drop > 3200 Then Return "MAXIMUM DROP IS 3200MM !"
        End If
        If String.IsNullOrEmpty(data.valanceoption) Then Return "VALANCE OPTION IS REQUIRED !"
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If String.IsNullOrEmpty(data.chaincolour) AndAlso (controltype = "Chain" OrElse controltype = "Motorised") Then
            If controltype = "Chain" Then Return "CHAIN COLOUR IS REQUIRED !"
            Return "REMOTE TYPE IS REQUIRED !"
        End If
        If controlname = "Cord" Then
            If String.IsNullOrEmpty(data.controlcolour) Then
                Return "CORD COLOUR IS REQUIRED !"
            End If
            If String.IsNullOrEmpty(data.acorncolour) Then Return "ACORN COLOUR IS REQUIRED !"
        End If
        If controlname = "Chain" OrElse controlname = "Cord" Then
            If String.IsNullOrEmpty(data.controllength) Then
                If controlname = "Chain" Then Return "CHAIN LENGTH IS REQUIRED !"
                If controlname = "Cord" Then Return "CORD LENGTH IS REQUIRED !"
            End If
            If data.controllength = "Custom" Then
                If controlname = "Chain" Then
                    If chainlength = "Static" Then
                        If String.IsNullOrEmpty(data.chainlengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                        If Not Integer.TryParse(data.chainlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
                    End If
                    If chainlength = "Flexible" Then
                        If String.IsNullOrEmpty(data.cordlengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                        If Not Integer.TryParse(data.cordlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
                    End If
                End If
                If controlname = "Cord" Then
                    If String.IsNullOrEmpty(data.cordlengthvalue) Then Return "CORD LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.cordlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CORD LENGTH VALUE !"
                End If
            End If
        End If
        If tubename = "Plantation" AndAlso String.IsNullOrEmpty(data.batten) Then Return "BATTEN COLOUR IS REQUIRED !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If tubename = "Classic" OrElse tubename = "Sewless" Then data.batten = String.Empty

        If controltype = "Chain" OrElse controltype = "Motorised" Then
            data.controlcolour = String.Empty
            data.acorncolour = String.Empty
        End If
        If controltype = "Motorised" Then
            data.controllength = String.Empty
            controllengthvalue = 0
        End If

        If controlname = "Cord" Then data.chaincolour = String.Empty

        If controlname = "Chain" OrElse controlname = "Cord" OrElse controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" Then
            data.charger = String.Empty
        End If

        If controlname = "Chain" OrElse controlname = "Cord" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy Sonesse 30 WF 2/20 RTS" Then
            data.extensioncable = String.Empty : data.supply = String.Empty
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim groupfabric As String = orderClass.GetFabricGroup(data.fabrictype)
        If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
            groupfabric = orderClass.GetFabricGroupLocal("Roman", data.fabrictype)
        End If

        Dim groupname As String = String.Format("{0} - {1} - {2}", designname, tubename, groupfabric)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.controllength = "Standard" Then
            If controlname = "Cord" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
            End If
            If controlname = "Chain" Then
                If chainlength = "Static" Then
                    controllengthvalue = 550
                    Dim thisFormula As Integer = Math.Ceiling(drop * 2 / 3)
                    If thisFormula > 500 Then controllengthvalue = 750
                    If thisFormula > 750 Then controllengthvalue = 1000
                    If thisFormula > 1000 Then controllengthvalue = 1200
                    If thisFormula > 1200 Then controllengthvalue = 1500
                End If
                If chainlength = "Flexible" Then
                    controllengthvalue = Math.Ceiling(drop * 2 / 3)
                End If
            End If
        End If

        If width > 1510 OrElse drop > 1510 Then
            orderClass.DeleteFilePrinting(data.orderid, data.printing)
            data.printing = String.Empty
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Roman", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                        thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlColour", If(String.IsNullOrEmpty(data.controlcolour), CType(DBNull.Value, Object), data.controlcolour))
                        thisCmd.Parameters.AddWithValue("@AcornColour", If(String.IsNullOrEmpty(data.acorncolour), CType(DBNull.Value, Object), data.acorncolour))
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@ValanceOption", data.valanceoption)
                        thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                        thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                        thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Roman", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                    thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlColour", If(String.IsNullOrEmpty(data.controlcolour), CType(DBNull.Value, Object), data.controlcolour))
                    thisCmd.Parameters.AddWithValue("@AcornColour", If(String.IsNullOrEmpty(data.acorncolour), CType(DBNull.Value, Object), data.acorncolour))
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@ValanceOption", data.valanceoption)
                    thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                    thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                    thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemId, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SampleProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "SAMPLE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "SAMPLE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If Not productname = "Roller Fabric" Then data.fabrictype = String.Empty

        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(productname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Sample", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Sample", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SaphoraDrapeProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim wandlengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "TRACK COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Fabric Only" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH ORDER !"
        If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
            If width < 300 Then Return "MINIMUM WIDTH IS 300MM !"
        End If
        If data.companyid = "2" OrElse (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If width > 5477 Then Return "MAXIMUM WIDTH IS 5477"
        End If
        If blindname = "Complete Set" OrElse blindname = "Fabric Only" Then
            If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
            If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP ORDER !"
            If data.rolename = "Customer" OrElse data.rolename = "Installer" Then
                If drop < 300 Then Return "MINIMUM DROP IS 300MM !"
            End If
            If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
                If drop > 3050 Then Return "MAXIMUM DROP IS 3050MM !"
            End If
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.stackposition) Then Return "STACK POSITION IS REQUIRED !"
            If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
            If String.IsNullOrEmpty(data.wandcolour) Then Return "WAND COLOUR IS REQUIRED !"
        End If
        If blindname = "Complete Set" Then
            If String.IsNullOrEmpty(data.controllength) Then Return "WAND LENGTH IS REQUIRED !"
        End If
        If blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.controllengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR WAND LENGTH !"
            If controllengthvalue > 2000 Then Return "MAXIMUM CONTROL LENGTH IS 2000MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If data.controllength = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR WAND LENGTH !"
                If controllengthvalue > 2000 Then Return "MAXIMUM CONTROL LENGTH IS 2000MM !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Complete Set" Then
            If data.controllength = "Standard" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
                If controllengthvalue > 2000 Then controllengthvalue = 2000
            End If
            If data.controllength = "Custom" Then
                controllengthvalue = data.controllengthvalue
            End If

            wandlengthvalue = controllengthvalue

            If data.stackposition = "Left" Then data.controlposition = "Right"
            If data.stackposition = "Right" Then data.controlposition = "Left"
        End If
        If blindname = "Fabric Only" Then
            data.mounting = String.Empty
            data.controllength = String.Empty
            controllengthvalue = 0 : wandlengthvalue = 0
            data.chaincolour = String.Empty : data.wandcolour = String.Empty
            data.stackposition = String.Empty
            data.controlposition = String.Empty
        End If
        If blindname = "Track Only" Then
            drop = 0
            data.controllength = "Custom"
            controllengthvalue = data.controllengthvalue
            wandlengthvalue = controllengthvalue

            If data.stackposition = "Left" Then data.controlposition = "Right"
            If data.stackposition = "Right" Then data.controlposition = "Left"
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim groupname As String = String.Format("{0} - {1}", designname, blindname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_SaphoraDrape", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                        thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid

            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_SaphoraDrape", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                    thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SkylineProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = orderClass.GetBlindName(data.blindtype)
        Dim shutterpricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.designid) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then shutterpricegroupid = orderClass.GetShutterPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer = 0
        Dim drop As Integer = 0
        Dim midrailheight1 As Integer = 0
        Dim midrailheight2 As Integer = 0
        Dim headerlength As Integer = 0
        Dim horizontalheight As Integer = 0

        Dim splitheight1 As Integer = 0
        Dim splitheight2 As Integer = 0

        Dim gap1 As Integer = 0
        Dim gap2 As Integer = 0
        Dim gap3 As Integer = 0
        Dim gap4 As Integer = 0
        Dim gap5 As Integer = 0

        Dim panelqty As Integer = 0
        Dim trackqty As Integer = 0
        Dim tracklength As Integer = 0
        Dim hingeqtyperpanel As Integer = 0
        Dim panelqtywithhinge As Integer = 0

        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "SHUTTER TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If String.IsNullOrEmpty(data.drop) Then Return "HEIGHT IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR HEIGHT !"
        If String.IsNullOrEmpty(data.louvresize) Then Return "LOUVRE SIZE IS REQUIRED !"
        If blindname = "Track Sliding" Then
            If String.IsNullOrEmpty(data.louvreposition) Then Return "SLIDING LOUVRE POSITION IS REQUIRED !"
            If data.louvreposition = "Open" AndAlso data.louvresize = "114" Then Return "THE LOUVRE SIZE & LOUVRE POSITION YOU SELECT CANNOT BE PROCESSED !"
        End If
        If Not String.IsNullOrEmpty(data.midrailheight1) Then
            If Not Integer.TryParse(data.midrailheight1, midrailheight1) OrElse midrailheight1 < 0 Then Return "PLEASE CHECK YOUR MIDRAIL HEIGHT 1 !"
        End If
        If Not String.IsNullOrEmpty(data.midrailheight2) Then
            If Not Integer.TryParse(data.midrailheight2, midrailheight2) OrElse midrailheight2 < 0 Then Return "PLEASE CHECK YOUR MIDRAIL HEIGHT 2 !"
        End If
        If midrailheight1 >= drop Then Return "THE HEIGHT OF MIDRAIL 1 SHOULD NOT BE EQUAL TO OR MORE THAN YOUR ORDER HEIGHT !"
        If midrailheight2 >= drop Then Return "THE HEIGHT OF MIDRAIL 2 SHOULD NOT BE EQUAL TO OR MORE THAN YOUR ORDER HEIGHT !"
        If drop > 1500 Then
            If midrailheight1 = 0 Then Return "MIDRAIL HEIGHT IS REQUIRED. <br /> MAXIMUM ONE SECTION IS 1500MM !"
        End If
        If data.rolename = "Customer" Then
            If midrailheight1 > 0 AndAlso midrailheight2 = 0 Then
                If midrailheight1 > 1500 Then Return "MAXIMUM MIDRAIL HEIGHT 1 IS 1500MM !"
                If drop - midrailheight1 > 1500 Then Return "MAXIMUM MIDRAIL HEIGHT FOR OTHER SECTIONS IS 1500MM !"
            End If
            If midrailheight1 > 0 AndAlso midrailheight2 > 0 Then
                If midrailheight1 = midrailheight2 Then Return "MIDRAIL HEIGHT IS IN THE SAME POSITION. PLEASE CHANGE MIDRAIL HEIGHT POSITION 2 !"
                If midrailheight1 > midrailheight2 Then Return "THE HEIGHT OF MIDRAIL 1 SHOULD NOT BE GREATER THAN THE HEIGHT OF MIDRAIL 2 !"

                If midrailheight1 > 1500 Then Return "MAXIMUM ONE SECTION IS 1500MM !"
                If midrailheight2 - midrailheight1 > 1500 Then Return "MAXIMUM ONE SECTION IS 1500MM !"
                If drop - midrailheight2 > 1500 Then Return "MAXIMUM ONE SECTION IS 1500MM !"
            End If
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" OrElse blindname = "Track Bi-fold" Then
            If String.IsNullOrEmpty(data.hingecolour) Then Return "HINGE COLOUR IS REQUIRED !"
        End If
        If blindname = "Track Sliding" OrElse blindname = "Track Sliding Single Track" Then
            If data.joinedpanels = "Yes" AndAlso String.IsNullOrEmpty(data.hingecolour) Then
                Return "HINGE COLOUR IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.customheaderlength) Then
                If Not Integer.TryParse(data.customheaderlength, headerlength) OrElse headerlength < 0 Then Return "PLEASE CHECK YOUR CUSTOM HEADER LENGTH !"
                If headerlength > 0 AndAlso headerlength > width * 2 Then
                    Return "MINIMUM CUSTOM HEADER LENGTH IS 2x FROM YOUR WIDTH !"
                End If
            End If
        End If
        Dim layoutCode As String = data.layoutcode
        If data.layoutcode = "Other" Then layoutCode = data.layoutcodecustom
        If Not blindname = "Panel Only" Then
            If String.IsNullOrEmpty(data.layoutcode) Then Return "LAYOUT CODE IS REQUIRED !"
            If data.layoutcode = "Other" AndAlso String.IsNullOrEmpty(data.layoutcodecustom) Then Return "CUSTOM LAYOUT CODE IS REQUIRED !"
            If blindname = "Hinged" Then
                If layoutCode.Contains("LL") OrElse layoutCode.Contains("RR") Then Return "YOUR LAYOUT CODE CANNOT BE USED !"
            End If
            If blindname = "Hinged Bi-fold" Then
                If layoutCode.Contains("LLL") OrElse layoutCode.Contains("RRR") Then Return "YOUR LAYOUT CODE CANNOT BE USED !"
            End If
            If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
                If layoutCode.Contains("RL") Then Return "RL LAYOUT CODE CANNOT BE USED. YOU MUST PUT T BETWEEN RL, THAT IS TO BECOME RTL !"
                Dim checkLayoutD As Boolean = orderClass.CheckStringLayoutD(layoutCode)
                If checkLayoutD = False Then Return "A DASH (-) IS REQUIRED BEFORE OR AFTER THE LATTER D !"
            End If
            If blindname = "Track Bi-fold" Then
                Dim stringL As Integer = layoutCode.Split("L").Length - 1
                Dim stringR As Integer = layoutCode.Split("R").Length - 1
                If Not stringL Mod 2 = 0 Then Return "LAYOUT CODE L SHOULD NOT BE ODD !"
                If Not stringR Mod 2 = 0 Then Return "LAYOUT CODE R SHOULD NOT BE ODD !"
            End If
            If blindname = "Track Sliding" Then
                If InStr(layoutCode, "M") > 0 AndAlso Not data.louvreposition = "Closed" Then Return "LOUVRE POSITION SHOULD BE CLOSED !"
            End If
            'If designName = "Skyline Shutter Express" AndAlso blindName = "Hinged" Then
            '    If String.IsNullOrEmpty(data.stiletype) Then Return "STILE TYPE IS REQUIRED !"
            'End If
            If String.IsNullOrEmpty(data.frametype) Then Return "FRAME TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.frameleft) Then Return "LEFT FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.frameright) Then Return "RIGHT FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.frametop) Then Return "TOP FRAME IS REQUIRED !"
            If String.IsNullOrEmpty(data.framebottom) Then Return "BOTTOM FRAME IS REQUIRED !"
        End If
        If blindname = "Track Bi-fold" OrElse blindname = "Track Sliding" OrElse blindname = "Track Sliding Single Track" Then
            If String.IsNullOrEmpty(data.bottomtracktype) Then Return "BOTTOM TRACK TYPE IS REQUIRED !"
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
            If (data.frametype = "Small Bullnose Z Frame" OrElse data.frametype = "Large Bullnose Z Frame" OrElse data.frametype = "Colonial Z Frame" OrElse data.frametype = "Regal Z Frame") AndAlso Not String.IsNullOrEmpty(data.buildout) AndAlso String.IsNullOrEmpty(data.buildoutposition) Then
                Return "BUILDOUT POSITION IS REQUIRED !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.gap1) Then
            If Not Integer.TryParse(data.gap1, gap1) OrElse gap1 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 1 !"
        End If
        If Not String.IsNullOrEmpty(data.gap2) Then
            If Not Integer.TryParse(data.gap2, gap2) OrElse gap2 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 2 !"
        End If
        If Not String.IsNullOrEmpty(data.gap3) Then
            If Not Integer.TryParse(data.gap3, gap3) OrElse gap3 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 3 !"
        End If
        If Not String.IsNullOrEmpty(data.gap4) Then
            If Not Integer.TryParse(data.gap4, gap4) OrElse gap4 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 4 !"
        End If
        If Not String.IsNullOrEmpty(data.gap5) Then
            If Not Integer.TryParse(data.gap5, gap5) OrElse gap5 <= 0 Then Return "PLEASE CHECK YOUR GAP / T-POST 5 !"
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
            If Not String.IsNullOrEmpty(data.horizontaltpostheight) Then
                If Not Integer.TryParse(data.horizontaltpostheight, horizontalheight) OrElse horizontalheight < 0 Then Return "PLEASE CHECK YOUR HORIZONTAL T-POST HEIGHT !"
                If horizontalheight > 0 AndAlso String.IsNullOrEmpty(data.horizontaltpost) Then
                    Return "HORIZONTAL T-POST (YES / NO POST) IS REQUIRED !"
                End If
            End If
        End If
        If String.IsNullOrEmpty(data.tiltrodtype) Then Return "TILTROD TYPE IS REQUIRED !"
        If data.tiltrodsplit = "Other" Then
            If Not String.IsNullOrEmpty(data.splitheight1) Then
                If Not Integer.TryParse(data.splitheight1, splitheight1) OrElse splitheight1 <= 0 Then Return "PLEASE CHECK YOUR SPLIT HEIGHT 1 ORDER !"
            End If
            If Not String.IsNullOrEmpty(data.splitheight2) Then
                If Not Integer.TryParse(data.splitheight2, splitheight2) OrElse splitheight2 <= 0 Then Return "PLEASE CHECK YOUR SPLIT HEIGHT 21 ORDER !"
            End If
        End If
        Dim datacheckpanelqty As String() = {blindname, data.panelqty, layoutCode, horizontalheight}
        panelqty = orderClass.GetPanelQty(datacheckpanelqty)

        'DEDUCTIONS
        If designname = "Skyline Shutter Ocean" AndAlso data.rolename = "Customer" Then
            Dim dataWidthDeductions As Object() = {blindname, "All", width, data.mounting, layoutCode, data.frametype, data.frameleft, data.frameright, panelqty}
            Dim dataHeightDeductions As String() = {blindname, drop, data.mounting, data.frametype, data.frametop, data.framebottom, data.bottomtracktype, data.horizontaltpost}

            Dim widthDeductions As Decimal = orderClass.WidthDeductShutter(dataWidthDeductions)
            Dim panelWidth As Decimal = widthDeductions / panelqty

            Dim heightDeduct As Decimal = orderClass.HeightDeductShutter(dataHeightDeductions)
            Dim panelHeight As Integer = heightDeduct

            If blindname = "Panel Only" Then
                If width < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If width > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"

                If drop < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If drop < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If drop < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If drop > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Hinged" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"

                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If panelHeight > 1900 AndAlso blindname = "Hinged Bi-fold" AndAlso (data.framebottom = "No" OrElse data.framebottom = "Light Block" OrElse data.framebottom = "L Striker Plate") Then
                    Return "MAXIMUM PANEL HEIGHT IS 1900MM !"
                End If

                If panelHeight > 2500 Then
                    Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
                End If
            End If

            If blindname = "Hinged Bi-fold" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If panelHeight > 1900 AndAlso data.framebottom = "No" Then Return "MAXIMUM PANEL HEIGHT IS 1900MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Bi-fold" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 600 Then Return "MAXIMUM PANEL WIDTH IS 600MM !"

                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Sliding" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MINIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Track Sliding Single Track" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MINIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"
                If panelHeight > 2500 Then Return "MAXIMUM PANEL HEIGHT IS 2500MM !"
            End If

            If blindname = "Fixed" Then
                If panelWidth < 200 Then Return "MINIMUM PANEL WIDTH IS 200MM !"
                If panelWidth > 900 Then Return "MAXIMUM PANEL WIDTH IS 900MM !"
                If panelHeight < 282 AndAlso data.louvresize = "63" Then Return "MINIMUM PANEL HEIGHT IS 282MM !"
                If panelHeight < 333 AndAlso data.louvresize = "89" Then Return "MINIMUM PANEL HEIGHT IS 333MM !"
                If panelHeight < 384 AndAlso data.louvresize = "114" Then Return "MINIMUM PANEL HEIGHT IS 384MM !"

                If blindname = "Fixed" AndAlso data.frametype = "U Channel" AndAlso panelHeight > 2527 Then Return "MAXIMUM PANEL HEIGHT IS 2527MM !"
                If blindname = "Fixed" AndAlso data.frametype = "19x19 Light Block" AndAlso panelHeight > 2506 Then Return "MAXIMUM PANEL HEIGHT IS 2506MM !"
            End If
        End If

        'GAP POSITION
        If designname = "Skyline Shutter Ocean" AndAlso data.rolename = "Customer" Then
            If String.IsNullOrEmpty(data.samesizepanel) Then
                If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then

                    Dim pemisah As Char() = {"T"c, "C"c, "B"c, "G"c}
                    Dim gaps As Integer() = {gap1, gap2, gap3, gap4, gap5}
                    Dim totalWidth As Integer = width

                    Dim sections As New List(Of String)
                    Dim startIndex As Integer = 0

                    For i As Integer = 1 To layoutCode.Length - 1
                        If pemisah.Contains(layoutCode(i)) Then
                            sections.Add(layoutCode.Substring(startIndex, i - startIndex + 1))
                            startIndex = i
                        End If
                    Next

                    If startIndex < layoutCode.Length Then
                        sections.Add(layoutCode.Substring(startIndex))
                    End If

                    Dim totalSeparator As Integer = layoutCode.Count(Function(c) pemisah.Contains(c))

                    Dim lastPosition As Integer = 0

                    For idx As Integer = 0 To sections.Count - 1
                        Dim sectionWidth As Integer

                        If idx < totalSeparator Then
                            Dim currentPosition As Integer = gaps(idx)

                            If currentPosition <= 0 Then
                                Return String.Format("GAP {0} IS REQUIRED !", idx + 1)
                            End If

                            If currentPosition >= totalWidth Then
                                Return String.Format("GAP {0} MUST BE LESS THAN TOTAL WIDTH !", idx + 1)
                            End If

                            If currentPosition <= lastPosition Then
                                Return String.Format("GAP {0} MUST BE GREATER THAN GAP {1} !", idx + 1, idx)
                            End If

                            sectionWidth = currentPosition - lastPosition

                            lastPosition = currentPosition
                        Else
                            sectionWidth = totalWidth - lastPosition

                            If sectionWidth <= 0 Then
                                Return "INVALID GAP POSITION. TOTAL WIDTH EXCEEDED !"
                            End If
                        End If

                        Dim section As String = sections(idx)
                        Dim panelCount As Integer = section.Count(Function(ch) "LRFM".Contains(ch))

                        If panelCount <= 0 Then
                            Return String.Format("INVALID PANEL CONFIGURATION IN SECTION {0}", idx + 1)
                        End If

                        Dim dataGap As Object() = {blindname, "Gap", sectionWidth, data.mounting, section, data.frametype, data.frameleft, data.frameright, panelCount}

                        Dim widthDeduct As Decimal = orderClass.WidthDeductShutter(dataGap)
                        Dim finalPanelWidth As Decimal = widthDeduct / panelCount

                        If finalPanelWidth < 200 Then
                            Return String.Format("MINIMUM PANEL WIDTH IS 200MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1}MM !", idx + 1, Math.Round(finalPanelWidth, 2))
                        End If

                        If blindname = "Hinged Bi-fold" AndAlso finalPanelWidth > 650 Then
                            Return String.Format("MAXIMUM PANEL WIDTH FOR HINGED BI-FOLD IS 650MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1}MM !", idx + 1, Math.Round(finalPanelWidth, 2))
                        End If

                        If finalPanelWidth > 900 Then
                            Return String.Format("MAXIMUM PANEL WIDTH IS 900MM.<br />FINAL PANEL WIDTH IN SECTION {0} IS {1}MM !", idx + 1, Math.Round(finalPanelWidth, 2))
                        End If
                    Next
                End If
            End If
        End If

        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Panel Only" Then
            data.louvreposition = String.Empty
            data.joinedpanels = String.Empty
            data.hingecolour = String.Empty
            data.semiinside = String.Empty

            data.layoutcode = String.Empty
            data.layoutcodecustom = String.Empty
            data.frametype = String.Empty
            data.frameleft = String.Empty : data.frameright = String.Empty
            data.frametop = String.Empty : data.framebottom = String.Empty
            data.bottomtracktype = String.Empty
            data.bottomtrackrecess = String.Empty
            data.buildout = String.Empty
            data.buildoutposition = String.Empty
            data.samesizepanel = String.Empty
            data.horizontaltpost = String.Empty

            data.reversehinged = String.Empty
            data.pelmetflat = String.Empty
            data.extrafascia = String.Empty
            data.hingesloose = String.Empty
            data.cutout = String.Empty
            data.specialshape = String.Empty
            data.templateprovided = String.Empty
            data.stiletype = String.Empty

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            horizontalheight = 0
            gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            headerlength = 0
            panelqty = 1
            trackqty = 0
            tracklength = 0
            hingeqtyperpanel = 0
            panelqtywithhinge = 0
        End If
        If blindname = "Hinged" OrElse blindname = "Hinged Bi-fold" Then
            data.louvreposition = String.Empty
            data.joinedpanels = String.Empty
            data.semiinside = String.Empty

            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = String.Empty
            End If

            If designname = "Skyline Shutter Ocean" Then
                data.stiletype = String.Empty
            End If
            If designname = "Skyline Shutter Express" Then
                If blindname = "Hinged Bi-fold" Then data.stiletype = "Rabbet"
            End If

            data.bottomtracktype = String.Empty
            data.bottomtrackrecess = String.Empty

            If data.frametype = "No Frame" Then data.buildout = String.Empty
            If data.buildout = "" Then data.buildoutposition = String.Empty

            If Not (layoutCode.Contains("T") OrElse layoutCode.Contains("B") OrElse layoutCode.Contains("C") OrElse layoutCode.Contains("G")) Then
                data.samesizepanel = String.Empty
                gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            End If

            If data.samesizepanel = "Yes" Then
                gap1 = 0 : gap2 = 0 : gap3 = 0 : gap4 = 0 : gap5 = 0
            End If

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            If horizontalheight = 0 Then data.horizontaltpost = ""
            data.reversehinged = String.Empty
            data.pelmetflat = String.Empty
            data.extrafascia = String.Empty

            If designname = "Skyline Shutter Express" Then
                data.cutout = String.Empty
                data.specialshape = String.Empty
            End If
            If data.specialshape = "" Then data.templateprovided = String.Empty

            headerlength = 0

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5

            Dim countL As Integer = 0
            Dim countR As Integer = 0
            countL = layoutCode.Split("L").Length - 1
            countR = layoutCode.Split("R").Length - 1

            panelqtywithhinge = countL + countR
        End If
        If blindname = "Track Bi-fold" Then
            data.louvreposition = ""
            data.joinedpanels = ""
            data.horizontaltpost = ""
            data.horizontaltpostheight = "0"
            data.buildout = ""
            data.buildoutposition = ""
            If data.mounting = "Outside" Then data.semiinside = ""

            data.customheaderlength = 0
            tracklength = width
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = String.Empty
            End If
            If data.bottomtracktype = "U Track" Then data.bottomtrackrecess = "Yes"
            data.stiletype = String.Empty

            data.buildout = "" : data.buildoutposition = ""
            data.samesizepanel = String.Empty

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If
            If data.specialshape = "" Then data.templateprovided = ""

            Dim result1 As Integer = 0
            Dim parts As String() = layoutCode.Split("/"c)
            If parts.Length > 0 Then
                result1 = orderClass.CountMultiLayout(parts(0), New String() {"L", "R", "F"}) - 1
            End If

            Dim result2 As Integer = 0
            If layoutCode.Contains("/") Then
                Dim partss As String() = layoutCode.Split("/"c)
                If partss.Length > 1 Then
                    result2 = orderClass.CountMultiLayout(partss(1), New String() {"L", "R", "F"}) - 1
                End If
            End If

            panelqtywithhinge = result1 + result2

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Track Sliding" Then
            If data.mounting = "Outside" Then data.semiinside = ""
            If data.joinedpanels = "" Then
                data.hingecolour = ""
                data.hingesloose = ""
            End If
            data.stiletype = String.Empty

            If Not data.layoutcode = "Other" Then data.layoutcodecustom = ""

            If data.bottomtracktype = "U Track" Then data.bottomtrackrecess = "Yes"

            data.buildout = "" : data.buildoutposition = ""
            data.samesizepanel = ""

            data.horizontaltpost = "" : data.horizontaltpostheight = 0
            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight1 = 0
            End If
            data.reversehinged = ""
            If data.specialshape = "" Then data.templateprovided = ""

            Dim countM As Integer = 0
            countM = layoutCode.Split("M").Length - 1

            trackqty = 2
            If countM > 0 Then trackqty = 3

            Dim countFF As Integer = 0
            Dim countMM As Integer = 0
            Dim countBB As Integer = 0
            countFF = layoutCode.Split("FF").Length - 1
            countMM = layoutCode.Split("MM").Length - 1
            countBB = layoutCode.Split("BB").Length - 1

            panelqtywithhinge = countFF + countMM + countBB

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Track Sliding Single Track" Then
            If data.mounting = "Outside" Then
                data.semiinside = ""
            End If
            data.louvreposition = ""
            If data.joinedpanels = "" Then
                data.hingecolour = ""
                data.hingesloose = ""
            End If
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = ""
            End If
            data.stiletype = String.Empty

            data.buildout = "" : data.buildoutposition = ""
            data.samesizepanel = ""

            If data.bottomtracktype = "U Track" Then
                data.bottomtrackrecess = "Yes"
            End If

            data.horizontaltpostheight = 0 : data.horizontaltpost = ""
            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If
            data.reversehinged = ""
            If data.specialshape = "" Then
                data.templateprovided = ""
            End If
            trackqty = 1

            Dim countFF As Integer = 0
            Dim countMM As Integer = 0
            Dim countBB As Integer = 0
            countFF = layoutCode.Split("FF").Length - 1
            countMM = layoutCode.Split("MM").Length - 1
            countBB = layoutCode.Split("BB").Length - 1

            panelqtywithhinge = countFF + countMM + countBB

            hingeqtyperpanel = 2
            If drop > 800 Then hingeqtyperpanel = 3
            If drop > 1400 Then hingeqtyperpanel = 4
            If drop > 2000 Then hingeqtyperpanel = 5
        End If
        If blindname = "Fixed" Then
            data.louvreposition = ""
            data.joinedpanels = ""
            data.hingecolour = ""

            data.semiinside = ""
            data.customheaderlength = ""
            If Not data.layoutcode = "Other" Then
                data.layoutcodecustom = ""
            End If
            data.bottomtracktype = "" : data.bottomtrackrecess = ""
            data.buildout = "" : data.buildoutposition = ""
            data.samesizepanel = ""
            data.stiletype = String.Empty

            data.horizontaltpostheight = 0 : data.horizontaltpost = ""

            If Not data.tiltrodsplit = "Other" Then
                splitheight1 = 0 : splitheight2 = 0
            End If

            data.reversehinged = ""
            data.pelmetflat = ""
            data.extrafascia = ""
            data.hingesloose = ""
            If data.specialshape = "" Then data.templateprovided = ""
        End If

        If blindname = "Skyline Shutter Ocean" Then
            data.painting = String.Empty : data.paintingcolour = String.Empty
        End If
        If data.companyid = "2" Then
            data.painting = String.Empty : data.paintingcolour = String.Empty
        End If
        If String.IsNullOrEmpty(data.painting) Then
            data.paintingcolour = String.Empty
        End If

        Dim groupname As String = String.Empty
        If designname = "Skyline Shutter Express" Then
            groupname = String.Format("{0} - {1}", designname, blindname)
        End If

        If designname = "Skyline Shutter Ocean" Then
            groupname = designname
            If data.cutout = "Yes" Then groupname = String.Format("{0} - French Door Cut-Out", designname)
        End If

        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, shutterpricegroupid)

        Dim squaremetre As Decimal = width * drop / 1000000
        Dim linearmetre As Decimal = width / 1000

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Skyline", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@SemiInsideMount", data.semiinside)
                        thisCmd.Parameters.AddWithValue("@LouvreSize", data.louvresize)
                        thisCmd.Parameters.AddWithValue("@LouvrePosition", data.louvreposition)
                        thisCmd.Parameters.AddWithValue("@HingeColour", data.hingecolour)
                        thisCmd.Parameters.AddWithValue("@MidrailHeight1", midrailheight1)
                        thisCmd.Parameters.AddWithValue("@MidrailHeight2", midrailheight2)
                        thisCmd.Parameters.AddWithValue("@MidrailCritical", data.midrailcritical)
                        thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                        thisCmd.Parameters.AddWithValue("@LayoutCodeCustom", data.layoutcodecustom)
                        thisCmd.Parameters.AddWithValue("@StileType", data.stiletype)
                        thisCmd.Parameters.AddWithValue("@CustomHeaderLength", headerlength)
                        thisCmd.Parameters.AddWithValue("@FrameType", data.frametype)
                        thisCmd.Parameters.AddWithValue("@FrameLeft", data.frameleft)
                        thisCmd.Parameters.AddWithValue("@FrameRight", data.frameright)
                        thisCmd.Parameters.AddWithValue("@FrameTop", data.frametop)
                        thisCmd.Parameters.AddWithValue("@FrameBottom", data.framebottom)
                        thisCmd.Parameters.AddWithValue("@BottomTrackType", data.bottomtracktype)
                        thisCmd.Parameters.AddWithValue("@BottomTrackRecess", data.bottomtrackrecess)
                        thisCmd.Parameters.AddWithValue("@Buildout", data.buildout)
                        thisCmd.Parameters.AddWithValue("@BuildoutPosition", data.buildoutposition)
                        thisCmd.Parameters.AddWithValue("@PanelQty", panelqty)
                        thisCmd.Parameters.AddWithValue("@TrackQty", trackqty)
                        thisCmd.Parameters.AddWithValue("@TrackLength", tracklength)
                        thisCmd.Parameters.AddWithValue("@SameSizePanel", data.samesizepanel)
                        thisCmd.Parameters.AddWithValue("@HingeQtyPerPanel", hingeqtyperpanel)
                        thisCmd.Parameters.AddWithValue("@PanelQtyWithHinge", panelqtywithhinge)
                        thisCmd.Parameters.AddWithValue("@Gap1", gap1)
                        thisCmd.Parameters.AddWithValue("@Gap2", gap2)
                        thisCmd.Parameters.AddWithValue("@Gap3", gap3)
                        thisCmd.Parameters.AddWithValue("@Gap4", gap4)
                        thisCmd.Parameters.AddWithValue("@Gap5", gap5)
                        thisCmd.Parameters.AddWithValue("@HorizontalTPost", data.horizontaltpost)
                        thisCmd.Parameters.AddWithValue("@HorizontalTPostHeight", horizontalheight)
                        thisCmd.Parameters.AddWithValue("@JoinedPanels", data.joinedpanels)
                        thisCmd.Parameters.AddWithValue("@ReverseHinged", data.reversehinged)
                        thisCmd.Parameters.AddWithValue("@PelmetFlat", data.pelmetflat)
                        thisCmd.Parameters.AddWithValue("@ExtraFascia", data.extrafascia)
                        thisCmd.Parameters.AddWithValue("@HingesLoose", data.hingesloose)
                        thisCmd.Parameters.AddWithValue("@TiltrodType", data.tiltrodtype)
                        thisCmd.Parameters.AddWithValue("@TiltrodSplit", data.tiltrodsplit)
                        thisCmd.Parameters.AddWithValue("@SplitHeight1", splitheight1)
                        thisCmd.Parameters.AddWithValue("@SplitHeight2", splitheight2)
                        thisCmd.Parameters.AddWithValue("@DoorCutOut", data.cutout)
                        thisCmd.Parameters.AddWithValue("@SpecialShape", data.specialshape)
                        thisCmd.Parameters.AddWithValue("@TemplateProvided", data.templateprovided)
                        thisCmd.Parameters.AddWithValue("@Painting", data.painting)
                        thisCmd.Parameters.AddWithValue("@PaintingColour", data.paintingcolour)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As SqlConnection = New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Skyline", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@SemiInsideMount", data.semiinside)
                    thisCmd.Parameters.AddWithValue("@LouvreSize", data.louvresize)
                    thisCmd.Parameters.AddWithValue("@LouvrePosition", data.louvreposition)
                    thisCmd.Parameters.AddWithValue("@HingeColour", data.hingecolour)
                    thisCmd.Parameters.AddWithValue("@MidrailHeight1", midrailheight1)
                    thisCmd.Parameters.AddWithValue("@MidrailHeight2", midrailheight2)
                    thisCmd.Parameters.AddWithValue("@MidrailCritical", data.midrailcritical)
                    thisCmd.Parameters.AddWithValue("@LayoutCode", data.layoutcode)
                    thisCmd.Parameters.AddWithValue("@LayoutCodeCustom", data.layoutcodecustom)
                    thisCmd.Parameters.AddWithValue("@StileType", data.stiletype)
                    thisCmd.Parameters.AddWithValue("@CustomHeaderLength", headerlength)
                    thisCmd.Parameters.AddWithValue("@FrameType", data.frametype)
                    thisCmd.Parameters.AddWithValue("@FrameLeft", data.frameleft)
                    thisCmd.Parameters.AddWithValue("@FrameRight", data.frameright)
                    thisCmd.Parameters.AddWithValue("@FrameTop", data.frametop)
                    thisCmd.Parameters.AddWithValue("@FrameBottom", data.framebottom)
                    thisCmd.Parameters.AddWithValue("@BottomTrackType", data.bottomtracktype)
                    thisCmd.Parameters.AddWithValue("@BottomTrackRecess", data.bottomtrackrecess)
                    thisCmd.Parameters.AddWithValue("@Buildout", data.buildout)
                    thisCmd.Parameters.AddWithValue("@BuildoutPosition", data.buildoutposition)
                    thisCmd.Parameters.AddWithValue("@PanelQty", panelqty)
                    thisCmd.Parameters.AddWithValue("@TrackQty", trackqty)
                    thisCmd.Parameters.AddWithValue("@TrackLength", tracklength)
                    thisCmd.Parameters.AddWithValue("@SameSizePanel", data.samesizepanel)
                    thisCmd.Parameters.AddWithValue("@HingeQtyPerPanel", hingeqtyperpanel)
                    thisCmd.Parameters.AddWithValue("@PanelQtyWithHinge", panelqtywithhinge)
                    thisCmd.Parameters.AddWithValue("@Gap1", gap1)
                    thisCmd.Parameters.AddWithValue("@Gap2", gap2)
                    thisCmd.Parameters.AddWithValue("@Gap3", gap3)
                    thisCmd.Parameters.AddWithValue("@Gap4", gap4)
                    thisCmd.Parameters.AddWithValue("@Gap5", gap5)
                    thisCmd.Parameters.AddWithValue("@HorizontalTPost", data.horizontaltpost)
                    thisCmd.Parameters.AddWithValue("@HorizontalTPostHeight", horizontalheight)
                    thisCmd.Parameters.AddWithValue("@JoinedPanels", data.joinedpanels)
                    thisCmd.Parameters.AddWithValue("@ReverseHinged", data.reversehinged)
                    thisCmd.Parameters.AddWithValue("@PelmetFlat", data.pelmetflat)
                    thisCmd.Parameters.AddWithValue("@ExtraFascia", data.extrafascia)
                    thisCmd.Parameters.AddWithValue("@HingesLoose", data.hingesloose)
                    thisCmd.Parameters.AddWithValue("@TiltrodType", data.tiltrodtype)
                    thisCmd.Parameters.AddWithValue("@TiltrodSplit", data.tiltrodsplit)
                    thisCmd.Parameters.AddWithValue("@SplitHeight1", splitheight1)
                    thisCmd.Parameters.AddWithValue("@SplitHeight2", splitheight2)
                    thisCmd.Parameters.AddWithValue("@DoorCutOut", data.cutout)
                    thisCmd.Parameters.AddWithValue("@SpecialShape", data.specialshape)
                    thisCmd.Parameters.AddWithValue("@TemplateProvided", data.templateprovided)
                    thisCmd.Parameters.AddWithValue("@Painting", data.painting)
                    thisCmd.Parameters.AddWithValue("@PaintingColour", data.paintingcolour)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", 1)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SoftRomanProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim controlname As String = String.Empty
        Dim controltype As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.controltype) Then controltype = orderClass.GetControlType(data.controltype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllengthvalue As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "BLIND TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "ROMAN STYLE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PLEASE CONTACT REZA@BIGBLINDS.CO.ID !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"

        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH ORDER !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If controltype = "Motorised" AndAlso width < 700 Then Return "MINIMUM WIDTH FOR MOTORISED IS 700MM !"
            If width < 360 Then Return "MINIMUM WIDTH IS 360MM !"
            If controlname = "Reg Cord Lock" Then
                If width > 2110 Then Return "MAXIMUM WIDTH FOR REG CORD LOCK IS 2110MM. PLEASE USE CHAIN OR MOTORISED !"
            End If
            If width > 2910 Then Return "MAXIMUM WIDTH IS 2910MM !"
        End If
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP ORDER !"
        If data.companyid = "2" AndAlso (data.rolename = "Customer" OrElse data.rolename = "Installer") Then
            If drop < 600 Then Return "MINIMUM DROP IS 600MM !"
            If drop > 3200 Then Return "MAXIMUM DROP IS 3200MM !"
        End If
        If String.IsNullOrEmpty(data.valanceoption) Then Return "VALANCE OPTION IS REQUIRED !"
        If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        If String.IsNullOrEmpty(data.chaincolour) AndAlso (controltype = "Chain" OrElse controltype = "Motorised") Then
            If controltype = "Chain" Then Return "CHAIN COLOUR IS REQUIRED !"
            Return "REMOTE TYPE IS REQUIRED !"
        End If
        If controlname = "Cord" Then
            If String.IsNullOrEmpty(data.controlcolour) Then Return "CORD COLOUR IS REQUIRED !"
            If String.IsNullOrEmpty(data.acorncolour) Then Return "ACORN COLOUR IS REQUIRED !"
        End If
        If controlname = "Chain" OrElse controlname = "Cord" Then
            If String.IsNullOrEmpty(data.controllength) Then
                If controlname = "Chain" Then Return "CHAIN LENGTH IS REQUIRED !"
                If controlname.Contains("Cord Lock") Then Return "CORD LENGTH IS REQUIRED !"
            End If
            If data.controllength = "Custom" Then
                If controlname = "Chain" Then
                    If String.IsNullOrEmpty(data.chainlengthvalue) Then Return "CHAIN LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.chainlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CHAIN LENGTH VALUE !"
                End If
                If controlname = "Cord" Then
                    If String.IsNullOrEmpty(data.cordlengthvalue) Then Return "CORD LENGTH VALUE IS REQUIRED !"
                    If Not Integer.TryParse(data.cordlengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CORD LENGTH VALUE !"
                End If
            End If
        End If
        If tubename = "Plantation" AndAlso String.IsNullOrEmpty(data.batten) Then Return "BATTEN COLOUR IS REQUIRED !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If tubename = "Classic" OrElse tubename = "Sewless" Then data.batten = String.Empty

        If controltype = "Chain" OrElse controltype = "Motorised" Then data.controlcolour = String.Empty
        If controltype = "Motorised" Then
            data.controllength = String.Empty
            controllengthvalue = 0
        End If

        If controlname = "Cord" Then data.chaincolour = Nothing

        If controlname = "Chain" OrElse controlname = "Cord" OrElse controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy LS40 3/30" Then
            data.charger = String.Empty
        End If

        If controlname = "Chain" OrElse controlname = "Cord" OrElse controlname = "Somfy LS40 3/30" OrElse controlname = "Somfy Altus 40 RTS 3/30" OrElse controlname = "Somfy Sonesse 30 WF 2/20 RTS" Then
            data.extensioncable = String.Empty : data.supply = String.Empty
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim groupfabric As String = orderClass.GetFabricGroup(data.fabrictype)
        If data.companydetailid = "5" OrElse data.companydetailid = "6" Then
            groupfabric = orderClass.GetFabricGroupLocal("Roman", data.fabrictype)
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, tubename)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.controllength = "Standard" Then
            If controlname = "Cord" Then controllengthvalue = Math.Ceiling(drop * 2 / 3)
            If controlname = "Chain" Then
                controllengthvalue = 550
                Dim thisFormula As Integer = Math.Ceiling(drop * 2 / 3)
                If thisFormula > 500 Then controllengthvalue = 750
                If thisFormula > 750 Then controllengthvalue = 1000
                If thisFormula > 1000 Then controllengthvalue = 1200
                If thisFormula > 1200 Then controllengthvalue = 1500
            End If
        End If

        If width > 1510 OrElse drop > 1510 Then
            orderClass.DeleteFilePrinting(data.orderid, data.printing)
            data.printing = String.Empty
        End If

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_SoftRoman", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                        thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", "1")
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlColour", If(String.IsNullOrEmpty(data.controlcolour), CType(DBNull.Value, Object), data.controlcolour))
                        thisCmd.Parameters.AddWithValue("@AcornColour", If(String.IsNullOrEmpty(data.acorncolour), CType(DBNull.Value, Object), data.acorncolour))
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@ValanceOption", data.valanceoption)
                        thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                        thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                        thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As SqlConnection = New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_SoftRoman", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", data.fabrictype)
                    thisCmd.Parameters.AddWithValue("@FabricColourId", data.fabriccolour)
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", "1")
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlColour", If(String.IsNullOrEmpty(data.controlcolour), CType(DBNull.Value, Object), data.controlcolour))
                    thisCmd.Parameters.AddWithValue("@AcornColour", If(String.IsNullOrEmpty(data.acorncolour), CType(DBNull.Value, Object), data.acorncolour))
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@ValanceOption", data.valanceoption)
                    thisCmd.Parameters.AddWithValue("@Batten", data.batten)
                    thisCmd.Parameters.AddWithValue("@Charger", data.charger)
                    thisCmd.Parameters.AddWithValue("@ExtensionCable", data.extensioncable)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@Printing", data.printing)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function VenetianProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim colourid As String = String.Empty
        Dim colourname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then colourid = orderClass.GetItemData("SELECT ColourType FROM Products WHERE Id='" & data.colourtype & "'")
        If Not String.IsNullOrEmpty(colourid) Then colourname = orderClass.GetColourName(colourid)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer

        Dim width As Integer
        Dim widthb As Integer
        Dim widthc As Integer

        Dim drop As Integer
        Dim dropb As Integer
        Dim dropc As Integer

        Dim markup As Integer

        Dim controlpositionb As String = String.Empty
        Dim tilterpositionb As String = String.Empty
        Dim controlpositionc As String = String.Empty
        Dim tilterpositionc As String = String.Empty

        Dim controllengthvalue As Integer
        Dim controllengthvalueb As Integer
        Dim controllengthvaluec As Integer

        Dim valancesizevalue As Integer
        Dim returnlengthvalue As Integer

        Dim cuttopleftwidth As Integer = 0
        Dim cuttopleftheight As Integer = 0
        Dim cuttoprightwidth As Integer = 0
        Dim cuttoprightheight As Integer = 0
        Dim cutbottomleftwidth As Integer = 0
        Dim cutbottomleftheight As Integer = 0
        Dim cutbottomrightwidth As Integer = 0
        Dim cutbottomrightheight As Integer = 0

        Dim cuttopleftwidthb As Integer = 0
        Dim cuttopleftheightb As Integer = 0
        Dim cuttoprightwidthb As Integer = 0
        Dim cuttoprightheightb As Integer = 0
        Dim cutbottomleftwidthb As Integer = 0
        Dim cutbottomleftheightb As Integer = 0
        Dim cutbottomrightwidthb As Integer = 0
        Dim cutbottomrightheightb As Integer = 0

        Dim cuttopleftwidthc As Integer = 0
        Dim cuttopleftheightc As Integer = 0
        Dim cuttoprightwidthc As Integer = 0
        Dim cuttoprightheightc As Integer = 0
        Dim cutbottomleftwidthc As Integer = 0
        Dim cutbottomleftheightc As Integer = 0
        Dim cutbottomrightwidthc As Integer = 0
        Dim cutbottomrightheightc As Integer = 0

        Dim linearmetre As Decimal
        Dim linearmetreb As Decimal
        Dim linearmetrec As Decimal

        Dim squaremetre As Decimal
        Dim squaremetreb As Decimal
        Dim squaremetrec As Decimal

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "VENETIAN TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.subtype) Then Return "SUB VENETIAN TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" OrElse blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" Then
            If String.IsNullOrEmpty(data.tassel) Then Return "TASSEL OPTION IS REQUIRED !"
        End If
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH ORDER !"
        If data.subtype = "Single" AndAlso (blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" OrElse blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm") Then
            If width < 250 Then Return "MINIMUM WIDTH IS 250MM !"
        End If
        If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
            If blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" Then
                If width < 300 Then Return "MINIMUM WIDTH IS 300MM !"
            End If
            If blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm" Then
                If width < 300 Then Return "MINIMUM WIDTH IS 300MM !"
            End If
        End If
        If blindname = "Econo 50mm (Cordless)" OrElse blindname = "Ultraslat 50mm (Cordless)" Then
            If width < 610 Then Return "MINIMUM WIDTH IS 610MM !"
        End If
        If blindname = "Basswood 50mm" Then
            If colourname = "Super White" OrElse colourname = "Pristine White" Then
                If width > 2710 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 2710MM !", colourname.ToUpper())
            End If
            If colourname = "Maraschino Cherry" OrElse colourname = "Oregon" OrElse colourname = "Chestnut" Then
                If width > 2410 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 2410MM !", colourname.ToUpper())
            End If
            If colourname = "Mocha" Then
                If width > 2110 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 2110MM !", colourname.ToUpper())
            End If
        End If
        If blindname = "Basswood 63mm" Then
            If colourname = "Super White" OrElse colourname = "Pristine White" Then
                If width > 2710 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 2710MM !", colourname.ToUpper())
            End If
            If colourname = "Maraschino Cherry" OrElse colourname = "Oregon" OrElse colourname = "Chestnut" OrElse colourname = "Mocha" Then
                If width > 2410 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 2410MM !", colourname.ToUpper())
            End If
            If colourname = "Sequoia" Then
                If width > 1610 Then Return String.Format("MAXIMUM WIDTH FOR {0} IS 1610MM !", colourname.ToUpper())
            End If
        End If
        If blindname = "Econo 50mm (Cordless)" OrElse blindname = "Ultraslat 50mm (Cordless)" Then
            If width > 2410 Then Return "MAXIMUM WIDTH IS 2410MM !"
        End If
        If width > 2710 Then Return "MAXIMUM WIDTH IS 2710MM !"

        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP ORDER !"
        If blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" Then
            If drop < 200 Then Return "MINIMUM DROP IS 200MM !"
            If drop > 3200 Then Return "MINIMUM DROP IS 3200MM !"
        End If
        If blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm" Then
            If drop < 200 Then Return "MINIMUM DROP IS 200MM !"
            If drop > 3200 Then Return "MINIMUM DROP IS 3200MM !"
        End If
        If blindname = "Econo 50mm (Cordless)" OrElse blindname = "Ultraslat 50mm (Cordless)" Then
            If drop < 600 Then Return "MINIMUM DROP IS 600MM !"
            If drop > 2410 Then Return "MINIMUM DROP IS 2500MM !"
        End If
        If data.subtype = "Single" AndAlso (blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" OrElse blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm") Then
            If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
        End If
        If data.subtype = "Single" AndAlso String.IsNullOrEmpty(data.tilterposition) Then Return "TILTER POSITION IS REQUIRED !"
        If width > 250 AndAlso width < 310 Then
            If data.controlposition <> "N/A" Then
                Return "THE CONTROL POSITION MUST BE SET TO N/A. PLEASE ALSO ENSURE THAT THE TILT POSITION IS SET TO CENTRE !"
            End If
            If data.tilterposition <> "Centre" Then
                Return "THE TILTER POSITION MUST BE SET TO CENTRE. PLEASE ALSO ENSURE THAT THE CONTROL POSITION IS SET TO N/A !"
            End If
        End If
        If width > 310 AndAlso width <= 410 AndAlso data.controlposition = data.tilterposition Then
            Return "PLEASE USE OPPOSITE CONTROL AND TILTER POSITIONS !"
        End If
        If blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" OrElse blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm" Then
            If String.IsNullOrEmpty(data.controllength) Then Return "CORD LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CONTROL LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.controllengthvalue, controllengthvalue) OrElse controllengthvalue <= 0 Then Return "PLEASE CHECK YOUR CORD LENGTH !"
            End If
        End If
        If blindname = "Econo 50mm (Cordless)" AndAlso String.IsNullOrEmpty(data.wandlengthvalue) Then Return "WAND LENGTH IS REQUIRED !"
        If data.cutout = "Yes" Then
            If String.IsNullOrEmpty(data.cuttopleftwidth) AndAlso String.IsNullOrEmpty(data.cuttoprightwidth) AndAlso String.IsNullOrEmpty(data.cutbottomleftwidth) AndAlso String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                Return "CUT OUT VALUE IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.cuttopleftwidth) Then
                If Not Integer.TryParse(data.cuttopleftwidth, cuttopleftwidth) OrElse cuttopleftwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP LEFT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP LEFT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cuttopleftheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP LEFT HEIGHT IS REQURIED !"
                    End If
                    Return "CUT TOP LEFT HEIGHT IS REQURIED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cuttopleftheight) Then
                If Not Integer.TryParse(data.cuttopleftheight, cuttopleftheight) OrElse cuttopleftheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP LEFT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP LEFT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cuttopleftwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP LEFT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT TOP LEFT WIDTH IS REQUIRED !"
                End If
            End If

            If Not String.IsNullOrEmpty(data.cuttoprightwidth) Then
                If Not Integer.TryParse(data.cuttoprightwidth, cuttoprightwidth) OrElse cuttoprightwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP RIGHT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP RIGHT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cuttoprightheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP RIGHT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT TOP RIGHT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cuttoprightheight) Then
                If Not Integer.TryParse(data.cuttoprightheight, cuttoprightheight) OrElse cuttoprightheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT TOP RIGHT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT TOP RIGHT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cuttoprightwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT TOP RIGHT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT TOP RIGHT WIDTH IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomleftwidth) Then
                If Not Integer.TryParse(data.cutbottomleftwidth, cutbottomleftwidth) OrElse cutbottomleftwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM LEFT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM LEFT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cutbottomleftheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomleftheight) Then
                If Not Integer.TryParse(data.cutbottomleftheight, cutbottomleftheight) OrElse cutbottomleftheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM LEFT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM LEFT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cutbottomleftwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                If Not Integer.TryParse(data.cutbottomrightwidth, cutbottomrightwidth) OrElse cutbottomrightwidth < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM RIGHT WIDTH !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM RIGHT WIDTH !"
                End If
                If String.IsNullOrEmpty(data.cutbottomrightheight) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM RIGHT HEIGHT IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM RIGHT HEIGHT IS REQUIRED !"
                End If
            End If
            If Not String.IsNullOrEmpty(data.cutbottomrightheight) Then
                If Not Integer.TryParse(data.cutbottomrightheight, cutbottomrightheight) OrElse cutbottomrightheight < 0 Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "PLEASE CHECK YOUR FIRST CUT BOTTOM RIGHT HEIGHT !"
                    End If
                    Return "PLEASE CHECK YOUR CUT BOTTOM RIGHT HEIGHT !"
                End If
                If String.IsNullOrEmpty(data.cutbottomrightwidth) Then
                    If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
                        Return "FIRST CUT BOTTOM RIGHT WIDTH IS REQUIRED !"
                    End If
                    Return "CUT BOTTOM RIGHT WIDTH IS REQUIRED !"
                End If
            End If
        End If
        If data.subtype.Contains("2 on 1") OrElse data.subtype.Contains("3 on 1") Then
            If String.IsNullOrEmpty(data.widthb) Then Return "SECOND WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthb, widthb) OrElse widthb <= 0 Then Return "PLEASE CHECK YOUR SECOND WIDTH !"
            If widthb < 300 Then Return "MINIMUM WIDTH FOR SECOND BLIND IS 300MM !"
            If widthb > 2710 Then Return "MAXIMUM WIDTH FOR SECOND BLIND IS 2710MM !"
            If width + widthb >= 4000 Then Return "MAXIMUM TOTAL WIDTH IS 4000MM !"
            If String.IsNullOrEmpty(data.dropb) Then Return "SECOND DROP IS REQUIRED !"
            If Not Integer.TryParse(data.dropb, dropb) OrElse dropb <= 0 Then Return "PLEASE CHECK YOUR SECOND DROP !"
            If String.IsNullOrEmpty(data.controllengthb) Then Return "SECOND CORD LENGTH IS REQUIRED !"
            If data.controllengthb = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalueb) Then Return "SECOND CORD LENGTH VALUE IS REQUIRED !"
                If Not String.IsNullOrEmpty(data.controllengthvalueb) Then
                    If Not Integer.TryParse(data.controllengthvalueb, controllengthvalueb) OrElse controllengthvalueb <= 0 Then Return "PLEASE CHECK YOUR SECOND CORD LENGTH !"
                End If
            End If
            If data.cutoutb = "Yes" Then
                If String.IsNullOrEmpty(data.cuttopleftwidthb) AndAlso String.IsNullOrEmpty(data.cuttoprightwidthb) AndAlso String.IsNullOrEmpty(data.cutbottomleftwidthb) AndAlso String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                    Return "SECOND CUT OUT VALUE IS REQUIRED !"
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftwidthb) Then
                    If Not Integer.TryParse(data.cuttopleftwidthb, cuttopleftwidthb) OrElse cuttopleftwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftheightb) Then
                        Return "SECOND CUT TOP LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftheightb) Then
                    If Not Integer.TryParse(data.cuttopleftheightb, cuttopleftheightb) OrElse cuttopleftheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftwidthb) Then
                        Return "SECOND CUT TOP LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightwidthb) Then
                    If Not Integer.TryParse(data.cuttoprightwidthb, cuttoprightwidthb) OrElse cuttoprightwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightheightb) Then
                        Return "SECOND CUT TOP RIGHT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightheightb) Then
                    If Not Integer.TryParse(data.cuttoprightheightb, cuttoprightheightb) OrElse cuttoprightheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT TOP RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightwidthb) Then
                        Return "SECOND CUT TOP RIGHT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftwidthb) Then
                    If Not Integer.TryParse(data.cutbottomleftwidthb, cutbottomleftwidthb) OrElse cutbottomleftwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftheightb) Then
                        Return "SECOND CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftheightb) Then
                    If Not Integer.TryParse(data.cutbottomleftheightb, cutbottomleftheightb) OrElse cutbottomleftheightb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftwidthb) Then
                        Return "SECOND CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                    If Not Integer.TryParse(data.cutbottomrightwidthb, cutbottomrightwidthb) OrElse cutbottomrightwidthb < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightheightb) Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT HEIGHT !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightheightb) Then
                    If Not Integer.TryParse(data.cutbottomrightheightb, cutbottomrightheightb) OrElse cutbottomrightheight < 0 Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightwidthb) Then
                        Return "PLEASE CHECK YOUR SECOND CUT BOTTOM RIGHT WIDTH !"
                    End If
                End If
            End If
        End If
        If data.subtype.Contains("3 on 1") Then
            If String.IsNullOrEmpty(data.widthc) Then Return "THIRD WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.widthc, widthc) OrElse widthc <= 0 Then Return "PLEASE CHECK YOUR THIRD WIDTH !"
            If widthc < 300 Then Return "MINIMUM WIDTH FOR THIRD BLIND IS 300MM !"
            If widthc > 2710 Then Return "MAXIMUM WIDTH FOR THIRD BLIND IS 2710MM !"
            If width + widthb + widthc >= 4000 Then Return "MAXIMUM TOTAL WIDTH IS 4000MM !"
            If String.IsNullOrEmpty(data.dropc) Then Return "THIRD DROP IS REQUIRED !"
            If Not Integer.TryParse(data.dropc, dropc) OrElse dropc <= 0 Then Return "PLEASE CHECK YOUR THIRD DROP !"
            If String.IsNullOrEmpty(data.controllengthc) Then Return "THIRD CORD LENGTH IS REQUIRED !"
            If data.controllengthb = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvaluec) Then Return "THIRD CORD LENGTH VALUE IS REQUIRED !"
                If Not String.IsNullOrEmpty(data.controllengthvaluec) Then
                    If Not Integer.TryParse(data.controllengthvaluec, controllengthvaluec) OrElse controllengthvaluec <= 0 Then Return "PLEASE CHECK YOUR THIRD CORD LENGTH !"
                End If
            End If
            If data.cutoutc = "Yes" Then
                If String.IsNullOrEmpty(data.cuttopleftwidthc) AndAlso String.IsNullOrEmpty(data.cuttoprightwidthc) AndAlso String.IsNullOrEmpty(data.cutbottomleftwidthc) AndAlso String.IsNullOrEmpty(data.cutbottomrightwidthc) Then
                    Return "THIRD CUT OUT VALUE IS REQUIRED !"
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftwidthc) Then
                    If Not Integer.TryParse(data.cuttopleftwidthc, cuttopleftwidthc) OrElse cuttopleftwidthc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT TOP LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftheightc) Then
                        Return "THIRD CUT TOP LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttopleftheightc) Then
                    If Not Integer.TryParse(data.cuttopleftheightc, cuttopleftheightc) OrElse cuttopleftheightc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT TOP LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttopleftwidthc) Then
                        Return "THIRD CUT TOP LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightwidthc) Then
                    If Not Integer.TryParse(data.cuttoprightwidthc, cuttoprightwidthc) OrElse cuttoprightwidthc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT TOP RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightheightc) Then
                        Return "THIRD CUT TOP RIGHT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cuttoprightheightc) Then
                    If Not Integer.TryParse(data.cuttoprightheightc, cuttoprightheightc) OrElse cuttoprightheightc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT TOP RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cuttoprightwidthc) Then
                        Return "THIRD CUT TOP RIGHT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftwidthc) Then
                    If Not Integer.TryParse(data.cutbottomleftwidthc, cutbottomleftwidthc) OrElse cutbottomleftwidthc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT BOTTOM LEFT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftheightc) Then
                        Return "THIRD CUT BOTTOM LEFT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomleftheightc) Then
                    If Not Integer.TryParse(data.cutbottomleftheightc, cutbottomleftheightc) OrElse cutbottomleftheightc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT BOTTOM LEFT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomleftwidthc) Then
                        Return "THIRD CUT BOTTOM LEFT WIDTH IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightwidthc) Then
                    If Not Integer.TryParse(data.cutbottomrightwidthc, cutbottomrightwidthc) OrElse cutbottomrightwidthc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT BOTTOM RIGHT WIDTH !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightheightc) Then
                        Return "THIRD CUT BOTTOM RIGHT HEIGHT IS REQUIRED !"
                    End If
                End If
                If Not String.IsNullOrEmpty(data.cutbottomrightheightc) Then
                    If Not Integer.TryParse(data.cutbottomrightheightc, cutbottomrightheightc) OrElse cutbottomrightheightc < 0 Then
                        Return "PLEASE CHECK YOUR THIRD CUT BOTTOM RIGHT HEIGHT !"
                    End If
                    If String.IsNullOrEmpty(data.cutbottomrightwidthc) Then
                        Return "THIRD CUT BOTTOM RIGHT WIDTH IS REQUIRED !"
                    End If
                End If
            End If
        End If
        If String.IsNullOrEmpty(data.valancetype) Then Return "VALANCE TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.valancesize) Then Return "VALANCE SIZE IS REQUIRED !"
        If data.valancesize = "Custom" Then
            If String.IsNullOrEmpty(data.valancesizevalue) Then Return "VALANCE SIZE VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.valancesizevalue, valancesizevalue) OrElse valancesizevalue <= 0 Then Return "PLEASE CHECK YOUR VALANCE SIZE VALUE ORDER !"
        End If
        If Not String.IsNullOrEmpty(data.returnposition) Then
            If String.IsNullOrEmpty(data.returnlength) Then Return "VALANCE RETURN LENGTH IS REQUIRED !"
            If data.returnlength = "Custom" Then
                If String.IsNullOrEmpty(data.returnlengthvalue) Then Return "VALANCE RETURN LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.returnlengthvalue, returnlengthvalue) OrElse returnlengthvalue <= 0 Then Return "PLEASE CHECK YOUR VALANCE RETURN LENGTH VALUE !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        linearmetre = width / 1000
        squaremetre = width * drop / 1000000

        If blindname = "Econo 50mm (Cordless)" Then
            widthb = 0 : dropb = 0
            data.controlposition = String.Empty

            data.controllengthb = String.Empty : controllengthvalueb = 0
            data.controllengthc = String.Empty : controllengthvaluec = 0
            data.tassel = String.Empty
            data.controllength = "Custom"
            controllengthvalue = data.wandlengthvalue
            data.cutout = String.Empty
            data.cutoutb = String.Empty
            data.cutoutc = String.Empty
        End If
        If blindname = "Basswood 50mm" OrElse blindname = "Basswood 63mm" OrElse blindname = "Econo 50mm" OrElse blindname = "Econo 63mm" OrElse blindname = "Ultraslat 50mm" OrElse blindname = "Ultraslat 63mm" Then
            If data.subtype = "Single" Then
                widthb = 0 : dropb = 0
                widthc = 0 : dropc = 0

                data.controllengthb = String.Empty
                data.controllengthc = String.Empty

                controllengthvalueb = 0
                controllengthvaluec = 0

                data.cutoutb = String.Empty
                data.cutoutc = String.Empty
            End If
            If data.subtype = "2 on 1 Left-Left" Then
                data.controlposition = "Left"
                data.tilterposition = "Left"
                controlpositionb = "Left"
                tilterpositionb = String.Empty

                data.controllengthc = String.Empty
                controllengthvalueb = 0

                linearmetreb = widthb / 1000
                squaremetreb = widthb * dropb / 1000000

                widthc = 0 : dropc = 0

                totalitems = 2
            End If
            If data.subtype = "2 on 1 Right-Right" Then
                data.controlposition = "Right"
                data.tilterposition = String.Empty
                controlpositionb = "Right"
                tilterpositionb = "Right"

                widthc = 0 : dropc = 0

                data.controllengthc = String.Empty
                controllengthvaluec = 0

                linearmetreb = widthb / 1000
                squaremetreb = widthb * dropb / 1000000

                totalitems = 2
            End If
            If data.subtype = "2 on 1 Left-Right" Then
                data.controlposition = "Left" : data.tilterposition = "Left"
                controlpositionb = "Right" : tilterpositionb = "Right"

                widthc = 0 : dropc = 0

                data.controllengthc = String.Empty
                controllengthvaluec = 0

                linearmetreb = widthb / 1000
                squaremetreb = widthb * dropb / 1000000

                totalitems = 2
            End If
            If data.subtype = "3 on 1 Left-Left-Right" Then
                data.controlposition = "Left" : data.tilterposition = "Left"
                controlpositionb = "Left" : tilterpositionb = "Left"
                controlpositionc = "Right" : tilterpositionc = "Right"

                linearmetreb = widthb / 1000
                squaremetreb = widthb * dropb / 1000000

                linearmetrec = widthc / 1000
                squaremetrec = widthc * dropc / 1000000

                totalitems = 3
            End If
            If data.subtype = "3 on 1 Left-Right-Right" Then
                data.controlposition = "Left" : data.tilterposition = "Left"
                controlpositionb = "Right" : tilterpositionb = "Right"
                controlpositionc = "Right" : tilterpositionc = "Right"

                linearmetreb = widthb / 1000
                squaremetreb = widthb * dropb / 1000000

                linearmetrec = widthc / 1000
                squaremetrec = widthc * dropc / 1000000

                totalitems = 3
            End If
            If data.cutout = "Yes" Then
                If Not String.IsNullOrEmpty(data.cuttopleftwidth) Then cuttopleftwidth = data.cuttopleftwidth
                If Not String.IsNullOrEmpty(data.cuttopleftheight) Then cuttopleftheight = data.cuttopleftheight
                If Not String.IsNullOrEmpty(data.cuttoprightwidth) Then cuttoprightwidth = data.cuttoprightwidth
                If Not String.IsNullOrEmpty(data.cuttoprightheight) Then cuttoprightheight = data.cuttoprightheight
                If Not String.IsNullOrEmpty(data.cutbottomleftwidth) Then cutbottomleftwidth = data.cutbottomleftwidth
                If Not String.IsNullOrEmpty(data.cutbottomleftheight) Then cutbottomleftheight = data.cutbottomleftheight
                If Not String.IsNullOrEmpty(data.cutbottomrightwidth) Then cutbottomrightwidth = data.cutbottomrightwidth
                If Not String.IsNullOrEmpty(data.cutbottomrightheight) Then cutbottomrightheight = data.cutbottomrightheight
            End If
            If data.cutoutb = "Yes" Then
                If Not String.IsNullOrEmpty(data.cuttopleftwidthb) Then cuttopleftwidthb = data.cuttopleftwidthb
                If Not String.IsNullOrEmpty(data.cuttopleftheightb) Then cuttopleftheightb = data.cuttopleftheightb
                If Not String.IsNullOrEmpty(data.cuttoprightwidthb) Then cuttoprightwidthb = data.cuttoprightwidthb
                If Not String.IsNullOrEmpty(data.cuttoprightheightb) Then cuttoprightheightb = data.cuttoprightheightb
                If Not String.IsNullOrEmpty(data.cutbottomleftwidthb) Then cutbottomleftwidthb = data.cutbottomleftwidthb
                If Not String.IsNullOrEmpty(data.cutbottomleftheightb) Then cutbottomleftheightb = data.cutbottomleftheightb
                If Not String.IsNullOrEmpty(data.cutbottomrightwidthb) Then cutbottomrightwidthb = data.cutbottomrightwidthb
                If Not String.IsNullOrEmpty(data.cutbottomrightheightb) Then cutbottomrightheightb = data.cutbottomrightheightb
            End If
            If data.cutoutc = "Yes" Then
                If Not String.IsNullOrEmpty(data.cuttopleftwidthc) Then cuttopleftwidthc = data.cuttopleftwidthc
                If Not String.IsNullOrEmpty(data.cuttopleftheightc) Then cuttopleftheightc = data.cuttopleftheightc
                If Not String.IsNullOrEmpty(data.cuttoprightwidthc) Then cuttoprightwidthc = data.cuttoprightwidthc
                If Not String.IsNullOrEmpty(data.cuttoprightheightc) Then cuttoprightheightc = data.cuttoprightheightc
                If Not String.IsNullOrEmpty(data.cutbottomleftwidthc) Then cutbottomleftwidthc = data.cutbottomleftwidthc
                If Not String.IsNullOrEmpty(data.cutbottomleftheightc) Then cutbottomleftheightc = data.cutbottomleftheightc
                If Not String.IsNullOrEmpty(data.cutbottomrightwidthc) Then cutbottomrightwidthc = data.cutbottomrightwidthc
                If Not String.IsNullOrEmpty(data.cutbottomrightheightc) Then cutbottomrightheightc = data.cutbottomrightheightc
            End If
            If data.controllength = "Standard" Then
                controllengthvalue = Math.Ceiling(drop * 2 / 3)
                If controllengthvalue < 550 Then controllengthvalue = 550
            End If
            If data.controllengthb = "Standard" Then
                controllengthvalueb = Math.Ceiling(dropb * 2 / 3)
                If controllengthvalueb < 550 Then controllengthvalueb = 550
            End If
            If data.controllengthc = "Standard" Then
                controllengthvaluec = Math.Ceiling(dropc * 2 / 3)
                If controllengthvaluec < 550 Then controllengthvaluec = 550
            End If
            If String.IsNullOrEmpty(data.returnposition) Then
                data.returnlength = String.Empty
                returnlengthvalue = 0
            End If
        End If
        If data.valancesize = "Standard" Then
            If data.mounting = "Opening Size Reveal Fit" Then valancesizevalue = width + widthb - 1
            If data.mounting = "Opening Size Face Fit" Then valancesizevalue = width + widthb + 20
            If data.mounting = "Make Size Reveal Fit" Then valancesizevalue = width + widthb + 9
            If data.mounting = "Make Size Face Fit" Then valancesizevalue = width + widthb + 20

            If data.returnposition = "Both Sides" Then
                valancesizevalue = width + widthb + 20
            End If
            If data.returnposition = "Left" OrElse data.returnposition = "Right" Then
                valancesizevalue = width + widthb + 10
            End If
        End If

        If data.returnlength = "Standard" Then
            returnlengthvalue = 70
            If blindName.Contains("Econo") Then returnlengthvalue = 77
            If data.mounting = "Opening Size Reveal Fit" OrElse data.mounting = "Make Size Reveal Fit" Then
                returnlengthvalue = 20
            End If
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, blindname)
        If blindname = "Ultraslat 50mm" Then
            groupname = String.Format("{0} - {1}", designname, "Econo 50mm")
        End If
        If blindname = "Ultraslat 63mm" Then
            groupname = String.Format("{0} - {1}", designname, "Econo 63mm")
        End If
        If blindname = "Ultraslat 50mm (Cordless)" Then
            groupname = String.Format("{0} - {1}", designname, "Econo 50mm (Cordless)")
        End If
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)
        Dim priceproductgroupb As String = String.Empty
        Dim priceproductgroupc As String = String.Empty

        If data.subtype.Contains("2 on 1") Then priceproductgroupb = priceproductgroup
        If data.subtype.Contains("3 on 1") Then priceproductgroupb = priceproductgroup : priceproductgroupc = priceproductgroup

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Venetian", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@SubType", data.subtype)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlPositionB", controlpositionb)
                        thisCmd.Parameters.AddWithValue("@ControlPositionC", controlpositionc)
                        thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                        thisCmd.Parameters.AddWithValue("@TilterPositionB", tilterpositionb)
                        thisCmd.Parameters.AddWithValue("@TilterPositionC", tilterpositionc)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                        thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@DropB", dropb)
                        thisCmd.Parameters.AddWithValue("@DropC", dropc)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthC", data.controllengthc)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthvalueb)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValueC", controllengthvaluec)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", data.wandlengthvalue)
                        thisCmd.Parameters.AddWithValue("@ValanceType", data.valancetype)
                        thisCmd.Parameters.AddWithValue("@ValanceSize", data.valancesize)
                        thisCmd.Parameters.AddWithValue("@ValanceSizeValue", valancesizevalue)
                        thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                        thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                        thisCmd.Parameters.AddWithValue("@CutOut", data.cutout)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftWidth", cuttopleftwidth)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftHeight", cuttopleftheight)
                        thisCmd.Parameters.AddWithValue("@CutTopRightWidth", cuttoprightwidth)
                        thisCmd.Parameters.AddWithValue("@CutTopRightHeight", cuttoprightheight)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftWidth", cutbottomleftwidth)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftHeight", cutbottomleftheight)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightWidth", cutbottomrightwidth)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightHeight", cutbottomrightheight)
                        thisCmd.Parameters.AddWithValue("@CutOutB", data.cutoutb)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftWidthB", cuttopleftwidthb)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftHeightB", cuttopleftheightb)
                        thisCmd.Parameters.AddWithValue("@CutTopRightWidthB", cuttoprightwidthb)
                        thisCmd.Parameters.AddWithValue("@CutTopRightHeightB", cuttoprightheightb)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthB", cutbottomleftwidthb)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightB", cutbottomleftheightb)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightWidthB", cutbottomrightwidthb)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightHeightB", cutbottomrightheightb)
                        thisCmd.Parameters.AddWithValue("@CutOutC", data.cutoutc)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftWidthC", cuttopleftwidthc)
                        thisCmd.Parameters.AddWithValue("@CutTopLeftHeightC", cuttopleftheightc)
                        thisCmd.Parameters.AddWithValue("@CutTopRightWidthC", cuttoprightwidthc)
                        thisCmd.Parameters.AddWithValue("@CutTopRightHeightC", cuttoprightheightc)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthC", cutbottomleftwidthc)
                        thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightC", cutbottomleftheightc)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightWidthC", cutbottomrightwidthc)
                        thisCmd.Parameters.AddWithValue("@CutBottomRightHeightC", cutbottomrightheightc)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                        thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                        thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                        thisCmd.Parameters.AddWithValue("@Tassel", data.tassel)
                        thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Venetian", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdB", If(String.IsNullOrEmpty(priceproductgroupb), CType(DBNull.Value, Object), priceproductgroupb))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupIdC", If(String.IsNullOrEmpty(priceproductgroupc), CType(DBNull.Value, Object), priceproductgroupc))
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@SubType", data.subtype)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlPositionB", controlpositionb)
                    thisCmd.Parameters.AddWithValue("@ControlPositionC", controlpositionc)
                    thisCmd.Parameters.AddWithValue("@TilterPosition", data.tilterposition)
                    thisCmd.Parameters.AddWithValue("@TilterPositionB", tilterpositionb)
                    thisCmd.Parameters.AddWithValue("@TilterPositionC", tilterpositionc)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@WidthB", widthb)
                    thisCmd.Parameters.AddWithValue("@WidthC", widthc)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@DropB", dropb)
                    thisCmd.Parameters.AddWithValue("@DropC", dropc)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthB", data.controllengthb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthC", data.controllengthc)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllengthvalue)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueB", controllengthvalueb)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValueC", controllengthvaluec)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", data.wandlengthvalue)
                    thisCmd.Parameters.AddWithValue("@ValanceType", data.valancetype)
                    thisCmd.Parameters.AddWithValue("@ValanceSize", data.valancesize)
                    thisCmd.Parameters.AddWithValue("@ValanceSizeValue", valancesizevalue)
                    thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                    thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                    thisCmd.Parameters.AddWithValue("@CutOut", data.cutout)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftWidth", cuttopleftwidth)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftHeight", cuttopleftheight)
                    thisCmd.Parameters.AddWithValue("@CutTopRightWidth", cuttoprightwidth)
                    thisCmd.Parameters.AddWithValue("@CutTopRightHeight", cuttoprightheight)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftWidth", cutbottomleftwidth)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftHeight", cutbottomleftheight)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightWidth", cutbottomrightwidth)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightHeight", cutbottomrightheight)
                    thisCmd.Parameters.AddWithValue("@CutOutB", data.cutoutb)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftWidthB", cuttopleftwidthb)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftHeightB", cuttopleftheightb)
                    thisCmd.Parameters.AddWithValue("@CutTopRightWidthB", cuttoprightwidthb)
                    thisCmd.Parameters.AddWithValue("@CutTopRightHeightB", cuttoprightheightb)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthB", cutbottomleftwidthb)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightB", cutbottomleftheightb)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightWidthB", cutbottomrightwidthb)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightHeightB", cutbottomrightheightb)
                    thisCmd.Parameters.AddWithValue("@CutOutC", data.cutoutc)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftWidthC", cuttopleftwidthc)
                    thisCmd.Parameters.AddWithValue("@CutTopLeftHeightC", cuttopleftheightc)
                    thisCmd.Parameters.AddWithValue("@CutTopRightWidthC", cuttoprightwidthc)
                    thisCmd.Parameters.AddWithValue("@CutTopRightHeightC", cuttoprightheightc)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftWidthC", cutbottomleftwidthc)
                    thisCmd.Parameters.AddWithValue("@CutBottomLeftHeightC", cutbottomleftheightc)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightWidthC", cutbottomrightwidthc)
                    thisCmd.Parameters.AddWithValue("@CutBottomRightHeightC", cutbottomrightheightc)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@LinearMetreB", linearmetreb)
                    thisCmd.Parameters.AddWithValue("@LinearMetreC", linearmetrec)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetreB", squaremetreb)
                    thisCmd.Parameters.AddWithValue("@SquareMetreC", squaremetrec)
                    thisCmd.Parameters.AddWithValue("@Tassel", data.tassel)
                    thisCmd.Parameters.AddWithValue("@Supply", data.supply)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If orderType = "Builder" AndAlso orderStatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemId, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function VerticalProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim tubename As String = String.Empty
        Dim controlname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.tubetype) Then tubename = orderClass.GetTubeName(data.tubetype)
        If Not String.IsNullOrEmpty(data.controltype) Then controlname = orderClass.GetControlName(data.controltype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim qtyblade As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim controllength As Integer
        Dim wandlength As Integer
        Dim markup As Integer

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "VERTICAL SYSTEM IS REQUIRED !"
        If String.IsNullOrEmpty(data.tubetype) Then Return "SLAT TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.controltype) Then Return "CONTROL TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "TRACK COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        End If
        If blindname = "Track Only" AndAlso data.fabricinsert = "Yes" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Slat Only" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
        End If
        If blindname = "Track Only" OrElse blindname = "Slat Only" Then
            If String.IsNullOrEmpty(data.qtyblade) Then Return "BLADE QTY IS REQUIRED !"
            If Not Integer.TryParse(data.qtyblade, qtyblade) OrElse qtyblade <= 0 Then Return "PLEASE CHECK YOUR BLADE QTY !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH ORDER !"
            If width < 300 Then Return "MINIMUM WIDTH IS 300MM !"
            If tubename = "89mm" AndAlso width > 5511 Then Return "MAXIMUM WIDTH IS 5511MM !"
            If tubename = "127mm" AndAlso width > 5477 Then Return "MAXIMUM WIDTH IS 5477MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Slat Only" Then
            If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
            If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
            If drop < 300 Then Return "MINIMUM DROP IS 300MM !"
            If drop > 3050 Then Return "MAXIMUM DROP IS 3050MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.stackposition) Then Return "STACK POSITION IS REQUIRED !"
            If controlname = "Chain" Then
                If String.IsNullOrEmpty(data.controlposition) Then Return "CONTROL POSITION IS REQUIRED !"
                If String.IsNullOrEmpty(data.chaincolour) Then Return "CHAIN COLOUR IS REQUIRED !"
            End If
            If controlname = "Wand" Then
                If String.IsNullOrEmpty(data.wandcolour) Then Return "WAND COLOUR IS REQUIRED !"
            End If
        End If
        If blindname = "Complete Set" Then
            If String.IsNullOrEmpty(data.controllength) Then Return "CONTROL LENGTH IS REQUIRED !"
            If data.controllength = "Custom" Then
                If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CONTROL LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.controllengthvalue, controllength) OrElse controllength <= 0 Then Return "PLEASE CHECK YOUR CONTROL LENGTH !"
                If controlname = "Wand" Then
                    Dim thisStandard As Integer = Math.Ceiling(drop * 2 / 3)
                    If controllength > 1000 Then Return "MAXIMUM WAND LENGTH IS 1000MM !"
                End If
            End If
        End If
        If blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.controllengthvalue) Then Return "CONTROL LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.controllengthvalue, controllength) OrElse controllength <= 0 Then Return "PLEASE CHECK YOUR CONTROL LENGTH !"
            If controlname = "Wand" AndAlso controllength > 1000 Then Return "MAXIMUM WAND LENGTH IS 1000MM !"
        End If
        If blindname = "Complete Set" OrElse blindname = "Slat Only" Then
            If String.IsNullOrEmpty(data.bottomjoining) Then Return "BOTTOM JOINING IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Complete Set" Then
            qtyblade = 0
            If data.controllength = "Standard" Then
                controllength = Math.Ceiling(drop * 2 / 3)
            End If
            If controlname = "Chain" Then
                data.wandcolour = String.Empty
            End If
            If controlname = "Wand" Then
                data.chaincolour = String.Empty
                wandlength = controllength
                If controllength > 1000 Then wandlength = 1000 : controllength = 1000

                If data.stackposition = "Left" Then data.controlposition = "Right"
                If data.stackposition = "Right" Then data.controlposition = "Left"
                If data.stackposition = "Centre" Then data.controlposition = "Right and Left"
                If data.stackposition = "Split" Then data.controlposition = "Middle"
            End If
        End If
        If blindname = "Slat Only" Then
            data.mounting = String.Empty
            data.fabricinsert = String.Empty
            data.stackposition = String.Empty
            data.controlposition = String.Empty
            data.controlcolour = String.Empty
            data.controllength = String.Empty
            controllength = 0 : wandlength = 0
            data.bracketextension = String.Empty
            data.sloping = String.Empty

            If tubename = "127mm" Then
                width = qtyblade * 115 : If qtyblade < 6 Then width = 472
            End If
            If tubename = "89mm" Then
                width = qtyblade * 79 : If qtyblade < 5 Then width = 591
            End If
        End If
        If blindname = "Track Only" Then
            If String.IsNullOrEmpty(data.fabricinsert) Then
                data.fabrictype = String.Empty : data.fabriccolour = String.Empty
            End If
            drop = 0
            data.bottomjoining = String.Empty
            data.controllength = "Custom"
            data.sloping = String.Empty

            If controlname = "Chain" Then
                data.wandcolour = String.Empty
            End If
            If controlname = "Wand" Then
                data.chaincolour = String.Empty
                wandlength = controllength

                If data.stackposition = "Stack Left" Then data.controlposition = "Right"
                If data.stackposition = "Stack Right" Then data.controlposition = "Left"
                If data.stackposition = "Stack Centre" Then data.controlposition = "Right and Left"
                If data.stackposition = "Stack Split" Then data.controlposition = "Middle"
            End If
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = width * drop / 1000000

        Dim groupname As String = String.Format("Vertical - {0} - {1}", blindname, tubename)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Vertical", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", 1)
                        thisCmd.Parameters.AddWithValue("@QtyBlade", qtyblade)
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                        thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                        thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                        thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                        thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlength)
                        thisCmd.Parameters.AddWithValue("@FabricInsert", data.fabricinsert)
                        thisCmd.Parameters.AddWithValue("@BottomJoining", data.bottomjoining)
                        thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                        thisCmd.Parameters.AddWithValue("@Sloping", data.sloping)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Vertical", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@ChainId", If(String.IsNullOrEmpty(data.chaincolour), CType(DBNull.Value, Object), data.chaincolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", 1)
                    thisCmd.Parameters.AddWithValue("@QtyBlade", qtyblade)
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@StackPosition", data.stackposition)
                    thisCmd.Parameters.AddWithValue("@ControlPosition", data.controlposition)
                    thisCmd.Parameters.AddWithValue("@ControlLength", data.controllength)
                    thisCmd.Parameters.AddWithValue("@ControlLengthValue", controllength)
                    thisCmd.Parameters.AddWithValue("@WandColour", data.wandcolour)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlength)
                    thisCmd.Parameters.AddWithValue("@FabricInsert", data.fabricinsert)
                    thisCmd.Parameters.AddWithValue("@BottomJoining", data.bottomjoining)
                    thisCmd.Parameters.AddWithValue("@BracketExtension", data.bracketextension)
                    thisCmd.Parameters.AddWithValue("@Sloping", data.sloping)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function WindowProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty
        Dim doorpricegroupid As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.headerid) Then doorpricegroupid = orderClass.GetDoorPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer
        Dim anglelength As Integer
        Dim angleqty As Integer
        Dim swivelqty As Integer
        Dim swivelqtyb As Integer
        Dim springqty As Integer
        Dim topplasticqty As Integer
        Dim markup As Integer

        Dim linearmetre As Decimal
        Dim squaremetre As Decimal

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If String.IsNullOrEmpty(data.room) OrElse data.room.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.room.Contains("&=") OrElse data.room.Contains("&+") Then
            Return "ROOM TO INSTALL IS REQUIRED AND MUST NOT CONTAIN: , & ` ' &= &+"
        End If
        If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
        If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
        If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
        If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        If String.IsNullOrEmpty(data.meshtype) Then Return "MESH TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.framecolour) Then Return "FRAME COLOUR IS REQUIRED !"
        If Not String.IsNullOrEmpty(data.angletype) Then
            If String.IsNullOrEmpty(data.anglelength) Then Return "ANGLE LENGTH IS REQUIRED !"
            If String.IsNullOrEmpty(data.angleqty) Then Return "ANGLE QTY IS REQUIRED !"
        End If
        If Not String.IsNullOrEmpty(data.anglelength) Then
            If String.IsNullOrEmpty(data.angletype) Then Return "ANGLE TYPE IS REQUIRED OR PLEASE REMOVE THE ANGLE LENGTH DATA !"
            If Not Integer.TryParse(data.anglelength, anglelength) OrElse anglelength <= 0 Then Return "PLEASE CHECK YOUR ANGLE LENGTH ORDER !"
            If anglelength > 5000 Then Return "MAXIMUM ANGLE IS 5000MM !"
        End If
        If Not String.IsNullOrEmpty(data.angleqty) Then
            If String.IsNullOrEmpty(data.angletype) Then Return "ANGLE TYPE IS REQUIRED OR PLEASE REMOVE THE ANGLE QTY DATA !"
            If Not Integer.TryParse(data.angleqty, angleqty) OrElse angleqty <= 0 Then Return "PLEASE CHECK YOUR ANGLE QTY ORDER !"
            If angleqty > 10 Then Return "MAXIMUM ANGLE QTY IS 10 QTY !"
        End If
        If blindname = "Flyscreen" Then
            If Not String.IsNullOrEmpty(data.swivelcolour) Then
                If String.IsNullOrEmpty(data.swivelqty) Then Return "SWIVEL CLIP QTY FOR 1.6MM IS REQUIRED !"
                If String.IsNullOrEmpty(data.swivelqtyb) Then Return "SWIVEL CLIP QTY FOR 11MM IS REQUIRED !"
            End If
            If Not String.IsNullOrEmpty(data.swivelqty) Then
                If String.IsNullOrEmpty(data.swivelcolour) Then Return "SWIVEL CLIP COLOUR IS REQUIRED !"
                If Not Integer.TryParse(data.swivelqty, swivelqty) OrElse swivelqty <= 0 Then Return "PLEASE CHECK YOUR SWIVEL CLIP QTY FOR 1.6MM ORDER !"
                If swivelqty > 10 Then Return "MAXIMUM SWIVEL CLIP QTY FOR 1.6MM IS 10 QTY !"
            End If
            If Not String.IsNullOrEmpty(data.swivelqtyb) Then
                If String.IsNullOrEmpty(data.swivelcolour) Then Return "SWIVEL CLIP COLOUR IS REQUIRED !"
                If Not Integer.TryParse(data.swivelqtyb, swivelqtyb) OrElse swivelqtyb <= 0 Then Return "PLEASE CHECK YOUR SWIVEL CLIP QTY FOR 11MM ORDER !"
                If swivelqtyb > 10 Then Return "MAXIMUM SWIVEL CLIP QTY FOR 11MM IS 10 QTY !"
            End If
            If Not String.IsNullOrEmpty(data.springqty) Then
                If Not Integer.TryParse(data.springqty, springqty) OrElse springqty <= 0 Then Return "PLEASE CHECK YOUR SPRING CLIP QTY ORDER !"
                If springqty > 10 Then Return "MAXIMUM SPRING CLIP QTY IS 10 QTY !"
            End If
            If Not String.IsNullOrEmpty(data.topplasticqty) Then
                If Not Integer.TryParse(data.topplasticqty, topplasticqty) OrElse topplasticqty <= 0 Then Return "PLEASE CHECK YOUR TOP CLIP PLASTIC QTY ORDER !"
                If topplasticqty > 10 Then Return "MAXIMUM TOP CLIP PLASTIC QTY IS 10 QTY !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If Not blindname = "Flyscreen" Then
            data.porthole = String.Empty
            data.plungerpin = String.Empty
            data.swivelcolour = String.Empty
        End If
        If blindname = "Security" Then
            data.brace = String.Empty
        End If

        linearmetre = width / 1000
        squareMetre = width * drop / 1000000

        Dim factory As String = String.Empty
        If data.framecolour.Contains("Express") Then factory = "Express"
        If data.framecolour.Contains("Regular") Then factory = "Regular"

        Dim typewindow As String = blindname
        If blindname = "Diamond Grille" Then typewindow = "Standard"

        Dim groupname As String = String.Format("{0} - {1} - {2}", designname, typewindow, factory)
        If blindname = "Diamond Grille" AndAlso (data.meshtype = "Fibreglass Mesh" OrElse data.meshtype = "Pawproof" OrElse data.meshtype = "SS Mesh") Then
            groupname = String.Format("{0} - {1} - {2} + Flyscreen Mesh", designname, typewindow, factory)
        End If
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, doorpricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_Window", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Qty", "1")
                        thisCmd.Parameters.AddWithValue("@Room", data.room)
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@MeshType", data.meshtype)
                        thisCmd.Parameters.AddWithValue("@FrameColour", data.framecolour)
                        thisCmd.Parameters.AddWithValue("@Brace", data.brace)
                        thisCmd.Parameters.AddWithValue("@AngleType", data.angletype)
                        thisCmd.Parameters.AddWithValue("@AngleLength", anglelength)
                        thisCmd.Parameters.AddWithValue("@AngleQty", angleqty)
                        thisCmd.Parameters.AddWithValue("@PortHole", data.porthole)
                        thisCmd.Parameters.AddWithValue("@PlungerPin", data.plungerpin)
                        thisCmd.Parameters.AddWithValue("@SwivelColour", data.swivelcolour)
                        thisCmd.Parameters.AddWithValue("@SwivelQty", swivelqty)
                        thisCmd.Parameters.AddWithValue("@SwivelQtyB", swivelqtyb)
                        thisCmd.Parameters.AddWithValue("@SpringQty", springqty)
                        thisCmd.Parameters.AddWithValue("@TopPlasticQty", topplasticqty)
                        thisCmd.Parameters.AddWithValue("@TotalItems", "1")
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_Window", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Qty", "1")
                    thisCmd.Parameters.AddWithValue("@Room", data.room)
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@MeshType", data.meshtype)
                    thisCmd.Parameters.AddWithValue("@FrameColour", data.framecolour)
                    thisCmd.Parameters.AddWithValue("@Brace", data.brace)
                    thisCmd.Parameters.AddWithValue("@AngleType", data.angletype)
                    thisCmd.Parameters.AddWithValue("@AngleLength", anglelength)
                    thisCmd.Parameters.AddWithValue("@AngleQty", angleqty)
                    thisCmd.Parameters.AddWithValue("@PortHole", data.porthole)
                    thisCmd.Parameters.AddWithValue("@PlungerPin", data.plungerpin)
                    thisCmd.Parameters.AddWithValue("@SwivelColour", data.swivelcolour)
                    thisCmd.Parameters.AddWithValue("@SwivelQty", swivelqty)
                    thisCmd.Parameters.AddWithValue("@SwivelQtyB", swivelqtyb)
                    thisCmd.Parameters.AddWithValue("@SpringQty", springqty)
                    thisCmd.Parameters.AddWithValue("@TopPlasticQty", topplasticqty)
                    thisCmd.Parameters.AddWithValue("@TotalItems", "1")
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    ' PART

    <WebMethod()>
    Public Shared Function AluminiumPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim wandLength As String = String.Empty
        Dim wandlengthvalue As Integer

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PART PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If productname = "Bottom Rail 10mm x 19mm" OrElse productname = "Head Rail 23.8mm x 24.8mm" Then
            If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        End If
        If productname = "Wand Clear" Then
            If String.IsNullOrEmpty(data.wandlengthvalue) Then Return "WAND LENGTH VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.wandlengthvalue, wandlengthvalue) OrElse wandlengthvalue <= 0 Then
                Return "PLEASE CHECK YOUR WAND LENGTH VALUE !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If productname = "Wand Clear" Then
            wandLength = "Custom"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_AluminiumPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@WandLength", wandLength)
                        thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_AluminiumPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@WandLength", wandLength)
                    thisCmd.Parameters.AddWithValue("@WandLengthValue", wandlengthvalue)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function CellularShadesPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If blindname = "Bottom Rail" OrElse blindname = "Middle Rail" OrElse blindname = "Bottom Rail" Then
            If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_CellularShadesPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", 0)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_CellularShadesPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", 0)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function CurtainPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_CurtainPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_CurtainPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function DesignShadesPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_DesignShadesPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_DesignShadesPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function DoorPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_DoorPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_DoorPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function EvolvePartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_EvolvePart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_EvolvePart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function OutdoorPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_OutdoorPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_OutdoorPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function PanelGlidePartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_PanelGlidePart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_PanelGlidePart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function PrivacyPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_PrivacyPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_PrivacyPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function RollerPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim drop As Integer
        Dim width As Integer
        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        Dim bottomname As String = String.Empty
        If Not String.IsNullOrEmpty(data.bottomtype) Then bottomname = orderClass.GetBottomName(data.bottomtype)

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If blindname = "Skin Only" Then
            If String.IsNullOrEmpty(data.fabrictype) Then Return "FABRIC TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.fabriccolour) Then Return "FABRIC COLOUR IS REQUIRED !"
            If productname = "Skin Only + Tube" OrElse productname = "Skin Only + Tube + Bottom Rail" Then
                If String.IsNullOrEmpty(data.parttube) Then Return "TUBE TYPE IS REQUIRED !"
            End If
            If productname = "Skin Only + Tube + Bottom Rail" OrElse productname = "Skin Only + Bottom Rail" Then
                If String.IsNullOrEmpty(data.bottomtype) Then Return "BOTTOM TYPE IS REQUIRED !"
                If String.IsNullOrEmpty(data.bottomcolour) Then
                    If bottomname = "Trim" Then Return "TRIM STYLE IS REQUIRED !"
                    Return "BOTTOM COLOUR IS REQUIRED !"
                End If
                If bottomname = "Flat" Then
                    If String.IsNullOrEmpty(data.bottomoption) Then Return "BOTTOM OPTION FOR FLAT IS REQUIRED !"
                End If
            End If
        End If
        If blindname = "Bottom Rail" OrElse blindname = "Skin Only" Then
            If String.IsNullOrEmpty(data.width) Then Return "WIDTH IS REQUIRED !"
            If Not Integer.TryParse(data.width, width) OrElse width <= 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        End If
        If blindname = "Skin Only" Then
            If String.IsNullOrEmpty(data.drop) Then Return "DROP IS REQUIRED !"
            If Not Integer.TryParse(data.drop, drop) OrElse drop <= 0 Then Return "PLEASE CHECK YOUR DROP !"
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Bottom Rail" Then
            drop = 0
        End If
        If blindname = "Skin Only" Then
            If productname = "Skin Only" Then
                data.parttube = String.Empty
                data.bottomtype = String.Empty
                data.bottomcolour = String.Empty
                data.bottomoption = String.Empty
            End If
            If productname = "Skin Only + Tube" Then
                data.bottomtype = String.Empty
                data.bottomcolour = String.Empty
                data.bottomoption = String.Empty
            End If
            If productname = "Skin Only + Bottom Rail" Then
                data.parttube = String.Empty
            End If
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_RollerPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                        thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                        thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                        thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@PartTube", data.parttube)
                        thisCmd.Parameters.AddWithValue("@FlatOption", data.bottomoption)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_RollerPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@FabricId", If(String.IsNullOrEmpty(data.fabrictype), CType(DBNull.Value, Object), data.fabrictype))
                    thisCmd.Parameters.AddWithValue("@FabricColourId", If(String.IsNullOrEmpty(data.fabriccolour), CType(DBNull.Value, Object), data.fabriccolour))
                    thisCmd.Parameters.AddWithValue("@BottomId", If(String.IsNullOrEmpty(data.bottomtype), CType(DBNull.Value, Object), data.bottomtype))
                    thisCmd.Parameters.AddWithValue("@BottomColourId", If(String.IsNullOrEmpty(data.bottomcolour), CType(DBNull.Value, Object), data.bottomcolour))
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@PartTube", data.parttube)
                    thisCmd.Parameters.AddWithValue("@FlatOption", data.bottomoption)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function RomanPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_RomanPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_RomanPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SaphoraDrapePartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)

        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer = 0
        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY ORDER !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP ORDER !"
        End If

        Dim groupName As String = String.Format("{0} - {1}", designname, productname)
        Dim priceProductGroup As String = orderClass.GetPriceProductGroupId(groupName, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_SaphoraDrapePart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceProductGroup), CType(DBNull.Value, Object), priceProductGroup))
                        thisCmd.Parameters.AddWithValue("@Width", 0)
                        thisCmd.Parameters.AddWithValue("@Drop", 0)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_SaphoraDrapePart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceProductGroup), CType(DBNull.Value, Object), priceProductGroup))
                    thisCmd.Parameters.AddWithValue("@Width", 0)
                    thisCmd.Parameters.AddWithValue("@Drop", 0)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SkylinePartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim shutterpricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then shutterpricegroupid = orderClass.GetShutterPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim markup As Integer

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.width) Then data.width = 0

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty < 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not Integer.TryParse(data.width, width) OrElse width < 0 Then Return "PLEASE CHECK YOUR WIDTH !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim linearmetre As Decimal = width / 1000
        Dim squaremetre As Decimal = 0

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, shutterpricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_SkylinePart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", 0)
                        thisCmd.Parameters.AddWithValue("@PartColour", data.partcolour)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_SkylinePart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", 0)
                    thisCmd.Parameters.AddWithValue("@PartColour", data.partcolour)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso ordertype = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function SoftRomanPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_SoftRomanPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_SoftRomanPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function VenetianPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim valancesizevalue As Integer
        Dim returnlengthvalue As Integer

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY ORDER !"
        If blindname = "Basswood Valance" OrElse blindname = "Econo Valance" OrElse blindname = "Ultraslat Valance" Then
            If String.IsNullOrEmpty(data.mounting) Then Return "MOUNTING IS REQUIRED !"
            If String.IsNullOrEmpty(data.valancetype) Then Return "VALANCE TYPE IS REQUIRED !"
            If String.IsNullOrEmpty(data.valancesizevalue) Then Return "VALANCE SIZE VALUE IS REQUIRED !"
            If Not Integer.TryParse(data.valancesizevalue, valancesizevalue) OrElse valancesizevalue <= 0 Then Return "PLEASE CHECK YOUR VALANCE SIZE VALUE !"
            If Not String.IsNullOrEmpty(data.returnposition) Then
                If String.IsNullOrEmpty(data.returnlengthvalue) Then Return "VALANCE RETURN LENGTH VALUE IS REQUIRED !"
                If Not Integer.TryParse(data.returnlengthvalue, returnlengthvalue) OrElse returnlengthvalue <= 0 Then Return "PLEASE CHECK YOUR VALANCE RETURN LENGTH VALUE !"
            End If
        End If
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        If blindname = "Basswood Valance" OrElse blindname = "Econo Valance" OrElse blindname = "Ultraslat Valance" Then
            width = data.valancesizevalue
            data.valancesize = "Custom"
            If Not String.IsNullOrEmpty(data.returnlength) Then
                data.returnlength = "Custom"
            End If
        End If
        If blindname = "Metal Accorn" OrElse blindname = "Other" Then
            width = 0
            data.mounting = String.Empty
            data.valancetype = String.Empty
            data.valancesize = String.Empty
            valancesizevalue = 0
            data.returnposition = String.Empty
            data.returnlength = String.Empty
            returnlengthvalue = 0
        End If
        If blindname = "Hold Down Clip" Then
            width = 0
            data.mounting = String.Empty
            data.valancetype = String.Empty
            data.valancesize = String.Empty
            valancesizevalue = 0
            data.returnposition = String.Empty
            data.returnlength = String.Empty
            returnlengthvalue = 0
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, blindname)
        If blindname = "Metal Accorn" Then
            groupname = String.Format("{0} - {1}", designname, blindname)
        End If
        If blindname = "Other" Then
            groupname = String.Format("{0} - {1}", designname, productname)
        End If
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_VenetianPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@ValanceType", data.valancetype)
                        thisCmd.Parameters.AddWithValue("@ValanceSize", data.valancesize)
                        thisCmd.Parameters.AddWithValue("@ValanceSizeValue", valancesizevalue)
                        thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                        thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                        thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_VenetianPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Mounting", data.mounting)
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@ValanceType", data.valancetype)
                    thisCmd.Parameters.AddWithValue("@ValanceSize", data.valancesize)
                    thisCmd.Parameters.AddWithValue("@ValanceSizeValue", valancesizevalue)
                    thisCmd.Parameters.AddWithValue("@ReturnPosition", data.returnposition)
                    thisCmd.Parameters.AddWithValue("@ReturnLength", data.returnlength)
                    thisCmd.Parameters.AddWithValue("@ReturnLengthValue", returnlengthvalue)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function VerticalPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer = 0
        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "PRODUCT IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY ORDER !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP ORDER !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_VerticalPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", 0)
                        thisCmd.Parameters.AddWithValue("@Drop", 0)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_VerticalPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", 0)
                    thisCmd.Parameters.AddWithValue("@Drop", 0)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Builder" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function

    <WebMethod()>
    Public Shared Function WindowPartProcess(data As ProccessData) As String
        Dim designname As String = String.Empty
        Dim blindname As String = String.Empty
        Dim productname As String = String.Empty
        Dim pricegroupid As String = String.Empty
        Dim ordertype As String = String.Empty
        Dim orderstatus As String = String.Empty

        If Not String.IsNullOrEmpty(data.designid) Then designname = orderClass.GetDesignName(data.designid)
        If Not String.IsNullOrEmpty(data.blindtype) Then blindname = orderClass.GetBlindName(data.blindtype)
        If Not String.IsNullOrEmpty(data.colourtype) Then productname = orderClass.GetProductName(data.colourtype)
        If Not String.IsNullOrEmpty(data.headerid) Then pricegroupid = orderClass.GetPriceGroupByOrder(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then ordertype = orderClass.GetOrderType(data.headerid)
        If Not String.IsNullOrEmpty(data.headerid) Then orderstatus = orderClass.GetOrderStatus(data.headerid)

        Dim qty As Integer
        Dim width As Integer
        Dim drop As Integer = 0

        Dim markup As Integer

        Dim linearmetre As Decimal = 0
        Dim squaremetre As Decimal = 0

        Dim totalitems As Integer = 1

        If data.rolename = "Customer" AndAlso Not orderstatus = "Unsubmitted" Then Return "THIS ORDER HAS ALREADY BEEN SUBMITTED. YOU ARE UNABLE TO PROCEED WITH THIS ACTION !"

        If String.IsNullOrEmpty(data.blindtype) Then Return "PART TYPE IS REQUIRED !"
        If String.IsNullOrEmpty(data.colourtype) Then Return "VENETIAN COLOUR IS REQUIRED !"
        If String.IsNullOrEmpty(data.qty) Then Return "QTY IS REQUIRED !"
        If Not Integer.TryParse(data.qty, qty) OrElse qty <= 0 Then Return "PLEASE CHECK YOUR QTY !"
        If Not String.IsNullOrEmpty(data.notes) Then
            If data.notes.IndexOfAny({","c, "&"c, "`"c, "'"c}) >= 0 OrElse data.notes.Contains("&=") OrElse data.notes.Contains("&+") Then
                Return "SPECIAL INFORMATION MUST NOT CONTAIN: , & ` ' &= &+"
            End If
            If data.notes.Trim().Length > 1000 Then Return "MAXIMUM 1000 CHARACTERS !"
        End If
        If Not String.IsNullOrEmpty(data.markup) Then
            If Not Integer.TryParse(data.markup, markup) OrElse markup < 0 Then Return "PLEASE CHECK YOUR MARK UP !"
        End If

        Dim groupname As String = String.Format("{0} - {1}", designname, productname)
        Dim priceproductgroup As String = orderClass.GetPriceProductGroupId(groupname, data.designid, pricegroupid)

        If data.itemaction = "create" OrElse data.itemaction = "copy" Then
            For i As Integer = 1 To qty
                Dim itemid As String = orderClass.GetNewOrderItemId()
                Using thisConn As SqlConnection = New SqlConnection(myConn)
                    Using thisCmd As New SqlCommand("sp_OrderDetails_Insert_WindowPart", thisConn)
                        thisCmd.CommandType = CommandType.StoredProcedure
                        thisCmd.Parameters.AddWithValue("@Id", itemid)
                        thisCmd.Parameters.AddWithValue("@HeaderId", data.headerid)
                        thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                        thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                        thisCmd.Parameters.AddWithValue("@Width", width)
                        thisCmd.Parameters.AddWithValue("@Drop", drop)
                        thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                        thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                        thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                        thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                        thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                        thisConn.Open()
                        thisCmd.ExecuteNonQuery()
                    End Using
                End Using

                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)

                Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Added"}
                orderClass.Logs(dataLog)
            Next
            orderClass.UpdateOrderFactory(data.headerid)

            Return "Success"
        End If
        If data.itemaction = "edit" OrElse data.itemaction = "view" Then
            Dim itemid As String = data.itemid
            Using thisConn As New SqlConnection(myConn)
                Using thisCmd As New SqlCommand("sp_OrderDetails_Update_WindowPart", thisConn)
                    thisCmd.CommandType = CommandType.StoredProcedure
                    thisCmd.Parameters.AddWithValue("@Id", itemid)
                    thisCmd.Parameters.AddWithValue("@ProductId", data.colourtype)
                    thisCmd.Parameters.AddWithValue("@PriceProductGroupId", If(String.IsNullOrEmpty(priceproductgroup), CType(DBNull.Value, Object), priceproductgroup))
                    thisCmd.Parameters.AddWithValue("@Width", width)
                    thisCmd.Parameters.AddWithValue("@Drop", drop)
                    thisCmd.Parameters.AddWithValue("@LinearMetre", linearmetre)
                    thisCmd.Parameters.AddWithValue("@SquareMetre", squaremetre)
                    thisCmd.Parameters.AddWithValue("@TotalItems", totalitems)
                    thisCmd.Parameters.AddWithValue("@Notes", data.notes)
                    thisCmd.Parameters.AddWithValue("@MarkUp", markup)
                    thisConn.Open()
                    thisCmd.ExecuteNonQuery()
                End Using
            End Using

            If ordertype = "Regular" OrElse ordertype = "Rework" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            If ordertype = "Regular" AndAlso orderstatus = "Unsubmitted" Then
                orderClass.ResetPriceDetail(data.headerid, itemid)
                orderClass.CalculatePrice(data.headerid, itemid)
                orderClass.FinalCostItem(data.headerid, itemid)
            End If
            orderClass.UpdateOrderFactory(data.headerid)

            Dim dataLog As Object() = {"OrderDetails", itemid, data.loginid, "Order Item Updated"}
            orderClass.Logs(dataLog)

            Return "Success"
        End If

        Return "PLEASE CONTACT YOUR CUSTOMER SERVICE !"
    End Function



    'DETAIL

    <WebMethod()>
    Public Shared Function ItemDetail(itemId As Integer, companyDetailId As String, orderStatus As String, roleAccess As String, action As String) As Object
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@ItemId", itemId)
        }
        Dim detailData As DataRow = orderClass.GetDataRowSP("sp_OrderDetails_GetById", params)
        If detailData Is Nothing Then Return Nothing

        Dim designId As String = detailData("DesignId").ToString()
        Dim blindId As String = detailData("BlindType").ToString()
        Dim tubeId As String = detailData("TubeType").ToString()
        Dim controlId As String = detailData("ControlType").ToString()
        Dim designName As String = detailData("DesignName").ToString()

        Dim itemData As New Dictionary(Of String, Object)
        For Each col As DataColumn In detailData.Table.Columns
            itemData(col.ColumnName) = detailData(col.ColumnName)
        Next

        Dim result As New Dictionary(Of String, Object) From {
            {"ItemData", itemData}
        }

        If designName = "Aluminium Blind" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim subTypeReq As New JSONList With {.type = "SubType", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("SubTypes") = ListData(subTypeReq)
        End If

        If designName = "Cellular Shades" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim fabricIdB As String = detailData("FabricIdB").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeCS", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqB As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdB, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("FabricColoursB") = ListData(fabricColourReqB)
            result("Chains") = ListData(chainReq)
        End If

        If designName = "Curtain" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim fabricIdB As String = detailData("FabricIdB").ToString()
            Dim heading As String = detailData("Heading").ToString()
            Dim headingb As String = detailData("HeadingB").ToString()
            Dim trackType As String = detailData("TrackType").ToString()
            Dim trackTypeb As String = detailData("TrackTypeB").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReqB As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqB As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdB, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackTypeReq As New JSONList With {.type = "CurtainTrackType", .customtype = heading, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackTypeReqB As New JSONList With {.type = "CurtainTrackType", .customtype = headingb, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackColourReq As New JSONList With {.type = "CurtainTrackColour", .customtype = trackType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackColourReqB As New JSONList With {.type = "CurtainTrackColour", .customtype = trackTypeb, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackDrawReq As New JSONList With {.type = "CurtainTrackDraw", .customtype = trackType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim trackDrawReqB As New JSONList With {.type = "CurtainTrackDraw", .customtype = trackTypeb, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricsB") = ListData(fabricReqB)
            result("FabricColours") = ListData(fabricColourReq)
            result("FabricColoursB") = ListData(fabricColourReqB)
            result("TrackTypes") = ListData(trackTypeReq)
            result("TrackTypesB") = ListData(trackTypeReqB)
            result("TrackColours") = ListData(trackColourReq)
            result("TrackColoursB") = ListData(trackColourReqB)
            result("TrackDraws") = ListData(trackDrawReq)
            result("TrackDrawsB") = ListData(trackDrawReqB)
        End If

        If designName = "Design Shades" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainColourReq As New JSONList With {.type = "ControlColour", .designtype = designId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("ChainColours") = ListData(chainColourReq)
        End If

        If designName = "Door" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodeDoor", .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim meshReq As New JSONList With {.type = "MeshDoor", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim interlockReq As New JSONList With {.type = "InterlockDoor", .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameColourReq As New JSONList With {.type = "FrameColourDoor", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
            result("MeshTypes") = ListData(meshReq)
            result("Interlocks") = ListData(interlockReq)
            result("FrameColours") = ListData(frameColourReq)
        End If

        If designName = "Evolve Shutter Express" Then
            Dim mounting As String = detailData("Mounting").ToString()
            Dim frameType As String = detailData("FrameType").ToString()
            Dim frameBottom As String = detailData("FrameBottom").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeEvolve", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodeEvolve", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameTypeReq As New JSONList With {.type = "FrameTypeEvolve", .blindtype = blindId, .customtype = mounting, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim leftFrameReq As New JSONList With {.type = "LeftFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim rightFrameReq As New JSONList With {.type = "RightFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim topFrameReq As New JSONList With {.type = "TopFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomFrameReq As New JSONList With {.type = "BottomFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomTrackReq As New JSONList With {.type = "BottomTrackEvolve", .blindtype = blindId, .customtype = frameBottom, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
            result("FrameTypes") = ListData(frameTypeReq)
            result("LeftFrames") = ListData(leftFrameReq)
            result("RightFrames") = ListData(rightFrameReq)
            result("TopFrames") = ListData(topFrameReq)
            result("BottomFrames") = ListData(bottomFrameReq)
            result("BottomTracks") = ListData(bottomTrackReq)
        End If

        If designName = "Evolve Shutter Ocean" Then
            Dim mounting As String = detailData("Mounting").ToString()
            Dim frameType As String = detailData("FrameType").ToString()
            Dim frameBottom As String = detailData("FrameBottom").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeEvolve", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodeEvolve", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameTypeReq As New JSONList With {.type = "FrameTypeEvolve", .blindtype = blindId, .customtype = mounting, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim leftFrameReq As New JSONList With {.type = "LeftFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim rightFrameReq As New JSONList With {.type = "RightFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim topFrameReq As New JSONList With {.type = "TopFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomFrameReq As New JSONList With {.type = "BottomFrameEvolve", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomTrackReq As New JSONList With {.type = "BottomTrackEvolve", .blindtype = blindId, .customtype = frameBottom, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
            result("FrameTypes") = ListData(frameTypeReq)
            result("LeftFrames") = ListData(leftFrameReq)
            result("RightFrames") = ListData(rightFrameReq)
            result("TopFrames") = ListData(topFrameReq)
            result("BottomFrames") = ListData(bottomFrameReq)
            result("BottomTracks") = ListData(bottomTrackReq)
        End If

        If designName = "Linea Valance" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeCS", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
        End If

        If designName = "Outdoor" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeCS", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Chains") = ListData(chainReq)
        End If

        If designName = "Panel Glide" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim trackType As String = detailData("TrackType").ToString()
            Dim panelQty As String = If(IsDBNull(detailData("PanelQty")), "", detailData("PanelQty").ToString())
            Dim customType As String = trackType & " - " & panelQty

            Dim blindReq As New JSONList With {.type = "BlindTypeCS", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricType", .designtype = designId, .companydetailid = companyDetailId, .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim panelQtyReq As New JSONList With {.type = "PanelPG", .customtype = trackType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodePG", .customtype = customType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Panels") = ListData(panelQtyReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
        End If

        If designName = "Pelmet" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
        End If

        If designName = "Privacy Venetian" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
        End If

        If designName = "Roller Blind" Then
            Dim blindName As String = detailData("BlindName").ToString()

            Dim fabricId As String = detailData("FabricId").ToString()
            Dim fabricIdB As String = detailData("FabricIdB").ToString()
            Dim fabricIdC As String = detailData("FabricIdC").ToString()
            Dim fabricIdD As String = detailData("FabricIdD").ToString()
            Dim fabricIdE As String = detailData("FabricIdE").ToString()
            Dim fabricIdF As String = detailData("FabricIdF").ToString()

            Dim bottomId As String = detailData("BottomId").ToString()
            Dim bottomIdB As String = detailData("BottomIdB").ToString()
            Dim bottomIdC As String = detailData("BottomIdC").ToString()
            Dim bottomIdD As String = detailData("BottomIdD").ToString()
            Dim bottomIdE As String = detailData("BottomIdE").ToString()
            Dim bottomIdF As String = detailData("BottomIdF").ToString()

            Dim chainId As String = detailData("ChainId").ToString()
            Dim chainIdB As String = detailData("ChainIdB").ToString()
            Dim chainIdC As String = detailData("ChainIdC").ToString()
            Dim chainIdD As String = detailData("ChainIdD").ToString()
            Dim chainIdE As String = detailData("ChainIdE").ToString()
            Dim chainIdF As String = detailData("ChainIdF").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqB As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdB, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqC As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdC, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqD As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdD, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqE As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdE, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReqF As New JSONList With {.type = "FabricColour", .fabrictype = fabricIdF, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim bottomReq As New JSONList With {.type = "BottomType", .designtype = designId, .companydetailid = companyDetailId, .tubetype = tubeId, .action = action}
            Dim bottomColourReq As New JSONList With {.type = "BottomColour", .bottomtype = bottomId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomColourReqB As New JSONList With {.type = "BottomColour", .bottomtype = bottomIdB, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomColourReqC As New JSONList With {.type = "BottomColour", .bottomtype = bottomIdC, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomColourReqD As New JSONList With {.type = "BottomColour", .bottomtype = bottomIdD, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomColourReqE As New JSONList With {.type = "BottomColour", .bottomtype = bottomIdE, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomColourReqF As New JSONList With {.type = "BottomColour", .bottomtype = bottomIdF, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim chainCustom As String = String.Empty
            If blindName = "Cassette" Then chainCustom = "Cassette"

            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .customtype = chainCustom, .action = action}

            Dim stopperReq As New JSONList With {.type = "ChainStopper", .chaincolour = chainId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim stopperReqB As New JSONList With {.type = "ChainStopper", .chaincolour = chainIdB, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim stopperReqC As New JSONList With {.type = "ChainStopper", .chaincolour = chainIdC, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim stopperReqD As New JSONList With {.type = "ChainStopper", .chaincolour = chainIdD, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim stopperReqE As New JSONList With {.type = "ChainStopper", .chaincolour = chainIdE, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim stopperReqF As New JSONList With {.type = "ChainStopper", .chaincolour = chainIdF, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("FabricColoursB") = ListData(fabricColourReqB)
            result("FabricColoursC") = ListData(fabricColourReqC)
            result("FabricColoursD") = ListData(fabricColourReqD)
            result("FabricColoursE") = ListData(fabricColourReqE)
            result("FabricColoursF") = ListData(fabricColourReqF)
            result("Bottoms") = ListData(bottomReq)
            result("BottomColours") = ListData(bottomColourReq)
            result("BottomColoursB") = ListData(bottomColourReqB)
            result("BottomColoursC") = ListData(bottomColourReqC)
            result("BottomColoursD") = ListData(bottomColourReqD)
            result("BottomColoursE") = ListData(bottomColourReqE)
            result("BottomColoursF") = ListData(bottomColourReqF)
            result("Chains") = ListData(chainReq)
            result("Stoppers") = ListData(stopperReq)
            result("StoppersB") = ListData(stopperReqB)
            result("StoppersC") = ListData(stopperReqC)
            result("StoppersD") = ListData(stopperReqD)
            result("StoppersE") = ListData(stopperReqE)
            result("StoppersF") = ListData(stopperReqF)
        End If

        If designName = "Roller Horizon" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim bottomId As String = detailData("BottomId").ToString()
            Dim chainId As String = detailData("ChainId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim bottomReq As New JSONList With {.type = "BottomType", .designtype = designId, .companydetailid = companyDetailId, .tubetype = tubeId, .action = action}
            Dim bottomColourReq As New JSONList With {.type = "BottomColour", .bottomtype = bottomId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .action = action}
            Dim stopperReq As New JSONList With {.type = "ChainStopper", .chaincolour = chainId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Bottoms") = ListData(bottomReq)
            result("BottomColours") = ListData(bottomColourReq)
            result("Chains") = ListData(chainReq)
            result("Stoppers") = ListData(stopperReq)
        End If

        If designName = "Roman Blind" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricType", .designtype = designId, .companydetailid = companyDetailId, .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim valanceReq As New JSONList With {.type = "ValanceRoman", .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Chains") = ListData(chainReq)
            result("Valances") = ListData(valanceReq)
        End If

        If designName = "Sample" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Fabrics") = ListData(fabricReq)
        End If

        If designName = "Saphora Drape" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
        End If

        If designName = "Skyline Shutter Express" Then
            Dim mounting As String = detailData("Mounting").ToString()
            Dim frameType As String = detailData("FrameType").ToString()
            Dim frameBottom As String = detailData("FrameBottom").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeSkyline", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodeSkyline_Express", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameTypeReq As New JSONList With {.type = "FrameTypeSkyline_Express", .blindtype = blindId, .customtype = mounting, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim leftFrameReq As New JSONList With {.type = "LeftFrameSkyline_Express", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim rightFrameReq As New JSONList With {.type = "RightFrameSkyline_Express", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim topFrameReq As New JSONList With {.type = "TopFrameSkyline_Express", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomFrameReq As New JSONList With {.type = "BottomFrameSkyline_Express", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomTrackReq As New JSONList With {.type = "BottomTrackSkyline_Express", .blindtype = blindId, .customtype = frameBottom, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
            result("FrameTypes") = ListData(frameTypeReq)
            result("LeftFrames") = ListData(leftFrameReq)
            result("RightFrames") = ListData(rightFrameReq)
            result("TopFrames") = ListData(topFrameReq)
            result("BottomFrames") = ListData(bottomFrameReq)
            result("BottomTracks") = ListData(bottomTrackReq)
        End If

        If designName = "Skyline Shutter Ocean" Then
            Dim mounting As String = detailData("Mounting").ToString()
            Dim frameType As String = detailData("FrameType").ToString()
            Dim frameBottom As String = detailData("FrameBottom").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeSkyline", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim layoutCodeReq As New JSONList With {.type = "LayoutCodeSkyline_Ocean", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameTypeReq As New JSONList With {.type = "FrameTypeSkyline_Ocean", .blindtype = blindId, .customtype = mounting, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim leftFrameReq As New JSONList With {.type = "LeftFrameSkyline_Ocean", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim rightFrameReq As New JSONList With {.type = "RightFrameSkyline_Ocean", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim topFrameReq As New JSONList With {.type = "TopFrameSkyline_Ocean", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomFrameReq As New JSONList With {.type = "BottomFrameSkyline_Ocean", .customtype = frameType, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim bottomTrackReq As New JSONList With {.type = "BottomTrackSkyline_Ocean", .blindtype = blindId, .customtype = frameBottom, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("LayoutCodes") = ListData(layoutCodeReq)
            result("FrameTypes") = ListData(frameTypeReq)
            result("LeftFrames") = ListData(leftFrameReq)
            result("RightFrames") = ListData(rightFrameReq)
            result("TopFrames") = ListData(topFrameReq)
            result("BottomFrames") = ListData(bottomFrameReq)
            result("BottomTracks") = ListData(bottomTrackReq)
        End If

        If designName = "Soft Roman" Then
            Dim fabricId As String = detailData("FabricId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .companydetailid = companyDetailId, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .orderstatus = orderStatus, .rolename = roleAccess, .controltype = controlId, .companydetailid = companyDetailId, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim valanceReq As New JSONList With {.type = "ValanceRoman", .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Chains") = ListData(chainReq)
            result("Valances") = ListData(valanceReq)
        End If

        If designName = "Venetian Blind" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim subTypeReq As New JSONList With {.type = "SubType", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim valanceTypeReq As New JSONList With {.type = "ValanceType", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim valancePositionReq As New JSONList With {.type = "ValancePosition", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("SubTypes") = ListData(subTypeReq)
            result("ValanceTypes") = ListData(valanceTypeReq)
            result("ValancePositions") = ListData(valancePositionReq)
        End If

        If designName = "Vertical" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim chainId As String = detailData("ChainId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeType", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlType", .blindtype = blindId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricReq As New JSONList With {.type = "FabricType", .designtype = designId, .tubetype = tubeId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim chainReq As New JSONList With {.type = "ControlColour", .designtype = designId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ControlTypes") = ListData(controlReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Chains") = ListData(chainReq)
        End If

        If designName = "Window" Then
            Dim blindReq As New JSONList With {.type = "BlindType", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ColourType", .blindtype = blindId, .tubetype = tubeId, .controltype = controlId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim meshReq As New JSONList With {.type = "MeshWindow", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim frameColourReq As New JSONList With {.type = "FrameColourWindow", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("MeshTypes") = ListData(meshReq)
            result("FrameColours") = ListData(frameColourReq)
        End If

        Return result
    End Function

    <WebMethod()>
    Public Shared Function PartDetail(itemId As Integer, companyDetailId As String, orderStatus As String, roleAccess As String, action As String) As Object
        Dim params As New List(Of SqlParameter) From {
            New SqlParameter("@ItemId", itemId)
        }
        Dim detailData As DataRow = orderClass.GetDataRowSP("sp_OrderDetails_GetById", params)
        If detailData Is Nothing Then Return Nothing

        Dim productId As String = detailData("ProductId").ToString()
        Dim designId As String = detailData("DesignId").ToString()
        Dim blindId As String = detailData("BlindType").ToString()
        Dim tubeId As String = detailData("TubeType").ToString()
        Dim controlId As String = detailData("ControlType").ToString()
        Dim designName As String = detailData("DesignName").ToString()

        Dim itemData As New Dictionary(Of String, Object)
        For Each col As DataColumn In detailData.Table.Columns
            itemData(col.ColumnName) = detailData(col.ColumnName)
        Next

        Dim result As New Dictionary(Of String, Object) From {
            {"ItemData", itemData}
        }

        If designName = "Venetian Part" Then
            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim valanceTypeReq As New JSONList With {.type = "ValanceType_Part", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("ValanceTypes") = ListData(valanceTypeReq)
        End If

        If designName = "Roller Part" Then
            Dim fabricId As String = detailData("FabricId").ToString()
            Dim bottomId As String = detailData("BottomId").ToString()

            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim mountingReq As New JSONList With {.type = "Mounting", .blindtype = blindId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim fabricReq As New JSONList With {.type = "FabricTypeByDesign", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim fabricColourReq As New JSONList With {.type = "FabricColour", .fabrictype = fabricId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim bottomReq As New JSONList With {.type = "BottomType", .designtype = designId, .companydetailid = companyDetailId, .tubetype = tubeId, .action = action}
            Dim bottomColourReq As New JSONList With {.type = "BottomColour", .bottomtype = bottomId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("Mountings") = ListData(mountingReq)
            result("Fabrics") = ListData(fabricReq)
            result("FabricColours") = ListData(fabricColourReq)
            result("Bottoms") = ListData(bottomReq)
            result("BottomColours") = ListData(bottomColourReq)
        End If

        If designName = "Skyline Part Express" Then
            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim partColour As New JSONList With {.type = "PartColour_Skyline", .designtype = designId, .blindtype = blindId, .colourtype = productId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("PartColours") = ListData(partColour)
        End If

        If designName = "Skyline Part Ocean" Then
            Dim blindReq As New JSONList With {.type = "BlindTypeRoller", .designtype = designId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim controlReq As New JSONList With {.type = "ControlTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim tubeReq As New JSONList With {.type = "TubeTypeRoller", .blindtype = blindId, .companydetailid = companyDetailId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}
            Dim colourReq As New JSONList With {.type = "ProductName", .blindtype = blindId, .companydetailid = companyDetailId, .tubetype = tubeId, .controltype = controlId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            Dim partColour As New JSONList With {.type = "PartColour_Skyline", .designtype = designId, .blindtype = blindId, .colourtype = productId, .orderstatus = orderStatus, .rolename = roleAccess, .action = action}

            result("BlindTypes") = ListData(blindReq)
            result("ControlTypes") = ListData(controlReq)
            result("TubeTypes") = ListData(tubeReq)
            result("ColourTypes") = ListData(colourReq)
            result("PartColours") = ListData(partColour)
        End If

        Return result
    End Function

    ' OTHER

    <WebMethod()>
    Public Shared Function GetOriginalOrder(id As String) As List(Of OriginalOrderDto)
        Try
            Dim result As New List(Of OriginalOrderDto)

            Dim originalId As String = orderClass.GetItemData("SELECT HeaderId FROM OrderReworks WHERE HeaderIdNew='" & id & "'")
            Dim thisTable As DataTable = orderClass.GetDataTable("SELECT OrderId, OrderNumber, OrderName FROM OrderHeaders WHERE Id='" & originalId & "'")

            For Each thisRow As DataRow In thisTable.Rows
                result.Add(New OriginalOrderDto With {
                    .OrderId = If(IsDBNull(thisRow("OrderId")), "", thisRow("OrderId").ToString()),
                    .OrderNumber = If(IsDBNull(thisRow("OrderNumber")), "", thisRow("OrderNumber").ToString()),
                    .OrderName = If(IsDBNull(thisRow("OrderName")), "", thisRow("OrderName").ToString())
                })
            Next

            Return result
        Catch ex As Exception
            Return New List(Of OriginalOrderDto)
        End Try
    End Function

    <WebMethod()>
    Public Shared Function GetLogs(type As String, dataId As String) As List(Of LogDto)
        Dim thisTable As DataTable = orderClass.GetDataTable("SELECT * FROM Logs WHERE Type='" & type & "' AND DataId='" & dataId & "' ORDER BY ActionDate ASC")

        Dim result As New List(Of LogDto)
        For Each thisRow As DataRow In thisTable.Rows
            result.Add(New LogDto With {
            .TextLog = orderClass.GetTextLog(thisRow("Id").ToString())
        })
        Next
        Return result
    End Function

    <WebMethod()>
    Public Shared Function GetCostings(itemId As String, customerId As String, companyId As String) As Object
        Dim AccessClass As New AccessClass

        Dim thisQuery As String = "SELECT *, FORMAT(CustomerPrice, '$#,##0.00;-$#,##0.00', 'en-US') AS CustomerPricing, FORMAT(SellPrice, '$#,##0.00;-$#,##0.00', 'en-US') AS SellPricing, FORMAT(BuyPrice, '$#,##0.00;-$#,##0.00', 'en-US') AS BuyPricing, FORMAT(FactoryPrice, '$#,##0.00;-$#,##0.00', 'en-US') AS FactoryPricing FROM OrderCostings WHERE ItemId='" & itemId & "' AND Type<>'Final' AND Number<>0 ORDER BY Number, CASE WHEN Type='Base' THEN 1 WHEN Type='Surcharge' THEN 2 ELSE 3 END ASC"
        If companyId = "3" OrElse companyId = "5" Then
            thisQuery = "SELECT *, FORMAT(CustomerPrice, 'Rp #,##0.00;-Rp #,##0.00', 'id-ID') AS CustomerPricing, FORMAT(SellPrice, 'Rp #,##0.00;-Rp #,##0.00', 'id-ID') AS SellPricing, FORMAT(BuyPrice, 'Rp #,##0.00;-Rp #,##0.00', 'id-ID') AS BuyPricing, FORMAT(FactoryPrice, 'Rp #,##0.00;-Rp #,##0.00', 'id-ID') AS FactoryPricing FROM OrderCostings WHERE ItemId='" & itemId & "' AND Type<>'Final' AND Number<>0 ORDER BY Number, CASE WHEN Type='Base' THEN 1 WHEN Type='Surcharge' THEN 2 ELSE 3 END ASC"
        End If

        Dim thisData = orderClass.GetDataTable(thisQuery)

        Dim list As New List(Of CostingDto)

        For Each thisRow As DataRow In thisData.Rows
            list.Add(New CostingDto With {
            .Type = thisRow("Type").ToString(),
            .Description = thisRow("Description").ToString(),
            .CustomerPricing = thisRow("CustomerPricing").ToString(),
            .Price = thisRow("SellPricing").ToString(),
            .SellPricing = thisRow("SellPricing").ToString(),
            .BuyPricing = thisRow("BuyPricing").ToString(),
            .FactoryPricing = thisRow("FactoryPricing").ToString()
        })
        Next

        Dim roleId As String = HttpContext.Current.Session("RoleId").ToString()
        Dim levelId As String = HttpContext.Current.Session("LevelId").ToString()
        Dim roleName As String = HttpContext.Current.Session("RoleName").ToString()

        Dim visiblePriceExlcPromo As Boolean = False
        If roleName = "Customer" Then
            Dim promoActive As Integer = orderClass.GetItemData_Integer("SELECT CASE WHEN EXISTS (SELECT 1 FROM CustomerPromos INNER JOIN Promos ON CustomerPromos.PromoId = Promos.Id WHERE CustomerPromos.CustomerId = '" & customerId & "' AND Promos.Status = 'Active' AND CONVERT(DATE, Promos.StartDate) <= CONVERT(DATE, GETDATE()) AND CONVERT(DATE, Promos.EndDate) >= CONVERT(DATE, GETDATE())) THEN 1 ELSE 0 END")
            If promoActive > 0 Then
                visiblePriceExlcPromo = True
            End If
        End If

        Return New With {
            .data = list,
            .showType = AccessClass.GetLoginAccess(roleId, levelId, "Order Detail", "Price Details | Visible Type"),
            .showCustomer = visiblePriceExlcPromo,
            .showPrice = AccessClass.GetLoginAccess(roleId, levelId, "Order Detail", "Price Details | Visible Price"),
            .showSell = AccessClass.GetLoginAccess(roleId, levelId, "Order Detail", "Price Details | Visible Sell Price"),
            .showBuy = AccessClass.GetLoginAccess(roleId, levelId, "Order Detail", "Price Details | Visible Buy Price"),
            .showFactory = AccessClass.GetLoginAccess(roleId, levelId, "Order Detail", "Price Details | Visible Factory Price")
        }
    End Function

    <WebMethod()>
    Public Shared Function GetHistoryNote(headerId As String) As List(Of HistoryNoteDto)
        Dim thisData = orderClass.GetDataTable("SELECT OrderInternalNotes.Note, Logins.FullName, FORMAT(OrderInternalNotes.CreatedDate, 'dd MMM yyyy') AS CreatedDate FROM OrderInternalNotes INNER JOIN Logins ON OrderInternalNotes.CreatedBy = Logins.Id WHERE OrderInternalNotes.HeaderId='" & headerId & "' ORDER BY OrderInternalNotes.CreatedDate DESC")

        Dim list As New List(Of HistoryNoteDto)

        For Each thisRow As DataRow In thisData.Rows
            list.Add(New HistoryNoteDto With {
                .FullName = thisRow("FullName").ToString(),
                .CreatedDate = thisRow("CreatedDate").ToString(),
                .Note = thisRow("Note").ToString()
            })
        Next
        Return list
    End Function
End Class

Public Class ProccessData
    Public Property headerid As String
    Public Property orderid As String
    Public Property itemaction As String
    Public Property itemid As String
    Public Property customerid As String
    Public Property companyid As String
    Public Property companydetailid As String
    Public Property loginid As String
    Public Property rolename As String
    Public Property designid As String
    Public Property blindtype As String
    Public Property tubetype As String
    Public Property controltype As String
    Public Property colourtype As String
    Public Property subtype As String
    Public Property qty As String
    Public Property qtyblade As String
    Public Property room As String
    Public Property mounting As String
    Public Property width As String
    Public Property widthb As String
    Public Property widthc As String
    Public Property widthd As String
    Public Property widthe As String
    Public Property widthf As String
    Public Property drop As String
    Public Property dropb As String
    Public Property dropc As String
    Public Property dropd As String
    Public Property drope As String
    Public Property dropf As String
    Public Property controlcolour As String
    Public Property controlcolourb As String
    Public Property acorncolour As String
    Public Property stackposition As String
    Public Property stackpositionb As String
    Public Property roll As String
    Public Property rollb As String
    Public Property rollc As String
    Public Property rolld As String
    Public Property rolle As String
    Public Property rollf As String
    Public Property controlposition As String
    Public Property controlpositionb As String
    Public Property controlpositionc As String
    Public Property controlpositiond As String
    Public Property controlpositione As String
    Public Property controlpositionf As String
    Public Property tilterposition As String
    Public Property controllength As String
    Public Property controllengthvalue As String
    Public Property controllengthvalue2 As String
    Public Property controllengthb As String
    Public Property controllengthvalueb As String
    Public Property controllengthvalueb2 As String
    Public Property controllengthc As String
    Public Property controllengthvaluec As String
    Public Property controllengthvaluec2 As String
    Public Property controllengthd As String
    Public Property controllengthvalued As String
    Public Property controllengthvalued2 As String
    Public Property controllengthe As String
    Public Property controllengthvaluee As String
    Public Property controllengthvaluee2 As String
    Public Property controllengthf As String
    Public Property controllengthvaluef As String
    Public Property controllengthvaluef2 As String
    Public Property cordlengthvalue As String
    Public Property chainlengthvalue As String
    Public Property wandposition As String
    Public Property wandcolour As String
    Public Property wandlength As String
    Public Property wandlengthvalue As String
    Public Property wandlengthb As String
    Public Property wandlengthvalueb As String
    Public Property layoutcode As String
    Public Property layoutcodecustom As String
    Public Property stiletype As String
    Public Property tracktype As String
    Public Property tracktypeb As String
    Public Property trackcolour As String
    Public Property trackcolourb As String
    Public Property trackdraw As String
    Public Property trackdrawb As String
    Public Property toptrack As String
    Public Property supply As String
    Public Property tassel As String
    Public Property batten As String
    Public Property battenb As String
    Public Property valanceoption As String
    Public Property valancetype As String
    Public Property valancesize As String
    Public Property valancesizevalue As String
    Public Property returnposition As String
    Public Property returnlength As String
    Public Property returnlengthb As String
    Public Property returnlengthc As String
    Public Property returnlengthd As String
    Public Property returnlengthvalue As String
    Public Property returnlengthvalueb As String
    Public Property returnlengthvaluec As String
    Public Property returnlengthvalued As String
    Public Property fabrictype As String
    Public Property fabrictypeb As String
    Public Property fabrictypec As String
    Public Property fabrictyped As String
    Public Property fabrictypee As String
    Public Property fabrictypef As String
    Public Property fabriccolour As String
    Public Property fabriccolourb As String
    Public Property fabriccolourc As String
    Public Property fabriccolourd As String
    Public Property fabriccoloure As String
    Public Property fabriccolourf As String
    Public Property remote As String
    Public Property drycontact As String
    Public Property charger As String
    Public Property extensioncable As String
    Public Property chaincolour As String
    Public Property chaincolourb As String
    Public Property chaincolourc As String
    Public Property chaincolourd As String
    Public Property chaincoloure As String
    Public Property chaincolourf As String
    Public Property chainstopper As String
    Public Property chainstopperb As String
    Public Property chainstopperc As String
    Public Property chainstopperd As String
    Public Property chainstoppere As String
    Public Property chainstopperf As String
    Public Property bottomtype As String
    Public Property bottomtypeb As String
    Public Property bottomtypec As String
    Public Property bottomtyped As String
    Public Property bottomtypee As String
    Public Property bottomtypef As String
    Public Property bottomcolour As String
    Public Property bottomcolourb As String
    Public Property bottomcolourc As String
    Public Property bottomcolourd As String
    Public Property bottomcoloure As String
    Public Property bottomcolourf As String
    Public Property bottomoption As String
    Public Property bottomoptionb As String
    Public Property bottomoptionc As String
    Public Property bottomoptiond As String
    Public Property bottomoptione As String
    Public Property bottomoptionf As String
    Public Property springassist As String
    Public Property brackettype As String
    Public Property bracketsize As String
    Public Property bracketextension As String
    Public Property sloping As String
    Public Property isblindin As String
    Public Property fabricinsert As String
    Public Property bottomjoining As String
    Public Property heading As String
    Public Property headingb As String
    Public Property fullness As String
    Public Property bottomhem As String
    Public Property tieback As String
    Public Property panelqty As String
    Public Property printing As String
    Public Property printingb As String
    Public Property printingc As String
    Public Property printingd As String
    Public Property printinge As String
    Public Property printingf As String
    Public Property printingg As String
    Public Property printingh As String
    Public Property adjusting As String
    Public Property sidechannel As String
    Public Property cutout As String
    Public Property cuttopleftwidth As String
    Public Property cuttopleftheight As String
    Public Property cuttoprightwidth As String
    Public Property cuttoprightheight As String
    Public Property cutbottomleftwidth As String
    Public Property cutbottomleftheight As String
    Public Property cutbottomrightwidth As String
    Public Property cutbottomrightheight As String
    Public Property cutoutb As String
    Public Property cuttopleftwidthb As String
    Public Property cuttopleftheightb As String
    Public Property cuttoprightwidthb As String
    Public Property cuttoprightheightb As String
    Public Property cutbottomleftwidthb As String
    Public Property cutbottomleftheightb As String
    Public Property cutbottomrightwidthb As String
    Public Property cutbottomrightheightb As String
    Public Property cutoutc As String
    Public Property cuttopleftwidthc As String
    Public Property cuttopleftheightc As String
    Public Property cuttoprightwidthc As String
    Public Property cuttoprightheightc As String
    Public Property cutbottomleftwidthc As String
    Public Property cutbottomleftheightc As String
    Public Property cutbottomrightwidthc As String
    Public Property cutbottomrightheightc As String
    Public Property cutlength As String

    'SHUTTER PUNYA
    Public Property louvresize As String
    Public Property louvreposition As String
    Public Property midrailheight1 As String
    Public Property midrailheight2 As String
    Public Property midrailcritical As String
    Public Property joinedpanels As String
    Public Property hingecolour As String
    Public Property semiinside As String
    Public Property customheaderlength As String
    Public Property framecolour As String
    Public Property frametype As String
    Public Property frameleft As String
    Public Property frameright As String
    Public Property frametop As String
    Public Property framebottom As String
    Public Property bottomtracktype As String
    Public Property bottomtrackrecess As String
    Public Property buildout As String
    Public Property buildoutposition As String
    Public Property samesizepanel As String
    Public Property gap1 As String
    Public Property gap2 As String
    Public Property gap3 As String
    Public Property gap4 As String
    Public Property gap5 As String
    Public Property horizontaltpostheight As String
    Public Property horizontaltpost As String
    Public Property tiltrodtype As String
    Public Property tiltrodsplit As String
    Public Property splitheight1 As String
    Public Property splitheight2 As String
    Public Property reversehinged As String
    Public Property pelmetflat As String
    Public Property extrafascia As String
    Public Property hingesloose As String
    Public Property specialshape As String
    Public Property templateprovided As String
    Public Property partcolour As String
    Public Property painting As String
    Public Property paintingcolour As String

    ' DOOR PUNYA
    Public Property midrailposition As String
    Public Property handletype As String
    Public Property handlelength As String
    Public Property triplelock As String
    Public Property bugseal As String
    Public Property pettype As String
    Public Property petposition As String
    Public Property doorcloser As String
    Public Property beading As String
    Public Property jambtype As String
    Public Property jambposition As String
    Public Property flushbold As String
    Public Property interlocktype As String
    Public Property toptracklength As String
    Public Property bottomtrack As String
    Public Property bottomtracklength As String
    Public Property receivertype As String
    Public Property receiverlength As String
    Public Property slidingqty As String
    Public Property meshtype As String
    Public Property brace As String
    Public Property angletype As String
    Public Property anglelength As String
    Public Property angleqty As String
    Public Property porthole As String
    Public Property plungerpin As String
    Public Property swivelcolour As String
    Public Property swivelqty As String
    Public Property swivelqtyb As String
    Public Property springqty As String
    Public Property topplasticqty As String
    Public Property notes As String
    Public Property markup As String

    ' PART
    Public Property parttube As String
End Class

Public Class JSONList
    Public Property type As String
    Public Property customtype As String
    Public Property designtype As String
    Public Property blindtype As String
    Public Property tubetype As String
    Public Property controltype As String
    Public Property colourtype As String
    Public Property fabrictype As String
    Public Property bottomtype As String
    Public Property chaincolour As String
    Public Property companyid As String
    Public Property companydetailid As String
    Public Property orderstatus As String
    Public Property rolename As String
    Public Property action As String
End Class

Public Class OriginalOrderDto
    Public Property OrderId As String
    Public Property OrderNumber As String
    Public Property OrderName As String
End Class

Public Class LogDto
    Public Property TextLog As String
End Class

Public Class CostingDto
    Public Property Type As String
    Public Property Description As String
    Public Property Price As String
    Public Property CustomerPricing As String
    Public Property SellPricing As String
    Public Property BuyPricing As String
    Public Property FactoryPricing As String
End Class

Public Class HistoryNoteDto
    Public Property FullName As String
    Public Property CreatedDate As String
    Public Property Note As String
End Class