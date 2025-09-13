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

namespace POS_SQLSever
{
    public partial class EditProduct : Form
    {
        public EditProduct()
        {
            InitializeComponent();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Ensure a valid data row is clicked (not header or empty space)
            if (e.RowIndex >= 0)
            {
                try
                {
                    DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                    // Populate PictureBox (Photo is at index 4)
                    if (row.Cells[4].Value != DBNull.Value)
                    {
                        byte[] img = (byte[])row.Cells[4].Value;
                        using (MemoryStream ms = new MemoryStream(img))
                        {
                            productImage.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        productImage.Image = null; // Clear image if no photo is present
                    }

                    // Populate TextBoxes using their column indices
                    txtName.Text = row.Cells[1].Value.ToString();     // Name (index 1)
                    txtPrice.Text = row.Cells[2].Value.ToString();    // Price (index 2)
                    txtQty.Text = row.Cells[3].Value.ToString();      // Quantity (index 3)

                    // Populate ComboBox (Category) and categoryid TextBox (Category ID is at index 5)
                    string selectedCid = row.Cells[5].Value.ToString();
                    //combocategory.Text = selectedCid; // Set the category ID in the dedicated textbox

                    // Find the index of the category ID in the 'Cid' list
                    int index = Cid.IndexOf(selectedCid);
                    if (index >= 0)
                    {
                        // Set the selected item in the ComboBox using the found index
                        // This will correctly display the category name
                        combocategory.SelectedIndex = index;
                    }
                    else
                    {
                        combocategory.SelectedIndex = -1; // No matching category found, clear selection
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading product data into fields: " + ex.Message, "Data Load Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void EditProduct_Load(object sender, EventArgs e)
        {
            loadProducts("");
            loadCategory();
        }

        private void loadProducts(string valueSearch)
        {
            try
            {
                if (DBConnection.DataCon.State != ConnectionState.Open)
                {
                    DBConnection.DataCon.Open();
                }

                string query = "SELECT * FROM tblProduct WHERE name LIKE @search OR CAST(price AS NVARCHAR) LIKE @search OR CAST(id AS NVARCHAR) LIKE @search";
                SqlCommand cmd = new SqlCommand(query, DBConnection.DataCon);
                cmd.Parameters.AddWithValue("@search", "%" + valueSearch + "%");

                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                // Rebuild only once
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = false;

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "ID",
                    DataPropertyName = "id"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Name",
                    DataPropertyName = "name"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Price",
                    DataPropertyName = "price"
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Qty",
                    DataPropertyName = "qty"
                });

                dataGridView1.Columns.Add(new DataGridViewImageColumn
                {
                    HeaderText = "Photo",
                    DataPropertyName = "photo",
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                });

                dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
                {
                    HeaderText = "Category ID",
                    DataPropertyName = "cid"
                });

                dataGridView1.RowTemplate.Height = 60;
                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.ToString(), "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private List<string> Cid = new List<string>();
        private void loadCategory()
        {

            try
            {
                string query = "SELECT * FROM tblCategory;";

                SqlCommand cmd = new SqlCommand(query, DBConnection.DataCon);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string id = reader[0].ToString();
                    string cname = reader[1].ToString();
                    combocategory.Items.Add(cname);
                    Cid.Add(id);

                }
                reader.Close();
                cmd.Dispose();
                combocategory.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            loadProducts(txtSearch.Text);
        }

        private void btnImage_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                productImage.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that a product is selected in the DataGridView
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select a product to update.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get product ID from the selected row (ID is at index 0)
                if (!int.TryParse(dataGridView1.CurrentRow.Cells[0].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Product ID is missing or invalid. Please select a product from the list.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Input validation for product name
                if (string.IsNullOrWhiteSpace(txtName.Text))
                {
                    MessageBox.Show("Product name is required.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Input validation for quantity
                if (string.IsNullOrWhiteSpace(txtQty.Text) || !int.TryParse(txtQty.Text.Trim(), out int qty))
                {
                    MessageBox.Show("Invalid quantity format. Please enter a whole number.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Input validation for price
                if (string.IsNullOrWhiteSpace(txtPrice.Text) || !double.TryParse(txtPrice.Text.Trim(), out double price))
                {
                    MessageBox.Show("Invalid price format. Please enter a valid number.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Input validation for category selection
                if (combocategory.SelectedIndex == -1)
                {
                    MessageBox.Show("Please select a valid category.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get selected category ID from the parallel Cid list
                string selectedCidString = Cid[combocategory.SelectedIndex];
                if (!int.TryParse(selectedCidString, out int categoryId))
                {
                    MessageBox.Show("Could not retrieve valid category ID.",
                        "Internal Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string name = txtName.Text.Trim();

                byte[] imageBytes = null;
                if (productImage.Image != null)
                {
                    using (MemoryStream ms = new MemoryStream())
                    {
                        // Save image as JPEG (adjust format if needed, e.g., Png)
                        using (Bitmap bmp = new Bitmap(productImage.Image))
                        {
                            bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Jpeg);
                        }
                        imageBytes = ms.ToArray();
                    }
                }
                else
                {
                    MessageBox.Show("Product image is required.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // SQL UPDATE query with parameters to prevent SQL injection
                string query = @"UPDATE tblProduct
                         SET name = @name, price = @price, qty = @qty, photo = @photo, cid = @cid
                         WHERE id = @id";

                if (DBConnection.DataCon.State != ConnectionState.Open)
                    DBConnection.DataCon.Open();

                using (SqlCommand cmd = new SqlCommand(query, DBConnection.DataCon))
                {
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.Parameters.AddWithValue("@name", name);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@qty", qty);
                    cmd.Parameters.AddWithValue("@photo", imageBytes);
                    cmd.Parameters.AddWithValue("@cid", categoryId);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product updated successfully.", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadProducts(""); // Reload products to refresh DataGridView
                    }
                    else
                    {
                        MessageBox.Show("No product found with the specified ID. Update failed.",
                            "Update Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString()); // Log full exception for debugging
                MessageBox.Show($"Error updating product: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                // Validate that a product is selected in the DataGridView
                if (dataGridView1.CurrentRow == null)
                {
                    MessageBox.Show("Please select a product to delete.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get product ID from the selected row (ID is at index 0)
                if (!int.TryParse(dataGridView1.CurrentRow.Cells[0].Value?.ToString(), out int id))
                {
                    MessageBox.Show("Product ID is missing or invalid. Please select a product from the list.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Confirm deletion with the user
                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to delete the product with ID {id}?",
                    "Confirm Deletion",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                {
                    return; // User canceled the deletion
                }

                // SQL DELETE query with parameter to prevent SQL injection
                string query = @"DELETE FROM tblProduct WHERE id = @id";

                if (DBConnection.DataCon.State != ConnectionState.Open)
                    DBConnection.DataCon.Open();

                using (SqlCommand cmd = new SqlCommand(query, DBConnection.DataCon))
                {
                    cmd.Parameters.AddWithValue("@id", id);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Product deleted successfully.", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        loadProducts(""); // Reload products to refresh DataGridView
                    }
                    else
                    {
                        MessageBox.Show("No product found with the specified ID. Deletion failed.",
                            "Deletion Failed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.ToString()); // Log full exception for debugging
                MessageBox.Show($"Error deleting product: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}
