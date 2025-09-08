namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void kilepToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //Form1 f = new Form1();
            // f.Close();
            System.Windows.Forms.Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            string[] r = new string[4] { textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text };
        }

        private void button1_Click(object sender, EventArgs e)
        {
            List<int> tt = idbacklb(textBox2.Text);
            listBox2.Items.Clear();
            for(int i=0; i < tt.Count; i++)
            {
                listBox2.Items.Add(listBox1.Items[tt[i]].ToString().Split(',')[0]);
            }
        }

        private void fajlToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog faj = new OpenFileDialog();
            faj.ShowDialog(this);
            string fajut = faj.FileName;
            List<bco> ll = beolvfajj(fajut);
            for (int i = 0; i < ll.Count(); i++)
            {
                listBox1.Items.Add(ll[i].ToString());
            }

        }
        static List<bco> beolvfajj(string ut)
        {

            List<bco> lb = new List<bco> { };
            StreamReader sr = new StreamReader(ut);
            sr.ReadLine();
            while (!sr.EndOfStream)
            {
                string line = sr.ReadLine();
                lb.Add(new bco(line));

            }
            return lb;

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            /* if (listBox1.SelectedItem.ToString().Split(", ").Length==4) {
                 string[] tempa = listBox1.SelectedItem.ToString().Split(", ");
                // label4.Text= tempa.Count().ToString(); label2.Text = listBox1.SelectedItem.ToString();
                 textBox1.Text = tempa[0]; textBox2.Text = tempa[1]; textBox3.Text = tempa[2]; textBox4.Text=tempa[3];



             }
             else
             {
                 label1.Text = listBox1.SelectedIndex.ToString();
             }*/
            string[] tempa = listBox1.SelectedItem.ToString().Split(", ");
            // label4.Text= tempa.Count().ToString(); label2.Text = listBox1.SelectedItem.ToString();
            textBox1.Text = tempa[0]; textBox2.Text = tempa[1]; textBox3.Text = tempa[2]; textBox4.Text = tempa[3];

        }
        List<int> idbacklb(string s) // pl 2. sor visszaad 3. sor 4. sor ugyanaz prog ezert idbacklb(2)==3,4
        {
            List<int> rt = new List<int> { };
            string[] tempa = listBox1.SelectedItem.ToString().Split(", ");
            int tid = listBox1.SelectedIndex;
            for (int i=0; i < listBox1.Items.Count; i++)
            {
                if (listBox1.Items[i].ToString().Contains(s))
                {
                    if (i != tid) { rt.Add(i); }
                }
            }
            return rt;
        }
    }
}
