Imports System.Globalization
Imports System.IO
Imports System.Net
Imports System.Net.Http
Imports System.Security.Cryptography
Imports System.Text
Imports System.Web.Script.Serialization

''' <summary>
''' Licence d'essai (30 jours par défaut) émise par le serveur de licences
''' (RouteLogixServer, même chemin que le webhook Stripe : POST /api/admin/licence/provision).
''' Le code obtenu s'active dans « À propos » de SigLogix, comme un code acheté.
''' Fenêtre construite par code (pas de concepteur).
''' </summary>
Public Class Frm_Essai
    Inherits Form

    Private Const UrlServeur As String = "https://routelogix.galogix.ca"
    Private Const VarEnvCle As String = "GALOGIX_LICENCE_PROVISION_KEY"
    Private Const PrefixeClient As String = "ESSAI-"

    Private ReadOnly TxtEntreprise As New TextBox()
    Private ReadOnly TxtCodeClient As New TextBox()
    Private ReadOnly CboProduit As New ComboBox()
    Private ReadOnly NumPostes As New NumericUpDown()
    Private ReadOnly NumJours As New NumericUpDown()
    Private ReadOnly LblFin As New Label()
    Private ReadOnly ButCreer As New Button()
    Private ReadOnly TxtCode As New TextBox()
    Private ReadOnly ButCopier As New Button()
    Private ReadOnly LblEtat As New Label()
    Private ReadOnly ButOublierCle As New LinkLabel()

    Private _codeClientModifie As Boolean = False

    Public Sub New()
        Text = "Licence d'essai"
        FormBorderStyle = FormBorderStyle.FixedDialog
        MaximizeBox = False
        MinimizeBox = False
        StartPosition = FormStartPosition.CenterParent
        ClientSize = New Drawing.Size(420, 360)
        Font = New Drawing.Font("Microsoft Sans Serif", 9.0F)

        Dim y As Integer = 12
        AjouterEtiquette("Nom de l'entreprise", y) : y += 18
        TxtEntreprise.SetBounds(12, y, 396, 24) : Controls.Add(TxtEntreprise) : y += 32

        AjouterEtiquette("Code client sur le serveur (modifiable)", y) : y += 18
        TxtCodeClient.SetBounds(12, y, 396, 24) : TxtCodeClient.CharacterCasing = CharacterCasing.Upper
        Controls.Add(TxtCodeClient) : y += 32

        AjouterEtiquette("Produit", 12, y) : AjouterEtiquette("Postes", 230, y) : AjouterEtiquette("Jours", 320, y) : y += 18
        CboProduit.DropDownStyle = ComboBoxStyle.DropDownList
        CboProduit.Items.AddRange(New Object() {"SigLogix pour QGIS", "SigLogix pour ArcGIS Pro", "SigLogix pour ArcMap"})
        CboProduit.SelectedIndex = 0
        CboProduit.SetBounds(12, y, 205, 24) : Controls.Add(CboProduit)
        NumPostes.Minimum = 1 : NumPostes.Maximum = 50 : NumPostes.Value = 1
        NumPostes.SetBounds(230, y, 75, 24) : Controls.Add(NumPostes)
        NumJours.Minimum = 1 : NumJours.Maximum = 365 : NumJours.Value = 30
        NumJours.SetBounds(320, y, 88, 24) : Controls.Add(NumJours) : y += 30

        LblFin.SetBounds(12, y, 396, 18) : Controls.Add(LblFin) : y += 26

        ButCreer.Text = "Créer la licence d'essai"
        ButCreer.SetBounds(12, y, 396, 36) : Controls.Add(ButCreer) : y += 46

        AjouterEtiquette("Code d'activation (à saisir dans « À propos » de SigLogix)", y) : y += 18
        TxtCode.ReadOnly = True
        TxtCode.Font = New Drawing.Font("Consolas", 11.0F, Drawing.FontStyle.Bold)
        TxtCode.SetBounds(12, y, 300, 26) : Controls.Add(TxtCode)
        ButCopier.Text = "Copier" : ButCopier.Enabled = False
        ButCopier.SetBounds(320, y - 1, 88, 28) : Controls.Add(ButCopier) : y += 36

        LblEtat.SetBounds(12, y, 396, 40) : Controls.Add(LblEtat) : y += 44

        ButOublierCle.Text = "Changer la clé d'accès au serveur"
        ButOublierCle.SetBounds(12, y, 250, 18) : Controls.Add(ButOublierCle)

        AddHandler TxtEntreprise.TextChanged, AddressOf TxtEntreprise_TextChanged
        AddHandler TxtCodeClient.KeyPress, Sub(s, e) _codeClientModifie = True
        AddHandler NumJours.ValueChanged, Sub(s, e) MajDateFin()
        AddHandler ButCreer.Click, AddressOf ButCreer_Click
        AddHandler ButCopier.Click, Sub(s, e)
                                        If TxtCode.Text <> "" Then Clipboard.SetText(TxtCode.Text)
                                    End Sub
        AddHandler ButOublierCle.LinkClicked, AddressOf ButOublierCle_LinkClicked

        MajDateFin()
    End Sub

    Private Sub AjouterEtiquette(texte As String, y As Integer)
        AjouterEtiquette(texte, 12, y)
    End Sub

    Private Sub AjouterEtiquette(texte As String, x As Integer, y As Integer)
        Dim l As New Label() With {.Text = texte, .AutoSize = True}
        l.Location = New Drawing.Point(x, y)
        Controls.Add(l)
    End Sub

    Private Function DateFin() As Date
        ' Fin de journée locale du dernier jour d'essai, convertie en UTC pour le serveur.
        Return Date.Today.AddDays(CDbl(NumJours.Value)).AddHours(23).AddMinutes(59)
    End Function

    Private Sub MajDateFin()
        LblFin.Text = "Fin de l'essai : " & DateFin().ToString("d MMMM yyyy", New CultureInfo("fr-CA"))
    End Sub

    Private Sub TxtEntreprise_TextChanged(sender As Object, e As EventArgs)
        If _codeClientModifie Then Return
        TxtCodeClient.Text = PrefixeClient & NormaliserCode(TxtEntreprise.Text)
    End Sub

    ''' <summary>Majuscules sans accents, lettres et chiffres seulement, espaces → tiret.</summary>
    Private Shared Function NormaliserCode(s As String) As String
        Dim d = (If(s, "")).Normalize(NormalizationForm.FormD)
        Dim sb As New StringBuilder()
        For Each c As Char In d
            If CharUnicodeInfo.GetUnicodeCategory(c) = UnicodeCategory.NonSpacingMark Then Continue For
            If Char.IsLetterOrDigit(c) Then
                sb.Append(Char.ToUpperInvariant(c))
            ElseIf sb.Length > 0 AndAlso sb(sb.Length - 1) <> "-"c Then
                sb.Append("-"c)
            End If
        Next
        Return sb.ToString().Trim("-"c)
    End Function

    Private Function ProduitServeur() As String
        Select Case CboProduit.SelectedIndex
            Case 1 : Return "arcpro"
            Case 2 : Return "arcmap"
            Case Else : Return "qgis"
        End Select
    End Function

    Private Async Sub ButCreer_Click(sender As Object, e As EventArgs)
        Dim entreprise = TxtEntreprise.Text.Trim()
        Dim codeClient = TxtCodeClient.Text.Trim()
        If entreprise = "" Then
            MsgBox("Entrez le nom de l'entreprise.", MsgBoxStyle.Exclamation, Text) : TxtEntreprise.Focus() : Return
        End If
        If codeClient.Length <= PrefixeClient.Length Then
            MsgBox("Le code client est vide.", MsgBoxStyle.Exclamation, Text) : TxtCodeClient.Focus() : Return
        End If

        Dim cle = LireCle()
        If String.IsNullOrEmpty(cle) Then Return

        Dim produit = ProduitServeur()
        ButCreer.Enabled = False
        Cursor = Cursors.WaitCursor
        TxtCode.Text = "" : ButCopier.Enabled = False
        LblEtat.ForeColor = Drawing.SystemColors.ControlText
        LblEtat.Text = "Communication avec le serveur…"
        Try
            ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol Or SecurityProtocolType.Tls12
            Using http As New HttpClient() With {.Timeout = TimeSpan.FromSeconds(30)}
                http.DefaultRequestHeaders.Add("X-Licence-Key", cle)
                Dim js As New JavaScriptSerializer()

                ' 1) Ce code client a-t-il déjà une licence pour ce produit ? (provision la prolongerait)
                Dim urlStatut = UrlServeur & "/api/admin/licence/status?clientCode=" & Uri.EscapeDataString(codeClient) &
                                "&produit=" & produit
                Dim repStatut = Await http.GetAsync(urlStatut)
                If repStatut.StatusCode = HttpStatusCode.Unauthorized Then
                    OublierCle()
                    Throw New ApplicationException("Clé d'accès au serveur refusée. Elle a été oubliée : la saisir de nouveau.")
                End If
                Dim txtStatut = Await repStatut.Content.ReadAsStringAsync()
                If Not repStatut.IsSuccessStatusCode Then Throw New ApplicationException($"Serveur (statut) : HTTP {CInt(repStatut.StatusCode)} {txtStatut}")
                Dim statut = js.Deserialize(Of Dictionary(Of String, Object))(txtStatut)
                Dim etat = If(statut.ContainsKey("status"), CStr(statut("status")), "none")
                If etat <> "none" Then
                    Dim fin = If(statut("validUntil") Is Nothing, "?", FormatDate(CStr(statut("validUntil"))))
                    Dim msg = $"Le code client « {codeClient} » a déjà une licence {produit} (état : {etat}, fin : {fin})." & vbCrLf & vbCrLf &
                              "Continuer prolongera cette licence jusqu'à la nouvelle date de fin, avec le même code d'activation." & vbCrLf &
                              "Continuer ?"
                    If MsgBox(msg, MsgBoxStyle.YesNo Or MsgBoxStyle.Question, Text) <> MsgBoxResult.Yes Then
                        LblEtat.Text = "Annulé."
                        Return
                    End If
                End If

                ' 2) Création (ou prolongation) de la licence d'essai
                Dim corps As New Dictionary(Of String, Object) From {
                    {"clientCode", codeClient},
                    {"companyName", entreprise & " (essai)"},
                    {"produit", produit},
                    {"seats", CInt(NumPostes.Value)},
                    {"validUntil", DateFin().ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ssZ", CultureInfo.InvariantCulture)}
                }
                Dim contenu As New StringContent(js.Serialize(corps), Encoding.UTF8, "application/json")
                Dim rep = Await http.PostAsync(UrlServeur & "/api/admin/licence/provision", contenu)
                Dim txt = Await rep.Content.ReadAsStringAsync()
                If rep.StatusCode = HttpStatusCode.Unauthorized Then
                    OublierCle()
                    Throw New ApplicationException("Clé d'accès au serveur refusée. Elle a été oubliée : la saisir de nouveau.")
                End If
                If Not rep.IsSuccessStatusCode Then Throw New ApplicationException($"Serveur : HTTP {CInt(rep.StatusCode)} {txt}")

                Dim res = js.Deserialize(Of Dictionary(Of String, Object))(txt)
                TxtCode.Text = CStr(res("code"))
                ButCopier.Enabled = True
                LblEtat.ForeColor = Drawing.Color.DarkGreen
                LblEtat.Text = $"Licence d'essai {produit} pour « {entreprise} » : {res("seats")} poste(s), " &
                               $"valide jusqu'au {FormatDate(CStr(res("validUntil")))}."
            End Using
        Catch ex As Exception
            Dim msg = If(TypeOf ex Is HttpRequestException OrElse TypeOf ex Is TaskCanceledException,
                         "Serveur injoignable : " & ex.Message, ex.Message)
            LblEtat.ForeColor = Drawing.Color.Firebrick
            LblEtat.Text = msg
        Finally
            Cursor = Cursors.Default
            ButCreer.Enabled = True
        End Try
    End Sub

    Private Shared Function FormatDate(iso As String) As String
        Dim d As DateTime
        If DateTime.TryParse(iso, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind, d) Then
            Return d.ToLocalTime().ToString("d MMMM yyyy", New CultureInfo("fr-CA"))
        End If
        Return iso
    End Function

    ' ------------------------------------------------------------
    ' Clé d'accès au serveur (X-Licence-Key) : jamais dans le dépôt.
    ' Variable d'environnement, sinon fichier chiffré DPAPI propre au compte Windows.
    ' ------------------------------------------------------------
    Private Shared ReadOnly Property FichierCle As String
        Get
            Return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                                "GaLogix", "Gestionnaire_License", "provision.key")
        End Get
    End Property

    Private Function LireCle() As String
        Dim env = Environment.GetEnvironmentVariable(VarEnvCle)
        If Not String.IsNullOrWhiteSpace(env) Then Return env.Trim()

        Try
            If File.Exists(FichierCle) Then
                Dim brut = ProtectedData.Unprotect(File.ReadAllBytes(FichierCle), Nothing, DataProtectionScope.CurrentUser)
                Return Encoding.UTF8.GetString(brut)
            End If
        Catch
            ' fichier illisible : on redemande
        End Try

        Dim saisie = DemanderCle()
        If String.IsNullOrWhiteSpace(saisie) Then Return Nothing
        Try
            Directory.CreateDirectory(Path.GetDirectoryName(FichierCle))
            File.WriteAllBytes(FichierCle, ProtectedData.Protect(Encoding.UTF8.GetBytes(saisie.Trim()), Nothing, DataProtectionScope.CurrentUser))
        Catch
            ' pas grave : elle sera redemandée la prochaine fois
        End Try
        Return saisie.Trim()
    End Function

    Private Shared Sub OublierCle()
        Try
            If File.Exists(FichierCle) Then File.Delete(FichierCle)
        Catch
        End Try
    End Sub

    Private Sub ButOublierCle_LinkClicked(sender As Object, e As LinkLabelLinkClickedEventArgs)
        OublierCle()
        If Not String.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(VarEnvCle)) Then
            MsgBox($"La clé vient de la variable d'environnement {VarEnvCle} : la modifier là.", MsgBoxStyle.Information, Text)
            Return
        End If
        LireCle()
    End Sub

    Private Function DemanderCle() As String
        Using f As New Form()
            f.Text = "Clé d'accès au serveur de licences"
            f.FormBorderStyle = FormBorderStyle.FixedDialog
            f.StartPosition = FormStartPosition.CenterParent
            f.MaximizeBox = False : f.MinimizeBox = False
            f.ClientSize = New Drawing.Size(380, 120)
            Dim l As New Label() With {.Text = "Clé X-Licence-Key (celle du webhook Stripe).", .AutoSize = True}
            l.Location = New Drawing.Point(12, 12)
            Dim t As New TextBox() With {.UseSystemPasswordChar = True}
            t.SetBounds(12, 36, 356, 24)
            Dim ok As New Button() With {.Text = "OK", .DialogResult = DialogResult.OK}
            ok.SetBounds(212, 76, 75, 30)
            Dim annuler As New Button() With {.Text = "Annuler", .DialogResult = DialogResult.Cancel}
            annuler.SetBounds(293, 76, 75, 30)
            f.Controls.AddRange(New Control() {l, t, ok, annuler})
            f.AcceptButton = ok : f.CancelButton = annuler
            If f.ShowDialog(Me) = DialogResult.OK Then Return t.Text
            Return Nothing
        End Using
    End Function

End Class
