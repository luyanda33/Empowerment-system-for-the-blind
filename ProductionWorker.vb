Public Class ProductionWorker
    Private WorkerID As Integer
    Private Products As String
    Private Price As Double
    Private Quantity As Integer
    Private TotalValue As Double

    Public Sub New(workerID As Integer, products As String, price As Double, quantity As Integer, totalValue As Double)
        Me.WorkerID = workerID
        Me.Products = products
        Me.Price = price
        Me.Quantity = quantity
        Me.TotalValue = totalValue
    End Sub

    Public Property WorkerIDProp As Integer
        Get
            Return WorkerID
        End Get
        Set(value As Integer)
            WorkerID = value
        End Set
    End Property

    Public Property ProductsProp As String
        Get
            Return Products
        End Get
        Set(value As String)
            Products = value
        End Set
    End Property

    Public Property PriceProp As Double
        Get
            Return Price
        End Get
        Set(value As Double)
            Price = value
        End Set
    End Property

    Public Property QuantityProp As Integer
        Get
            Return Quantity
        End Get
        Set(value As Integer)
            Quantity = value
        End Set
    End Property

    Public Property TotalValueProp As Double
        Get
            Return TotalValue
        End Get
        Set(value As Double)
            TotalValue = value
        End Set
    End Property

    '  Methods
    Public Function CalculateTotalValue() As Double
        TotalValue = Price * Quantity
        Return TotalValue
    End Function
    Public Function UpdateProductDetails(newProducts As String, newPrice As Double, newQuantity As Integer) As String
        Products = newProducts
        Price = newPrice
        Quantity = newQuantity
        TotalValue = CalculateTotalValue()
        Return "Product details updated for Worker " & WorkerID
    End Function
    Public Function DisplayWorkerInfo() As String
        Return "Worker ID: " & WorkerID & ", Products: " & Products & ", Price: " & Price & ", Quantity: " & Quantity & ", Total Value: " & TotalValue
    End Function
    Public Function ProcessOrder(orderQuantity As Integer) As String
        If orderQuantity <= Quantity Then
            Quantity -= orderQuantity
            TotalValue = CalculateTotalValue()
            Return "Order processed for " & orderQuantity & " units. Remaining quantity: " & Quantity
        Else
            Return "Insufficient quantity to process the order."
        End If
    End Function
End Class
