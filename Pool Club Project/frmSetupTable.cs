using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pool_Club_Project
{
    public partial class frmSetupTable : Form
    {
        string _PlayerName = "";
        string _TableName = "";
        float _RatePerHour = 0;
        public string PlayerName { get { return _PlayerName; } }
        public string TableTitle { get { return _TableName; } }
        public float RatePerHour { get { return _RatePerHour; } }

        public frmSetupTable()
        {
            InitializeComponent();
            ApplyModernStyle();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {

            if (!this.ValidateChildren())
            {
                MessageBox.Show("Same fields are not valid! put the mouse over the red icon(s) to see error",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _PlayerName = txtPlayerName.Text;
            _TableName = txtTableTitle.Text;
            _RatePerHour = Convert.ToSingle(txtHourlyRate.Text);

            this.Close();

        }

        private void txtPlayerName_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtPlayerName.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtPlayerName, "This Player Name is required");
            }
            else
            {
                errorProvider1.SetError(txtPlayerName, null);
                //e.Cancel = false;
            }
        }

        private void txtTableTitle_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtTableTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtTableTitle, "This Table Title is required");
            }
            else
            {
                errorProvider1.SetError(txtTableTitle, null);
                //e.Cancel = false;
            }
        }

        private void txtHourlyRate_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtHourlyRate.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtHourlyRate, "This Hoyrly Rate is required");
            }
            else
            {
                errorProvider1.SetError(txtHourlyRate, null);
                //e.Cancel = false;
            }
        }

        private void txtHourlyRate_KeyPress(object sender, KeyPressEventArgs e)
        {
            // chick if the pressed Key is Enter (Key char 13)
            if (e.KeyChar == (char)13)
            {
                btnSave.PerformClick();
            }

            e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void frmSetupTable_Load(object sender, EventArgs e)
        {

        }

        private void ApplyModernStyle()
        {
            // الفورم
            this.BackColor = Color.FromArgb(20, 20, 20);
            this.ForeColor = Color.White;

            // العنوان (Header)
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 50;
            header.BackColor = Color.FromArgb(0, 100, 0);

            Label title = new Label();
            title.Text = "SETUP TABLE";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleCenter;

            header.Controls.Add(title);
            this.Controls.Add(header);
            header.BringToFront();

            // TextBoxes
            StyleTextBox(txtPlayerName);
            StyleTextBox(txtTableTitle);
            StyleTextBox(txtHourlyRate);

            // Labels
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Label lbl)
                {
                    lbl.ForeColor = Color.LightGray;
                }
            }

            // زر الحفظ
            btnSave.BackColor = Color.FromArgb(0, 150, 0);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Font = new Font("Segoe UI", 10, FontStyle.Bold);

            // Hover effect 🔥
            btnSave.MouseEnter += (s, e) => btnSave.BackColor = Color.FromArgb(0, 200, 0);
            btnSave.MouseLeave += (s, e) => btnSave.BackColor = Color.FromArgb(0, 150, 0);
        }

        private void StyleTextBox(TextBox txt)
        {
            txt.BackColor = Color.FromArgb(30, 30, 30);
            txt.ForeColor = Color.White;
            txt.BorderStyle = BorderStyle.FixedSingle;
        }
    }
}
