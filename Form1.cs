namespace PilaPalabraInvertida
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
        private void btnInvertir_Click_1(object sender, EventArgs e)
        {
            string palabra = txtPalabra.Text.Trim(); // Nos ayuda para quitar espacios en blanco al inicio y final

            if (string.IsNullOrEmpty(palabra))
            {
                MessageBox.Show("Por favor, escribe una palabra.", "Aviso",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Crear objeto de la clase "CadenaInversor"
            CadenaInversor inversor = new CadenaInversor();

            // Invertir palabra que el usuario ingresó
            string invertida = inversor.Invertir(palabra);

            // Mostrar resultado en MessageBox
            MessageBox.Show("La palabra invertida es: " + invertida,
                            "Resultado", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
