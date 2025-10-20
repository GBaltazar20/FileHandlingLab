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

namespace FileHandlingLab
{
    public partial class FrmRegistration : Form
    {
        public FrmRegistration()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                string path = @"C:\StudentRecords.txt";
                using (StreamWriter writer = new StreamWriter(path, true))
                {
                    writer.WriteLine($"{txtStudentNo.Text}, {txtLastName.Text}, {txtFirstName.Text}, {txtMI.Text}, {txtAge.Text}, {cmbProgram.Text}, {dptBirthday.Text}, {cmbGender.Text}, {txtContact.Text}");
                }

                MessageBox.Show("Student successfully registered!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error while registering student: " + ex.Message, "Exception", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            FrmStudentRecord recordForm = new FrmStudentRecord();
            recordForm.Show();
        }
        private void ClearFields()
        {
            txtStudentNo.Clear();
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMI.Clear();
            txtAge.Clear();
            txtContact.Clear();
            cmbProgram.SelectedIndex = -1;
            cmbGender.SelectedIndex = -1;
        }

        private void btnRecords_Click(object sender, EventArgs e)
        {
            FrmStudentRecord recordForm = new FrmStudentRecord();
            recordForm.Show();
            this.Hide();
        }
    }
}
