Imports System.Xml.Serialization

Namespace ArServices

    <XmlRoot(ElementName:="ResultHeader")>
    Public Class ResultHeader
        <XmlElement(ElementName:="Version")>
        Public Property Version As Integer
        <XmlElement(ElementName:="ResultCode")>
        Public Property ResultCode As Integer
        <XmlElement(ElementName:="MsgLanguageCode")>
        Public Property MsgLanguageCode As Integer
        <XmlElement(ElementName:="ResultDesc")>
        Public Property ResultDesc As String
    End Class

    <XmlRoot(ElementName:="AcctBalOriginal")>
    Public Class AcctBalOriginal
        <XmlElement(ElementName:="OriginalType")>
        Public Property OriginalType As Integer
        <XmlElement(ElementName:="OriginalID")>
        Public Property OriginalID As Integer
    End Class

    <XmlRoot(ElementName:="BalanceDetail")>
    Public Class BalanceDetail
        <XmlElement(ElementName:="BalanceInstanceID")>
        Public Property BalanceInstanceID As Double
        <XmlElement(ElementName:="Amount")>
        Public Property Amount As Integer
        <XmlElement(ElementName:="InitialAmount")>
        Public Property InitialAmount As Integer
        <XmlElement(ElementName:="EffectiveTime")>
        Public Property EffectiveTime As Double
        <XmlElement(ElementName:="ExpireTime")>
        Public Property ExpireTime As Double
        <XmlElement(ElementName:="AcctBalOriginal")>
        Public Property AcctBalOriginal As AcctBalOriginal
        <XmlElement(ElementName:="LastUpdateTime")>
        Public Property LastUpdateTime As Double
    End Class

    <XmlRoot(ElementName:="BalanceResult")>
    Public Class BalanceResult
        <XmlElement(ElementName:="BalanceType")>
        Public Property BalanceType As String
        <XmlElement(ElementName:="BalanceTypeName")>
        Public Property BalanceTypeName As String
        <XmlElement(ElementName:="TotalAmount")>
        Public Property TotalAmount As Integer
        <XmlElement(ElementName:="ReservedAmount")>
        Public Property ReservedAmount As Integer
        <XmlElement(ElementName:="DepositFlag")>
        Public Property DepositFlag As String
        <XmlElement(ElementName:="RefundFlag")>
        Public Property RefundFlag As Integer
        <XmlElement(ElementName:="CurrencyID")>
        Public Property CurrencyID As Integer
        <XmlElement(ElementName:="BalanceDetail")>
        Public Property BalanceDetail As BalanceDetail
    End Class

    <XmlRoot(ElementName:="AccountCredit")>
    Public Class AccountCredit
        <XmlElement(ElementName:="TotalCreditAmount")>
        Public Property TotalCreditAmount As Integer
        <XmlElement(ElementName:="TotalUsageAmount")>
        Public Property TotalUsageAmount As Integer
        <XmlElement(ElementName:="TotalRemainAmount")>
        Public Property TotalRemainAmount As Integer
        <XmlElement(ElementName:="CurrencyID")>
        Public Property CurrencyID As Integer
    End Class

    <XmlRoot(ElementName:="AcctList")>
    Public Class AcctList
        <XmlElement(ElementName:="AcctKey")>
        Public Property AcctKey As Double
        <XmlElement(ElementName:="BalanceResult")>
        Public Property BalanceResult As List(Of BalanceResult)
        <XmlElement(ElementName:="AccountCredit")>
        Public Property AccountCredit As AccountCredit
    End Class

    <XmlRoot(ElementName:="QueryBalanceResult")>
    Public Class QueryBalanceResult
        <XmlElement(ElementName:="AcctList")>
        Public Property AcctList As AcctList
    End Class

    <XmlRoot(ElementName:="QueryBalanceResultMsg")>
    Public Class QueryBalanceResultMsg
        <XmlElement(ElementName:="ResultHeader")>
        Public Property ResultHeader As ResultHeader
        <XmlElement(ElementName:="QueryBalanceResult")>
        Public Property QueryBalanceResult As QueryBalanceResult
        <XmlAttribute(AttributeName:="ars")>
        Public Property Ars As String
        <XmlAttribute(AttributeName:="cbs")>
        Public Property Cbs As String
        <XmlAttribute(AttributeName:="arc")>
        Public Property Arc As String
        <XmlText>
        Public Property Text As String
    End Class

    <XmlRoot(ElementName:="Body")>
    Public Class Body
        <XmlElement(ElementName:="QueryBalanceResultMsg")>
        Public Property QueryBalanceResultMsg As QueryBalanceResultMsg
    End Class

    <XmlRoot(ElementName:="Envelope")>
    Public Class Envelope
        <XmlElement(ElementName:="Body")>
        Public Property Body As Body
        <XmlAttribute(AttributeName:="soapenv")>
        Public Property Soapenv As String
        <XmlText>
        Public Property Text As String
    End Class

End Namespace


