Imports System.Xml.Serialization

Namespace UvcServices


    <XmlRoot(ElementName:="ResultHeader")>
    Public Class ResultHeader
        <XmlElement(ElementName:="Version")>
        Public Property Version As Integer
        <XmlElement(ElementName:="ResultCode")>
        Public Property ResultCode As Integer
        <XmlElement(ElementName:="ResultDesc")>
        Public Property ResultDesc As String
    End Class

    <XmlRoot(ElementName:="VoucherInfo")>
    Public Class VoucherInfo
        <XmlElement(ElementName:="BatchID")>
        Public Property BatchID As Integer
        <XmlElement(ElementName:="SerialNo")>
        Public Property SerialNo As Double
        <XmlElement(ElementName:="FaceValue")>
        Public Property FaceValue As Integer
        <XmlElement(ElementName:="Currency")>
        Public Property Currency As Integer
        <XmlElement(ElementName:="CardStartDate")>
        Public Property CardStartDate As Double
        <XmlElement(ElementName:="CardStopDate")>
        Public Property CardStopDate As Double
        <XmlElement(ElementName:="HotCardFlag")>
        Public Property HotCardFlag As Integer
        <XmlElement(ElementName:="CurDistributor")>
        Public Property CurDistributor As Integer
        <XmlElement(ElementName:="CardCosID")>
        Public Property CardCosID As Integer
        <XmlElement(ElementName:="CardCosName")>
        Public Property CardCosName As String
    End Class

    <XmlRoot(ElementName:="RechargeResource")>
    Public Class RechargeResource
        <XmlElement(ElementName:="ResId")>
        Public Property ResId As Integer
        <XmlElement(ElementName:="ResLeft")>
        Public Property ResLeft As Integer
    End Class

    <XmlRoot(ElementName:="SimpleVoucherOperation")>
    Public Class SimpleVoucherOperation
        <XmlElement(ElementName:="OperationType")>
        Public Property OperationType As Integer
        <XmlElement(ElementName:="OperationDate")>
        Public Property OperationDate As Double
    End Class

    <XmlRoot(ElementName:="QueryVoucherbyPINResult")>
    Public Class QueryVoucherbyPINResult
        <XmlElement(ElementName:="VoucherInfo")>
        Public Property VoucherInfo As VoucherInfo
        <XmlElement(ElementName:="RechargeResource")>
        Public Property RechargeResource As RechargeResource
        <XmlElement(ElementName:="SimpleVoucherOperation")>
        Public Property SimpleVoucherOperation As List(Of SimpleVoucherOperation)
    End Class

    <XmlRoot(ElementName:="QueryVoucherbyPINResultMsg")>
    Public Class QueryVoucherbyPINResultMsg
        <XmlElement(ElementName:="ResultHeader")>
        Public Property ResultHeader As ResultHeader
        <XmlElement(ElementName:="QueryVoucherbyPINResult")>
        Public Property QueryVoucherbyPINResult As QueryVoucherbyPINResult
        <XmlAttribute(AttributeName:="uvc")>
        Public Property Uvc As String
        <XmlAttribute(AttributeName:="uvc1")>
        Public Property Uvc1 As String
        <XmlAttribute(AttributeName:="uvc2")>
        Public Property Uvc2 As String
        <XmlText>
        Public Property Text As String
    End Class

    <XmlRoot(ElementName:="Body")>
    Public Class Body
        <XmlElement(ElementName:="QueryVoucherbyPINResultMsg")>
        Public Property QueryVoucherbyPINResultMsg As QueryVoucherbyPINResultMsg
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
