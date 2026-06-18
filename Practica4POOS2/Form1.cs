namespace Practica4POOS2
{
    public partial class Form1 : Form
       {
        // Lista de tipo Empleado (puede guardar Fijo y Freelance)
        List<Empleado> listaEmpleados = new List<Empleado>();

        public Form1()
        {
            InitializeComponent();
        }

        // Mostrar u ocultar campos según el tipo de empleado
        private void cboTipo_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool esFijo      = cboTipo.SelectedIndex == 0;
            bool esFreelance = cboTipo.SelectedIndex == 1;

            lblDato1.Text    = esFijo ? "Sueldo Base:" : "Horas trabajadas:";
            lblDato2.Text    = esFijo ? "Bonificación:" : "Pago por hora:";

            lblDato1.Visible = esFijo || esFreelance;
            lblDato2.Visible = esFijo || esFreelance;
            txtDato1.Visible = esFijo || esFreelance;
            txtDato2.Visible = esFijo || esFreelance;
        }

        // Botón Agregar
        private void btnAgregar_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtNombre.Text) ||
                string.IsNullOrEmpty(txtPuesto.Text) ||
                string.IsNullOrEmpty(txtDato1.Text)  ||
                string.IsNullOrEmpty(txtDato2.Text)  ||
                cboTipo.SelectedIndex == -1)
            {
                MessageBox.Show("Llena todos los campos.");
                return;
            }

            Empleado empleado;

            if (cboTipo.SelectedIndex == 0) // Fijo
            {
                empleado = new EmpleadoFijo(
                    txtNombre.Text,
                    txtPuesto.Text,
                    double.Parse(txtDato1.Text),
                    double.Parse(txtDato2.Text)
                );
            }
            else // Freelance
            {
                empleado = new EmpleadoFreelance(
                    txtNombre.Text,
                    txtPuesto.Text,
                    int.Parse(txtDato1.Text),
                    double.Parse(txtDato2.Text)
                );
            }

            listaEmpleados.Add(empleado);
            lstEmpleados.Items.Add(empleado.ObtenerInfo());

            txtNombre.Clear();
            txtPuesto.Clear();
            txtDato1.Clear();
            txtDato2.Clear();
            txtNombre.Focus();
        }

        // Botón Resumen — aquí se ve el polimorfismo en acción
        private void btnResumen_Click(object sender, EventArgs e)
        {
            if (listaEmpleados.Count == 0)
            {
                MessageBox.Show("No hay empleados registrados.");
                return;
            }

            double totalNomina = 0;

            // Recorremos la lista de Empleado y cada uno calcula su sueldo diferente
            foreach (Empleado emp in listaEmpleados)
            {
                totalNomina += emp.CalcularSueldo(); // Polimorfismo aquí
            }

            MessageBox.Show($"Total empleados: {listaEmpleados.Count}\n" +
                            $"Nómina total: ${Math.Round(totalNomina, 2)}");
        }

        // Botón Limpiar
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            listaEmpleados.Clear();
            lstEmpleados.Items.Clear();
            txtNombre.Clear();
            txtPuesto.Clear();
            txtDato1.Clear();
            txtDato2.Clear();
            cboTipo.SelectedIndex = -1;
            lblDato1.Visible = false;
            lblDato2.Visible = false;
            txtDato1.Visible = false;
            txtDato2.Visible = false;
        }
    }
}