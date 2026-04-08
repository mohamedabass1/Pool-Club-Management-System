using System;
using System.Drawing;
using System.Windows.Forms;

namespace Pool_Club_Project
{
    public partial class Main : Form
    {
        public Main()
        {
            InitializeComponent();
            ApplyMainTheme();
            AddHeader();
        }



        private void Main_Load(object sender, System.EventArgs e)
        {
            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is ctrPoolTable table)
                {
                    table.OnGameStarts += Table_OnGameStarts;
                    table.OnGameCompleted += Table_OnGameCompleted;
                }
            }

        }

        private void Table_OnGameStarts(object sender, EventArgs e)
        {
            ctrPoolTable table = sender as ctrPoolTable;

            frmSetupTable frm = new frmSetupTable();
            frm.ShowDialog();


            table.TablePlayer = frm.PlayerName;
            table.TableTitle = frm.TableTitle;
            table.HourlyRate = frm.RatePerHour;
        }

        private void Table_OnGameCompleted(object sender, ctrPoolTable.TableCompletedEventArgs e)
        {
            frmCheckout frm = new frmCheckout(
                e.PlayerName,
                e.TableTitle,
                e.TimeText,
                e.RatePerHuor,
                e.TotalFees
            );

            frm.ShowDialog();
        }


        // UI Enhacement
        #region
        private void ApplyMainTheme()
        {
            // الخلفية العامة للفورم
            this.BackColor = Color.FromArgb(10, 10, 10);
            this.ForeColor = Color.White;

            // عنوان الفورم
            this.Text = "🎱 Pool Club Management";

            // تحسين الخط العام (اختياري)
            this.Font = new Font("Segoe UI", 8, FontStyle.Regular);

            // إضافة Border خفيف داخلي (إحساس احترافي)
            this.Padding = new Padding(10);

            // المرور على كل الكنترولات داخل الفورم
            foreach (Control ctrl in this.Controls)
            {
                StyleControl(ctrl);
            }
        }
        private void StyleControl(Control ctrl)
        {
            // إذا كان PoolTable → لا تغيّر كثير (لأنه عنده Theme خاص)
            if (ctrl is ctrPoolTable)
            {
                ctrl.BackColor = Color.FromArgb(20, 20, 20);
            }

            // لو Panel أو Layout
            if (ctrl is Panel || ctrl is TableLayoutPanel)
            {
                ctrl.BackColor = Color.FromArgb(15, 15, 15);
            }

            // تطبيق Recursion على العناصر الداخلية
            foreach (Control child in ctrl.Controls)
            {
                StyleControl(child);
            }
        }

        private void AddHeader()
        {
            Panel header = new Panel();
            header.Dock = DockStyle.Top;
            header.Height = 50;
            header.BackColor = Color.FromArgb(0, 100, 0); // أخضر بلياردو

            Label title = new Label();
            title.Text = "POOL CLUB SYSTEM";
            title.ForeColor = Color.White;
            title.Font = new Font("Segoe UI", 14, FontStyle.Bold);
            title.Dock = DockStyle.Fill;
            title.TextAlign = ContentAlignment.MiddleCenter;

            header.Controls.Add(title);
            this.Controls.Add(header);
            header.BringToFront();
        }

        #endregion



    }
}
