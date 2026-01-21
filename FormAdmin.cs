using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using RoboticHardwareShopManagementSystem;

namespace PharmacyManagementSystem
{
    public partial class FormAdmin : Form
    {
       
        private DataAccess Da { get; set; }
        private string AdminName; 
        private Form ParentForm;

        public FormAdmin(string name, Form parentForm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.AdminName = name;
            this.ParentForm = parentForm;

        }

        private void btnManageSeller_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormSeller formseller = new FormSeller(this.AdminName, this);
            formseller.Show();
        }

        private void btnManageProduct_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormProduct formproduct = new FormProduct(this.AdminName, this); 
            formproduct.Show();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormLogin login = new FormLogin();
            login.Show();
        }

        private void FormAdmin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
