using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlTypes;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using RoboticHardwareShopManagementSystem;

namespace PharmacyManagementSystem
{
    public partial class FormLogin : Form
    {
        private DataAccess Da { get; set; }

        public FormLogin()
        {
            InitializeComponent();
            this.Da = new DataAccess();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtUserId.Text) || string.IsNullOrEmpty(this.txtPassword.Text))
            {
                MessageBox.Show("Please fill all the information");
                return;
            }


            string sql = $"SELECT Id, Name, Role FROM UserInfo WHERE Id = '{this.txtUserId.Text}' AND Password = '{this.txtPassword.Text}'";
            var ds = this.Da.ExecuteQuery(sql);

            if (ds.Tables[0].Rows.Count == 1)
            {
                this.Visible = false;
                MessageBox.Show("Valid User");

               
                string name = ds.Tables[0].Rows[0]["Name"].ToString();
                string role = ds.Tables[0].Rows[0]["Role"].ToString();

                
                if (role.Equals("admin", StringComparison.OrdinalIgnoreCase))
                {
                    new FormAdmin(name, this).Show();
                }
                else if (role.Equals("seller", StringComparison.OrdinalIgnoreCase))
                {
                    new FormBill(name, this).Show(); 
                }
            }
            else
            {
                MessageBox.Show("Invalid User");
            }
        }
        
        private void btnClear_Click(object sender, EventArgs e)
        {
            this.txtUserId.Clear();
            this.txtPassword.Clear();
        }

        private void chbxShowPass_CheckedChanged(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !chbxShowPass.Checked;
        }

        private void FormLogin_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
    }
