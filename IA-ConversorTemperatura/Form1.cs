using System;
using System.Windows.Forms;

namespace ConversorTemperatura
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConvertir_Click(object sender, EventArgs e)
        {
            // Verificar que solo un campo tenga valor
            int camposConValor = 0;
            if (!string.IsNullOrEmpty(txtCelsius.Text)) camposConValor++;
            if (!string.IsNullOrEmpty(txtFahrenheit.Text)) camposConValor++;
            if (!string.IsNullOrEmpty(txtKelvin.Text)) camposConValor++;

            if (camposConValor != 1)
            {
                MessageBox.Show("Por favor, ingrese un valor en un solo campo", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                if (!string.IsNullOrEmpty(txtCelsius.Text))
                {
                    double celsius = Convert.ToDouble(txtCelsius.Text);
                    double fahrenheit = (celsius * 9 / 5) + 32;
                    double kelvin = celsius + 273.15;

                    txtFahrenheit.Text = fahrenheit.ToString("F2");
                    txtKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrEmpty(txtFahrenheit.Text))
                {
                    double fahrenheit = Convert.ToDouble(txtFahrenheit.Text);
                    double celsius = (fahrenheit - 32) * 5 / 9;
                    double kelvin = celsius + 273.15;

                    txtCelsius.Text = celsius.ToString("F2");
                    txtKelvin.Text = kelvin.ToString("F2");
                }
                else if (!string.IsNullOrEmpty(txtKelvin.Text))
                {
                    double kelvin = Convert.ToDouble(txtKelvin.Text);
                    double celsius = kelvin - 273.15;
                    double fahrenheit = (celsius * 9 / 5) + 32;

                    txtCelsius.Text = celsius.ToString("F2");
                    txtFahrenheit.Text = fahrenheit.ToString("F2");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Por favor, ingrese un valor numérico válido", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtCelsius.Clear();
            txtFahrenheit.Clear();
            txtKelvin.Clear();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}