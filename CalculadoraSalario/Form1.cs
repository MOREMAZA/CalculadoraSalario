using System;
using System.Drawing;
using System.Windows.Forms;

namespace CalculadoraSalario
{
    public partial class Form1 : Form
    {
        private TextBox? txtNombre;
        private TextBox? txtApellido;
        private TextBox? txtHorasTrabajadas;
        private TextBox? txtPagoPorHora;
        private TextBox? txtSalarioBruto;
        private TextBox? txtDescuento;
        private TextBox? txtSalarioNeto;
        private Button? btnCalcular;
        private Button? btnLimpiar;
        private Button? btnSalir;
        private Label? label1, label2, label3, label4, label5, label6, label7;

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            // Configurar el formulario
            this.SuspendLayout();
            this.Text = "Calculadora de Salario Neto";
            this.Size = new Size(450, 400);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Crear controles
            CrearControles();

            // Agregar controles al formulario
            AgregarControles();

            this.ResumeLayout(false);
        }

        private void CrearControles()
        {
            // Labels
            label1 = new Label { Text = "Nombre:", Location = new Point(30, 30), Size = new Size(120, 20) };
            label2 = new Label { Text = "Apellido:", Location = new Point(30, 60), Size = new Size(120, 20) };
            label3 = new Label { Text = "Horas Trabajadas:", Location = new Point(30, 90), Size = new Size(120, 20) };
            label4 = new Label { Text = "Pago por Hora:", Location = new Point(30, 120), Size = new Size(120, 20) };
            label5 = new Label { Text = "Salario Bruto:", Location = new Point(30, 160), Size = new Size(120, 20) };
            label6 = new Label { Text = "Descuento (20%):", Location = new Point(30, 190), Size = new Size(120, 20) };
            label7 = new Label { Text = "Salario Neto:", Location = new Point(30, 220), Size = new Size(120, 20) };

            // TextBoxes
            txtNombre = new TextBox { Location = new Point(160, 30), Size = new Size(200, 23) };
            txtApellido = new TextBox { Location = new Point(160, 60), Size = new Size(200, 23) };
            txtHorasTrabajadas = new TextBox { Location = new Point(160, 90), Size = new Size(100, 23) };
            txtPagoPorHora = new TextBox { Location = new Point(160, 120), Size = new Size(100, 23) };
            txtSalarioBruto = new TextBox { Location = new Point(160, 160), Size = new Size(150, 23), ReadOnly = true };
            txtDescuento = new TextBox { Location = new Point(160, 190), Size = new Size(150, 23), ReadOnly = true };
            txtSalarioNeto = new TextBox { Location = new Point(160, 220), Size = new Size(150, 23), ReadOnly = true };

            // Botones
            btnCalcular = new Button { Text = "Calcular", Location = new Point(80, 270), Size = new Size(80, 30) };
            btnLimpiar = new Button { Text = "Limpiar", Location = new Point(170, 270), Size = new Size(80, 30) };
            btnSalir = new Button { Text = "Salir", Location = new Point(260, 270), Size = new Size(80, 30) };

            // Eventos
            btnCalcular.Click += BtnCalcular_Click;
            btnLimpiar.Click += BtnLimpiar_Click;
            btnSalir.Click += BtnSalir_Click;
        }

        private void AgregarControles()
        {
            if (label1 != null) this.Controls.Add(label1);
            if (label2 != null) this.Controls.Add(label2);
            if (label3 != null) this.Controls.Add(label3);
            if (label4 != null) this.Controls.Add(label4);
            if (label5 != null) this.Controls.Add(label5);
            if (label6 != null) this.Controls.Add(label6);
            if (label7 != null) this.Controls.Add(label7);
            
            if (txtNombre != null) this.Controls.Add(txtNombre);
            if (txtApellido != null) this.Controls.Add(txtApellido);
            if (txtHorasTrabajadas != null) this.Controls.Add(txtHorasTrabajadas);
            if (txtPagoPorHora != null) this.Controls.Add(txtPagoPorHora);
            if (txtSalarioBruto != null) this.Controls.Add(txtSalarioBruto);
            if (txtDescuento != null) this.Controls.Add(txtDescuento);
            if (txtSalarioNeto != null) this.Controls.Add(txtSalarioNeto);
            
            if (btnCalcular != null) this.Controls.Add(btnCalcular);
            if (btnLimpiar != null) this.Controls.Add(btnLimpiar);
            if (btnSalir != null) this.Controls.Add(btnSalir);
        }

        private void BtnCalcular_Click(object? sender, EventArgs e)
        {
            try
            {
                // Validar campos obligatorios
                if (txtNombre == null || txtApellido == null || 
                    string.IsNullOrWhiteSpace(txtNombre.Text) || 
                    string.IsNullOrWhiteSpace(txtApellido.Text))
                {
                    MessageBox.Show("Por favor, ingrese nombre y apellido.");
                    return;
                }

                if (txtHorasTrabajadas == null || txtPagoPorHora == null || 
                    string.IsNullOrWhiteSpace(txtHorasTrabajadas.Text) || 
                    string.IsNullOrWhiteSpace(txtPagoPorHora.Text))
                {
                    MessageBox.Show("Por favor, ingrese las horas trabajadas y el pago por hora.");
                    return;
                }

                double horas = Convert.ToDouble(txtHorasTrabajadas.Text);
                double pago = Convert.ToDouble(txtPagoPorHora.Text);

                if (horas < 0 || pago < 0)
                {
                    MessageBox.Show("Los valores no pueden ser negativos.");
                    return;
                }

                double salarioBruto = horas * pago;
                double descuento = 0.2 * salarioBruto;
                double salarioNeto = salarioBruto - descuento;

                if (txtSalarioBruto != null) txtSalarioBruto.Text = salarioBruto.ToString("C2");
                if (txtDescuento != null) txtDescuento.Text = descuento.ToString("C2");
                if (txtSalarioNeto != null) txtSalarioNeto.Text = salarioNeto.ToString("C2");

                // Mostrar mensaje con nombre completo
                string nombreCompleto = $"{txtNombre.Text} {txtApellido.Text}";
                MessageBox.Show($"Cálculo completado para: {nombreCompleto}\n" +
                              $"Salario Neto: {salarioNeto.ToString("C2")}", 
                              "Cálculo Exitoso");
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese valores numéricos válidos en horas y pago.");
            }
        }

        private void BtnLimpiar_Click(object? sender, EventArgs e)
        {
            if (txtNombre != null) txtNombre.Clear();
            if (txtApellido != null) txtApellido.Clear();
            if (txtHorasTrabajadas != null) txtHorasTrabajadas.Clear();
            if (txtPagoPorHora != null) txtPagoPorHora.Clear();
            if (txtSalarioBruto != null) txtSalarioBruto.Clear();
            if (txtDescuento != null) txtDescuento.Clear();
            if (txtSalarioNeto != null) txtSalarioNeto.Clear();
            if (txtNombre != null) txtNombre.Focus();
        }

        private void BtnSalir_Click(object? sender, EventArgs e)
        {
            // Preguntar antes de salir
            DialogResult resultado = MessageBox.Show(
                "¿Está seguro que desea salir de la aplicación?", 
                "Confirmar Salida", 
                MessageBoxButtons.YesNo, 
                MessageBoxIcon.Question);

            if (resultado == DialogResult.Yes)
            {
                Application.Exit();
            }
        }
    }
}