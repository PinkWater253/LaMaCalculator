namespace LaMaCalculator
{
    public partial class Form1 : Form
    {
        private readonly LaMaLogic logic = new LaMaLogic();
        public Form1()
        {
            InitializeComponent();
        }

        //Nút chuyển đổi
        private void button1_Click(object sender, EventArgs e)
        {
            if(!logic.KiemTraSoLaMa(textBox1.Text))
            {
                MessageBox.Show("Số La Mã không hợp lệ. Vui lòng nhập lại", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                textBox2.Text = logic.ChuyenDoiSoLaMa(textBox1.Text.ToCharArray()).ToString();

            }
        }
    }
}
