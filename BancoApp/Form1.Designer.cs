namespace BancoApp
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el diseñador de Windows Forms

        // ---- Contenedores principales ----
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabClientes;
        private System.Windows.Forms.TabPage tabDepositos;
        private System.Windows.Forms.TabPage tabEstadoCuenta;

        // ---- Pestaña Clientes ----
        private System.Windows.Forms.DataGridView dgvClientes;
        private System.Windows.Forms.GroupBox groupBoxNuevoCliente;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblDireccion;
        private System.Windows.Forms.TextBox txtDireccion;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.Label lblCorreo;
        private System.Windows.Forms.TextBox txtCorreo;
        private System.Windows.Forms.Label lblNumeroCuenta;
        private System.Windows.Forms.TextBox txtNumeroCuenta;
        private System.Windows.Forms.Label lblSaldoInicial;
        private System.Windows.Forms.TextBox txtSaldoInicial;
        private System.Windows.Forms.Button btnAgregarCliente;

        // ---- Pestaña Depósitos ----
        private System.Windows.Forms.GroupBox groupBoxDeposito;
        private System.Windows.Forms.Label lblCuentaDeposito;
        private System.Windows.Forms.ComboBox cmbCuentasDeposito;
        private System.Windows.Forms.Label lblMontoDeposito;
        private System.Windows.Forms.TextBox txtMontoDeposito;
        private System.Windows.Forms.Button btnDepositar;
        private System.Windows.Forms.Label lblInfoBono;
        private System.Windows.Forms.TextBox txtResultadoDeposito;

        // ---- Pestaña Estado de Cuenta ----
        private System.Windows.Forms.Label lblCuentaEstado;
        private System.Windows.Forms.ComboBox cmbCuentasEstado;
        private System.Windows.Forms.Button btnMostrarEstado;
        private System.Windows.Forms.TextBox txtEstadoCuenta;

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblSubtitulo = new Label();
            lblTitulo = new Label();
            tabControl1 = new TabControl();
            tabClientes = new TabPage();
            dgvClientes = new DataGridView();
            groupBoxNuevoCliente = new GroupBox();
            btnAgregarCliente = new Button();
            txtSaldoInicial = new TextBox();
            lblSaldoInicial = new Label();
            txtNumeroCuenta = new TextBox();
            lblNumeroCuenta = new Label();
            txtCorreo = new TextBox();
            lblCorreo = new Label();
            txtTelefono = new TextBox();
            lblTelefono = new Label();
            txtDireccion = new TextBox();
            lblDireccion = new Label();
            txtNombre = new TextBox();
            lblNombre = new Label();
            tabDepositos = new TabPage();
            txtResultadoDeposito = new TextBox();
            lblInfoBono = new Label();
            groupBoxDeposito = new GroupBox();
            btnDepositar = new Button();
            txtMontoDeposito = new TextBox();
            lblMontoDeposito = new Label();
            cmbCuentasDeposito = new ComboBox();
            lblCuentaDeposito = new Label();
            tabEstadoCuenta = new TabPage();
            txtEstadoCuenta = new TextBox();
            btnMostrarEstado = new Button();
            cmbCuentasEstado = new ComboBox();
            lblCuentaEstado = new Label();
            label1 = new Label();
            label2 = new Label();
            panelHeader.SuspendLayout();
            tabControl1.SuspendLayout();
            tabClientes.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClientes).BeginInit();
            groupBoxNuevoCliente.SuspendLayout();
            tabDepositos.SuspendLayout();
            groupBoxDeposito.SuspendLayout();
            tabEstadoCuenta.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.Firebrick;
            panelHeader.Controls.Add(lblSubtitulo);
            panelHeader.Controls.Add(lblTitulo);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Margin = new Padding(3, 4, 3, 4);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1029, 93);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitulo
            // 
            lblSubtitulo.AutoSize = true;
            lblSubtitulo.Font = new Font("Segoe UI", 9F);
            lblSubtitulo.ForeColor = Color.Gainsboro;
            lblSubtitulo.Location = new Point(322, 46);
            lblSubtitulo.Name = "lblSubtitulo";
            lblSubtitulo.Size = new Size(342, 20);
            lblSubtitulo.TabIndex = 1;
            lblSubtitulo.Text = "Administracion de cuentas proyecto de POO, UDB.";
            lblSubtitulo.Click += lblSubtitulo_Click;
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitulo.ForeColor = Color.White;
            lblTitulo.Location = new Point(261, 9);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(460, 37);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "  Gestión de Clientes de Banco KCK";
            lblTitulo.Click += lblTitulo_Click;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabClientes);
            tabControl1.Controls.Add(tabDepositos);
            tabControl1.Controls.Add(tabEstadoCuenta);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Font = new Font("Segoe UI", 10F);
            tabControl1.Location = new Point(0, 93);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1029, 734);
            tabControl1.TabIndex = 1;
            // 
            // tabClientes
            // 
            tabClientes.BackColor = Color.White;
            tabClientes.Controls.Add(dgvClientes);
            tabClientes.Controls.Add(groupBoxNuevoCliente);
            tabClientes.Location = new Point(4, 32);
            tabClientes.Margin = new Padding(3, 4, 3, 4);
            tabClientes.Name = "tabClientes";
            tabClientes.Padding = new Padding(14, 16, 14, 16);
            tabClientes.Size = new Size(1021, 698);
            tabClientes.TabIndex = 0;
            tabClientes.Text = "📋 Clientes";
            // 
            // dgvClientes
            // 
            dgvClientes.AllowUserToAddRows = false;
            dgvClientes.AllowUserToDeleteRows = false;
            dgvClientes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvClientes.BackgroundColor = Color.White;
            dgvClientes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClientes.Location = new Point(18, 21);
            dgvClientes.Margin = new Padding(3, 4, 3, 4);
            dgvClientes.Name = "dgvClientes";
            dgvClientes.ReadOnly = true;
            dgvClientes.RowHeadersWidth = 25;
            dgvClientes.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvClientes.Size = new Size(981, 294);
            dgvClientes.TabIndex = 0;
            // 
            // groupBoxNuevoCliente
            // 
            groupBoxNuevoCliente.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBoxNuevoCliente.Controls.Add(btnAgregarCliente);
            groupBoxNuevoCliente.Controls.Add(txtSaldoInicial);
            groupBoxNuevoCliente.Controls.Add(lblSaldoInicial);
            groupBoxNuevoCliente.Controls.Add(txtNumeroCuenta);
            groupBoxNuevoCliente.Controls.Add(lblNumeroCuenta);
            groupBoxNuevoCliente.Controls.Add(txtCorreo);
            groupBoxNuevoCliente.Controls.Add(lblCorreo);
            groupBoxNuevoCliente.Controls.Add(txtTelefono);
            groupBoxNuevoCliente.Controls.Add(lblTelefono);
            groupBoxNuevoCliente.Controls.Add(txtDireccion);
            groupBoxNuevoCliente.Controls.Add(lblDireccion);
            groupBoxNuevoCliente.Controls.Add(txtNombre);
            groupBoxNuevoCliente.Controls.Add(lblNombre);
            groupBoxNuevoCliente.Location = new Point(18, 334);
            groupBoxNuevoCliente.Margin = new Padding(3, 4, 3, 4);
            groupBoxNuevoCliente.Name = "groupBoxNuevoCliente";
            groupBoxNuevoCliente.Padding = new Padding(3, 4, 3, 4);
            groupBoxNuevoCliente.Size = new Size(981, 333);
            groupBoxNuevoCliente.TabIndex = 1;
            groupBoxNuevoCliente.TabStop = false;
            groupBoxNuevoCliente.Text = "➕ Agregar Nuevo Cliente";
            // 
            // btnAgregarCliente
            // 
            btnAgregarCliente.BackColor = Color.FromArgb(25, 55, 109);
            btnAgregarCliente.FlatStyle = FlatStyle.Flat;
            btnAgregarCliente.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAgregarCliente.ForeColor = Color.White;
            btnAgregarCliente.Location = new Point(686, 240);
            btnAgregarCliente.Margin = new Padding(3, 4, 3, 4);
            btnAgregarCliente.Name = "btnAgregarCliente";
            btnAgregarCliente.Size = new Size(263, 53);
            btnAgregarCliente.TabIndex = 12;
            btnAgregarCliente.Text = "Agregar Cliente";
            btnAgregarCliente.UseVisualStyleBackColor = false;
            btnAgregarCliente.Click += btnAgregarCliente_Click;
            // 
            // txtSaldoInicial
            // 
            txtSaldoInicial.Location = new Point(686, 89);
            txtSaldoInicial.Margin = new Padding(3, 4, 3, 4);
            txtSaldoInicial.Name = "txtSaldoInicial";
            txtSaldoInicial.Size = new Size(262, 30);
            txtSaldoInicial.TabIndex = 11;
            txtSaldoInicial.Text = "0.00";
            // 
            // lblSaldoInicial
            // 
            lblSaldoInicial.AutoSize = true;
            lblSaldoInicial.Location = new Point(526, 93);
            lblSaldoInicial.Name = "lblSaldoInicial";
            lblSaldoInicial.Size = new Size(104, 23);
            lblSaldoInicial.TabIndex = 10;
            lblSaldoInicial.Text = "Saldo inicial:";
            // 
            // txtNumeroCuenta
            // 
            txtNumeroCuenta.Location = new Point(686, 43);
            txtNumeroCuenta.Margin = new Padding(3, 4, 3, 4);
            txtNumeroCuenta.Name = "txtNumeroCuenta";
            txtNumeroCuenta.Size = new Size(262, 30);
            txtNumeroCuenta.TabIndex = 9;
            // 
            // lblNumeroCuenta
            // 
            lblNumeroCuenta.AutoSize = true;
            lblNumeroCuenta.Location = new Point(526, 47);
            lblNumeroCuenta.Name = "lblNumeroCuenta";
            lblNumeroCuenta.Size = new Size(158, 23);
            lblNumeroCuenta.TabIndex = 8;
            lblNumeroCuenta.Text = "Número de cuenta:";
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(183, 183);
            txtCorreo.Margin = new Padding(3, 4, 3, 4);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(285, 30);
            txtCorreo.TabIndex = 7;
            // 
            // lblCorreo
            // 
            lblCorreo.AutoSize = true;
            lblCorreo.Location = new Point(23, 187);
            lblCorreo.Name = "lblCorreo";
            lblCorreo.Size = new Size(155, 23);
            lblCorreo.TabIndex = 6;
            lblCorreo.Text = "Correo electrónico:";
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(183, 136);
            txtTelefono.Margin = new Padding(3, 4, 3, 4);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(285, 30);
            txtTelefono.TabIndex = 5;
            // 
            // lblTelefono
            // 
            lblTelefono.AutoSize = true;
            lblTelefono.Location = new Point(23, 140);
            lblTelefono.Name = "lblTelefono";
            lblTelefono.Size = new Size(78, 23);
            lblTelefono.TabIndex = 4;
            lblTelefono.Text = "Teléfono:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(183, 89);
            txtDireccion.Margin = new Padding(3, 4, 3, 4);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(285, 30);
            txtDireccion.TabIndex = 3;
            // 
            // lblDireccion
            // 
            lblDireccion.AutoSize = true;
            lblDireccion.Location = new Point(23, 93);
            lblDireccion.Name = "lblDireccion";
            lblDireccion.Size = new Size(85, 23);
            lblDireccion.TabIndex = 2;
            lblDireccion.Text = "Dirección:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(183, 43);
            txtNombre.Margin = new Padding(3, 4, 3, 4);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 30);
            txtNombre.TabIndex = 1;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Location = new Point(23, 47);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(77, 23);
            lblNombre.TabIndex = 0;
            lblNombre.Text = "Nombre:";
            // 
            // tabDepositos
            // 
            tabDepositos.BackColor = Color.White;
            tabDepositos.Controls.Add(label2);
            tabDepositos.Controls.Add(label1);
            tabDepositos.Controls.Add(txtResultadoDeposito);
            tabDepositos.Controls.Add(lblInfoBono);
            tabDepositos.Controls.Add(groupBoxDeposito);
            tabDepositos.Location = new Point(4, 32);
            tabDepositos.Margin = new Padding(3, 4, 3, 4);
            tabDepositos.Name = "tabDepositos";
            tabDepositos.Padding = new Padding(14, 16, 14, 16);
            tabDepositos.Size = new Size(1021, 698);
            tabDepositos.TabIndex = 1;
            tabDepositos.Text = "💰 Depósitos";
            // 
            // txtResultadoDeposito
            // 
            txtResultadoDeposito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtResultadoDeposito.BackColor = Color.White;
            txtResultadoDeposito.Font = new Font("Consolas", 10.5F);
            txtResultadoDeposito.Location = new Point(18, 267);
            txtResultadoDeposito.Margin = new Padding(3, 4, 3, 4);
            txtResultadoDeposito.Multiline = true;
            txtResultadoDeposito.Name = "txtResultadoDeposito";
            txtResultadoDeposito.ReadOnly = true;
            txtResultadoDeposito.ScrollBars = ScrollBars.Vertical;
            txtResultadoDeposito.Size = new Size(980, 373);
            txtResultadoDeposito.TabIndex = 2;
            // 
            // lblInfoBono
            // 
            lblInfoBono.AutoSize = true;
            lblInfoBono.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblInfoBono.ForeColor = Color.DimGray;
            lblInfoBono.Location = new Point(23, 233);
            lblInfoBono.Name = "lblInfoBono";
            lblInfoBono.Size = new Size(417, 20);
            lblInfoBono.TabIndex = 1;
            lblInfoBono.Text = "Si depositas mas de $500 lleva un bono de $0.10 por cada 10.00";
            lblInfoBono.Click += lblInfoBono_Click;
            // 
            // groupBoxDeposito
            // 
            groupBoxDeposito.Controls.Add(btnDepositar);
            groupBoxDeposito.Controls.Add(txtMontoDeposito);
            groupBoxDeposito.Controls.Add(lblMontoDeposito);
            groupBoxDeposito.Controls.Add(cmbCuentasDeposito);
            groupBoxDeposito.Controls.Add(lblCuentaDeposito);
            groupBoxDeposito.Location = new Point(18, 21);
            groupBoxDeposito.Margin = new Padding(3, 4, 3, 4);
            groupBoxDeposito.Name = "groupBoxDeposito";
            groupBoxDeposito.Padding = new Padding(3, 4, 3, 4);
            groupBoxDeposito.Size = new Size(981, 200);
            groupBoxDeposito.TabIndex = 0;
            groupBoxDeposito.TabStop = false;
            groupBoxDeposito.Text = "Realizar Depósito";
            // 
            // btnDepositar
            // 
            btnDepositar.BackColor = Color.Green;
            btnDepositar.FlatStyle = FlatStyle.Flat;
            btnDepositar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDepositar.ForeColor = Color.White;
            btnDepositar.Location = new Point(658, 63);
            btnDepositar.Margin = new Padding(3, 4, 3, 4);
            btnDepositar.Name = "btnDepositar";
            btnDepositar.Size = new Size(206, 53);
            btnDepositar.TabIndex = 4;
            btnDepositar.Text = "Depositar";
            btnDepositar.UseVisualStyleBackColor = false;
            btnDepositar.Click += btnDepositar_Click;
            // 
            // txtMontoDeposito
            // 
            txtMontoDeposito.Location = new Point(209, 103);
            txtMontoDeposito.Margin = new Padding(3, 4, 3, 4);
            txtMontoDeposito.Name = "txtMontoDeposito";
            txtMontoDeposito.Size = new Size(342, 30);
            txtMontoDeposito.TabIndex = 3;
            // 
            // lblMontoDeposito
            // 
            lblMontoDeposito.AutoSize = true;
            lblMontoDeposito.Location = new Point(6, 110);
            lblMontoDeposito.Name = "lblMontoDeposito";
            lblMontoDeposito.Size = new Size(179, 23);
            lblMontoDeposito.TabIndex = 2;
            lblMontoDeposito.Text = "Monto a depositar ($):";
            // 
            // cmbCuentasDeposito
            // 
            cmbCuentasDeposito.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentasDeposito.FormattingEnabled = true;
            cmbCuentasDeposito.Location = new Point(209, 45);
            cmbCuentasDeposito.Margin = new Padding(3, 4, 3, 4);
            cmbCuentasDeposito.Name = "cmbCuentasDeposito";
            cmbCuentasDeposito.Size = new Size(342, 31);
            cmbCuentasDeposito.TabIndex = 1;
            // 
            // lblCuentaDeposito
            // 
            lblCuentaDeposito.AutoSize = true;
            lblCuentaDeposito.Location = new Point(24, 53);
            lblCuentaDeposito.Name = "lblCuentaDeposito";
            lblCuentaDeposito.Size = new Size(151, 23);
            lblCuentaDeposito.TabIndex = 0;
            lblCuentaDeposito.Text = "Seleccione cuenta:";
            // 
            // tabEstadoCuenta
            // 
            tabEstadoCuenta.BackColor = Color.White;
            tabEstadoCuenta.Controls.Add(txtEstadoCuenta);
            tabEstadoCuenta.Controls.Add(btnMostrarEstado);
            tabEstadoCuenta.Controls.Add(cmbCuentasEstado);
            tabEstadoCuenta.Controls.Add(lblCuentaEstado);
            tabEstadoCuenta.Location = new Point(4, 32);
            tabEstadoCuenta.Margin = new Padding(3, 4, 3, 4);
            tabEstadoCuenta.Name = "tabEstadoCuenta";
            tabEstadoCuenta.Padding = new Padding(14, 16, 14, 16);
            tabEstadoCuenta.Size = new Size(1021, 698);
            tabEstadoCuenta.TabIndex = 2;
            tabEstadoCuenta.Text = "📄 Estado de Cuenta";
            // 
            // txtEstadoCuenta
            // 
            txtEstadoCuenta.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEstadoCuenta.BackColor = Color.White;
            txtEstadoCuenta.Font = new Font("Consolas", 12F);
            txtEstadoCuenta.Location = new Point(18, 93);
            txtEstadoCuenta.Margin = new Padding(3, 4, 3, 4);
            txtEstadoCuenta.Multiline = true;
            txtEstadoCuenta.Name = "txtEstadoCuenta";
            txtEstadoCuenta.ReadOnly = true;
            txtEstadoCuenta.Size = new Size(980, 546);
            txtEstadoCuenta.TabIndex = 3;
            // 
            // btnMostrarEstado
            // 
            btnMostrarEstado.BackColor = Color.FromArgb(0, 192, 0);
            btnMostrarEstado.FlatStyle = FlatStyle.Flat;
            btnMostrarEstado.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnMostrarEstado.ForeColor = Color.White;
            btnMostrarEstado.Location = new Point(573, 17);
            btnMostrarEstado.Margin = new Padding(3, 4, 3, 4);
            btnMostrarEstado.Name = "btnMostrarEstado";
            btnMostrarEstado.Size = new Size(304, 43);
            btnMostrarEstado.TabIndex = 2;
            btnMostrarEstado.Text = "Mostrar Estado de Cuenta";
            btnMostrarEstado.UseVisualStyleBackColor = false;
            btnMostrarEstado.Click += btnMostrarEstado_Click;
            // 
            // cmbCuentasEstado
            // 
            cmbCuentasEstado.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCuentasEstado.FormattingEnabled = true;
            cmbCuentasEstado.Location = new Point(183, 29);
            cmbCuentasEstado.Margin = new Padding(3, 4, 3, 4);
            cmbCuentasEstado.Name = "cmbCuentasEstado";
            cmbCuentasEstado.Size = new Size(342, 31);
            cmbCuentasEstado.TabIndex = 1;
            // 
            // lblCuentaEstado
            // 
            lblCuentaEstado.AutoSize = true;
            lblCuentaEstado.Location = new Point(23, 33);
            lblCuentaEstado.Name = "lblCuentaEstado";
            lblCuentaEstado.Size = new Size(151, 23);
            lblCuentaEstado.TabIndex = 0;
            lblCuentaEstado.Text = "Seleccione cuenta:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            label1.ForeColor = Color.DimGray;
            label1.Location = new Point(24, 253);
            label1.Name = "label1";
            label1.Size = new Size(281, 20);
            label1.TabIndex = 3;
            label1.Text = "Deposite en el banco KCK (Kike Castillo K)";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(24, 273);
            label2.Name = "label2";
            label2.Size = new Size(287, 20);
            label2.TabIndex = 4;
            label2.Text = "Aproveche este gran bono, solo por ahora!!!";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1029, 827);
            Controls.Add(tabControl1);
            Controls.Add(panelHeader);
            Margin = new Padding(3, 4, 3, 4);
            MinimumSize = new Size(912, 718);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sistema Bancario - Gestión de Clientes";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            tabControl1.ResumeLayout(false);
            tabClientes.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvClientes).EndInit();
            groupBoxNuevoCliente.ResumeLayout(false);
            groupBoxNuevoCliente.PerformLayout();
            tabDepositos.ResumeLayout(false);
            tabDepositos.PerformLayout();
            groupBoxDeposito.ResumeLayout(false);
            groupBoxDeposito.PerformLayout();
            tabEstadoCuenta.ResumeLayout(false);
            tabEstadoCuenta.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
    }
}
