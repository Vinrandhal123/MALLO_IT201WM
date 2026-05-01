using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MALLO_IT201WM
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Wire parking slot buttons dynamically
            foreach (Control c in this.GroupBox3.Controls)
            {
                if (c is Button btn)
                {
                    btn.Click += SlotButton_Click;
                }
            }

            // Wire action buttons in Payment and Receipts group if present
            this.Button26.Click += ProcessPayment_Click; // Process Payment
            this.Button32.Click += GenerateReceipt_Click; // Generate Receipt
            this.Button38.Click += ClearForm_Click; // Clear Form
            // Wire register/update controls (these are TextBoxes used as buttons in the designer)
            this.TextBox5.Click += RegisterVehicle_Click;
            this.TextBox6.Click += UpdateStatus_Click;
        }
        
        private void Form1_Load(object sender, EventArgs e)
        {
            // Simple startup action — show a welcome message when the form loads
            MessageBox.Show("Form loaded", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void SlotButton_Click(object sender, EventArgs e)
        {
            var btn = sender as Button;
            if (btn == null) return;

            // Toggle occupancy: available = Chartreuse, occupied = Red
            if (btn.BackColor == Color.Chartreuse)
            {
                btn.BackColor = Color.Red;
                // Fill registration/transaction fields from current inputs
                this.TextBox4.Text = btn.Text; // assigned slot
                this.Label8.Text = btn.Text; // Current Transaction -> Slot
                this.Label5.Text = this.TextBox1.Text; // Plate Number
                this.Label6.Text = this.ComboBox2.Text; // Vehicle Info (type)
                this.Label7.Text = this.TextBox3.Text; // Duration / Hours
            }
            else
            {
                btn.BackColor = Color.Chartreuse;
                // If this slot was assigned in the form, clear it
                if (this.TextBox4.Text == btn.Text)
                {
                    this.TextBox4.Text = string.Empty;
                    this.Label8.Text = string.Empty;
                    this.Label5.Text = string.Empty;
                    this.Label6.Text = string.Empty;
                    this.Label7.Text = string.Empty;
                }
            }
        }

        private void ProcessPayment_Click(object sender, EventArgs e)
        {
            // Compute basic fee using hours and vehicle type
            double hours = 0;
            double.TryParse(this.TextBox3.Text, out hours);

            double rate = 25.0; // default
            if (this.ComboBox2.SelectedIndex == 1) rate = 30.0;
            else if (this.ComboBox2.SelectedIndex == 2) rate = 20.0;

            double total = hours * rate;

            // Apply discount if provided in ComboBox1 (as percent number)
            double discountPercent = 0;
            if (this.ComboBox1 != null && double.TryParse(this.ComboBox1.Text, out double d))
            {
                discountPercent = d;
            }
            double discountAmount = total * (discountPercent / 100.0);
            double net = total - discountAmount;

            this.Label18.Text = net.ToString("F2"); // Fee
            this.Label19.Text = discountAmount.ToString("F2"); // Discount amount
            this.Label20.Text = rate.ToString("F2"); // rate for reference

            // If pay amount provided, compute change
            if (double.TryParse(this.TextBox7.Text, out double payAmount))
            {
                double change = payAmount - net;
                this.Label24.Text = change.ToString("F2");
            }
        }

        private void GenerateReceipt_Click(object sender, EventArgs e)
        {
            var plate = this.TextBox1.Text;
            var type = this.ComboBox2.Text;
            var slot = this.TextBox4.Text;
            var hours = this.TextBox3.Text;
            var fee = this.Label18.Text;

            string receipt = $"Plate: {plate} | Type: {type} | Slot: {slot} | Hours: {hours} | Fee: {fee}";
            this.ListBox1.Items.Add(receipt);
        }

        private void ClearForm_Click(object sender, EventArgs e)
        {
            // Reset input fields and labels
            this.TextBox1.Clear();
            this.TextBox3.Clear();
            this.TextBox4.Clear();
            this.TextBox7.Clear();
            this.ComboBox1.Text = string.Empty;
            this.ComboBox2.Text = string.Empty;

            this.Label5.Text = string.Empty;
            this.Label6.Text = string.Empty;
            this.Label7.Text = string.Empty;
            this.Label8.Text = string.Empty;
            this.Label9.Text = string.Empty;
            this.Label10.Text = string.Empty;
            this.Label11.Text = string.Empty;
            this.Label12.Text = string.Empty;
            this.Label13.Text = string.Empty;
            this.Label14.Text = string.Empty;
            this.Label18.Text = string.Empty;
            this.Label19.Text = string.Empty;
            this.Label20.Text = string.Empty;
            this.Label24.Text = string.Empty;

            // Reset all parking buttons to available
            foreach (Control c in this.GroupBox3.Controls)
            {
                if (c is Button b)
                {
                    b.BackColor = Color.Chartreuse;
                }
            }
        }

        private void RegisterVehicle_Click(object sender, EventArgs e)
        {
            var plate = this.TextBox1.Text.Trim();
            if (string.IsNullOrEmpty(plate))
            {
                MessageBox.Show("Enter plate number before registering.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Determine slot: use TextBox4 if provided, otherwise pick first available
            var slot = this.TextBox4.Text.Trim();
            Button slotButton = null;
            if (!string.IsNullOrEmpty(slot))
            {
                slotButton = this.GroupBox3.Controls.OfType<Button>().FirstOrDefault(b => string.Equals(b.Text, slot, StringComparison.OrdinalIgnoreCase));
            }

            if (slotButton == null)
            {
                slotButton = this.GroupBox3.Controls.OfType<Button>().FirstOrDefault(b => b.BackColor == Color.Chartreuse);
                if (slotButton == null)
                {
                    MessageBox.Show("No available slots.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                this.TextBox4.Text = slotButton.Text;
            }

            // Mark slot as occupied and update transaction display
            slotButton.BackColor = Color.Red;
            this.Label5.Text = plate;
            this.Label6.Text = this.ComboBox2.Text;
            this.Label7.Text = this.TextBox3.Text;
            this.Label8.Text = slotButton.Text;

            this.ListBox1.Items.Add($"Registered {plate} -> {slotButton.Text}");
        }

        private void UpdateStatus_Click(object sender, EventArgs e)
        {
            var slot = this.TextBox4.Text.Trim();
            if (string.IsNullOrEmpty(slot))
            {
                MessageBox.Show("Enter assigned slot to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var slotButton = this.GroupBox3.Controls.OfType<Button>().FirstOrDefault(b => string.Equals(b.Text, slot, StringComparison.OrdinalIgnoreCase));
            if (slotButton == null)
            {
                MessageBox.Show("Slot not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Toggle status
            if (slotButton.BackColor == Color.Chartreuse)
            {
                // make occupied
                slotButton.BackColor = Color.Red;
                this.Label5.Text = this.TextBox1.Text;
                this.Label6.Text = this.ComboBox2.Text;
                this.Label7.Text = this.TextBox3.Text;
                this.Label8.Text = slotButton.Text;
                this.ListBox1.Items.Add($"Slot {slotButton.Text} set to Occupied");
            }
            else
            {
                // free slot
                slotButton.BackColor = Color.Chartreuse;
                // clear current transaction if it refers to this slot
                if (this.Label8.Text == slotButton.Text || this.TextBox4.Text == slotButton.Text)
                {
                    this.Label5.Text = string.Empty;
                    this.Label6.Text = string.Empty;
                    this.Label7.Text = string.Empty;
                    this.Label8.Text = string.Empty;
                    this.TextBox4.Text = string.Empty;
                }
                this.ListBox1.Items.Add($"Slot {slotButton.Text} set to Available");
            }
        }
    }
}
