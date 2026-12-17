Namespace UvcEvoucherServices
    Public Class QueryPosKeyResult
        Public Property PosKey As String
    End Class

    Public Class PosKey
        Public Property QueryPosKeyResult As QueryPosKeyResult
    End Class

    Public Class PosKeyResult
        Public Property PosKey As String
    End Class

    Public Class SellingCardResult
        Public Property RetCode As String
        Public Property PINCode As String
        Public Property PIN As String
        Public Property SerialNumber As String
        Public Property FaceValue As String
        Public Property TransactionID As String
        Public Property ExpireDate As String
    End Class

    Public Class SellingCard
        Public Property SellingCardResult As SellingCardResult
    End Class
End Namespace
