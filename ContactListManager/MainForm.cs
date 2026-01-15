using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ContactListManager
{
    public partial class MainForm : Form
    {
        private readonly BindingList<Contact> contacts = new BindingList<Contact>();
        private readonly string filePath = "contacts.csv";

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            dgvContacts.AutoGenerateColumns = true;
            dgvContacts.DataSource = contacts;
            LoadContacts();
        }

        private void LoadContacts()
        {
            if (!File.Exists(filePath))
            {
                return;
            }

            var lines = File.ReadAllLines(filePath);
            contacts.Clear();

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                {
                    continue;
                }

                if (line.StartsWith("Name", StringComparison.OrdinalIgnoreCase))
                {
                    continue;
                }

                var parts = line.Split(',');
                if (parts.Length < 3)
                {
                    continue;
                }

                contacts.Add(new Contact
                {
                    Name = parts[0],
                    Email = parts[1],
                    PhoneNumber = parts[2]
                });
            }
        }

        private void SaveContactsToCSV()
        {
            var lines = new List<string> { "Name,Email,PhoneNumber" };
            foreach (var contact in contacts)
            {
                lines.Add($"{contact.Name},{contact.Email},{contact.PhoneNumber}");
            }

            File.WriteAllLines(filePath, lines);
        }

        private void UpdateContactGrid()
        {
            dgvContacts.Refresh();
        }

        private void btnAddContact_Click(object sender, EventArgs e)
        {
            using (var popup = new ContactPopup())
            {
                if (popup.ShowDialog() == DialogResult.OK && popup.Contact != null)
                {
                    contacts.Add(popup.Contact);
                    UpdateContactGrid();
                }
            }
        }

        private void btnEditContact_Click(object sender, EventArgs e)
        {
            if (dgvContacts.CurrentRow == null || dgvContacts.CurrentRow.DataBoundItem == null)
            {
                return;
            }

            var selected = dgvContacts.CurrentRow.DataBoundItem as Contact;
            if (selected == null)
            {
                return;
            }

            using (var popup = new ContactPopup(selected))
            {
                if (popup.ShowDialog() == DialogResult.OK && popup.Contact != null)
                {
                    UpdateContactGrid();
                }
            }
        }

        private void btnSaveToCSV_Click(object sender, EventArgs e)
        {
            SaveContactsToCSV();
            MessageBox.Show("Contacts saved successfully!");
        }
    }
}
