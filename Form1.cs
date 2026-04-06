using System.Collections;
namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        ArrayList sehirler = new ArrayList();

        //metot
        public void Listele()
        {
            listBox1.Items.Clear();
            foreach (var item in sehirler)
            {
                listBox1.Items.Add(item);
            }
        }
        public Form1()
        {
            InitializeComponent();
        }

        //listeye ekleme
        private void button1_Click(object sender, EventArgs e)
        {
            sehirler.Add(textBox1.Text).ToString();

            listBox1.Items.Clear();

            textBox1.Clear();
            Listele();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int indexNo = listBox1.SelectedIndex;
            sehirler.Insert(indexNo, textBox1.Text);
            //ınstert araya eklemedir.
            Listele();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            int indexNo = listBox1.SelectedIndex;
            sehirler[indexNo] = textBox1.Text;
            Listele();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int indexNo = listBox1.SelectedIndex;
            sehirler.RemoveAt(indexNo);
            Listele();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (sehirler.Contains(textBox1.Text))
            {
                label1.Text = "Bu şehir listede var.";
                listBox1.SelectedIndex = sehirler.IndexOf(textBox1.Text);
            }
            else
            {
                label1.Text = "Bu şehir listede yok.";
            }
        }
    }
}
