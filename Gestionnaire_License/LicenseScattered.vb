Imports System
Imports System.Security.Cryptography
Imports System.Text
Imports System.Collections.Generic
Imports System.Linq

Public Module LicenseScattered

    ' ---------------------------
    ' Constantes / paramètres
    ' ---------------------------
    Private ReadOnly Secret As String = "lalicenceestok"
    Private ReadOnly TotalLength As Integer = 256
    Private ReadOnly SeedLen As Integer = 32           ' Les 32 premiers chars du token servent de seed
    Private ReadOnly DefaultNumChunks As Integer = 5   ' Nombre de fragments par défaut
    Private ReadOnly Chars As Char() = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789!@#$%^&*()-_=+[]{}".ToCharArray()

    ' ------------------------------------------------------------
    ' API publique
    ' ------------------------------------------------------------

    ''' <summary>
    ''' Crée un token de longueur 256. Deux modes :
    ''' - Si positionsAndFragments ≠ Nothing : insère ces fragments aux positions 1-based (mode manuel).
    ''' - Si positionsAndFragments = Nothing : crée un token avec seed (32 premiers chars) puis
    '''   insère des fragments dérivés déterministiquement depuis seed+Secret (mode standard).
    ''' Retourne (token, usedPositions) - le 2e item est informatif (peut être ignoré).
    ''' </summary>
    Public Function CreateLicenseTokenScattered(Optional positionsAndFragments As Dictionary(Of Integer, String) = Nothing,
                                                Optional numChunks As Integer = 0) As (String, Dictionary(Of Integer, String))

        ' Mode manuel (compatibilité)
        If positionsAndFragments IsNot Nothing Then
            ValidatePositionsAndFragments(positionsAndFragments)
            Dim tokenManual = BuildTokenFromFragments(positionsAndFragments)
            Return (tokenManual, New Dictionary(Of Integer, String)(positionsAndFragments))
        End If

        ' Mode standard déterministe (recommandé)
        If numChunks <= 0 Then numChunks = DefaultNumChunks

        ' 1) Buffer aléatoire
        Dim buffer(TotalLength - 1) As Char
        For i As Integer = 0 To TotalLength - 1
            buffer(i) = GetRandomChar()
        Next

        ' 2) Seed = 32 premiers caractères (la zone seed ne sera pas écrasée)
        Dim seed As String = New String(buffer, 0, SeedLen)

        ' 3) Dérive les fragments/positions de façon déterministe à partir du seed
        Dim detFragments As Dictionary(Of Integer, String) = DeriveDeterministicPlacement(seed, numChunks)

        ' 4) Insère les fragments (en évitant la zone seed)
        For Each kvp In detFragments
            Dim pos0 = kvp.Key - 1
            Dim frag = kvp.Value
            For j As Integer = 0 To frag.Length - 1
                buffer(pos0 + j) = frag(j)
            Next
        Next

        Dim finalToken As String = New String(buffer)
        Return (finalToken, detFragments)
    End Function

    ''' <summary>
    ''' Vérification STANDARD (sans usedPositions) :
    ''' - Relit le seed dans le token
    ''' - Recalcule positions/fragments depuis seed+Secret
    ''' - Compare
    ''' </summary>
    Public Function VerifyLicenseTokenStandard(token As String, Optional numChunks As Integer = 0) As Boolean
        If token Is Nothing OrElse token.Length <> TotalLength Then Return False
        If numChunks <= 0 Then numChunks = DefaultNumChunks

        Dim seed As String = token.Substring(0, SeedLen)
        Dim expected As Dictionary(Of Integer, String) = DeriveDeterministicPlacement(seed, numChunks)

        Return VerifyLicenseTokenScattered(token, expected)
    End Function

    ''' <summary>
    ''' Vérifie que token contient les fragments fournis aux positions 1-based (mode manuel).
    ''' </summary>
    Public Function VerifyLicenseTokenScattered(token As String, positionsAndFragments As Dictionary(Of Integer, String)) As Boolean
        If token Is Nothing Then Return False
        If token.Length <> TotalLength Then Return False
        If positionsAndFragments Is Nothing OrElse positionsAndFragments.Count = 0 Then Return False

        ' Validation simple des bornes
        For Each kvp In positionsAndFragments
            Dim pos = kvp.Key
            Dim frag = kvp.Value
            If frag Is Nothing OrElse frag.Length = 0 Then Return False
            If pos < 1 OrElse pos > TotalLength Then Return False
            If pos + frag.Length - 1 > TotalLength Then Return False
        Next

        ' Vérifier chaque fragment
        For Each kvp In positionsAndFragments
            Dim pos = kvp.Key
            Dim frag = kvp.Value
            Dim substr = token.Substring(pos - 1, frag.Length)
            If Not String.Equals(substr, frag, StringComparison.Ordinal) Then
                Return False
            End If
        Next

        Return True
    End Function

    ' ------------------------------------------------------------
    ' Helpers (communs)
    ' ------------------------------------------------------------

    ' Génère un token 256 en remplissant aléatoirement puis insérant chaque fragment.
    Private Function BuildTokenFromFragments(fragments As Dictionary(Of Integer, String)) As String
        Dim buffer(TotalLength - 1) As Char
        For i As Integer = 0 To TotalLength - 1
            buffer(i) = GetRandomChar()
        Next

        ' Insérer les fragments (positions 1-based)
        For Each kvp In fragments
            Dim pos = kvp.Key - 1 ' 0-based
            Dim frag = kvp.Value
            For j As Integer = 0 To frag.Length - 1
                buffer(pos + j) = frag(j)
            Next
        Next

        Return New String(buffer)
    End Function

    ' Valide que les fragments tiennent dans la chaîne et ne se chevauchent pas
    Private Sub ValidatePositionsAndFragments(fragments As Dictionary(Of Integer, String))
        If fragments Is Nothing Then Throw New ArgumentNullException(NameOf(fragments))
        Dim occupied(TotalLength - 1) As Boolean

        For Each kvp In fragments
            Dim pos = kvp.Key
            Dim frag = kvp.Value
            If pos < 1 OrElse pos > TotalLength Then
                Throw New ArgumentOutOfRangeException($"Position {pos} hors limites (1..{TotalLength})")
            End If
            If frag Is Nothing OrElse frag.Length = 0 Then
                Throw New ArgumentException($"Fragment vide pour la position {pos}")
            End If
            If pos + frag.Length - 1 > TotalLength Then
                Throw New ArgumentException($"Fragment '{frag}' à la position {pos} dépasse la longueur totale {TotalLength}")
            End If
            For i As Integer = pos - 1 To pos + frag.Length - 2
                If occupied(i) Then
                    Throw New ArgumentException($"Chevauchement détecté pour fragment '{frag}' à la position {pos}")
                End If
                occupied(i) = True
            Next
        Next
    End Sub

    ' ------------------------------------------------------------
    ' Dérivation déterministe (seed + Secret) — pas de stockage requis
    ' ------------------------------------------------------------
    Private Function DeriveDeterministicPlacement(seed As String, numChunks As Integer) As Dictionary(Of Integer, String)
        If numChunks <= 0 Then numChunks = 1
        If numChunks > Secret.Length Then numChunks = Secret.Length

        ' 1) Partition déterministe du Secret en numChunks parts (>=1)
        Dim sizes As List(Of Integer) = DeterministicPartition(Secret.Length, numChunks, seed)
        Dim frags As New List(Of String)
        Dim idx As Integer = 0
        For Each s In sizes
            frags.Add(Secret.Substring(idx, s))
            idx += s
        Next

        ' 2) PRNG déterministe basé sur SHA256(seed+Secret)
        Dim rnd As New DeterministicPrng(HashSha256(seed & Secret))

        ' 3) Placement sans chevauchement (en évitant la zone seed [1..SeedLen])
        Dim occupied(TotalLength - 1) As Boolean
        For i = 0 To SeedLen - 1
            occupied(i) = True ' réserve la zone du seed
        Next

        Dim result As New Dictionary(Of Integer, String)()
        For Each frag In frags
            Dim maxStart As Integer = TotalLength - frag.Length + 1
            Dim placed As Boolean = False
            Dim tries As Integer = 0
            While Not placed AndAlso tries < 1000
                tries += 1
                Dim p As Integer = 1 + (rnd.Nextc() Mod maxStart)

                ' ne pas autoriser un fragment à rester entièrement dans la zone seed
                If p <= SeedLen AndAlso p + frag.Length - 1 <= SeedLen Then
                    Continue While
                End If

                Dim conflict As Boolean = False
                For i As Integer = p - 1 To p + frag.Length - 2
                    If occupied(i) Then
                        conflict = True
                        Exit For
                    End If
                Next
                If Not conflict Then
                    result(p) = frag
                    For i As Integer = p - 1 To p + frag.Length - 2
                        occupied(i) = True
                    Next
                    placed = True
                End If
            End While

            If Not placed Then
                Throw New InvalidOperationException("Placement déterministe impossible (chevauchement).")
            End If
        Next

        Return result
    End Function

    Private Function DeterministicPartition(n As Integer, k As Integer, seed As String) As List(Of Integer)
        If k <= 0 Then k = 1
        If k > n Then k = n

        ' Démarre avec k parts de 1, puis redistribue le reste de façon pseudo-aléatoire déterministe
        Dim parts As New List(Of Integer)(Enumerable.Repeat(1, k))
        Dim remaining As Integer = n - k

        Dim rnd As New DeterministicPrng(HashSha256("PART" & seed & Secret))
        While remaining > 0
            Dim i As Integer = rnd.Nextc() Mod k
            parts(i) += 1
            remaining -= 1
        End While
        Return parts
    End Function

    Private Function HashSha256(s As String) As Byte()
        Using sha As Security.Cryptography.SHA256 = Security.Cryptography.SHA256.Create()
            Return sha.ComputeHash(Encoding.UTF8.GetBytes(s))
        End Using
    End Function

    ' PRNG léger et déterministe (seedé par 16+ octets)
    Private Class DeterministicPrng
        Private s1 As ULong
        Private s2 As ULong
        Public Sub New(seedBytes As Byte())
            If seedBytes Is Nothing OrElse seedBytes.Length < 16 Then
                s1 = &H9E3779B97F4A7C15UL
                s2 = &HBF58476D1CE4E5B9UL
            Else
                s1 = BitConverter.ToUInt64(seedBytes, 0)
                s2 = BitConverter.ToUInt64(seedBytes, 8)
                If s1 = 0 AndAlso s2 = 0 Then
                    s1 = &H9E3779B97F4A7C15UL
                    s2 = &HBF58476D1CE4E5B9UL
                End If
            End If
        End Sub
        Public Function Nextc() As Integer
            Dim x As ULong = s1
            Dim y As ULong = s2
            s1 = y
            x = x Xor (x << 23)
            x = x Xor (x >> 17)
            x = x Xor y
            x = x Xor (y >> 26)
            s2 = x
            Dim lo As ULong = (s1 And &HFFFFFFFFUL) + (s2 And &HFFFFFFFFUL)
            Dim hi As ULong = (s1 >> 32) + (s2 >> 32) + (lo >> 32)

            Dim res As ULong = ((hi And &HFFFFFFFFUL) << 32) Or (lo And &HFFFFFFFFUL)

            Return CInt(res And &H7FFFFFFFUL)
        End Function
    End Class

    ' ------------------------------------------------------------
    ' Utilitaires RNG (aléatoire crypto pour la création)
    ' ------------------------------------------------------------
    Private Function GetRandomChar() As Char
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            Dim b(0) As Byte
            rng.GetBytes(b)
            Dim idx As Integer = b(0) Mod Chars.Length
            Return Chars(idx)
        End Using
    End Function

    Private Function GetRandomInt(min As Integer, max As Integer) As Integer
        If min > max Then Throw New ArgumentException("min > max")
        Dim range As UInteger = CUInt(max - min + 1)
        Dim four(3) As Byte
        Using rng As RandomNumberGenerator = RandomNumberGenerator.Create()
            rng.GetBytes(four)
        End Using
        Dim val As UInteger = BitConverter.ToUInt32(four, 0)
        Return CInt((val Mod range) + CUInt(min))
    End Function

End Module
