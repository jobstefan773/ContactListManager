using System;
using System.Windows.Forms;

namespace ContactListManager
{
    public partial class ContactPopup : Form
    {
        public Contact Contact { get; private set; }
        private readonly Contact existingContact;

        public ContactPopup()
        {
            InitializeComponent();
        }

        public ContactPopup(Contact contact) : this()
        {
            existingContact = contact;
            if (existingContact != null)
            {
                txtName.Text = existingContact.Name;
                txtEmail.Text = existingContact.Email;
                txtPhoneNumber.Text = existingContact.PhoneNumber;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (existingContact != null)
            {
                existingContact.Name = txtName.Text;
                existingContact.Email = txtEmail.Text;
                existingContact.PhoneNumber = txtPhoneNumber.Text;
                Contact = existingContact;
            }
            else
            {
                Contact = new Contact
                {
                    Name = txtName.Text,
                    Email = txtEmail.Text,
                    PhoneNumber = txtPhoneNumber.Text
                };
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
