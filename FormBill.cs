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
    public partial class FormBill : Form
    {
        private DataAccess Da { get; set; }
        private string SellerName;
        private Form ParentForm;
        public FormBill(string name, Form parentForm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.SellerName = name;
            this.ParentForm = parentForm;
        }
    }
}
