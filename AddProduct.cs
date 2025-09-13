using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using POS_SQLServer;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace POS_SQLSever
{
    public partial class AddProduct : Form
    {
        private string selectedImagePath = "";
        public AddProduct()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void LoadCategories()
        {
            try
            {
                string query = "SELECT id, name FROM tblCategory";
                SqlCommand cmd = new SqlCommand(query, DBConnection.DataCon);

                if (DBConnection.DataCon.State == ConnectionState.Closed)
                    DBConnection.DataCon.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                categoryId.Items.Clear();

                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1);

                    categoryId.Items.Add($"{id}- {name}");
                }

                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void AddProduct_Load(object sender, EventArgs e)
        {
            LoadCategories();
        }

        private bool ValidateFields()
        {

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a product name.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtName.Focus();
                return false;
            }

            if (!decimal.TryParse(txtPrice.Text.Trim(), out decimal price) || price < 0)
            {
                MessageBox.Show("Please enter a valid price.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtPrice.Focus();
                return false;
            }

            if (!int.TryParse(txtQty.Text.Trim(), out int quantity) || quantity < 0)
            {
                MessageBox.Show("Please enter a valid quantity.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtQty.Focus();
                return false;
            }

            if (string.IsNullOrEmpty(selectedImagePath) || !File.Exists(selectedImagePath))
            {
                MessageBox.Show("Please select a product image.",
                    "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (!ValidateFields())
                return;

            try
            {
                string name = txtName.Text.Trim();
                decimal price = decimal.Parse(txtPrice.Text.Trim());
                int quantity = int.Parse(txtQty.Text.Trim());

                // Get Category ID
                if (categoryId.SelectedItem == null)
                {
                    MessageBox.Show("Please select a category.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string selectedCategory = categoryId.SelectedItem.ToString();
                int catId = int.Parse(selectedCategory.Split('-')[0].Trim());

                // Save image to a local path (optional)
                string imageName = Path.GetFileName(selectedImagePath);
                string destinationPath = Path.Combine(Application.StartupPath, "Images", imageName);

                // Create directory if it doesn't exist
                Directory.CreateDirectory(Path.GetDirectoryName(destinationPath));

                File.Copy(selectedImagePath, destinationPath, true); // overwrite if exists

                // Save product to DB
                string insertQuery = "INSERT INTO tblProduct (name, price, qty, photo, cid) VALUES (@name, @price, @qty, @image, @category_id)";

                using (SqlCommand cmd = new SqlCommand(insertQuery, DBConnection.DataCon))
                {
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@qty", quantity);
                    byte[] imageBytes = File.ReadAllBytes(selectedImagePath);
                    cmd.Parameters.Add("@image", SqlDbType.Image).Value = imageBytes;
                    cmd.Parameters.AddWithValue("@category_id", catId);

                    if (DBConnection.DataCon.State == ConnectionState.Closed)
                        DBConnection.DataCon.Open();

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Product added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Clear form
                txtName.Clear();
                txtPrice.Clear();
                txtQty.Clear();
                categoryId.SelectedIndex = -1;
                pictProduct.Image = null;
                selectedImagePath = string.Empty;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding product: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog fileDialog = new OpenFileDialog();

            fileDialog.Title = "Select Product Image";
            fileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (fileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    selectedImagePath = fileDialog.FileName;
                    pictProduct.Image = Image.FromFile(selectedImagePath);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading image: {ex.Message}",
                        "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void pictProduct_Click(object sender, EventArgs e)
        {

        }
    }
}
