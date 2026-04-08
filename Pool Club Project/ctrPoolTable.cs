using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace Pool_Club_Project
{
    public partial class ctrPoolTable : UserControl
    {
        public class TableCompletedEventArgs : EventArgs
        {
            public string PlayerName { get; }
            public string TableTitle { get; }
            public string TimeText { get; }
            public int TimeInSeconds { get; }
            public float RatePerHuor { get; }
            public float TotalFees { get; }

            public TableCompletedEventArgs(string PlayerName, string TableTitle, string TimeText, int TimeInSeconds, float RatePerHuor, float TotalFees)
            {
                this.PlayerName = PlayerName;
                this.TableTitle = TableTitle;
                this.TimeText = TimeText;
                this.TimeInSeconds = TimeInSeconds;
                this.RatePerHuor = RatePerHuor;
                this.TotalFees = TotalFees;
            }
        }


        public event EventHandler<TableCompletedEventArgs> OnGameCompleted;

        void RaiseOnTableCompleted(string PlayerName, string TableTitle, string TimeText, int TimeInSeconds, float RatePerHuor, float TotalFees)
        {
            RaiseOnTableCompleted(new TableCompletedEventArgs(PlayerName, TableTitle, TimeText, TimeInSeconds, RatePerHuor, TotalFees));
        }

        void RaiseOnTableCompleted(TableCompletedEventArgs e)
        {
            OnGameCompleted?.Invoke(this, e);

        }

        public event EventHandler OnGameStarts;


        void RaiseOnTableStarts()
        {
            OnGameStarts?.Invoke(this, EventArgs.Empty);

        }

        // Private data member that backs the EndColor property.  
        private string _TableTitle = "Table";


        // The Category attribute tells the designer to display  
        // it in the Flash grouping.
        // The Description attribute provides a description of  
        // the property.
        [
        Category("Pool Config"),
        Description("The table Name.")
        ]
        // The public property EndColor accesses endColor.  
        public string TableTitle
        {
            get
            {
                return _TableTitle;
            }
            set
            {
                _TableTitle = value;

                gbTable.Text = value;

                // The Invalidate method calls the OnPaint method, which redraws
                // the control.  
                Invalidate();
            }
        }


        private string _TablePlayer = "Player";
        [
        Category("Pool Config"),
        Description("The Player Name.")
        ]

        public string TablePlayer
        {
            get
            {
                return _TablePlayer;
            }
            set
            {
                _TablePlayer = value;

                lblPlayerName.Text = value;

                // The Invalidate method calls the OnPaint method, which redraws
                // the control.  
                Invalidate();
            }
        }


        private float _HourlyRate = 10.00F;

        [
        Category("Pool Config"),
        Description("Rate Per Hour.")
        ]
        public float HourlyRate
        {
            get
            {
                return _HourlyRate;
            }
            set
            {
                _HourlyRate = value;

            }
        }

        public ctrPoolTable()
        {
            InitializeComponent();
            //ApplyModernStyle();
            ApplyColorTheme();
        }


        private int _seconds = 0;

        private void timer1_Tick(object sender, System.EventArgs e)
        {
            _seconds++;

            TimeSpan time = TimeSpan.FromSeconds(_seconds);
            string str = time.ToString(@"hh\:mm\:ss");
            lblTime.Text = str;
            lblTime.Refresh();


        }

        private void btnStart_Click(object sender, System.EventArgs e)
        {
            RaiseOnTableStarts();

            timer1.Start();
            lblTime.ForeColor = Color.GreenYellow;
            btnStart.Enabled = false;


        }


        private void btnEnd_Click(object sender, System.EventArgs e)
        {
            timer1.Stop();
            float TotalFees = ((float)_seconds / 60 / 60) * _HourlyRate;
            RaiseOnTableCompleted(_TablePlayer, _TableTitle, lblTime.Text, _seconds, _HourlyRate, TotalFees);

            gbTable.Text = "Table";
            lblPlayerName.Text = "Player";
            lblTime.Text = "00:00:00";
            btnStart.Text = "Start";
            _seconds = 0;
            btnStart.Enabled = true;


        }

        private void ApplyColorTheme()
        {
            // الخلفية العامة
            this.BackColor = Color.FromArgb(10, 10, 10);

            // GroupBox
            gbTable.BackColor = Color.FromArgb(25, 25, 25);
            gbTable.ForeColor = Color.Gold;

            // اسم اللاعب
            lblPlayerName.ForeColor = Color.LightGray;

            // الوقت (ستايل شاشة رقمية)
            lblTime.ForeColor = Color.LimeGreen;
            lblTime.BackColor = Color.Black;

            // زر Start / Stop
            btnStart.BackColor = Color.FromArgb(0, 150, 0);
            btnStart.ForeColor = Color.White;
            btnStart.FlatStyle = FlatStyle.Flat;
            btnStart.FlatAppearance.BorderSize = 0;

            // زر End
            btnEnd.BackColor = Color.FromArgb(180, 30, 30);
            btnEnd.ForeColor = Color.White;
            btnEnd.FlatStyle = FlatStyle.Flat;
            btnEnd.FlatAppearance.BorderSize = 0;

            // Hover Effects 🔥
            btnStart.MouseEnter += (s, e) => btnStart.BackColor = Color.FromArgb(0, 200, 0);
            btnStart.MouseLeave += (s, e) => btnStart.BackColor = Color.FromArgb(0, 150, 0);

            btnEnd.MouseEnter += (s, e) => btnEnd.BackColor = Color.FromArgb(220, 50, 50);
            btnEnd.MouseLeave += (s, e) => btnEnd.BackColor = Color.FromArgb(180, 30, 30);

            // تحسين الصورة
            pictureBox1.BackColor = Color.Transparent;
        }
    }
}
