Imports System.Security.Cryptography
Imports System.Text

Public Class EncDec

    ' Encryption key (32 bytes for AES-256)
    Private Shared ReadOnly EncryptionKey As String = "MySecretKey12345MySecretKey12345"

    ' Encrypt string
    Public Shared Function Encrypt(ByVal plainText As String) As String
        If String.IsNullOrEmpty(plainText) Then
            Return plainText
        End If

        Try
            Dim key As Byte() = Encoding.UTF8.GetBytes(EncryptionKey)

            Using aes As Aes = Aes.Create()
                aes.Key = key
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7
                aes.GenerateIV()

                Dim iv As Byte() = aes.IV

                Using encryptor As ICryptoTransform = aes.CreateEncryptor(aes.Key, aes.IV)
                    Dim plainBytes As Byte() = Encoding.UTF8.GetBytes(plainText)
                    Dim encryptedBytes As Byte() = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length)

                    ' Combine IV and encrypted data
                    Dim result(iv.Length + encryptedBytes.Length - 1) As Byte
                    Buffer.BlockCopy(iv, 0, result, 0, iv.Length)
                    Buffer.BlockCopy(encryptedBytes, 0, result, iv.Length, encryptedBytes.Length)

                    Return Convert.ToBase64String(result)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Encryption failed: " & ex.Message, ex)
        End Try
    End Function

    ' Decrypt string
    Public Shared Function Decrypt(ByVal encryptedText As String) As String
        If String.IsNullOrEmpty(encryptedText) Then
            Return encryptedText
        End If

        Try
            Dim key As Byte() = Encoding.UTF8.GetBytes(EncryptionKey)
            Dim fullCipher As Byte() = Convert.FromBase64String(encryptedText)

            Using aes As Aes = Aes.Create()
                aes.Key = key
                aes.Mode = CipherMode.CBC
                aes.Padding = PaddingMode.PKCS7

                ' Extract IV from the beginning
                Dim iv(15) As Byte
                Buffer.BlockCopy(fullCipher, 0, iv, 0, iv.Length)
                aes.IV = iv

                ' Extract encrypted data
                Dim cipherText(fullCipher.Length - iv.Length - 1) As Byte
                Buffer.BlockCopy(fullCipher, iv.Length, cipherText, 0, cipherText.Length)

                Using decryptor As ICryptoTransform = aes.CreateDecryptor(aes.Key, aes.IV)
                    Dim decryptedBytes As Byte() = decryptor.TransformFinalBlock(cipherText, 0, cipherText.Length)
                    Return Encoding.UTF8.GetString(decryptedBytes)
                End Using
            End Using
        Catch ex As Exception
            Throw New Exception("Decryption failed: " & ex.Message, ex)
        End Try
    End Function

End Class