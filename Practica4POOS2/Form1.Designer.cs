namespace Practica4POOS2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblNombre = new Label();
            lblPuesto = new Label();
            lblTipo = new Label();
            lblDato1 = new Label();
            lblDato2 = new Label();
            txtNombre = new TextBox();
            txtPuesto = new TextBox();
            cboTipo = new ComboBox();
            txtDato1 = new TextBox();
            txtDato2 = new TextBox();
            btnAgregar = new Button();
            btnResumen = new Button();
            btnLimpiar = new Button();
            lblLista = new Label();
            lstEmpleados = new ListBox();

            // ---- Labels y TextBoxes principales ----
            lblNombre.Text = "Nombre:";
            lblNombre.Location = new Point(10, 15);
            lblNombre.Size = new Size(80, 20);

            txtNombre.Location = new Point(100, 12);
            txtNombre.Size = new Size(180, 23);

            lblPuesto.Text = "Puesto:";
            lblPuesto.Location = new Point(10, 48);
            lblPuesto.Size = new Size(80, 20);

            txtPuesto.Location = new Point(100, 45);
            txtPuesto.Size = new Size(180, 23);

            lblTipo.Text = "Tipo:";
            lblTipo.Location = new Point(10, 81);
            lblTipo.Size = new Size(80, 20);

            cboTipo.Location = new Point(100, 78);
            cboTipo.Size = new Size(180, 23);
            cboTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            cboTipo.Items.Add("Empleado Fijo");
            cboTipo.Items.Add("Empleado Freelance");
            cboTipo.SelectedIndexChanged += new EventHandler(cboTipo_SelectedIndexChanged);

            // ---- Labels y TextBoxes dinámicos ----
            lblDato1.Text = "";
            lblDato1.Location = new Point(10, 114);
            lblDato1.Size = new Size(110, 20);
            lblDato1.Visible = false;

            txtDato1.Location = new Point(130, 111);
            txtDato1.Size = new Size(150, 23);
            txtDato1.Visible = false;

            lblDato2.Text = "";
            lblDato2.Location = new Point(10, 147);
            lblDato2.Size = new Size(110, 20);
            lblDato2.Visible = false;

            txtDato2.Location = new Point(130, 144);
            txtDato2.Size = new Size(150, 23);
            txtDato2.Visible = false;

            // ---- Botones ----
            btnAgregar.Text = "Agregar";
            btnAgregar.Location = new Point(10, 185);
            btnAgregar.Size = new Size(90, 30);
            btnAgregar.Click += new EventHandler(btnAgregar_Click);

            btnResumen.Text = "Ver Nómina";
            btnResumen.Location = new Point(115, 185);
            btnResumen.Size = new Size(90, 30);
            btnResumen.Click += new EventHandler(btnResumen_Click);

            btnLimpiar.Text = "Limpiar";
            btnLimpiar.Location = new Point(220, 185);
            btnLimpiar.Size = new Size(90, 30);
            btnLimpiar.Click += new EventHandler(btnLimpiar_Click);

            // ---- ListBox ----
            lblLista.Text = "Empleados registrados:";
            lblLista.Location = new Point(10, 230);
            lblLista.Size = new Size(160, 20);

            lstEmpleados.Location = new Point(10, 253);
            lstEmpleados.Size = new Size(580, 150);
            lstEmpleados.HorizontalScrollbar = true;

            // ---- Form ----
            this.Text = "Empleados - Herencia y Polimorfismo";
            this.Size = new Size(620, 460);
            this.StartPosition = FormStartPosition.CenterScreen;

            this.Controls.Add(lblNombre);
            this.Controls.Add(txtNombre);
            this.Controls.Add(lblPuesto);
            this.Controls.Add(txtPuesto);
            this.Controls.Add(lblTipo);
            this.Controls.Add(cboTipo);
            this.Controls.Add(lblDato1);
            this.Controls.Add(txtDato1);
            this.Controls.Add(lblDato2);
            this.Controls.Add(txtDato2);
            this.Controls.Add(btnAgregar);
            this.Controls.Add(btnResumen);
            this.Controls.Add(btnLimpiar);
            this.Controls.Add(lblLista);
            this.Controls.Add(lstEmpleados);
        }

        // Declaración de controles
        private Label lblNombre, lblPuesto, lblTipo, lblDato1, lblDato2, lblLista;
        private TextBox txtNombre, txtPuesto, txtDato1, txtDato2;
        private ComboBox cboTipo;
        private Button btnAgregar, btnResumen, btnLimpiar;
        private ListBox lstEmpleados;
    }
}
