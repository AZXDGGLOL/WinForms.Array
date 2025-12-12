namespace WinForms.Array
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string[] data = textBox1.Lines;
            int[] numbers = new int[data.Length];
            for (int i = 0; i < data.Length; i++)
            {
                if (int.TryParse(data[i], out int num))
                {
                    numbers[i] = num;
                }
                else
                {
                    numbers[1] = 0;
                }

            }

            int sum = 0;
            for (int i = 0; i < numbers.Length; i++)
            {
                sum += numbers[i];
            }
            
            double average = (double)sum / numbers.Length;
            labelcount.Text = $"จำนวนข้อมูล: {numbers.Length}";
            labelsum.Text = $"ผลรวม: {sum}";
            labelavg.Text = $"ค่าเฉลี่ย: {average:F2}";
        }
    }
}
