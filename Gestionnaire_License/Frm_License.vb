Imports System.IO
Imports Newtonsoft.Json

Public Class Frm_License

    Private SigLogixArcgis As String = "SigLogixArcgis"

    Private SigLogixADPro As String = "SigLogixAGPro"
    Private SyncLogix As String = "SigLogixQGIS"
    Private Sub ButGenere_Click(sender As Object, e As EventArgs) Handles ButGenere.Click
        ' Garmin uses its own panel
        If RadGarmin.Checked Then
            GenerateGarminKey()
            Return
        End If

        TxtLicence.Text = TxtLicence.Text.ToUpper
        If TxtIdClient.Text = String.Empty Then
            TxtLicence.Text = ""
            Return
        End If

        If TxtIdClient.Text.Length < 15 Then
            TxtLicence.Text = ""
            Return
        End If

        If RadSigAG.Checked Then
            TxtLicence.Text = GenerateUniqueNumber(TxtIdClient.Text, SigLogixArcgis)
        ElseIf RadSigAGPro.Checked Then
            TxtLicence.Text = GenerateUniqueNumber(TxtIdClient.Text, SigLogixADPro)
        ElseIf RadSyncLogix.Checked Then
            TxtLicence.Text = GenerateUniqueNumber(TxtIdClient.Text, SyncLogix)
        Else
            MsgBox("Choisir une option")
        End If
    End Sub

    Private Sub GenerateGarminKey()
        If String.IsNullOrWhiteSpace(TxtClientGarmin.Text) Then
            MsgBox("Entrez le nom du client Garmin.", MsgBoxStyle.Exclamation, "Licence Garmin")
            TxtClientGarmin.Focus()
            Return
        End If

        Dim expiryDate As Integer = 0
        If Not ChkPermanent.Checked Then
            Dim dt As Date = DtpExpiry.Value
            expiryDate = dt.Year * 10000 + dt.Month * 100 + dt.Day
            If Not ValidateGarminExpiry(expiryDate) Then
                MsgBox("Date d'expiration invalide.", MsgBoxStyle.Exclamation, "Licence Garmin")
                Return
            End If
        End If

        TxtLicenceGarmin.Text = GenerateGarminLicense(TxtClientGarmin.Text.Trim(), expiryDate)
    End Sub

    Private Sub RadGarmin_CheckedChanged(sender As Object, e As EventArgs) Handles RadGarmin.CheckedChanged
        GrpGarmin.Visible = RadGarmin.Checked
        ' Resize form based on selection
        If RadGarmin.Checked Then
            Me.ClientSize = New System.Drawing.Size(389, 470 + DecalageEssai)
        Else
            Me.ClientSize = New System.Drawing.Size(389, 280 + DecalageEssai)
        End If
    End Sub

    ' Bouton « Licence d'essai » (serveur de licences, comme Stripe), ajouté sous « Licence corporative ».
    Private Const DecalageEssai As Integer = 40
    Private WithEvents ButEssai As Button

    Private Sub AjouterBoutonEssai()
        ButEssai = New Button() With {
            .Text = "Licence d'essai 30 jours (serveur)",
            .Location = New System.Drawing.Point(ButLicCorpo.Left, ButLicCorpo.Bottom + 6),
            .Size = ButLicCorpo.Size,
            .Font = ButLicCorpo.Font
        }
        Me.Controls.Add(ButEssai)
        GrpGarmin.Top += DecalageEssai
    End Sub

    Private Sub ButEssai_Click(sender As Object, e As EventArgs) Handles ButEssai.Click
        Using f As New Frm_Essai()
            f.ShowDialog(Me)
        End Using
    End Sub

    Private Sub ChkPermanent_CheckedChanged(sender As Object, e As EventArgs) Handles ChkPermanent.CheckedChanged
        DtpExpiry.Enabled = Not ChkPermanent.Checked
    End Sub

    Private Sub ButQuit_Click(sender As Object, e As EventArgs) Handles ButQuit.Click
        Me.Close()
        GC.Collect()
    End Sub



    Private Sub TxtIdClient_KeyPress(sender As Object, e As KeyPressEventArgs) Handles TxtIdClient.KeyPress
        If Char.IsLetter(e.KeyChar) Then
            e.Handled = True
            e.KeyChar = e.KeyChar.ToString.ToUpper
        End If
    End Sub

    Private Sub Frm_License_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        TxtIdClient.Focus()
        TxtIdClient.Select()
        TxtIdClient.SelectAll()

        ' Start compact, Garmin panel hidden
        GrpGarmin.Visible = False
        DtpExpiry.Enabled = Not ChkPermanent.Checked
        AjouterBoutonEssai()
        Me.ClientSize = New System.Drawing.Size(389, 280 + DecalageEssai)
    End Sub

    Private Sub ButLicCorpo_Click(sender As Object, e As EventArgs) Handles ButLicCorpo.Click

        Dim chemin As String = ChoisirCheminLicence() ' ou ChoisirCheminLicenceWpf()


        If Not String.IsNullOrEmpty(chemin) Then
            Dim result = LicenseScattered.CreateLicenseTokenScattered()
            Dim token As String = result.Item1
            SaveLicenseFile(token, chemin)
            '  SetConfigValue(dbPath, "LicenseFragments", JsonSerializer.Serialize(usedPositions))
            MsgBox(token)
            Dim verif As String = ImportLicenseFromFileToDb(chemin)
            Dim usedPositions As Dictionary(Of Integer, String) = result.Item2
            Dim ok = LicenseScattered.VerifyLicenseTokenScattered(verif, usedPositions)
            MsgBox(ok)
        End If




    End Sub


    Public Sub SaveLicenseFile(licenseNumber As String, filePath As String)
        If String.IsNullOrWhiteSpace(licenseNumber) Then
            Throw New ArgumentException("licenseNumber vide")
        End If
        Dim dir = Path.GetDirectoryName(filePath)
        If Not Directory.Exists(dir) Then Directory.CreateDirectory(dir)
        File.WriteAllText(filePath, licenseNumber, System.Text.Encoding.UTF8)
    End Sub
    Public Function ChoisirCheminLicence() As String
        Using sfd As New SaveFileDialog()
            sfd.Title = "Enregistrer le fichier de licence"
            sfd.Filter = "Fichier licence (*.lic)|*.lic|Tous les fichiers (*.*)|*.*"
            sfd.FileName = "licence.lic"
            sfd.AddExtension = True
            sfd.OverwritePrompt = True
            sfd.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)

            If sfd.ShowDialog() = DialogResult.OK Then
                Return sfd.FileName
            Else
                Return Nothing
            End If
        End Using
    End Function

    Public Function ImportLicenseFromFileToDb(filePath As String) As String
        If Not File.Exists(filePath) Then
            Throw New FileNotFoundException("Fichier de licence introuvable", filePath)
        End If
        Dim licenseNumber As String = File.ReadAllText(filePath, System.Text.Encoding.UTF8).Trim()
        If String.IsNullOrWhiteSpace(licenseNumber) Then
            Throw New InvalidDataException("Le fichier de licence est vide")
        End If
        Return licenseNumber
        'Dim dbPath As String = GetDataConfPath() ' <- ta fonction existante
        'EnsureConfigTable(dbPath)
        'SetConfigValue(dbPath, "LicenseNumber", licenseNumber)
    End Function

End Class
