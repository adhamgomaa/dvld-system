using DVLD.DTOs.Countries;
using DVLD.DTOs.People;
using DVLD.WinForms.Forms.People;
using DVLD.WinForms.Properties;
using DVLD.WinForms.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD.WinForms.Forms.Controls.PeopleControls
{
    public partial class CtrlPersonInfo : UserControl
    {
        private int _PersonId = -1;
        public int PersonId
        {
            get { return _PersonId; }
        }
        public CtrlPersonInfo()
        {
            InitializeComponent();
        }

        private void _ResetPersonInfo()
        {
            _PersonId = -1;
            lblPersonId.Text = "[???]";
            lblName.Text = "[???]";
            lblNationalNo.Text = "[???]";
            pbGendor.BackgroundImage = Resources.patient_boy__1_;
            lblGendor.Text = "Male";
            lblEmail.Text = "[???]";
            lblAddress.Text = "[???]";
            lblDate.Text = "[???]";
            lblPhone.Text = "[???]";
            lblCountry.Text = "[???]";
            pbPerson.Image = Resources.Male_512;
            linkLabel1.Enabled = false;
        }

        private async Task _LoadPersonInfo(GetPersonDto person)
        {
            linkLabel1.Enabled = true;
            _PersonId = person.PersonId;
            lblPersonId.Text = _PersonId.ToString();
            string fullName = person.FirstName + " " + person.SecondName + " " + person.ThirdName + " " + person.LastName;
            lblName.Text = fullName;
            lblNationalNo.Text = person.NationalNo;
            if (person.Gender == "Male")
            {
                lblGendor.Text = "Male";
                pbGendor.BackgroundImage = Resources.patient_boy__1_;
                pbPerson.Image = Resources.Male_512;
            }
            else
            {
                lblGendor.Text = "Female";
                pbGendor.BackgroundImage = Resources.user_female;
                pbPerson.Image = Resources.Female_512;
            }
            lblEmail.Text = person.Email;
            lblAddress.Text = person.Address;
            lblDate.Text = person.Date.ToShortDateString();
            lblPhone.Text = person.Phone;
            CountriesDto? country = await new CountryApiService().GetCountryByIdAsync(person.NationalityId);
            lblCountry.Text = country!.CountryName;

            if (person.ImagePath != "")
            {
                if (File.Exists(person.ImagePath))
                    pbPerson.ImageLocation = person.ImagePath;
            }
        }

        public async Task LoadPersonInfo(int id)
        {
            var person = await new PersonApiService().GetPersonByIdAsync(id);
            if (person == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No person with Person ID = " + id, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                await _LoadPersonInfo(person);
        }

        public async Task LoadPersonInfo(string nationalNo)
        {
            var person = await new PersonApiService().GetPersonByNationalNumberAsync(nationalNo);
            if (person == null)
            {
                _ResetPersonInfo();
                MessageBox.Show("No person with National Number = " + nationalNo, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
                await _LoadPersonInfo(person);
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            FrmAddEditPerson editPerson = new(_PersonId);
            editPerson.Person += LoadPersonInfo;
            editPerson.ShowDialog();
        }
    }
}
