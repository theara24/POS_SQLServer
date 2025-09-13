// Form1.cs
using System;
using System.Windows.Forms;
using POS_Product;

namespace POS_SQLServer
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            new LoginForm().ShowDialog(this);
        }

        private void btnOrderProduct_Click(object sender, EventArgs e)
        {
            try
            {
                MyData.Products = DBConnection.GetAllProducts();
                new POS_Product.Form1().ShowDialog(this);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading products: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnAddNew_Click_1(object sender, EventArgs e)
        {
            new POS_SQLSever.AddProduct().ShowDialog(this);
        }

        private void btnEdit_Click_1(object sender, EventArgs e)
        {
            new POS_SQLSever.EditProduct().ShowDialog(this);
        }
    }
}