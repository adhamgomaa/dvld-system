using DVLD.DTOs.Drivers;
using DVLD.DTOs.LicenseClass;
using DVLD.DTOs.Licenses;
using DVLD.DTOs.People;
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

namespace DVLD.WinForms.Forms.Controls.DriversControls
{
    public partial class CtrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID = -1;
        public int LicenseID
        {
            get
            {
                return _LicenseID;
            }
        }
        public CtrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private async Task _LoadLicenseData(GetLicenseDto License)
        {
            _LicenseID = License.LicenseID;
            LicenseClassDto? licenseClass = await new LicenseClassApiService().GetLicenseClassByIdAsync(License.ClassID);
            lblClass.Text = licenseClass!.ClassName;
            lblId.Text = _LicenseID.ToString();
            GetDriverDto? driver = await new DriverApiService().GetDriverByIdAsync(License.DriverID);
            GetPersonDto? person = await new PersonApiService().GetPersonByIdAsync(driver!.PersonID);
            string fullName = person!.FirstName + " " + person.SecondName + " " + person.ThirdName + " " + person.LastName;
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
            lblIssueDate.Text = License.IssueDate.ToString("dd/MMM/yyyy");
            lblExipration.Text = License.ExpiredDate.ToString("dd/MMM/yyyy");
            lblBirth.Text = person.Date.ToString("dd/MMM/yyyy");
            lblReason.Text = new LicenseApiService().GetIssueReasonText(License.IssueReason);
            lblDriverId.Text = License.DriverID.ToString();
            lblNotes.Text = License.Notes ?? "No Notes";
            lblActive.Text = License.IsActive ? "Yes" : "No";
            bool result = await new DetainLicenseApiService().IsLicenseDetainedAsync(_LicenseID);
            lblDetain.Text = result ? "Yes" : "No";
            if (person.ImagePath != "")
            {
                if (File.Exists(person.ImagePath))
                    pbPerson.Load(person.ImagePath);
            }
        }

        public async Task<bool> LoadLicenseData(int LicenseId)
        {
            var License = await new LicenseApiService().GetLicenseByIdAsync(LicenseId);
            if (License != null)
            {
                await _LoadLicenseData(License);
                return true;
            }
            return false;
        }
    }
}
