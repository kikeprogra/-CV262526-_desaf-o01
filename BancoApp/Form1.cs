using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace BancoApp
{
    public partial class Form1 : Form
    {
        private readonly List<Cliente> listaClientes = new List<Cliente>();

        public Form1()
        {
            InitializeComponent();

            CargarClientesDeEjemplo();
            ActualizarGridClientes();
            ActualizarComboBoxes();
        }


        private void CargarClientesDeEjemplo()
        {
            listaClientes.Add(new Cliente("Marcos Enrique Castillo Velis", "San Pedro Masahuat, La Paz", "7680-0283",
                "castillomarcos235@gmail.com", "1", 1000000.00m)); ;
        }


        private void ActualizarGridClientes()
        {

            var filas = listaClientes.Select(c => new
            {
                Cuenta = c.NumeroCuenta,
                c.Nombre,
                c.Direccion,
                c.Telefono,
                Correo = c.CorreoElectronico,
                Saldo = c.Saldo.ToString("C2", CultureInfo.GetCultureInfo("en-US"))
            }).ToList();

            dgvClientes.DataSource = null;
            dgvClientes.DataSource = filas;
        }


        private void ActualizarComboBoxes()
        {
            cmbCuentasDeposito.DataSource = null;
            cmbCuentasDeposito.DataSource = new List<Cliente>(listaClientes);

            cmbCuentasEstado.DataSource = null;
            cmbCuentasEstado.DataSource = new List<Cliente>(listaClientes);

            if (cmbCuentasDeposito.Items.Count > 0) cmbCuentasDeposito.SelectedIndex = 0;
            if (cmbCuentasEstado.Items.Count > 0) cmbCuentasEstado.SelectedIndex = 0;
        }


        private void btnAgregarCliente_Click(object sender, EventArgs e)
        {
            string nombre = txtNombre.Text.Trim();
            string direccion = txtDireccion.Text.Trim();
            string telefono = txtTelefono.Text.Trim();
            string correo = txtCorreo.Text.Trim();
            string numeroCuenta = txtNumeroCuenta.Text.Trim();

            if (string.IsNullOrEmpty(nombre) || string.IsNullOrEmpty(direccion) ||
                string.IsNullOrEmpty(telefono) || string.IsNullOrEmpty(correo) ||
                string.IsNullOrEmpty(numeroCuenta))
            {
                MessageBox.Show("Por favor complete todos los campos.", "Datos incompletos",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (listaClientes.Any(c => c.NumeroCuenta.Equals(numeroCuenta, StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show("Ya existe un cliente con ese número de cuenta.", "Cuenta duplicada",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtSaldoInicial.Text.Trim(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal saldoInicial) || saldoInicial < 0)
            {
                MessageBox.Show("El saldo inicial debe ser un número válido mayor o igual a 0.", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Cliente nuevoCliente = new Cliente(nombre, direccion, telefono, correo, numeroCuenta, saldoInicial);
            listaClientes.Add(nuevoCliente);

            ActualizarGridClientes();
            ActualizarComboBoxes();
            LimpiarFormularioCliente();

            MessageBox.Show("Cliente agregado exitosamente.", "Éxito",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void LimpiarFormularioCliente()
        {
            txtNombre.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtCorreo.Clear();
            txtNumeroCuenta.Clear();
            txtSaldoInicial.Text = "0.00";
            txtNombre.Focus();
        }



        private void btnDepositar_Click(object sender, EventArgs e)
        {
            if (cmbCuentasDeposito.SelectedItem is not Cliente clienteSeleccionado)
            {
                MessageBox.Show("Debe seleccionar una cuenta.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!decimal.TryParse(txtMontoDeposito.Text.Trim(), NumberStyles.Number,
                    CultureInfo.InvariantCulture, out decimal monto) || monto <= 0)
            {
                MessageBox.Show("Ingrese un monto de depósito válido (mayor a 0).", "Dato inválido",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            decimal saldoAnterior = clienteSeleccionado.Saldo;

            decimal bono = clienteSeleccionado.Depositar(monto);

            string resultado =
                "═══════════════════════════════════\n" +
                "        COMPROBANTE DE DEPÓSITO\n" +
                "═══════════════════════════════════\n\n" +
                $"Cliente          : {clienteSeleccionado.Nombre}\n" +
                $"Número de Cuenta : {clienteSeleccionado.NumeroCuenta}\n\n" +
                $"Saldo anterior   : {saldoAnterior:C2}\n" +
                $"Monto depositado : {monto:C2}\n";

            if (bono > 0)
            {
                resultado += $"Bono ganado      : {bono:C2}  ($0.10 por cada $10 depositados, por superar $500)\n";
            }
            else
            {
                resultado += "Bono ganado      : $0.00  (el depósito no supera los $500.00)\n";
            }

            resultado +=
                $"\nSaldo actual     : {clienteSeleccionado.Saldo:C2}\n" +
                "═══════════════════════════════════";

            txtResultadoDeposito.Text = resultado;
            txtMontoDeposito.Clear();

            ActualizarGridClientes();
        }

        private void btnMostrarEstado_Click(object sender, EventArgs e)
        {
            if (cmbCuentasEstado.SelectedItem is not Cliente clienteSeleccionado)
            {
                MessageBox.Show("Debe seleccionar una cuenta.", "Aviso",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            txtEstadoCuenta.Text = clienteSeleccionado.MostrarEstadoCuenta();
        }

        private void lblTitulo_Click(object sender, EventArgs e)
        {

        }

        private void lblSubtitulo_Click(object sender, EventArgs e)
        {

        }

        private void lblInfoBono_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
