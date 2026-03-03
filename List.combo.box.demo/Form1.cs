namespace List.combo.box.demo
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            label1.Text = "Du har valt " + listBox1.SelectedItem.ToString();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            label2.Text = "Du har valt " + comboBox1.SelectedItem.ToString();
        }
    }
}
