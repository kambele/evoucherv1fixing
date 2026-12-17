Imports System.Security.Cryptography
Imports Org.BouncyCastle.Crypto.Engines
Imports Org.BouncyCastle.Crypto.Modes
Imports Org.BouncyCastle.Crypto.Parameters
Imports Org.BouncyCastle.Security
Imports Org.BouncyCastle.Utilities

Public Class AESGCMEncryption
    Private ReadOnly key As Byte()
    Private Const AES_KEY As String = "BMEIMPL@YYYYMMDD"
    Private Const IV_SIZE As Integer = 12
    Private Const TAG_SIZE As Integer = 16
    Public Sub New(key As String)
        'If key.Length <> 16 Then
        '    Throw New ArgumentException("Key must be 16 bytes long for AES-128.")
        'End If
        ' Convert key to bytes
        Dim keyBytes As Byte()
        If key.Length = 32 OrElse key.Length = 64 Then
            ' Key is likely a hex string
            keyBytes = StringToByteArray(key)
        Else
            ' Assume key is UTF-8 encoded
            keyBytes = Encoding.UTF8.GetBytes(key)
        End If
        Me.key = keyBytes
    End Sub

    Public Function Encrypt(plainText As String) As String
        Dim iv(11) As Byte ' 12 bytes IV for GCM
        Using rng = New RNGCryptoServiceProvider()

            rng.GetBytes(iv)
        End Using

        Dim plainBytes = Encoding.UTF8.GetBytes(plainText)
        Dim gcmBlockCipher As New GcmBlockCipher(New AesFastEngine())
        Dim aeadParameters As New AeadParameters(New KeyParameter(key), 128, iv, Nothing)
        gcmBlockCipher.Init(True, aeadParameters)
        Dim encryptedBytes = New Byte(gcmBlockCipher.GetOutputSize(plainBytes.Length) - 1) {}
        Dim len = gcmBlockCipher.ProcessBytes(plainBytes, 0, plainBytes.Length, encryptedBytes, 0)
        gcmBlockCipher.DoFinal(encryptedBytes, len)

        ' Combine IV, Tag, and CipherText
        Dim result As Byte() = New Byte(iv.Length + encryptedBytes.Length - 1) {}
        Buffer.BlockCopy(iv, 0, result, 0, iv.Length)
        Buffer.BlockCopy(encryptedBytes, 0, result, iv.Length, encryptedBytes.Length)

        Return Convert.ToBase64String(result)
    End Function

    Public Function Decrypt(cipherText As String) As String
        Dim fullCipher = Convert.FromBase64String(cipherText)

        Dim iv As Byte() = New Byte(IV_SIZE - 1) {}
        Dim encryptedBytes(fullCipher.Length - iv.Length - 1) As Byte

        Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length)
        Buffer.BlockCopy(fullCipher, iv.Length, encryptedBytes, 0, encryptedBytes.Length)

        Dim gcmBlockCipher As New GcmBlockCipher(New AesFastEngine())
        Dim aeadParameters As New AeadParameters(New KeyParameter(key), 128, iv, Nothing)

        gcmBlockCipher.Init(False, aeadParameters)

        Dim decryptedBytes = New Byte(gcmBlockCipher.GetOutputSize(encryptedBytes.Length) - 1) {}
        Dim len = gcmBlockCipher.ProcessBytes(encryptedBytes, 0, encryptedBytes.Length, decryptedBytes, 0)
        gcmBlockCipher.DoFinal(decryptedBytes, len)

        Return Encoding.UTF8.GetString(decryptedBytes).TrimEnd(ControlChars.NullChar)
    End Function

    'Private Function DecryptAESGCM(encryptedText As String, key As String) As String
    '    Try
    '        ' Decode the Base64 encrypted data
    '        Dim encryptedBytes As Byte() = Convert.FromBase64String(encryptedText)

    '        ' Extract IV (first 12 bytes)
    '        Dim iv As Byte() = New Byte(IV_SIZE - 1) {}
    '        Buffer.BlockCopy(encryptedBytes, 0, iv, 0, IV_SIZE)

    '        ' Extract ciphertext
    '        Dim ciphertext As Byte() = New Byte(encryptedBytes.Length - IV_SIZE - TAG_SIZE - 1) {}
    '        Buffer.BlockCopy(encryptedBytes, IV_SIZE, ciphertext, 0, ciphertext.Length)

    '        ' Extract tag (last 16 bytes)
    '        Dim tag As Byte() = New Byte(TAG_SIZE - 1) {}
    '        Buffer.BlockCopy(encryptedBytes, encryptedBytes.Length - TAG_SIZE, tag, 0, TAG_SIZE)

    '        ' Convert key to bytes
    '        Dim keyBytes As Byte()
    '        If key.Length = 32 OrElse key.Length = 64 Then
    '            ' Key is likely a hex string
    '            keyBytes = StringToByteArray(key)
    '        Else
    '            ' Assume key is UTF-8 encoded
    '            keyBytes = Encoding.UTF8.GetBytes(key)
    '        End If

    '        ' Create AesGcm object
    '        Using aesGcm As New AesGcm(keyBytes)
    '            Dim decryptedBytes As Byte() = New Byte(ciphertext.Length - 1) {}

    '            ' Decrypt
    '            aesGcm.Decrypt(iv, ciphertext, tag, decryptedBytes)

    '            ' Convert decrypted bytes to string
    '            Return Encoding.UTF8.GetString(decryptedBytes).TrimEnd(ChrW(0))
    '        End Using
    '    Catch ex As Exception
    '        Throw New Exception("Decryption failed: " & ex.Message)
    '    End Try
    'End Function

    Private Function StringToByteArray(hex As String) As Byte()
        Dim NumberChars As Integer = hex.Length
        Dim bytes As Byte() = New Byte(NumberChars / 2 - 1) {}
        For i As Integer = 0 To NumberChars - 1 Step 2
            bytes(i / 2) = Convert.ToByte(hex.Substring(i, 2), 16)
        Next
        Return bytes
    End Function


End Class