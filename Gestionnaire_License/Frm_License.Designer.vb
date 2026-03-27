<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Frm_License
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Frm_License))
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.RadSyncLogix = New System.Windows.Forms.RadioButton()
        Me.RadSigAGPro = New System.Windows.Forms.RadioButton()
        Me.RadSigAG = New System.Windows.Forms.RadioButton()
        Me.RadGarmin = New System.Windows.Forms.RadioButton()
        Me.ButGenere = New System.Windows.Forms.Button()
        Me.ButQuit = New System.Windows.Forms.Button()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.TxtIdClient = New System.Windows.Forms.MaskedTextBox()
        Me.TxtLicence = New System.Windows.Forms.MaskedTextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.ButLicCorpo = New System.Windows.Forms.Button()
        Me.GrpGarmin = New System.Windows.Forms.GroupBox()
        Me.LblClientGarmin = New System.Windows.Forms.Label()
        Me.TxtClientGarmin = New System.Windows.Forms.TextBox()
        Me.LblExpiry = New System.Windows.Forms.Label()
        Me.DtpExpiry = New System.Windows.Forms.DateTimePicker()
        Me.ChkPermanent = New System.Windows.Forms.CheckBox()
        Me.TxtLicenceGarmin = New System.Windows.Forms.TextBox()
        Me.LblLicenceGarmin = New System.Windows.Forms.Label()
        Me.GroupBox1.SuspendLayout()
        Me.GrpGarmin.SuspendLayout()
        Me.SuspendLayout()
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.RadGarmin)
        Me.GroupBox1.Controls.Add(Me.RadSyncLogix)
        Me.GroupBox1.Controls.Add(Me.RadSigAGPro)
        Me.GroupBox1.Controls.Add(Me.RadSigAG)
        Me.GroupBox1.Location = New System.Drawing.Point(12, 12)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(176, 140)
        Me.GroupBox1.TabIndex = 0
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Produit "
        '
        'RadSyncLogix
        '
        Me.RadSyncLogix.AutoSize = True
        Me.RadSyncLogix.Location = New System.Drawing.Point(17, 92)
        Me.RadSyncLogix.Name = "RadSyncLogix"
        Me.RadSyncLogix.Size = New System.Drawing.Size(127, 17)
        Me.RadSyncLogix.TabIndex = 2
        Me.RadSyncLogix.Text = "SyncLogix pour QGIS"
        Me.RadSyncLogix.UseVisualStyleBackColor = True
        '
        'RadSigAGPro
        '
        Me.RadSigAGPro.AutoSize = True
        Me.RadSigAGPro.Location = New System.Drawing.Point(17, 55)
        Me.RadSigAGPro.Name = "RadSigAGPro"
        Me.RadSigAGPro.Size = New System.Drawing.Size(148, 17)
        Me.RadSigAGPro.TabIndex = 1
        Me.RadSigAGPro.Text = "SIGLogix pour ArcGIS Pro"
        Me.RadSigAGPro.UseVisualStyleBackColor = True
        '
        'RadGarmin
        '
        Me.RadGarmin.AutoSize = True
        Me.RadGarmin.Location = New System.Drawing.Point(17, 116)
        Me.RadGarmin.Name = "RadGarmin"
        Me.RadGarmin.Size = New System.Drawing.Size(131, 17)
        Me.RadGarmin.TabIndex = 3
        Me.RadGarmin.Text = "Licence Garmin (mapg)"
        Me.RadGarmin.UseVisualStyleBackColor = True
        '
        'RadSigAG
        '
        Me.RadSigAG.AutoSize = True
        Me.RadSigAG.Checked = True
        Me.RadSigAG.Location = New System.Drawing.Point(17, 17)
        Me.RadSigAG.Name = "RadSigAG"
        Me.RadSigAG.Size = New System.Drawing.Size(129, 17)
        Me.RadSigAG.TabIndex = 0
        Me.RadSigAG.TabStop = True
        Me.RadSigAG.Text = "SIGLogix pour ArcGIS"
        Me.RadSigAG.UseVisualStyleBackColor = True
        '
        'ButGenere
        '
        Me.ButGenere.Image = Global.Gestionnaire_License.My.Resources.Resources.Refresh
        Me.ButGenere.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ButGenere.Location = New System.Drawing.Point(22, 176)
        Me.ButGenere.Name = "ButGenere"
        Me.ButGenere.Size = New System.Drawing.Size(166, 49)
        Me.ButGenere.TabIndex = 1
        Me.ButGenere.Text = "Générer"
        Me.ButGenere.UseVisualStyleBackColor = True
        '
        'ButQuit
        '
        Me.ButQuit.Image = Global.Gestionnaire_License.My.Resources.Resources.xit
        Me.ButQuit.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ButQuit.Location = New System.Drawing.Point(211, 176)
        Me.ButQuit.Name = "ButQuit"
        Me.ButQuit.Size = New System.Drawing.Size(166, 49)
        Me.ButQuit.TabIndex = 2
        Me.ButQuit.Text = "Quitter"
        Me.ButQuit.UseVisualStyleBackColor = True
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(208, 9)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(45, 13)
        Me.Label1.TabIndex = 3
        Me.Label1.Text = "Id Client"
        '
        'TxtIdClient
        '
        Me.TxtIdClient.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtIdClient.Location = New System.Drawing.Point(194, 25)
        Me.TxtIdClient.Mask = "AAAA-AAAAA-AAAA"
        Me.TxtIdClient.Name = "TxtIdClient"
        Me.TxtIdClient.Size = New System.Drawing.Size(170, 26)
        Me.TxtIdClient.TabIndex = 37
        Me.TxtIdClient.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'TxtLicence
        '
        Me.TxtLicence.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtLicence.Location = New System.Drawing.Point(194, 74)
        Me.TxtLicence.Mask = "AAAA-AAAA-AAAAA"
        Me.TxtLicence.Name = "TxtLicence"
        Me.TxtLicence.Size = New System.Drawing.Size(170, 26)
        Me.TxtLicence.TabIndex = 39
        Me.TxtLicence.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(208, 58)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 13)
        Me.Label2.TabIndex = 38
        Me.Label2.Text = "Numéro de licence"
        '
        'ButLicCorpo
        '
        Me.ButLicCorpo.Image = Global.Gestionnaire_License.My.Resources.Resources.Refresh
        Me.ButLicCorpo.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.ButLicCorpo.Location = New System.Drawing.Point(22, 231)
        Me.ButLicCorpo.Name = "ButLicCorpo"
        Me.ButLicCorpo.Size = New System.Drawing.Size(355, 34)
        Me.ButLicCorpo.TabIndex = 40
        Me.ButLicCorpo.Text = "Licence corporative"
        Me.ButLicCorpo.UseVisualStyleBackColor = True
        '
        'GrpGarmin
        '
        Me.GrpGarmin.Controls.Add(Me.LblLicenceGarmin)
        Me.GrpGarmin.Controls.Add(Me.TxtLicenceGarmin)
        Me.GrpGarmin.Controls.Add(Me.ChkPermanent)
        Me.GrpGarmin.Controls.Add(Me.DtpExpiry)
        Me.GrpGarmin.Controls.Add(Me.LblExpiry)
        Me.GrpGarmin.Controls.Add(Me.TxtClientGarmin)
        Me.GrpGarmin.Controls.Add(Me.LblClientGarmin)
        Me.GrpGarmin.Location = New System.Drawing.Point(12, 280)
        Me.GrpGarmin.Name = "GrpGarmin"
        Me.GrpGarmin.Size = New System.Drawing.Size(365, 175)
        Me.GrpGarmin.TabIndex = 41
        Me.GrpGarmin.TabStop = False
        Me.GrpGarmin.Text = "Licence Garmin (mapg_secure)"
        Me.GrpGarmin.Visible = False
        '
        'LblClientGarmin
        '
        Me.LblClientGarmin.AutoSize = True
        Me.LblClientGarmin.Location = New System.Drawing.Point(10, 25)
        Me.LblClientGarmin.Name = "LblClientGarmin"
        Me.LblClientGarmin.Size = New System.Drawing.Size(66, 13)
        Me.LblClientGarmin.TabIndex = 0
        Me.LblClientGarmin.Text = "Nom du client"
        '
        'TxtClientGarmin
        '
        Me.TxtClientGarmin.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtClientGarmin.Location = New System.Drawing.Point(13, 41)
        Me.TxtClientGarmin.Name = "TxtClientGarmin"
        Me.TxtClientGarmin.Size = New System.Drawing.Size(340, 24)
        Me.TxtClientGarmin.TabIndex = 1
        '
        'LblExpiry
        '
        Me.LblExpiry.AutoSize = True
        Me.LblExpiry.Location = New System.Drawing.Point(10, 72)
        Me.LblExpiry.Name = "LblExpiry"
        Me.LblExpiry.Size = New System.Drawing.Size(82, 13)
        Me.LblExpiry.TabIndex = 2
        Me.LblExpiry.Text = "Date d'expiration"
        '
        'DtpExpiry
        '
        Me.DtpExpiry.Format = System.Windows.Forms.DateTimePickerFormat.Short
        Me.DtpExpiry.Location = New System.Drawing.Point(13, 88)
        Me.DtpExpiry.Name = "DtpExpiry"
        Me.DtpExpiry.Size = New System.Drawing.Size(150, 20)
        Me.DtpExpiry.TabIndex = 3
        '
        'ChkPermanent
        '
        Me.ChkPermanent.AutoSize = True
        Me.ChkPermanent.Checked = True
        Me.ChkPermanent.CheckState = System.Windows.Forms.CheckState.Checked
        Me.ChkPermanent.Location = New System.Drawing.Point(175, 90)
        Me.ChkPermanent.Name = "ChkPermanent"
        Me.ChkPermanent.Size = New System.Drawing.Size(119, 17)
        Me.ChkPermanent.TabIndex = 4
        Me.ChkPermanent.Text = "Licence permanente"
        Me.ChkPermanent.UseVisualStyleBackColor = True
        '
        'TxtLicenceGarmin
        '
        Me.TxtLicenceGarmin.BackColor = System.Drawing.SystemColors.Info
        Me.TxtLicenceGarmin.Font = New System.Drawing.Font("Consolas", 14.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TxtLicenceGarmin.Location = New System.Drawing.Point(13, 120)
        Me.TxtLicenceGarmin.Name = "TxtLicenceGarmin"
        Me.TxtLicenceGarmin.ReadOnly = True
        Me.TxtLicenceGarmin.Size = New System.Drawing.Size(272, 29)
        Me.TxtLicenceGarmin.TabIndex = 5
        Me.TxtLicenceGarmin.TextAlign = System.Windows.Forms.HorizontalAlignment.Center
        '
        'LblLicenceGarmin
        '
        Me.LblLicenceGarmin.AutoSize = True
        Me.LblLicenceGarmin.Location = New System.Drawing.Point(290, 128)
        Me.LblLicenceGarmin.Name = "LblLicenceGarmin"
        Me.LblLicenceGarmin.Size = New System.Drawing.Size(60, 13)
        Me.LblLicenceGarmin.TabIndex = 6
        Me.LblLicenceGarmin.Text = "Clé Garmin"
        '
        'Frm_License
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(389, 470)
        Me.Controls.Add(Me.GrpGarmin)
        Me.Controls.Add(Me.ButLicCorpo)
        Me.Controls.Add(Me.TxtLicence)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.TxtIdClient)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.ButQuit)
        Me.Controls.Add(Me.ButGenere)
        Me.Controls.Add(Me.GroupBox1)
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximizeBox = False
        Me.MinimizeBox = False
        Me.Name = "Frm_License"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Licence GaLogix"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.GrpGarmin.ResumeLayout(False)
        Me.GrpGarmin.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents GroupBox1 As GroupBox
    Friend WithEvents RadSigAG As RadioButton
    Friend WithEvents RadSigAGPro As RadioButton
    Friend WithEvents ButGenere As Button
    Friend WithEvents ButQuit As Button
    Friend WithEvents Label1 As Label
    Friend WithEvents TxtIdClient As MaskedTextBox
    Friend WithEvents TxtLicence As MaskedTextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents RadSyncLogix As RadioButton
    Friend WithEvents RadGarmin As RadioButton
    Friend WithEvents ButLicCorpo As Button
    Friend WithEvents GrpGarmin As GroupBox
    Friend WithEvents LblClientGarmin As Label
    Friend WithEvents TxtClientGarmin As TextBox
    Friend WithEvents LblExpiry As Label
    Friend WithEvents DtpExpiry As DateTimePicker
    Friend WithEvents ChkPermanent As CheckBox
    Friend WithEvents TxtLicenceGarmin As TextBox
    Friend WithEvents LblLicenceGarmin As Label
End Class
