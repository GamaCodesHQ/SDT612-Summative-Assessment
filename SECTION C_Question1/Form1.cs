using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace SECTION_C_Question1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            
            //Getting Record Values from the textboxes
            string MobileCode = txtCode.Text;
            string Make = txtMake.Text;
            string Quantity = txtQuantity.Text;

            //  if (string.IsNullOrEmpty(MobileCode) || string.IsNullOrEmpty(Make) || string.IsNullOrEmpty(Quantity))
            //{
            //  MessageBox.Show("Please fill in all fields.");
            // return;
            //}

            
            // ListViewItem item = new ListViewItem(MobileCode);
            //item.SubItems.Add(Make);
            //item.SubItems.Add(Quantity);
            //tblMobilePhones.Items.Add(item);

            //Inserting record into panel1 as record as a list
            Label lblMobileCode = new Label();
            lblMobileCode.Text = MobileCode;
            panel1.Controls.Add(lblMobileCode);
            Label lblMake = new Label();
            lblMake.Text = Make;
            panel1.Controls.Add(lblMake);
            Label lblQuantity = new Label();
            lblQuantity.Text = Quantity;
            panel1.Controls.Add(lblQuantity);
            //Displaying the record was added
            lblOutput.Text = "Record Added";
            
            
     

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Deleting the record from the ListView if record is the same as MobileCode in the textbox (txtCode)
            // if (tblMobilePhones.SelectedItems.Count > 0)
            //{
            //  ListViewItem selectedItem = tblMobilePhones.SelectedItems[0];
            //if (selectedItem.Text == txtCode.Text)
            //{
            // tblMobilePhones.Items.Remove(selectedItem);
            //lblOutput.Text = "Record Found";
            //}
            //else
            //{
            //lblOutput.Text = "Record NOT Found";
            //  }
            //}

            ///

            //Checking if the record is the same as MobileCode in the textbox (txtCode) and deleting the record from panel1
            string MobileCode = txtCode.Text;

            if (MobileCode == txtCode.Text)
            {
                panel1.Controls.Clear();
                lblOutput.Text = "Record Found";
            }
            else
            {
                lblOutput.Text = "Record NOT Found";
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            string MobileCode = txtCode.Text;

            if (MobileCode == txtCode.Text)
            {
                panel1.Controls.Clear();
                lblOutput.Text = "Record Deleted";
            }
        }   
    }
}
