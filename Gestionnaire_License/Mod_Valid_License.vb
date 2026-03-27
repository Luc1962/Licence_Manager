Imports System.Management
Imports System.Net.NetworkInformation
Imports System.Security.Cryptography
Imports System.Text


Module Mod_Valid_License

    Friend Function GenerateMachineId() As String
        Dim biosSerial As String = GetBiosSerialNumber()
        Dim macAddress As String = GetMacAddress()
        Dim hash As String = GetHashString(biosSerial & macAddress)
        Return FormatMachineId(hash)
    End Function

    Function FormatMachineId(hash As String) As String
        ' Extrait les 16 premiers caractères hexadécimaux pour créer un format de type AAAA-AAAAA-AAAA
        Return hash.Substring(0, 4) & "-" & hash.Substring(4, 5) & "-" & hash.Substring(9, 4)
    End Function

    Function GetBiosSerialNumber() As String
        Dim serialNumber As String = ""
        Try
            Dim searcher As New ManagementObjectSearcher("root\CIMV2", "SELECT SerialNumber FROM Win32_BIOS")
            For Each queryObj As ManagementObject In searcher.Get()
                serialNumber = queryObj("SerialNumber").ToString()
            Next
        Catch err As ManagementException
            Console.WriteLine("An error occurred: " & err.Message)
        End Try
        Return serialNumber
    End Function

    Function GetMacAddress() As String
        Dim nics As NetworkInterface() = NetworkInterface.GetAllNetworkInterfaces()
        Dim macAddress As String = String.Empty
        For Each nic As NetworkInterface In nics
            If nic.NetworkInterfaceType <> NetworkInterfaceType.Loopback AndAlso
               nic.OperationalStatus = OperationalStatus.Up Then
                macAddress = nic.GetPhysicalAddress().ToString()
                Exit For
            End If
        Next
        Return macAddress
    End Function

    Function GetHashString(inputString As String) As String
        Using hasher As SHA256 = SHA256Managed.Create()
            Dim inputBytes As Byte() = Encoding.UTF8.GetBytes(inputString)
            Dim hashedBytes As Byte() = hasher.ComputeHash(inputBytes)
            Dim stringBuilder As New StringBuilder()
            For Each b As Byte In hashedBytes
                stringBuilder.Append(b.ToString("X2"))
            Next
            Return stringBuilder.ToString()
        End Using
    End Function

    'Function ValidateLicense(Serie_Valider As String) As Boolean
    '    Dim licenseKey As String = GenerateMachineId()
    '    licenseKey = GenerateUniqueNumber(licenseKey)
    '    licenseKey = Replace(licenseKey, "-", "")
    '    Serie_Valider = Replace(Serie_Valider, "-", "")
    '    ' Implémentez la logique de validation ici, par exemple comparer machineId avec une base de données ou un service web.
    '    Return licenseKey = Serie_Valider
    'End Function


    Friend Function GenerateUniqueNumber(machineId As String, salt As String) As String
        ' Utiliser un salage avec une clé ou une chaîne constante pour personnaliser le hash
        '  Dim salt As String = "SigLogixArcgis" ' Utiliser une clé de salage unique pour votre application
        Dim combinedString As String = machineId & salt
        Return FormatMachineId(GetHashString(combinedString))

    End Function


End Module
