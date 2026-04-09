namespace EST_DATOS_PCT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Lista l = new Lista();
        private void BtnInsertar_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            l.insertar(int.Parse(BoxNum.Text));
            l.mostrar(listBox1);
            BoxNum.Clear();
        }

        private void BtnEliminar_Click(object sender, EventArgs e)
        {
            l.eliminar(int.Parse(BoxNum.Text));
            listBox1.Items.Clear();
            l.mostrar(listBox1);
                BoxNum.Clear();
        }
    }
}
