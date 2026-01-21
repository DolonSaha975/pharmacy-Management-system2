using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RoboticHardwareShopManagementSystem;

namespace PharmacyManagementSystem
{
    public partial class FormSeller : Form
    {
        
        private DataAccess Da { get; set; }
        private string AdminName; 
        private Form ParentForm;
        public FormSeller(string name, Form parentForm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.AdminName = name;
            this.ParentForm = parentForm;
        }

        private void PopulateSellerGridView(string sql = "select * from SellerInfo;")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvSeller.AutoGenerateColumns = false;
            this.dgvSeller.DataSource = ds.Tables[0];
        }
        private void AutoSellerIdGenerate()
        {
            var query = "Select max(SellerId) from SellerInfo";
            var ds = this.Da.ExecuteQuery(query);
            var oldId = ds.Tables[0].Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var number = Convert.ToInt32(temp[1]);
            var newId = "S-" + (++number).ToString("d2");
            this.txtSellerId.Text = newId;
        }


        private void ClearAll()
        {
            this.txtSellerId.Clear();
            this.txtSellerName.Clear();
            this.txtSellerEmail.Clear();
            this.txtSellerPassword.Clear();
            this.txtSalary.Clear();
            this.txtAutoSellerSearch.Clear();
            this.PopulateSellerGridView();
            this.dgvSeller.ClearSelection();
            this.AutoSellerIdGenerate();
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtSellerId.Text) || string.IsNullOrEmpty(this.txtSellerName.Text) ||
                string.IsNullOrEmpty(this.txtSellerEmail.Text) || string.IsNullOrEmpty(this.dtpJoiningDate.Text) ||
                string.IsNullOrEmpty(this.txtSellerPassword.Text) || string.IsNullOrEmpty(this.txtSalary.Text))
                return false;
            else
                return true;
        }

        private void btnSaveSeller_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Information not properly field up");
                    return;
                }
                var query = " Select * from SellerInfo where SellerId='" + this.txtSellerId.Text + "'";
                DataSet ds = this.Da.ExecuteQuery(query);
                if (ds.Tables[0].Rows.Count == 1)
                {
                    var sql = @"update SellerInfo 
                     set SellerName = '" + this.txtSellerName.Text + "', Email = '" + this.txtSellerEmail.Text + "', JoiningDate = '" + this.dtpJoiningDate.Value.ToString("yyyy-MM-dd") +
                              "', SellerPassword = '" + this.txtSellerPassword.Text + "', Salary = '" + this.txtSalary.Text + "' where SellerId = '" + this.txtSellerId.Text + "';";
                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data updated successfully");
                    }
                    else
                    {
                        MessageBox.Show("failed to update data");
                    }
                }
                else
                {
                    var sql = @"insert into SellerInfo (SellerId, SellerName, Email, JoiningDate, SellerPassword,Salary) values ('" + this.txtSellerId.Text + "', '" + this.txtSellerName.Text + "', '" + this.txtSellerEmail.Text + "', '" + this.dtpJoiningDate.Value.ToString("yyyy-MM-dd") + "', '" + this.txtSellerPassword.Text + "', '" + this.txtSalary.Text + "');";
                    int count = this.Da.ExecuteDMLQuery(sql);
                    if (count == 1)
                    {
                        MessageBox.Show("Data insertion Successfull");
                    }
                    else
                    {
                        MessageBox.Show("Data insetion failed");
                    }

                }
                this.PopulateSellerGridView();
                this.ClearAll();
            }

            catch (Exception exc)
            {
                MessageBox.Show("An error has occured, please check: " + exc.Message);
            }

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnDeleteSeller_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvSeller.Rows.Count < 1)
                {
                    MessageBox.Show("Select the row first");
                    return;
                }
                var id = this.dgvSeller.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvSeller.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure to delet" + id + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
                var sql = "Delete from SellerInfo where SellerId = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);
                if (count == 1)
                {
                    MessageBox.Show(id + "has been deleted successfully");
                }
                else
                {
                    MessageBox.Show("Failed to delete data");
                }
                this.PopulateSellerGridView();
                this.ClearAll();

            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void dgvSeller_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtSellerId.Text = this.dgvSeller.CurrentRow.Cells["SellerId"].Value.ToString();
            this.txtSellerName.Text = this.dgvSeller.CurrentRow.Cells[1].Value.ToString();
            this.txtSellerEmail.Text = this.dgvSeller.CurrentRow.Cells["Email"].Value.ToString();
            this.dtpJoiningDate.Text = this.dgvSeller.CurrentRow.Cells["JoiningDate"].Value.ToString();
            this.txtSellerPassword.Text = this.dgvSeller.CurrentRow.Cells["SellerPassword"].Value.ToString();
            this.txtSalary.Text = this.dgvSeller.CurrentRow.Cells["Salary"].Value.ToString();
        }

        private void txtAutoSellerSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from SellerInfo where SellerName like '" + this.txtAutoSellerSearch.Text + "%'or SellerID like '" + this.txtAutoSellerSearch.Text + "%';";
            this.PopulateSellerGridView(sql);
            this.dgvSeller.ClearSelection();
        }

        private void txtAutoSellerSearch_MouseEnter(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtAutoSellerSearch.Text))
            {
                this.txtAutoSellerSearch.Text = "Search by Id or name";
                this.txtAutoSellerSearch.ForeColor = Color.Gray;
                this.PopulateSellerGridView();
                this.dgvSeller.ClearSelection();

            }
        }

        private void txtAutoSellerSearch_MouseClick(object sender, MouseEventArgs e)
        {
            this.txtAutoSellerSearch.Clear();
            this.txtAutoSellerSearch.ForeColor = Color.Black;
        }

        private void txtAutoSellerSearch_MouseLeave(object sender, EventArgs e)
        {
            this.txtAutoSellerSearch.Clear();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            FormAdmin adminForm = new FormAdmin(this.AdminName, this); 
            adminForm.Show();
        }

        private void FormSeller_Load(object sender, EventArgs e)
        {
           
            this.PopulateSellerGridView();
            this.AutoSellerIdGenerate();
        }

        private void FormSeller_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

