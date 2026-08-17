using System;

namespace BancoApp
{
    /// <summary>
    /// Representa a un cliente del banco junto con su cuenta.
    /// Contiene los atributos, propiedades y métodos que permiten
    /// administrar la información y el saldo de cada cliente.
    /// </summary>
    public class Cliente
    {
        // ---------- ATRIBUTOS (propiedades públicas) ----------
        public string Nombre { get; set; }
        public string Direccion { get; set; }
        public string Telefono { get; set; }
        public string CorreoElectronico { get; set; }
        public string NumeroCuenta { get; set; }

        // El saldo solo se puede modificar desde dentro de la clase (a través de sus métodos)
        public decimal Saldo { get; private set; }

        // ---------- CONSTRUCTOR ----------
        public Cliente(string nombre, string direccion, string telefono,
                        string correoElectronico, string numeroCuenta, decimal saldoInicial)
        {
            Nombre = nombre;
            Direccion = direccion;
            Telefono = telefono;
            CorreoElectronico = correoElectronico;
            NumeroCuenta = numeroCuenta;
            Saldo = saldoInicial;
        }

        // ---------- MÉTODOS ----------

        /// <summary>
        /// Realiza un depósito a la cuenta del cliente.
        /// Si el depósito es mayor a $500.00, se otorga un bono de
        /// $0.10 por cada $10.00 depositados, el cual se abona también a la cuenta.
        /// </summary>
        /// <param name="monto">Cantidad a depositar (debe ser mayor a 0).</param>
        /// <returns>El monto del bono ganado (0 si no aplica).</returns>
        public decimal Depositar(decimal monto)
        {
            if (monto <= 0)
                throw new ArgumentException("El monto a depositar debe ser mayor a cero.");

            Saldo += monto;

            decimal bono = 0m;

            // Regla del negocio: depósitos mayores a $500 generan bono
            if (monto > 500.00m)
            {
                // $0.10 por cada $10 depositados
                bono = Math.Floor(monto / 10m) * 0.10m;
                Saldo += bono;
            }

            return bono;
        }

        /// <summary>
        /// Devuelve un texto con toda la información del estado de cuenta del cliente.
        /// </summary>
        public string MostrarEstadoCuenta()
        {
            return
                "═══════════════════════════════════\n" +
                "        ESTADO DE CUENTA\n" +
                "═══════════════════════════════════\n\n" +
                $"Número de Cuenta : {NumeroCuenta}\n" +
                $"Nombre           : {Nombre}\n" +
                $"Dirección        : {Direccion}\n" +
                $"Teléfono         : {Telefono}\n" +
                $"Correo           : {CorreoElectronico}\n\n" +
                $"Saldo Actual     : {Saldo:C2}\n" +
                "═══════════════════════════════════";
        }

        /// <summary>
        /// Representación corta del cliente, usada para mostrarlo en los ComboBox.
        /// </summary>
        public override string ToString()
        {
            return $"{NumeroCuenta} - {Nombre}";
        }
    }
}
