<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.Web1 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.TextBox1 = New System.Windows.Forms.TextBox()
        Me.Home = New System.Windows.Forms.Button()
        Me.Reload = New System.Windows.Forms.Button()
        Me.Forward = New System.Windows.Forms.Button()
        Me.Back = New System.Windows.Forms.Button()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Web2 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Web3 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Web4 = New Microsoft.Web.WebView2.WinForms.WebView2()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Tab1 = New System.Windows.Forms.Button()
        Me.Tab2 = New System.Windows.Forms.Button()
        Me.Tab4 = New System.Windows.Forms.Button()
        Me.Tab3 = New System.Windows.Forms.Button()
        CType(Me.Web1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.Web2, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Web3, System.ComponentModel.ISupportInitialize).BeginInit()
        CType(Me.Web4, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Web1
        '
        Me.Web1.AllowExternalDrop = True
        Me.Web1.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Web1.CreationProperties = Nothing
        Me.Web1.DefaultBackgroundColor = System.Drawing.Color.White
        Me.Web1.Location = New System.Drawing.Point(281, 87)
        Me.Web1.Margin = New System.Windows.Forms.Padding(272, 72, 12, 12)
        Me.Web1.Name = "Web1"
        Me.Web1.Size = New System.Drawing.Size(482, 453)
        Me.Web1.TabIndex = 3
        Me.Web1.ZoomFactor = 1.0R
        '
        'Panel1
        '
        Me.Panel1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Panel1.BackColor = System.Drawing.Color.Tomato
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Controls.Add(Me.TextBox1)
        Me.Panel1.Controls.Add(Me.Home)
        Me.Panel1.Controls.Add(Me.Reload)
        Me.Panel1.Controls.Add(Me.Forward)
        Me.Panel1.Controls.Add(Me.Back)
        Me.Panel1.Location = New System.Drawing.Point(21, 12)
        Me.Panel1.Margin = New System.Windows.Forms.Padding(12, 3, 12, 3)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(742, 60)
        Me.Panel1.TabIndex = 4
        '
        'TextBox1
        '
        Me.TextBox1.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.TextBox1.BackColor = System.Drawing.Color.IndianRed
        Me.TextBox1.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.TextBox1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TextBox1.Location = New System.Drawing.Point(252, 20)
        Me.TextBox1.Margin = New System.Windows.Forms.Padding(12, 12, 72, 12)
        Me.TextBox1.Name = "TextBox1"
        Me.TextBox1.Size = New System.Drawing.Size(418, 28)
        Me.TextBox1.TabIndex = 4
        '
        'Home
        '
        Me.Home.BackColor = System.Drawing.Color.DarkOrange
        Me.Home.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Home.Image = CType(resources.GetObject("Home.Image"), System.Drawing.Image)
        Me.Home.Location = New System.Drawing.Point(186, 6)
        Me.Home.Margin = New System.Windows.Forms.Padding(6)
        Me.Home.Name = "Home"
        Me.Home.Size = New System.Drawing.Size(48, 48)
        Me.Home.TabIndex = 3
        Me.Home.UseVisualStyleBackColor = False
        '
        'Reload
        '
        Me.Reload.BackColor = System.Drawing.Color.DarkOrange
        Me.Reload.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Reload.Image = CType(resources.GetObject("Reload.Image"), System.Drawing.Image)
        Me.Reload.Location = New System.Drawing.Point(126, 6)
        Me.Reload.Margin = New System.Windows.Forms.Padding(6)
        Me.Reload.Name = "Reload"
        Me.Reload.Size = New System.Drawing.Size(48, 48)
        Me.Reload.TabIndex = 2
        Me.Reload.UseVisualStyleBackColor = False
        '
        'Forward
        '
        Me.Forward.BackColor = System.Drawing.Color.DarkOrange
        Me.Forward.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Forward.Image = CType(resources.GetObject("Forward.Image"), System.Drawing.Image)
        Me.Forward.Location = New System.Drawing.Point(66, 6)
        Me.Forward.Margin = New System.Windows.Forms.Padding(6)
        Me.Forward.Name = "Forward"
        Me.Forward.Size = New System.Drawing.Size(48, 48)
        Me.Forward.TabIndex = 1
        Me.Forward.UseVisualStyleBackColor = False
        '
        'Back
        '
        Me.Back.BackColor = System.Drawing.Color.DarkOrange
        Me.Back.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Back.Image = CType(resources.GetObject("Back.Image"), System.Drawing.Image)
        Me.Back.Location = New System.Drawing.Point(6, 6)
        Me.Back.Margin = New System.Windows.Forms.Padding(6)
        Me.Back.Name = "Back"
        Me.Back.Size = New System.Drawing.Size(48, 48)
        Me.Back.TabIndex = 0
        Me.Back.UseVisualStyleBackColor = False
        '
        'Panel2
        '
        Me.Panel2.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left), System.Windows.Forms.AnchorStyles)
        Me.Panel2.BackColor = System.Drawing.Color.Maroon
        Me.Panel2.Controls.Add(Me.Tab4)
        Me.Panel2.Controls.Add(Me.Tab3)
        Me.Panel2.Controls.Add(Me.Tab2)
        Me.Panel2.Controls.Add(Me.Tab1)
        Me.Panel2.Location = New System.Drawing.Point(21, 87)
        Me.Panel2.Margin = New System.Windows.Forms.Padding(12)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(234, 453)
        Me.Panel2.TabIndex = 5
        '
        'Web2
        '
        Me.Web2.AllowExternalDrop = True
        Me.Web2.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Web2.CreationProperties = Nothing
        Me.Web2.DefaultBackgroundColor = System.Drawing.Color.White
        Me.Web2.Location = New System.Drawing.Point(281, 87)
        Me.Web2.Margin = New System.Windows.Forms.Padding(272, 72, 12, 12)
        Me.Web2.Name = "Web2"
        Me.Web2.Size = New System.Drawing.Size(482, 453)
        Me.Web2.TabIndex = 6
        Me.Web2.ZoomFactor = 1.0R
        '
        'Web3
        '
        Me.Web3.AllowExternalDrop = True
        Me.Web3.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Web3.CreationProperties = Nothing
        Me.Web3.DefaultBackgroundColor = System.Drawing.Color.White
        Me.Web3.Location = New System.Drawing.Point(281, 87)
        Me.Web3.Margin = New System.Windows.Forms.Padding(272, 72, 12, 12)
        Me.Web3.Name = "Web3"
        Me.Web3.Size = New System.Drawing.Size(482, 453)
        Me.Web3.TabIndex = 7
        Me.Web3.ZoomFactor = 1.0R
        '
        'Web4
        '
        Me.Web4.AllowExternalDrop = True
        Me.Web4.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Web4.CreationProperties = Nothing
        Me.Web4.DefaultBackgroundColor = System.Drawing.Color.White
        Me.Web4.Location = New System.Drawing.Point(281, 87)
        Me.Web4.Margin = New System.Windows.Forms.Padding(272, 72, 12, 12)
        Me.Web4.Name = "Web4"
        Me.Web4.Size = New System.Drawing.Size(482, 453)
        Me.Web4.TabIndex = 8
        Me.Web4.ZoomFactor = 1.0R
        '
        'Button1
        '
        Me.Button1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Button1.BackColor = System.Drawing.Color.DarkOrange
        Me.Button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Button1.Image = CType(resources.GetObject("Button1.Image"), System.Drawing.Image)
        Me.Button1.Location = New System.Drawing.Point(688, 6)
        Me.Button1.Margin = New System.Windows.Forms.Padding(6)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(48, 48)
        Me.Button1.TabIndex = 5
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Tab1
        '
        Me.Tab1.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tab1.BackColor = System.Drawing.Color.DarkOrange
        Me.Tab1.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tab1.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab1.Location = New System.Drawing.Point(12, 12)
        Me.Tab1.Margin = New System.Windows.Forms.Padding(12)
        Me.Tab1.Name = "Tab1"
        Me.Tab1.Size = New System.Drawing.Size(210, 56)
        Me.Tab1.TabIndex = 6
        Me.Tab1.Text = "Tab 1"
        Me.Tab1.UseVisualStyleBackColor = False
        '
        'Tab2
        '
        Me.Tab2.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tab2.BackColor = System.Drawing.Color.DarkOrange
        Me.Tab2.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tab2.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab2.Location = New System.Drawing.Point(12, 92)
        Me.Tab2.Margin = New System.Windows.Forms.Padding(12)
        Me.Tab2.Name = "Tab2"
        Me.Tab2.Size = New System.Drawing.Size(210, 56)
        Me.Tab2.TabIndex = 7
        Me.Tab2.Text = "Tab 2"
        Me.Tab2.UseVisualStyleBackColor = False
        '
        'Tab4
        '
        Me.Tab4.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tab4.BackColor = System.Drawing.Color.DarkOrange
        Me.Tab4.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tab4.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab4.Location = New System.Drawing.Point(12, 252)
        Me.Tab4.Margin = New System.Windows.Forms.Padding(12)
        Me.Tab4.Name = "Tab4"
        Me.Tab4.Size = New System.Drawing.Size(210, 56)
        Me.Tab4.TabIndex = 9
        Me.Tab4.Text = "Tab 4"
        Me.Tab4.UseVisualStyleBackColor = False
        '
        'Tab3
        '
        Me.Tab3.Anchor = CType((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Tab3.BackColor = System.Drawing.Color.DarkOrange
        Me.Tab3.FlatStyle = System.Windows.Forms.FlatStyle.Flat
        Me.Tab3.Font = New System.Drawing.Font("Segoe UI", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Tab3.Location = New System.Drawing.Point(12, 172)
        Me.Tab3.Margin = New System.Windows.Forms.Padding(12)
        Me.Tab3.Name = "Tab3"
        Me.Tab3.Size = New System.Drawing.Size(210, 56)
        Me.Tab3.TabIndex = 8
        Me.Tab3.Text = "Tab 3"
        Me.Tab3.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Firebrick
        Me.ClientSize = New System.Drawing.Size(784, 561)
        Me.Controls.Add(Me.Web4)
        Me.Controls.Add(Me.Web3)
        Me.Controls.Add(Me.Web2)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Web1)
        Me.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle
        Me.Icon = CType(resources.GetObject("$this.Icon"), System.Drawing.Icon)
        Me.MaximumSize = New System.Drawing.Size(3840, 2160)
        Me.MinimumSize = New System.Drawing.Size(800, 600)
        Me.Name = "Form1"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "FlareStack"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        CType(Me.Web1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        CType(Me.Web2, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Web3, System.ComponentModel.ISupportInitialize).EndInit()
        CType(Me.Web4, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub
    Friend WithEvents Web1 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Forward As Button
    Friend WithEvents Back As Button
    Friend WithEvents Home As Button
    Friend WithEvents Reload As Button
    Friend WithEvents Web2 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Web3 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents Web4 As Microsoft.Web.WebView2.WinForms.WebView2
    Friend WithEvents TextBox1 As TextBox
    Friend WithEvents Button1 As Button
    Friend WithEvents Tab2 As Button
    Friend WithEvents Tab1 As Button
    Friend WithEvents Tab4 As Button
    Friend WithEvents Tab3 As Button
End Class
