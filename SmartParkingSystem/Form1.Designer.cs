namespace SmartParkingSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.TextBox txtPlate;
        private System.Windows.Forms.ComboBox cmbVehicle;
        private System.Windows.Forms.TextBox txtHours;
        private System.Windows.Forms.TextBox txtSlot;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Panel panelSlots;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.TextBox txtTotal;
        private System.Windows.Forms.ComboBox cmbDiscount;
        private System.Windows.Forms.TextBox txtPayment;
        private System.Windows.Forms.TextBox txtChange;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Button btnClear;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtPlate = new System.Windows.Forms.TextBox();
            this.cmbVehicle = new System.Windows.Forms.ComboBox();
            this.txtHours = new System.Windows.Forms.TextBox();
            this.txtSlot = new System.Windows.Forms.TextBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.panelSlots = new System.Windows.Forms.Panel();
            this.lblInfo = new System.Windows.Forms.Label();
            this.txtTotal = new System.Windows.Forms.TextBox();
            this.cmbDiscount = new System.Windows.Forms.ComboBox();
            this.txtPayment = new System.Windows.Forms.TextBox();
            this.txtChange = new System.Windows.Forms.TextBox();
            this.btnPay = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // txtPlate
            txtPlate.Location = new System.Drawing.Point(20, 20);
            txtPlate.Width = 150;

            // cmbVehicle
            cmbVehicle.Location = new System.Drawing.Point(20, 50);
            cmbVehicle.Items.AddRange(new object[] { "Car", "Motorcycle", "Van" });

            // txtHours
            txtHours.Location = new System.Drawing.Point(20, 80);

            // txtSlot
            txtSlot.Location = new System.Drawing.Point(20, 110);

            // btnRegister
            btnRegister.Text = "Register";
            btnRegister.Location = new System.Drawing.Point(20, 140);
            btnRegister.Click += new System.EventHandler(this.btnRegister_Click);

            // panelSlots
            panelSlots.Location = new System.Drawing.Point(200, 20);
            panelSlots.Size = new System.Drawing.Size(300, 350);

            // lblInfo
            lblInfo.Location = new System.Drawing.Point(520, 20);
            lblInfo.Size = new System.Drawing.Size(200, 100);

            // txtTotal
            txtTotal.Location = new System.Drawing.Point(520, 130);

            // cmbDiscount
            cmbDiscount.Location = new System.Drawing.Point(520, 160);
            cmbDiscount.Items.AddRange(new object[] { "None", "Employee", "Senior" });

            // txtPayment
            txtPayment.Location = new System.Drawing.Point(520, 190);

            // txtChange
            txtChange.Location = new System.Drawing.Point(520, 220);

            // btnPay
            btnPay.Text = "Process Payment";
            btnPay.Location = new System.Drawing.Point(520, 250);
            btnPay.Click += new System.EventHandler(this.btnPay_Click);

            // btnClear
            btnClear.Text = "Clear";
            btnClear.Location = new System.Drawing.Point(520, 280);
            btnClear.Click += new System.EventHandler(this.btnClear_Click);

            // Form
            this.ClientSize = new System.Drawing.Size(750, 400);
            this.Controls.Add(txtPlate);
            this.Controls.Add(cmbVehicle);
            this.Controls.Add(txtHours);
            this.Controls.Add(txtSlot);
            this.Controls.Add(btnRegister);
            this.Controls.Add(panelSlots);
            this.Controls.Add(lblInfo);
            this.Controls.Add(txtTotal);
            this.Controls.Add(cmbDiscount);
            this.Controls.Add(txtPayment);
            this.Controls.Add(txtChange);
            this.Controls.Add(btnPay);
            this.Controls.Add(btnClear);

            this.Text = "Smart Parking System";

            this.ResumeLayout(false);
        }
    }
}