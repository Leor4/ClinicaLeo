
Imports System.Security.Cryptography
Imports System.Text

Public Class Seguridad

    Public Shared Function HashearContrasenaSHA256(ByVal contrasenaEnTextoPlano As String) As String ' Renombrado: parámetro
        Using algoritmoHash As SHA256 = SHA256.Create()
            Dim bytesDeContrasena As Byte() = algoritmoHash.ComputeHash(Encoding.UTF8.GetBytes(contrasenaEnTextoPlano)) ' Renombrado: variable local
            Dim constructorDeCadena As New StringBuilder()
            For i As Integer = 0 To bytesDeContrasena.Length - 1
                constructorDeCadena.Append(bytesDeContrasena(i).ToString("x2"))
            Next
            Return constructorDeCadena.ToString()
        End Using
    End Function

    Public Shared Function VerificarContrasenaSHA256(ByVal contrasenaIngresadaPorUsuario As String, ByVal contrasenaHasheadaAlmacenada As String) As Boolean ' Renombrado: parámetros
        Dim contrasenaIngresadaHasheada As String = HashearContrasenaSHA256(contrasenaIngresadaPorUsuario) ' Renombrado: variable local y uso de parámetro renombrado
        Return String.Equals(contrasenaIngresadaHasheada, contrasenaHasheadaAlmacenada, StringComparison.OrdinalIgnoreCase)
    End Function

End Class