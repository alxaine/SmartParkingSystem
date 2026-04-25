using System;
using System.Drawing;
using System.Windows.Forms;

namespace SmartParkingSystem
{
    public partial class Form1 : Form
    {
        string selectedSlot = "";

        public Form1()
        {
            InitializeComponent();
            GenerateSlots();
        }

        void GenerateSlots()
        {
            int x = 10, y = 20;
            char row = 'A';

            for (int i = 0; i < 7; i++)
            {
                for (int j = 1; j <= 5; j++)
                {
                    Button btn = new Button();
                    btn.Text = row + j.ToString();
                    btn.Size = new Size(45, 35);
                    btn.Location = new Point(x, y);
                    btn.BackColor = Color.LimeGreen;

                    btn.Click += (s, e) =>
                    {
                        selectedSlot = btn.Text;
                        txtSlot.Text = selectedSlot;
                        btn.BackColor = Color.Red;
                    };

                    panelSlots.Controls.Add(btn);
                    x += 50;
                }
                x = 10;
                y += 45;
                row++;
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            ParkingRecord rec = new ParkingRecord(
                txtPlate.Text,
                cmbVehicle.Text,
                int.Parse(txtHours.Text),
                txtSlot.Text
            );

            txtTotal.Text = rec.TotalFee.ToString();
            lblInfo.Text = $"Plate: {rec.PlateNumber}\nVehicle: {rec.VehicleType}\nHours: {rec.HoursParked}\nSlot: {rec.SlotNumber}";
        }

        private void btnPay_Click(object sender, EventArgs e)
        {
            ParkingRecord rec = new ParkingRecord(
                txtPlate.Text,
                cmbVehicle.Text,
                int.Parse(txtHours.Text),
                txtSlot.Text
            );

            double total = rec.TotalFee;

            if (cmbDiscount.Text != "None")
                total = rec.ApplyDiscount(cmbDiscount.Text);

            double pay = double.Parse(txtPayment.Text);
            txtChange.Text = (pay - total).ToString();
            txtTotal.Text = total.ToString();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtPlate.Clear();
            txtHours.Clear();
            txtSlot.Clear();
            txtTotal.Clear();
            txtPayment.Clear();
            txtChange.Clear();
            lblInfo.Text = "";
        }
    }
}