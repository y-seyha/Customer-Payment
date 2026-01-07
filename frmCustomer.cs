using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Customer_Form
{
    public partial class frmCustomer : Form
    {
        public frmCustomer()
        {
            InitializeComponent();
        }

        bool isDataSaved = true; 
        private void frmCustomer_Load(object sender, EventArgs e)
        {
            cboNames.Items.Add("Mike Smith");
            cboNames.Items.Add("Nancy Johnes");
            cboNames.SelectedIndexChanged += DataChanged;

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void DataChanged(object sender, EventArgs e)
        {
            isDataSaved = false;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                SaveData(); 
            }
        }

        private void btnSelectPayment_Click(object sender, EventArgs e)
        {
            Form paymentForm = new Payment();
            DialogResult selectdButton = paymentForm.ShowDialog();
            if (selectdButton == DialogResult.OK)
            {
                lblPayment.Text = (string)paymentForm.Tag;
                isDataSaved = false;
            }

        }

        private void SaveData()
        {
            cboNames.SelectedIndex = -1;
            lblPayment.Text = "";
            isDataSaved = true;
            cboNames.Focus(); 
        }

        private bool IsValidData()
        {
            if(cboNames.SelectedIndex == -1)
            {
                MessageBox.Show("You must select a customer.", "Entry Error");
                cboNames.Focus();
                return false; 
            }

            if(lblPayment.Text == ""){
                MessageBox.Show("You must enter a payment method.", "Entry Error");
                return false; 
            }

            return true; 
        }

        private void frmCustomer_FormClosing(object sender, FormClosingEventArgs e)
        {
          
            if (isDataSaved == false)
            {
                
                string message = "This form contains unsaved data .\n\n" + "Do you want to save it?"; 

                DialogResult button = MessageBox.Show(message,"Customer", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning);

                if (button == DialogResult.Yes)
                {
                    if (IsValidData())
                        this.SaveData();
                    else e.Cancel = true; 
                    
                }

                if(button == DialogResult.Cancel)
                {
                    e.Cancel = true; 
                }
            }
        }
    }
}
