namespace Section_C
{
    public partial class Form1 : Form
    {
        // In-memory representation of tblMobilePhones
        private readonly System.Collections.Generic.List<MobilePhone> tblMobilePhones = new();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object? sender, EventArgs e)
        {
            // Clear previous output
            lblOutput.Text = "";

            // Validate all fields
            var code = txtCode.Text.Trim();
            var make = txtMake.Text.Trim();
            var quantityText = txtQuantity.Text.Trim();

            // Check for null/empty MobileCode
            if (string.IsNullOrEmpty(code))
            {
                lblOutput.Text = "MobileCode is required";
                return;
            }

            // Check for null/empty Make
            if (string.IsNullOrEmpty(make))
            {
                lblOutput.Text = "Make is required";
                return;
            }

            // Check for null/empty Quantity
            if (string.IsNullOrEmpty(quantityText))
            {
                lblOutput.Text = "Quantity is required";
                return;
            }

            // Validate Quantity is a valid number
            if (!int.TryParse(quantityText, out var qty))
            {
                lblOutput.Text = "Quantity must be a valid number";
                return;
            }

            // Validate Quantity is positive
            if (qty < 0)
            {
                lblOutput.Text = "Quantity must be a positive number";
                return;
            }

            // Check for duplicate MobileCode
            var existingPhone = tblMobilePhones.Find(p => string.Equals(p.MobileCode, code, StringComparison.OrdinalIgnoreCase));
            if (existingPhone != null)
            {
                lblOutput.Text = "MobileCode already exists. Please use a unique code.";
                return;
            }

            // Add the new mobile phone
            tblMobilePhones.Add(new MobilePhone { MobileCode = code, Make = make, Quantity = qty });
            lblOutput.Text = "Record Added Successfully";

            // Clear fields after successful addition (optional)
            ClearFields();
        }

        private void btnDelete_Click(object? sender, EventArgs e)
        {
            // Clear previous output
            lblOutput.Text = "";

            var code = txtCode.Text.Trim();

            // Validate MobileCode is provided
            if (string.IsNullOrEmpty(code))
            {
                lblOutput.Text = "MobileCode is required for deletion";
                return;
            }

            // Find the item to delete
            var item = tblMobilePhones.Find(p => string.Equals(p.MobileCode, code, StringComparison.OrdinalIgnoreCase));

            if (item != null)
            {
                tblMobilePhones.Remove(item);
                lblOutput.Text = "Record Deleted Successfully";
                ClearFields();
            }
            else
            {
                lblOutput.Text = "Record NOT Found - Cannot delete";
            }
        }

        private void btnFind_Click(object? sender, EventArgs e)
        {
            // Clear previous output
            lblOutput.Text = "";

            var code = txtCode.Text.Trim();

            // Validate MobileCode is provided
            if (string.IsNullOrEmpty(code))
            {
                lblOutput.Text = "MobileCode is required for search";
                return;
            }

            // Find the item
            var item = tblMobilePhones.Find(p => string.Equals(p.MobileCode, code, StringComparison.OrdinalIgnoreCase));

            if (item != null)
            {
                // Display the found record details
                lblOutput.Text = $"Record Found - Code: {item.MobileCode}, Make: {item.Make}, Quantity: {item.Quantity}";

                // Optional: Populate the fields with found record
                txtCode.Text = item.MobileCode;
                txtMake.Text = item.Make;
                txtQuantity.Text = item.Quantity.ToString();
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        // Helper method to clear all input fields
        private void ClearFields()
        {
            txtCode.Text = "";
            txtMake.Text = "";
            txtQuantity.Text = "";
        }

        private class MobilePhone
        {
            public string MobileCode { get; set; } = string.Empty;
            public string Make { get; set; } = string.Empty;
            public int Quantity { get; set; }
        }
    }
}