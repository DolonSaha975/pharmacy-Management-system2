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
    public partial class FormProduct : Form
    {
        private DataAccess Da { get; set; }
        private string AdminName;
        private Form ParentForm;
        public FormProduct(string name, Form parentForm)
        {
            InitializeComponent();
            this.Da = new DataAccess();
            this.AdminName = name;
            this.ParentForm = parentForm;
        }

        private void PopulateProductGridView(string sql = "Select * from ProductInfo")
        {
            var ds = this.Da.ExecuteQuery(sql);
            this.dgvProduct.AutoGenerateColumns = false;
            this.dgvProduct.DataSource = ds.Tables[0];
            this.dgvProduct.ClearSelection();
            this.dgvProduct.CurrentCell = null;

        }
        private void AutoProductIdGenerate()
        {
            var query = "Select max(pId) from ProductInfo";
            var ds = this.Da.ExecuteQuery(query);
            var oldId = ds.Tables[0].Rows[0][0].ToString();
            string[] temp = oldId.Split('-');
            var number = Convert.ToInt32(temp[1]);
            var newId = "P-" + (++number).ToString("d2");
            this.txtProductId.Text = newId;
        }
        private void ClearAll()
        {
            this.txtProductId.Clear();
            this.txtProductName.Clear();
            this.txtProductCategory.Clear();
            this.txtProductPrice.Clear();
            this.txtAutoProductSearch.Clear();
            this.PopulateProductGridView();
            this.dgvProduct.ClearSelection();
            this.AutoProductIdGenerate();
        }
        private bool IsValidToSave()
        {
            if (string.IsNullOrEmpty(this.txtProductId.Text) || string.IsNullOrEmpty(this.txtProductName.Text) ||
                string.IsNullOrEmpty(this.txtProductCategory.Text) || string.IsNullOrEmpty(this.txtProductPrice.Text))
                return false;
            else
                return true;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            this.ClearAll();
        }

        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (!this.IsValidToSave())
                {
                    MessageBox.Show("Information not properly field up");
                    return;
                }
                var query = " Select * from ProductInfo where pId='" + this.txtProductId.Text + "'";
                DataSet ds = this.Da.ExecuteQuery(query);
                if (ds.Tables[0].Rows.Count == 1)
                {
                    var sql = @"update ProductInfo set pName = '" + this.txtProductName.Text + "', pCategory = '" + this.txtProductCategory.Text + "', pPrice = '" + this.txtProductPrice.Text + "' where pId = '" + this.txtProductId.Text + "';";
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
                    var sql = @"insert into ProductInfo (pId, pName, pCategory,pPrice) values ('" + this.txtProductId.Text + "', '" + this.txtProductName.Text + "', '" + this.txtProductCategory.Text + "', '" + this.txtProductPrice.Text + "');";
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
                this.PopulateProductGridView();
                this.ClearAll();
            }
            catch (Exception exc)
            {
                MessageBox.Show("An error has occured, please check: " + exc.Message);
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            try
            {
                if (this.dgvProduct.Rows.Count < 1)
                {
                    MessageBox.Show("Select the row first");
                    return;
                }
                var id = this.dgvProduct.CurrentRow.Cells[0].Value.ToString();
                var name = this.dgvProduct.CurrentRow.Cells[1].Value.ToString();

                DialogResult result = MessageBox.Show("Are you sure to delete" + id + "?", "Alert", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.No)
                {
                    return;
                }
                var sql = "Delete from ProductInfo where pId = '" + id + "';";
                var count = this.Da.ExecuteDMLQuery(sql);
                if (count == 1)
                {
                    MessageBox.Show(id + "has been deleted successfully");
                }
                else
                {
                    MessageBox.Show("Failed to delete data");
                }
                this.PopulateProductGridView();
                this.ClearAll();

            }
            catch (Exception exc)
            {
                MessageBox.Show("Error: " + exc.Message);
            }
        }

        private void dgvProduct_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            this.txtProductId.Text = this.dgvProduct.CurrentRow.Cells["pId"].Value.ToString();
            this.txtProductName.Text = this.dgvProduct.CurrentRow.Cells[1].Value.ToString();
            this.txtProductCategory.Text = this.dgvProduct.CurrentRow.Cells["pCategory"].Value.ToString();
            this.txtProductPrice.Text = this.dgvProduct.CurrentRow.Cells["pPrice"].Value.ToString();
        }

        private void txtAutoProductSearch_TextChanged(object sender, EventArgs e)
        {
            var sql = "select * from ProductInfo where pName like '" + this.txtAutoProductSearch.Text + "%';";
            this.PopulateProductGridView(sql);
            this.dgvProduct.ClearSelection();
        }

        private void txtAutoProductSearch_MouseEnter(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(this.txtAutoProductSearch.Text))
            {
                this.txtAutoProductSearch.Text = "Search by name";
                this.txtAutoProductSearch.ForeColor = Color.Gray;
                this.PopulateProductGridView();
            }

        }

        private void txtAutoProductSearch_MouseLeave(object sender, EventArgs e)
        {
            this.txtAutoProductSearch.Clear();
        }

        private void txtAutoProductSearch_MouseClick(object sender, MouseEventArgs e)
        {
            this.txtAutoProductSearch.Clear();
            this.txtAutoProductSearch.ForeColor = Color.Black;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            FormAdmin adminForm = new FormAdmin(AdminName, this);
            adminForm.Show();
        }

        private void FormProduct_Load(object sender, EventArgs e)
        {
            this.PopulateProductGridView();
            this.AutoProductIdGenerate();
        }

        private void FormProduct_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
