Imports System.Data.Common
Imports System.Data.Odbc
Imports System.Runtime.ConstrainedExecution
Imports System.Security.Cryptography

Public Class ProduktProvRegisterF
    Dim objConn As New System.Data.Odbc.OdbcConnection
    Dim objCmd As New System.Data.Odbc.OdbcCommand
    Dim dtAdapter As New System.Data.Odbc.OdbcDataAdapter
    Dim ds As New DataSet, ds2 As New DataSet, ds3 As New DataSet
    Dim analystyp As String
    Dim builder As OdbcCommandBuilder = New OdbcCommandBuilder(dtAdapter)
    Private Sub ProduktProvRegisterF_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim MySQLConnection As String
        MySQLConnection = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen

        Dim rect As Rectangle = Screen.PrimaryScreen.WorkingArea
        Me.Top = (rect.Height / 2) - (Me.Height / 2)
        Me.Left = (rect.Width / 2) - (Me.Width / 2)

        Ver.Text = "Version: " + vernr
        Huvud.Text = Prognamn + " - Produkt Analysregister"
        datum.Text = today
        KlientIdl.Text = "KlientID:" + KlientID
        odbcsource.Text = "ODBCsource:" + odbcsourcer
        databas.Text = "Databasnamn:" + databasnamn
        Gnamn.Text = Firmanamn
        DataGridView2.DataSource = CreateDataSet2.Tables(0).DefaultView
        DataGridView1.DataSource = CreateDataSet.Tables(0).DefaultView
        With DataGridView1.ColumnHeadersDefaultCellStyle
            .BackColor = Color.Gray
            .ForeColor = Color.White
            .Font = New Font(DataGridView1.Font, FontStyle.Bold)
        End With
        DataGridView1.Columns(0).Width = 80
        DataGridView1.Columns(1).Width = 80
        DataGridView1.Columns(2).Width = 80


    End Sub
    Function CreateDataSet() As DataSet

        Dim strConnString, strSQL As String
        strConnString = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        strSQL = "SELECT * FROM produktprovregister "
        strSQL = strSQL + "  order by ProvID,Regdatum"

        objConn.ConnectionString = strConnString
        With objCmd
            .Connection = objConn
            .CommandText = strSQL
            .CommandType = CommandType.Text
        End With
        dtAdapter.SelectCommand = objCmd
        dtAdapter.Fill(ds)
        Return ds '*** Return DataSet ***'  
        dtAdapter = Nothing
    End Function

    Function CreateDataSet2() As DataSet

        Dim strConnString, strSQL As String
        strConnString = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        strSQL = "Select ProduktID  FROM LabprodukterNya "

        strSQL = strSQL + " ORDER BY ProduktId"

        objConn.ConnectionString = strConnString
        With objCmd
            .Connection = objConn
            .CommandText = strSQL
            .CommandType = CommandType.Text
        End With
        dtAdapter.SelectCommand = objCmd
        dtAdapter.Fill(ds2)
        Return ds2 '*** Return DataSet ***'  
        dtAdapter = Nothing
    End Function
    Function CreateDataSet3() As DataSet

        Dim strConnString, strSQL As String
        strConnString = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        strSQL = "Select * FROM LabtesterPerProdukt "
        strSQL = strSQL + "Where ProduktID = '" + ProduktIDL.Text + "' "
        strSQL = strSQL + "  order by SortOrder"

        objConn.ConnectionString = strConnString
        With objCmd
            .Connection = objConn
            .CommandText = strSQL
            .CommandType = CommandType.Text
        End With
        dtAdapter.SelectCommand = objCmd
        ds3.Clear()
        dtAdapter.Fill(ds3)
        Return ds3 '*** Return DataSet ***'  
        dtAdapter = Nothing
    End Function
    Private Sub AvslutaK_Click(sender As Object, e As EventArgs) Handles AvslutaK.Click
        Me.Close()
    End Sub


    Private Sub InfogaB_Click(sender As Object, e As EventArgs) Handles InfogaB.Click
        If ProduktIDL.Text = "Välj produkt" Then
            MessageBox.Show("Välj produkt!", "Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If
        If TestnamnCB.Text = "Välj test" Then
            MessageBox.Show("Ange test namn!", "Information",
                MessageBoxButtons.OK, MessageBoxIcon.Information)
            Exit Sub
        End If


        Dim cn As OdbcConnection, mySQL As String
        Dim connStr As String, falt As String, varden As String
        connStr = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        cn = New OdbcConnection(connStr)
        cn.Open()
        mySQL = "DELETE FROM ProduktProvRegister "
        mySQL = mySQL + " Where ProvID= '" + ProvIDTB.Text + "' "



        Dim myCmd As New OdbcCommand(mySQL, cn)
        myCmd.ExecuteNonQuery()

        falt = "" : varden = ""
        mySQL = "INSERT INTO  ProduktProvRegister "

        falt = falt + "ProvID,"
        If analystyp = "Ny" Then
            varden = varden + "'" + getnummer("Next", "Nästa produktprovnr") + "',"
        Else
            varden = varden + "'" + ProvIDTB.Text + "',"
        End If

        falt = falt + "Regdatum, "
        varden = varden + "'" + kommatillpunkt(DatumTB.Text) + "', "
        falt = falt + "ProduktID, "
        varden = varden + "'" + kommatillpunkt(ProduktIDTB.Text) + "', "
        falt = falt + "Batchnr,"
        varden = varden + "'" + kommatillpunkt(BatchnrTB.Text) + "', "
        falt = falt + "Ansvarig,"
        varden = varden + "'" + kommatillpunkt(AnsvarigCB.Text) + "', "
        falt = falt + "SenastUppdatering, "
        varden = varden + "'" + kommatillpunkt(SenastUppdateringTB.Text) + "', "

        falt = falt + "Provstatus "
        varden = varden + "'" + kommatillpunkt(ProvstatusCB.Text) + "' "

        mySQL = mySQL & "(" & falt & ") VALUES (" & varden & ");"
        myCmd = New OdbcCommand(mySQL, cn)
        myCmd.ExecuteNonQuery()
        cn.Close()
        nolla()

        DataGridView1.DataSource.Table.Rows.Clear()
        DataGridView1.DataSource = CreateDataSet.Tables(0).DefaultView
    End Sub

    Private Sub Huvud_Click(sender As Object, e As EventArgs) Handles Huvud.Click


        nolla()


    End Sub

    Sub nolla()
        ProduktIDL.Text = ""
        ProduktIDTB.Text = ""
        DatumTB.Text = ""
        ProvIDTB.Text = ""

        ProvstatusCB.Text = ""
        AnsvarigCB.Text = ""
        BatchnrTB.Text = ""
        SenastUppdateringTB.Text = ""
        TestnamnCB.Text = ""
        ProvkroppTB.Text = ""
        MetodTB.Text = ""
        EnhetTB.Text = ""
        MaxvärdeTB.Text = ""
        MinvärdeTB.Text = ""
        AnnanInfoTB.Text = ""
        HistorikTB.Text = ""
        DokumentTB.Text = ""
        ProdSpecInfoTB.Text = ""
        VardeTB.Text = ""
        DataGridView3.DataSource = CreateDataSet3.Tables(0).DefaultView
        ProdIDTB.Text = ""
    End Sub

    Private Sub KlientIdl_Click(sender As Object, e As EventArgs) Handles KlientIdl.Click
        MessageBox.Show("ProduktProvReg.vb")

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub DataGridView2_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellClick
        Dim r2 As Integer, c2 As Integer
        nolla()
        r2 = Me.DataGridView2.CurrentRow.Index
        c2 = DataGridView2.CurrentCell.ColumnIndex
        ProduktIDL.Text = nullhantering(DataGridView2.Item(0, r2).Value, "S")
        ProdIDTB.Text = nullhantering(DataGridView2.Item(0, r2).Value, "S")
        ProduktIDTB.Text = nullhantering(DataGridView2.Item(0, r2).Value, "S")
        DatumTB.Text = today
        ProvIDTB.Text = getnummer("Kolla", "Nästa produktprovnr")
        ProvstatusCB.Text = "Pågående"
        AnsvarigCB.Text = "Jonny"
        analystyp = "Ny" : AnalystypL.Text = analystyp
        DataGridView3.DataSource = CreateDataSet3.Tables(0).DefaultView
        DataGridView3.Columns(0).Width = 0
        DataGridView3.Columns(1).Width = 150
    End Sub

    Private Sub SparaTestB_Click(sender As Object, e As EventArgs) Handles SparaTestB.Click

        Dim cn As OdbcConnection, mySQL As String
        Dim connStr As String, falt As String, varden As String
        connStr = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        cn = New OdbcConnection(connStr)
        cn.Open()
        mySQL = "DELETE FROM TestVarden "
        mySQL = mySQL + " Where ProvID= '" + ProvIDTB.Text + "' "
        mySQL = mySQL + " and Provnamn= '" + TestnamnCB.Text + "' "

        Dim myCmd As New OdbcCommand(mySQL, cn)
        myCmd.ExecuteNonQuery()

        falt = "" : varden = ""
        mySQL = "INSERT INTO  TestVarden  "
        falt = falt + "Timestamp,"
        varden = varden + "'" + gettimestamp() + "',"
        falt = falt + "ProvID,"
        varden = varden + "'" + kommatillpunkt(ProvIDTB.Text) + "',"
        falt = falt + "Provnamn,"
        varden = varden + "'" + kommatillpunkt(TestnamnCB.Text) + "',"
        falt = falt + "Matvarde,"
        varden = varden + "'" + kommatillpunkt(VardeTB.Text) + "',"

        falt = falt + "Regdatum "
        varden = varden + "'" + kommatillpunkt(today) + "'  "

        mySQL = mySQL & "(" & falt & ") VALUES (" & varden & ");"
        myCmd = New OdbcCommand(mySQL, cn)
        myCmd.ExecuteNonQuery()
        cn.Close()



    End Sub

    Private Sub DataGridView3_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellClick
        Dim r2 As Integer, c2 As Integer
        r2 = Me.DataGridView3.CurrentRow.Index
        c2 = DataGridView3.CurrentCell.ColumnIndex
        TestnamnCB.Text = nullhantering(DataGridView3.Item(1, r2).Value, "S")
        ProvkroppTB.Text = nullhantering(DataGridView3.Item(3, r2).Value, "S")
        MetodTB.Text = nullhantering(DataGridView3.Item(4, r2).Value, "S")
        EnhetTB.Text = nullhantering(DataGridView3.Item(5, r2).Value, "S")
        MaxvärdeTB.Text = nullhantering(DataGridView3.Item(7, r2).Value, "S")
        MinvärdeTB.Text = nullhantering(DataGridView3.Item(6, r2).Value, "S")
        AnnanInfoTB.Text = nullhantering(DataGridView3.Item(8, r2).Value, "S")
        HistorikTB.Text = nullhantering(DataGridView3.Item(10, r2).Value, "S")
        DokumentTB.Text = nullhantering(DataGridView3.Item(11, r2).Value, "S")
        ProdSpecInfoTB.Text = nullhantering(DataGridView3.Item(12, r2).Value, "S")
        VardeTB.Text = getmatvarde(ProvIDTB.Text, TestnamnCB.Text)
    End Sub

    Private Sub DataGridView3_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView3.CellContentClick

    End Sub

    Private Sub DataGridView2_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView2.CellContentClick

    End Sub

    Private Sub NyttProvB_Click(sender As Object, e As EventArgs) Handles NyttProvB.Click

    End Sub

    Private Sub DataGridView1_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick

        Dim r2 As Integer, c2 As Integer
        analystyp = "" : AnalystypL.Text = analystyp
        ' nolla()
        r2 = Me.DataGridView1.CurrentRow.Index
        c2 = DataGridView1.CurrentCell.ColumnIndex
        ProvIDTB.Text = nullhantering(DataGridView1.Item(0, r2).Value, "S")
        DatumTB.Text = nullhantering(DataGridView1.Item(1, r2).Value, "S")
        ProduktIDTB.Text = nullhantering(DataGridView1.Item(2, r2).Value, "S")
        ProduktIDL.Text = ProduktIDTB.Text
        ProdIDTB.Text = ProduktIDTB.Text
        DataGridView3.DataSource = CreateDataSet3.Tables(0).DefaultView
        DataGridView3.Columns(0).Width = 0
        DataGridView3.Columns(1).Width = 150
        BatchnrTB.Text = nullhantering(DataGridView1.Item(3, r2).Value, "S")
        AnsvarigCB.Text = nullhantering(DataGridView1.Item(4, r2).Value, "S")
        SenastUppdateringTB.Text = nullhantering(DataGridView1.Item(5, r2).Value, "S")
        ProvstatusCB.Text = nullhantering(DataGridView1.Item(6, r2).Value, "S")

    End Sub
    Function getmatvarde(ByVal id As String, testnamn As String)
        'On Error Resume Next

        Dim cn As OdbcConnection, mySQL As String
        Dim connStr As String, utpris(10) As Double
        Dim myCmd As OdbcCommand
        Dim tabel As OdbcDataReader
        getmatvarde = "Värde saknas"
        connStr = "DSN=" + odbcsourcer + "; Database=" + Labdatabasnamn + ";Uid=v2000;Pwd=" + odbclosen
        cn = New OdbcConnection(connStr)
        cn.Open()
        mySQL = "SELECT * FROM Testvarden"
        mySQL = mySQL + " Where ProvID = " & "'" + id + "'"
        mySQL = mySQL + " And Provnamn = '" + testnamn + "' "

        myCmd = New OdbcCommand(mySQL, cn)
        tabel = myCmd.ExecuteReader(CommandBehavior.CloseConnection)

        tabel.Read()

        If tabel.HasRows = False Then

            'MessageBox.Show("Värde " + testnamn + " saknas")

        Else
            getmatvarde = nullhantering(tabel("Matvarde"), "S")

        End If
        cn.Close()

    End Function
End Class