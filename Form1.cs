using System.Globalization;

namespace BibliotecaApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private const decimal TARIFA_MORA_POR_DIA = 25m;
        private bool prestamoActivo = false;
        private DateTime fechaLimiteActual;
        private decimal moraAcumulada = 0m;


        private void Form(object sender, EventArgs e)
        {
            LimpiarCamposYEstado(desbloquear: true);
            lblFechaLimite.Text = "Fecha límite:";
            lblResultadoMora.Text = "Retraso: 0 días Mora: RD$ 0.00";
        }

        private void btnPrestar_Click(object sender, EventArgs e)
        {


            if (!ValidarCamposPrestamo())
            {
                MessageBox.Show(
                    "Hay campos inválidos. Revise los indicadores de error.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            int dias = int.Parse(txtDias.Text.Trim());
            DateTime fechaPrestamo = dtpPrestamo.Value.Date;
            fechaLimiteActual = fechaPrestamo.AddDays(dias);

            prestamoActivo = true;
            lblFechaLimite.Text = $"Fecha límite: {fechaLimiteActual:dd/MM/yyyy}";
            lblResultadoMora.Text = "Retraso: 0 días Mora: RD$ 0.00";

            EstablecerBloqueoCampos(bloquear: true);
        }

        private void btnDevolver_Click(object sender, EventArgs e)
        {


            if (!prestamoActivo)
            {
                MessageBox.Show(
                    "No hay un préstamo registrado activo para devolver.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            if (!ValidarFechaDevolucion())
            {
                MessageBox.Show(
                    "Hay campos inválidos. La fecha de devolución no puede ser anterior a la fecha del préstamo.",
                    "Error de validación",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
                return;
            }

            DateTime fechaDevolucion = dtpDevolucion.Value.Date;
            int diasRetraso = (fechaDevolucion - fechaLimiteActual).Days;
            if (diasRetraso < 0)
            {
                diasRetraso = 0;
            }

            decimal moraPagar = diasRetraso * TARIFA_MORA_POR_DIA;

            if (diasRetraso > 0)
            {
                MessageBox.Show(
                    $"El libro se está entregando con {diasRetraso} día(s) de retraso. Mora a pagar: RD${moraPagar:N2}.",
                    "Entrega con retraso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
            }

            DialogResult confirmacion = MessageBox.Show(
                $"¿Confirmar la devolución del libro?\nDías de retraso: {diasRetraso}\nMora a pagar: RD${moraPagar:N2}",
                "Confirmar devolución",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmacion != DialogResult.Yes)
            {
                return;
            }

            moraAcumulada += moraPagar;
            lblResultadoMora.Text = $"Retraso: {diasRetraso} días Mora: RD$ {moraPagar:N2}";

            MessageBox.Show(
                $"Devolución registrada.\nDías de retraso: {diasRetraso}\nMora a pagar: RD${moraPagar:N2}\nMora acumulada cobrada: RD${moraAcumulada:N2}",
                "Detalle de devolución",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );

            prestamoActivo = false;
            EstablecerBloqueoCampos(bloquear: false);
            LimpiarCamposYEstado(desbloquear: true);
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            DialogResult opcion = MessageBox.Show(
                "¿Desea salir de la aplicación?",
                "Confirmar salida",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (opcion == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private bool ValidarCamposPrestamo()
        {
            bool esValido = true;


            string estudiante = txtEstudiante.Text.Trim();
            if (string.IsNullOrWhiteSpace(estudiante) ||
                !estudiante.All(c => char.IsLetter(c) || char.IsWhiteSpace(c)))
            {
                errorProvider1.SetError(txtEstudiante, "Ingrese un nombre válido (sin números ni símbolos).");
                esValido = false;
            }


            string codigo = txtCodigo.Text.Trim();
            if (codigo.Length != 4 || !codigo.All(char.IsDigit))
            {
                errorProvider1.SetError(txtCodigo, "El código debe tener exactamente 4 dígitos.");
                esValido = false;
            }


            if (string.IsNullOrWhiteSpace(txtTitulo.Text))
            {
                errorProvider1.SetError(txtTitulo, "El título del libro no puede estar vacío.");
                esValido = false;
            }


            if (!int.TryParse(txtDias.Text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out int dias) ||
                dias < 1 || dias > 15)
            {
                errorProvider1.SetError(txtDias, "Ingrese un número entero entre 1 y 15.");
                esValido = false;
            }

            return esValido;
        }

        private bool ValidarFechaDevolucion()
        {
            if (dtpDevolucion.Value.Date < dtpPrestamo.Value.Date)
            {
                errorProvider1.SetError(dtpDevolucion, "La fecha de devolución no puede ser anterior a la fecha del préstamo.");
                return false;
            }
            return true;
        }

        private void EstablecerBloqueoCampos(bool bloquear)
        {
            txtEstudiante.Enabled = !bloquear;
            txtCodigo.Enabled = !bloquear;
            txtTitulo.Enabled = !bloquear;
            txtDias.Enabled = !bloquear;
            dtpPrestamo.Enabled = !bloquear;
            btnPrestar.Enabled = !bloquear;
            btnDevolver.Enabled = bloquear;
        }

        private void LimpiarCamposYEstado(bool desbloquear)
        {
            txtEstudiante.Clear();
            txtCodigo.Clear();
            txtTitulo.Clear();
            txtDias.Clear();
            dtpPrestamo.Value = DateTime.Today;
            dtpDevolucion.Value = DateTime.Today;
            errorProvider1.Clear();
            EstablecerBloqueoCampos(!desbloquear);
        }

        private void lblResultadoMora_Click(object sender, EventArgs e)
        {

        }
    }
}

    

