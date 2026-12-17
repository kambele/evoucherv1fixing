Namespace GetBalance
    Public Class AcctBalOriginal
        Public Property OriginalType As String
        Public Property OriginalID As String
    End Class

    Public Class BalanceDetail
        Public Property BalanceInstanceID As String
        Public Property Amount As String
        Public Property InitialAmount As String
        Public Property UsedAmount As String
        Public Property EffectiveTime As String
        Public Property ExpireTime As String
        Public Property AcctBalOriginal As AcctBalOriginal
        Public Property LastUpdateTime As String
    End Class

    Public Class BalanceResult
        Public Property BalanceType As String
        Public Property BalanceTypeName As String
        Public Property TotalAmount As String
        Public Property ReservedAmount As String
        Public Property DepositFlag As String
        Public Property RefundFlag As String
        Public Property CurrencyID As String
        Public Property BalanceDetail As BalanceDetail
    End Class

    Public Class CreditAmountInfo
        Public Property CreditInstID As String
        Public Property LimitClass As String
        Public Property Amount As String
        Public Property EffectiveTime As String
        Public Property ExpireTime As String
        Public Property ReserveAmount As String
    End Class

    Public Class AccountCredit
        Public Property CreditLimitType As String
        Public Property CreditLimitTypeName As String
        Public Property TotalCreditAmount As String
        Public Property TotalUsageAmount As String
        Public Property TotalRemainAmount As String
        Public Property CurrencyID As String
        Public Property CreditAmountInfo As CreditAmountInfo
        Public Property NoLimitFlag As String
    End Class

    Public Class AcctList
        Public Property AcctKey As String
        Public Property BalanceResult As BalanceResult()
        Public Property AccountCredit As AccountCredit
    End Class

    Public Class QueryBalanceResult
        Public Property AcctList As AcctList
    End Class

    Public Class Data
        Public Property QueryBalanceResult As QueryBalanceResult
    End Class

    Public Class GetBalance
        Public Property status As String
        Public Property message As String
        Public Property data As Data
    End Class
End Namespace
