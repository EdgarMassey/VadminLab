<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class ProduktProvRegisterF
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Me.Huvud = New System.Windows.Forms.Button()
        Me.Ver = New System.Windows.Forms.GroupBox()
        Me.Gnamn = New System.Windows.Forms.Label()
        Me.KlientIdl = New System.Windows.Forms.Label()
        Me.odbcsource = New System.Windows.Forms.Label()
        Me.databas = New System.Windows.Forms.Label()
        Me.datum = New System.Windows.Forms.Label()
        Me.Versionl = New System.Windows.Forms.Label()
        Me.AvslutaK = New System.Windows.Forms.Button()
        Me.DataGridView1 = New System.Windows.Forms.DataGridView()
        Me.Dokumentl = New System.Windows.Forms.Label()
        Me.HistorikL = New System.Windows.Forms.Label()
        Me.HistorikTB = New System.Windows.Forms.TextBox()
        Me.ProvkroppL = New System.Windows.Forms.Label()
        Me.ProvkroppTB = New System.Windows.Forms.TextBox()
        Me.AnnanInfoTB = New System.Windows.Forms.TextBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.MinvärdeTB = New System.Windows.Forms.TextBox()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.MaxvärdeTB = New System.Windows.Forms.TextBox()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.EnhetTB = New System.Windows.Forms.TextBox()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.MetodTB = New System.Windows.Forms.TextBox()
        Me.TestnamnCB = New System.Windows.Forms.ComboBox()
        Me.Label26 = New System.Windows.Forms.Label()
        Me.ProdSpecInfoTB = New System.Windows.Forms.TextBox()
        Me.ProdSpecL = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.ProduktIDL = New System.Windows.Forms.Label()
        Me.DataGridView2 = New System.Windows.Forms.DataGridView()
        Me.NyttProvB = New System.Windows.Forms.Button()
        Me.DataGridView3 = New System.Windows.Forms.DataGridView()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ProvIDTB = New System.Windows.Forms.TextBox()
        Me.Label20 = New System.Windows.Forms.Label()
        Me.SenastUppdateringTB = New System.Windows.Forms.TextBox()
        Me.Label19 = New System.Windows.Forms.Label()
        Me.ProvstatusCB = New System.Windows.Forms.ComboBox()
        Me.AnsvarigCB = New System.Windows.Forms.ComboBox()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.BatchnrTB = New System.Windows.Forms.TextBox()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.DatumTB = New System.Windows.Forms.TextBox()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.Label14 = New System.Windows.Forms.Label()
        Me.DokumentTB = New System.Windows.Forms.TextBox()
        Me.ProduktIDTB = New System.Windows.Forms.TextBox()
        Me.InfogaB = New System.Windows.Forms.Button()
        Me.ProdIDTB = New System.Windows.Forms.TextBox()
        Me.MenuStrip1 = New System.Windows.Forms.MenuStrip()
        Me.VardeTB = New System.Windows.Forms.TextBox()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.SparaTestB = New System.Windows.Forms.Button()
        Me.AnalystypL = New System.Windows.Forms.Label()
        Me.Ver.SuspendLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Huvud
        '
        Me.Huvud.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Huvud.ForeColor = System.Drawing.Color.Maroon
        Me.Huvud.Location = New System.Drawing.Point(104, 22)
        Me.Huvud.Name = "Huvud"
        Me.Huvud.Size = New System.Drawing.Size(782, 33)
        Me.Huvud.TabIndex = 278
        Me.Huvud.Text = "ProduktProvRegister"
        Me.Huvud.UseVisualStyleBackColor = True
        '
        'Ver
        '
        Me.Ver.Controls.Add(Me.Gnamn)
        Me.Ver.Controls.Add(Me.KlientIdl)
        Me.Ver.Controls.Add(Me.odbcsource)
        Me.Ver.Controls.Add(Me.databas)
        Me.Ver.Controls.Add(Me.datum)
        Me.Ver.Controls.Add(Me.Versionl)
        Me.Ver.ForeColor = System.Drawing.Color.Gray
        Me.Ver.Location = New System.Drawing.Point(3, 676)
        Me.Ver.Name = "Ver"
        Me.Ver.Size = New System.Drawing.Size(197, 73)
        Me.Ver.TabIndex = 323
        Me.Ver.TabStop = False
        Me.Ver.Text = "Version"
        '
        'Gnamn
        '
        Me.Gnamn.Location = New System.Drawing.Point(9, 57)
        Me.Gnamn.Name = "Gnamn"
        Me.Gnamn.Size = New System.Drawing.Size(182, 13)
        Me.Gnamn.TabIndex = 17
        Me.Gnamn.Text = "Företagsnamn"
        Me.Gnamn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'KlientIdl
        '
        Me.KlientIdl.Location = New System.Drawing.Point(6, 13)
        Me.KlientIdl.Name = "KlientIdl"
        Me.KlientIdl.Size = New System.Drawing.Size(185, 13)
        Me.KlientIdl.TabIndex = 4
        Me.KlientIdl.Text = "Klientid"
        Me.KlientIdl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'odbcsource
        '
        Me.odbcsource.Location = New System.Drawing.Point(6, 42)
        Me.odbcsource.Name = "odbcsource"
        Me.odbcsource.Size = New System.Drawing.Size(185, 13)
        Me.odbcsource.TabIndex = 3
        Me.odbcsource.Text = "Odbcsource"
        Me.odbcsource.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'databas
        '
        Me.databas.Location = New System.Drawing.Point(12, 26)
        Me.databas.Name = "databas"
        Me.databas.Size = New System.Drawing.Size(185, 13)
        Me.databas.TabIndex = 2
        Me.databas.Text = "Databas"
        Me.databas.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'datum
        '
        Me.datum.AutoSize = True
        Me.datum.Location = New System.Drawing.Point(120, 0)
        Me.datum.Name = "datum"
        Me.datum.Size = New System.Drawing.Size(38, 13)
        Me.datum.TabIndex = 1
        Me.datum.Text = "Datum"
        '
        'Versionl
        '
        Me.Versionl.AutoSize = True
        Me.Versionl.Location = New System.Drawing.Point(22, 16)
        Me.Versionl.Name = "Versionl"
        Me.Versionl.Size = New System.Drawing.Size(0, 13)
        Me.Versionl.TabIndex = 0
        '
        'AvslutaK
        '
        Me.AvslutaK.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AvslutaK.ForeColor = System.Drawing.Color.Maroon
        Me.AvslutaK.Location = New System.Drawing.Point(868, 718)
        Me.AvslutaK.Name = "AvslutaK"
        Me.AvslutaK.Size = New System.Drawing.Size(98, 25)
        Me.AvslutaK.TabIndex = 324
        Me.AvslutaK.Text = "Avsluta"
        Me.AvslutaK.UseVisualStyleBackColor = True
        '
        'DataGridView1
        '
        Me.DataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView1.Location = New System.Drawing.Point(12, 430)
        Me.DataGridView1.Name = "DataGridView1"
        Me.DataGridView1.RowHeadersWidth = 51
        Me.DataGridView1.Size = New System.Drawing.Size(690, 240)
        Me.DataGridView1.TabIndex = 325
        '
        'Dokumentl
        '
        Me.Dokumentl.AutoSize = True
        Me.Dokumentl.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Dokumentl.Location = New System.Drawing.Point(386, 61)
        Me.Dokumentl.Name = "Dokumentl"
        Me.Dokumentl.Size = New System.Drawing.Size(64, 15)
        Me.Dokumentl.TabIndex = 521
        Me.Dokumentl.Text = "Produkt ID"
        '
        'HistorikL
        '
        Me.HistorikL.AutoSize = True
        Me.HistorikL.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HistorikL.Location = New System.Drawing.Point(402, 284)
        Me.HistorikL.Name = "HistorikL"
        Me.HistorikL.Size = New System.Drawing.Size(48, 15)
        Me.HistorikL.TabIndex = 519
        Me.HistorikL.Text = "Historik"
        '
        'HistorikTB
        '
        Me.HistorikTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.HistorikTB.Location = New System.Drawing.Point(456, 284)
        Me.HistorikTB.Name = "HistorikTB"
        Me.HistorikTB.Size = New System.Drawing.Size(203, 22)
        Me.HistorikTB.TabIndex = 518
        '
        'ProvkroppL
        '
        Me.ProvkroppL.AutoSize = True
        Me.ProvkroppL.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProvkroppL.Location = New System.Drawing.Point(388, 259)
        Me.ProvkroppL.Name = "ProvkroppL"
        Me.ProvkroppL.Size = New System.Drawing.Size(62, 15)
        Me.ProvkroppL.TabIndex = 517
        Me.ProvkroppL.Text = "Provkropp"
        '
        'ProvkroppTB
        '
        Me.ProvkroppTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProvkroppTB.Location = New System.Drawing.Point(456, 259)
        Me.ProvkroppTB.Name = "ProvkroppTB"
        Me.ProvkroppTB.Size = New System.Drawing.Size(92, 22)
        Me.ProvkroppTB.TabIndex = 516
        '
        'AnnanInfoTB
        '
        Me.AnnanInfoTB.Location = New System.Drawing.Point(456, 312)
        Me.AnnanInfoTB.Multiline = True
        Me.AnnanInfoTB.Name = "AnnanInfoTB"
        Me.AnnanInfoTB.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.AnnanInfoTB.Size = New System.Drawing.Size(217, 42)
        Me.AnnanInfoTB.TabIndex = 515
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(398, 312)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(54, 15)
        Me.Label5.TabIndex = 514
        Me.Label5.Text = "STD info"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(394, 229)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(58, 15)
        Me.Label3.TabIndex = 513
        Me.Label3.Text = "Minvärde"
        '
        'MinvärdeTB
        '
        Me.MinvärdeTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MinvärdeTB.Location = New System.Drawing.Point(456, 230)
        Me.MinvärdeTB.Name = "MinvärdeTB"
        Me.MinvärdeTB.Size = New System.Drawing.Size(92, 22)
        Me.MinvärdeTB.TabIndex = 512
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(389, 202)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(61, 15)
        Me.Label4.TabIndex = 511
        Me.Label4.Text = "Maxvärde"
        '
        'MaxvärdeTB
        '
        Me.MaxvärdeTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MaxvärdeTB.Location = New System.Drawing.Point(456, 202)
        Me.MaxvärdeTB.Name = "MaxvärdeTB"
        Me.MaxvärdeTB.Size = New System.Drawing.Size(92, 22)
        Me.MaxvärdeTB.TabIndex = 510
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(405, 176)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(45, 17)
        Me.Label2.TabIndex = 509
        Me.Label2.Text = "Enhet"
        '
        'EnhetTB
        '
        Me.EnhetTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.EnhetTB.Location = New System.Drawing.Point(456, 176)
        Me.EnhetTB.Name = "EnhetTB"
        Me.EnhetTB.Size = New System.Drawing.Size(92, 22)
        Me.EnhetTB.TabIndex = 508
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(407, 118)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(47, 17)
        Me.Label1.TabIndex = 507
        Me.Label1.Text = "Metod"
        '
        'MetodTB
        '
        Me.MetodTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.MetodTB.Location = New System.Drawing.Point(456, 118)
        Me.MetodTB.Name = "MetodTB"
        Me.MetodTB.Size = New System.Drawing.Size(155, 22)
        Me.MetodTB.TabIndex = 506
        '
        'TestnamnCB
        '
        Me.TestnamnCB.FormattingEnabled = True
        Me.TestnamnCB.Location = New System.Drawing.Point(456, 91)
        Me.TestnamnCB.Name = "TestnamnCB"
        Me.TestnamnCB.Size = New System.Drawing.Size(176, 21)
        Me.TestnamnCB.TabIndex = 505
        '
        'Label26
        '
        Me.Label26.AutoSize = True
        Me.Label26.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label26.Location = New System.Drawing.Point(386, 91)
        Me.Label26.Name = "Label26"
        Me.Label26.Size = New System.Drawing.Size(64, 15)
        Me.Label26.TabIndex = 504
        Me.Label26.Text = "TestNamn"
        '
        'ProdSpecInfoTB
        '
        Me.ProdSpecInfoTB.Location = New System.Drawing.Point(456, 360)
        Me.ProdSpecInfoTB.Multiline = True
        Me.ProdSpecInfoTB.Name = "ProdSpecInfoTB"
        Me.ProdSpecInfoTB.ScrollBars = System.Windows.Forms.ScrollBars.Vertical
        Me.ProdSpecInfoTB.Size = New System.Drawing.Size(217, 40)
        Me.ProdSpecInfoTB.TabIndex = 524
        '
        'ProdSpecL
        '
        Me.ProdSpecL.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProdSpecL.Location = New System.Drawing.Point(377, 360)
        Me.ProdSpecL.Name = "ProdSpecL"
        Me.ProdSpecL.Size = New System.Drawing.Size(73, 40)
        Me.ProdSpecL.TabIndex = 523
        Me.ProdSpecL.Text = "Produkt specifik info"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 10.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(815, 585)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(102, 17)
        Me.Label6.TabIndex = 527
        Me.Label6.Text = "Aktuell produkt"
        '
        'ProduktIDL
        '
        Me.ProduktIDL.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.ProduktIDL.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProduktIDL.Location = New System.Drawing.Point(787, 603)
        Me.ProduktIDL.Name = "ProduktIDL"
        Me.ProduktIDL.Size = New System.Drawing.Size(172, 21)
        Me.ProduktIDL.TabIndex = 526
        Me.ProduktIDL.Text = "Välj produkt"
        Me.ProduktIDL.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'DataGridView2
        '
        Me.DataGridView2.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView2.Location = New System.Drawing.Point(769, 473)
        Me.DataGridView2.Name = "DataGridView2"
        Me.DataGridView2.ReadOnly = True
        Me.DataGridView2.RowHeadersWidth = 51
        Me.DataGridView2.Size = New System.Drawing.Size(183, 107)
        Me.DataGridView2.TabIndex = 525
        '
        'NyttProvB
        '
        Me.NyttProvB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.NyttProvB.ForeColor = System.Drawing.Color.Maroon
        Me.NyttProvB.Location = New System.Drawing.Point(769, 442)
        Me.NyttProvB.Name = "NyttProvB"
        Me.NyttProvB.Size = New System.Drawing.Size(183, 25)
        Me.NyttProvB.TabIndex = 528
        Me.NyttProvB.Text = "Lägg upp ny analys"
        Me.NyttProvB.UseVisualStyleBackColor = True
        '
        'DataGridView3
        '
        Me.DataGridView3.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.DataGridView3.Location = New System.Drawing.Point(776, 81)
        Me.DataGridView3.Name = "DataGridView3"
        Me.DataGridView3.ReadOnly = True
        Me.DataGridView3.RowHeadersWidth = 51
        Me.DataGridView3.Size = New System.Drawing.Size(183, 170)
        Me.DataGridView3.TabIndex = 529
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(809, 58)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(117, 18)
        Me.Label8.TabIndex = 530
        Me.Label8.Text = "Ingående tester"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(79, 74)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(58, 16)
        Me.Label9.TabIndex = 532
        Me.Label9.Text = "Prov ID"
        '
        'ProvIDTB
        '
        Me.ProvIDTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProvIDTB.Location = New System.Drawing.Point(139, 71)
        Me.ProvIDTB.Name = "ProvIDTB"
        Me.ProvIDTB.Size = New System.Drawing.Size(155, 22)
        Me.ProvIDTB.TabIndex = 531
        '
        'Label20
        '
        Me.Label20.AutoSize = True
        Me.Label20.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label20.Location = New System.Drawing.Point(7, 227)
        Me.Label20.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label20.Name = "Label20"
        Me.Label20.Size = New System.Drawing.Size(130, 15)
        Me.Label20.TabIndex = 556
        Me.Label20.Text = "SenastUppdatering"
        '
        'SenastUppdateringTB
        '
        Me.SenastUppdateringTB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SenastUppdateringTB.Location = New System.Drawing.Point(142, 224)
        Me.SenastUppdateringTB.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.SenastUppdateringTB.Name = "SenastUppdateringTB"
        Me.SenastUppdateringTB.Size = New System.Drawing.Size(95, 22)
        Me.SenastUppdateringTB.TabIndex = 555
        '
        'Label19
        '
        Me.Label19.AutoSize = True
        Me.Label19.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label19.Location = New System.Drawing.Point(62, 256)
        Me.Label19.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label19.Name = "Label19"
        Me.Label19.Size = New System.Drawing.Size(75, 15)
        Me.Label19.TabIndex = 554
        Me.Label19.Text = "ProvStatus"
        '
        'ProvstatusCB
        '
        Me.ProvstatusCB.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProvstatusCB.FormattingEnabled = True
        Me.ProvstatusCB.Items.AddRange(New Object() {"Pågående", "Godkänd", "Underkänd", "Omarbetas"})
        Me.ProvstatusCB.Location = New System.Drawing.Point(142, 256)
        Me.ProvstatusCB.Margin = New System.Windows.Forms.Padding(2)
        Me.ProvstatusCB.Name = "ProvstatusCB"
        Me.ProvstatusCB.Size = New System.Drawing.Size(95, 26)
        Me.ProvstatusCB.TabIndex = 553
        '
        'AnsvarigCB
        '
        Me.AnsvarigCB.Font = New System.Drawing.Font("Microsoft Sans Serif", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AnsvarigCB.FormattingEnabled = True
        Me.AnsvarigCB.Items.AddRange(New Object() {"Jonny", "Edgar"})
        Me.AnsvarigCB.Location = New System.Drawing.Point(139, 190)
        Me.AnsvarigCB.Margin = New System.Windows.Forms.Padding(2)
        Me.AnsvarigCB.Name = "AnsvarigCB"
        Me.AnsvarigCB.Size = New System.Drawing.Size(95, 26)
        Me.AnsvarigCB.TabIndex = 552
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(73, 192)
        Me.Label10.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(61, 15)
        Me.Label10.TabIndex = 550
        Me.Label10.Text = "Ansvarig"
        '
        'BatchnrTB
        '
        Me.BatchnrTB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BatchnrTB.Location = New System.Drawing.Point(139, 162)
        Me.BatchnrTB.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.BatchnrTB.Name = "BatchnrTB"
        Me.BatchnrTB.Size = New System.Drawing.Size(92, 21)
        Me.BatchnrTB.TabIndex = 549
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label11.Location = New System.Drawing.Point(77, 165)
        Me.Label11.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(56, 15)
        Me.Label11.TabIndex = 548
        Me.Label11.Text = "Batchnr"
        '
        'DatumTB
        '
        Me.DatumTB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DatumTB.Location = New System.Drawing.Point(139, 101)
        Me.DatumTB.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.DatumTB.Name = "DatumTB"
        Me.DatumTB.Size = New System.Drawing.Size(115, 21)
        Me.DatumTB.TabIndex = 547
        '
        'Label12
        '
        Me.Label12.AutoSize = True
        Me.Label12.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label12.Location = New System.Drawing.Point(82, 101)
        Me.Label12.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(49, 15)
        Me.Label12.TabIndex = 546
        Me.Label12.Text = "Datum"
        '
        'Label13
        '
        Me.Label13.AutoSize = True
        Me.Label13.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label13.Location = New System.Drawing.Point(73, 135)
        Me.Label13.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(60, 15)
        Me.Label13.TabIndex = 545
        Me.Label13.Text = "Produkt "
        '
        'Label14
        '
        Me.Label14.AutoSize = True
        Me.Label14.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label14.Location = New System.Drawing.Point(386, 146)
        Me.Label14.Name = "Label14"
        Me.Label14.Size = New System.Drawing.Size(64, 15)
        Me.Label14.TabIndex = 558
        Me.Label14.Text = "Dokument"
        '
        'DokumentTB
        '
        Me.DokumentTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DokumentTB.Location = New System.Drawing.Point(456, 146)
        Me.DokumentTB.Name = "DokumentTB"
        Me.DokumentTB.Size = New System.Drawing.Size(176, 22)
        Me.DokumentTB.TabIndex = 557
        '
        'ProduktIDTB
        '
        Me.ProduktIDTB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProduktIDTB.Location = New System.Drawing.Point(139, 132)
        Me.ProduktIDTB.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.ProduktIDTB.Name = "ProduktIDTB"
        Me.ProduktIDTB.Size = New System.Drawing.Size(115, 21)
        Me.ProduktIDTB.TabIndex = 559
        '
        'InfogaB
        '
        Me.InfogaB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.InfogaB.ForeColor = System.Drawing.Color.Maroon
        Me.InfogaB.Location = New System.Drawing.Point(27, 388)
        Me.InfogaB.Name = "InfogaB"
        Me.InfogaB.Size = New System.Drawing.Size(134, 25)
        Me.InfogaB.TabIndex = 560
        Me.InfogaB.Text = "Infoga/Redigera"
        Me.InfogaB.UseVisualStyleBackColor = True
        '
        'ProdIDTB
        '
        Me.ProdIDTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ProdIDTB.Location = New System.Drawing.Point(456, 63)
        Me.ProdIDTB.Name = "ProdIDTB"
        Me.ProdIDTB.Size = New System.Drawing.Size(92, 22)
        Me.ProdIDTB.TabIndex = 561
        '
        'MenuStrip1
        '
        Me.MenuStrip1.Location = New System.Drawing.Point(0, 0)
        Me.MenuStrip1.Name = "MenuStrip1"
        Me.MenuStrip1.Size = New System.Drawing.Size(993, 24)
        Me.MenuStrip1.TabIndex = 562
        Me.MenuStrip1.Text = "MenuStrip1"
        '
        'VardeTB
        '
        Me.VardeTB.BackColor = System.Drawing.SystemColors.Info
        Me.VardeTB.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VardeTB.Location = New System.Drawing.Point(610, 206)
        Me.VardeTB.Name = "VardeTB"
        Me.VardeTB.Size = New System.Drawing.Size(92, 22)
        Me.VardeTB.TabIndex = 563
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.SystemColors.Info
        Me.Label7.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(585, 181)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(168, 22)
        Me.Label7.TabIndex = 564
        Me.Label7.Text = "Uppmät resultvärde"
        '
        'SparaTestB
        '
        Me.SparaTestB.BackColor = System.Drawing.SystemColors.Info
        Me.SparaTestB.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SparaTestB.ForeColor = System.Drawing.Color.Maroon
        Me.SparaTestB.Location = New System.Drawing.Point(570, 230)
        Me.SparaTestB.Name = "SparaTestB"
        Me.SparaTestB.Size = New System.Drawing.Size(183, 25)
        Me.SparaTestB.TabIndex = 565
        Me.SparaTestB.Text = "Spara testvärde"
        Me.SparaTestB.UseVisualStyleBackColor = False
        '
        'AnalystypL
        '
        Me.AnalystypL.AutoSize = True
        Me.AnalystypL.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AnalystypL.Location = New System.Drawing.Point(301, 75)
        Me.AnalystypL.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.AnalystypL.Name = "AnalystypL"
        Me.AnalystypL.Size = New System.Drawing.Size(0, 15)
        Me.AnalystypL.TabIndex = 566
        '
        'ProduktProvRegisterF
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(993, 762)
        Me.Controls.Add(Me.AnalystypL)
        Me.Controls.Add(Me.SparaTestB)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.VardeTB)
        Me.Controls.Add(Me.ProdIDTB)
        Me.Controls.Add(Me.InfogaB)
        Me.Controls.Add(Me.ProduktIDTB)
        Me.Controls.Add(Me.Label14)
        Me.Controls.Add(Me.DokumentTB)
        Me.Controls.Add(Me.Label20)
        Me.Controls.Add(Me.SenastUppdateringTB)
        Me.Controls.Add(Me.Label19)
        Me.Controls.Add(Me.ProvstatusCB)
        Me.Controls.Add(Me.AnsvarigCB)
        Me.Controls.Add(Me.Label10)
        Me.Controls.Add(Me.BatchnrTB)
        Me.Controls.Add(Me.Label11)
        Me.Controls.Add(Me.DatumTB)
        Me.Controls.Add(Me.Label12)
        Me.Controls.Add(Me.Label13)
        Me.Controls.Add(Me.Label9)
        Me.Controls.Add(Me.ProvIDTB)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.DataGridView3)
        Me.Controls.Add(Me.NyttProvB)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.ProduktIDL)
        Me.Controls.Add(Me.DataGridView2)
        Me.Controls.Add(Me.ProdSpecInfoTB)
        Me.Controls.Add(Me.ProdSpecL)
        Me.Controls.Add(Me.Dokumentl)
        Me.Controls.Add(Me.HistorikL)
        Me.Controls.Add(Me.HistorikTB)
        Me.Controls.Add(Me.ProvkroppL)
        Me.Controls.Add(Me.ProvkroppTB)
        Me.Controls.Add(Me.AnnanInfoTB)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.MinvärdeTB)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.MaxvärdeTB)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.EnhetTB)
        Me.Controls.Add(Me.Label1)
        Me.Controls.Add(Me.MetodTB)
        Me.Controls.Add(Me.TestnamnCB)
        Me.Controls.Add(Me.Label26)
        Me.Controls.Add(Me.DataGridView1)
        Me.Controls.Add(Me.AvslutaK)
        Me.Controls.Add(Me.Ver)
        Me.Controls.Add(Me.Huvud)
        Me.Controls.Add(Me.MenuStrip1)
        Me.MainMenuStrip = Me.MenuStrip1
        Me.Name = "ProduktProvRegisterF"
        Me.Text = "Produkt Prov Register"
        Me.Ver.ResumeLayout(False)
        Me.Ver.PerformLayout()
        CType(Me.DataGridView1, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.DataGridView3, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Huvud As Button
    Friend WithEvents Ver As GroupBox
    Friend WithEvents Gnamn As Label
    Friend WithEvents KlientIdl As Label
    Friend WithEvents odbcsource As Label
    Friend WithEvents databas As Label
    Friend WithEvents datum As Label
    Friend WithEvents Versionl As Label
    Friend WithEvents AvslutaK As Button
    Friend WithEvents DataGridView1 As DataGridView
    Friend WithEvents Dokumentl As Label
    Friend WithEvents HistorikL As Label
    Friend WithEvents HistorikTB As TextBox
    Friend WithEvents ProvkroppL As Label
    Friend WithEvents ProvkroppTB As TextBox
    Friend WithEvents AnnanInfoTB As TextBox
    Friend WithEvents Label5 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents MinvärdeTB As TextBox
    Friend WithEvents Label4 As Label
    Friend WithEvents MaxvärdeTB As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents EnhetTB As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents MetodTB As TextBox
    Friend WithEvents TestnamnCB As ComboBox
    Friend WithEvents Label26 As Label
    Friend WithEvents ProdSpecInfoTB As TextBox
    Friend WithEvents ProdSpecL As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents ProduktIDL As Label
    Friend WithEvents DataGridView2 As DataGridView
    Friend WithEvents NyttProvB As Button
    Friend WithEvents DataGridView3 As DataGridView
    Friend WithEvents Label8 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents ProvIDTB As TextBox
    Friend WithEvents Label20 As Label
    Friend WithEvents SenastUppdateringTB As TextBox
    Friend WithEvents Label19 As Label
    Friend WithEvents ProvstatusCB As ComboBox
    Friend WithEvents AnsvarigCB As ComboBox
    Friend WithEvents Label10 As Label
    Friend WithEvents BatchnrTB As TextBox
    Friend WithEvents Label11 As Label
    Friend WithEvents DatumTB As TextBox
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label14 As Label
    Friend WithEvents DokumentTB As TextBox
    Friend WithEvents ProduktIDTB As TextBox
    Friend WithEvents InfogaB As Button
    Friend WithEvents ProdIDTB As TextBox
    Friend WithEvents MenuStrip1 As MenuStrip
    Friend WithEvents VardeTB As TextBox
    Friend WithEvents Label7 As Label
    Private WithEvents SparaTestB As Button
    Friend WithEvents AnalystypL As Label
End Class
