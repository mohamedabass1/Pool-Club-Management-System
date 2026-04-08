using System.Drawing;
using System.Windows.Forms;

namespace Pool_Club_Project
{


    public partial class frmCheckout : Form
    {
        public frmCheckout(string PlayerName, string TableTitle, string TimeText, float RatePerHuor, float TotalFees)
        {
            InitializeComponent();
            AddHeader();

            lblPlayerName.Text = PlayerName;
            lblTableName.Text = TableTitle;
            lblSpentTime.Text = TimeText;
            lblRatePerHour.Text = RatePerHuor.ToString();
            lblTotalFees.Text = TotalFees.ToString("0.00");
        }
        private void AddHeader()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 50;
            header.BackColor = Color.FromArgb(0, 100, 0); // أخضر بلياردو

            Label title = new Label();
            title.Text = "POOL CLUB BILL";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleCenter;

            header.Controls.Add(title);
            this.Controls.Add(header);
            header.BringToFront();
        }

        private void btnCheckout_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }

        private void frmCheckout_Load(object sender, System.EventArgs e)
        {
            ApplyModernStyle();
        }

        private void ApplyModernStyle()
        {
            // الخلفية
            this.BackColor = Color.FromArgb(15, 15, 15);
            this.ForeColor = Color.White;

            // GroupBox
            groupBox1.BackColor = Color.FromArgb(25, 25, 25);
            groupBox1.ForeColor = Color.Gold;
            groupBox1.Font = new Font("Segoe UI", 11, FontStyle.Bold);

            // Labels العناوين
            foreach (Control ctrl in groupBox1.Controls)
            {
                if (ctrl is Label lbl)
                {
                    if (lbl.Text.Contains(":")) // العناوين
                    {
                        lbl.ForeColor = Color.LightGray;
                        lbl.Font = new Font("Segoe UI", 10, FontStyle.Bold);
                    }
                    else // القيم
                    {
                        lbl.ForeColor = Color.White;
                        lbl.Font = new Font("Consolas", 12, FontStyle.Bold);
                    }
                }
            }

            // السعر النهائي 💰
            lblTotalFees.ForeColor = Color.LimeGreen;
            lblTotalFees.Font = new Font("Consolas", 16, FontStyle.Bold);

            // زر Checkout
            btnCheckout.BackColor = Color.FromArgb(0, 120, 215);
            btnCheckout.ForeColor = Color.White;
            btnCheckout.FlatStyle = FlatStyle.Flat;
            btnCheckout.FlatAppearance.BorderSize = 0;
            btnCheckout.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Hover effect 🔥
            btnCheckout.MouseEnter += (s, e) => btnCheckout.BackColor = Color.FromArgb(0, 160, 255);
            btnCheckout.MouseLeave += (s, e) => btnCheckout.BackColor = Color.FromArgb(0, 120, 215);

            // تحسين النص السفلي
            label6.ForeColor = Color.Gold;
        }
    }



}
