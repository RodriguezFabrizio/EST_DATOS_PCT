namespace EST_DATOS_PCT_2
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
            l.Mostrar(listBox1);
            BoxNum.Clear();
        }
    }
}
