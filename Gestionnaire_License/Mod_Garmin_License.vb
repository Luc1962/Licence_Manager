Module Mod_Garmin_License

    Private Const LICENSE_SEED As String = "GALogix-Garmin-2025-Secure"

    ''' <summary>
    ''' DJB2 hash (same as C++ simpleHash)
    ''' </summary>
    Private Function SimpleHash(str As String) As UInteger
        Dim hash As ULong = 5381UL
        For Each c As Char In str
            hash = ((hash << 5) + hash) + CULng(AscW(c))
            hash = hash And &HFFFFFFFFUL  ' keep 32 bits (simulate C unsigned int overflow)
        Next
        Return CUInt(hash)
    End Function

    Private Function GenerateChecksum(clientName As String, expiry As Integer) As UInteger
        Dim combined As String = LICENSE_SEED & clientName & expiry.ToString()
        Return SimpleHash(combined)
    End Function

    ''' <summary>
    ''' Generate a Garmin license key in format XXXX-XXXX-XXXX-XXXX
    ''' </summary>
    ''' <param name="clientName">Client name string</param>
    ''' <param name="expiryDate">Expiry as YYYYMMDD integer, or 0 for permanent</param>
    Friend Function GenerateGarminLicense(clientName As String, expiryDate As Integer) As String
        Dim checksum As UInteger = GenerateChecksum(clientName, expiryDate) And &HFFFFUI
        Dim expEncoded As UInteger = If(expiryDate = 0, &HFFFFUI, CUInt(expiryDate - 20200000))
        Dim clientHash As UInteger = SimpleHash(clientName) And &HFFFFUI
        Dim verify As UInteger = (checksum Xor expEncoded Xor clientHash) And &HFFFFUI

        Return String.Format("{0:X4}-{1:X4}-{2:X4}-{3:X4}", checksum, expEncoded, clientHash, verify)
    End Function

    ''' <summary>
    ''' Validate expiry date format YYYYMMDD
    ''' </summary>
    Friend Function ValidateGarminExpiry(expiryDate As Integer) As Boolean
        If expiryDate = 0 Then Return True
        Dim year As Integer = expiryDate \ 10000
        Dim month As Integer = (expiryDate Mod 10000) \ 100
        Dim day As Integer = expiryDate Mod 100
        Return year >= 2024 AndAlso year <= 2100 AndAlso month >= 1 AndAlso month <= 12 AndAlso day >= 1 AndAlso day <= 31
    End Function

End Module
