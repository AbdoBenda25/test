using DVLDDataAccessLayer;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLDBussinessLayer
{
    public class clsPeople
    {
        public enum enMode
        {
            eAdd,
            eUpdate
        }

        public int PersonID { get; set; }
        public string NationalNo { get; set; }
        public string FirstName { get; set; }
        public string SecondName { get; set; }
        public string ThirdName { get; set; }
        public string LastName { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gendor { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public int NationalityCountryID { get; set; }
        public string ImagePath { get; set; }

        public enMode mode { get; set; }
        public clsPeople()
        {
            PersonID = -1;
            this.NationalNo = "";
            this.FirstName = "";
            this.SecondName = "";
            this.ThirdName = "";
            this.LastName = "";
            this.DateOfBirth = DateTime.Now;
            this.Gendor = "";
            this.Address = "";
            this.Phone = "";
            this.Email = "";
            this.NationalityCountryID = -1;
            this.ImagePath = "";
            mode = enMode.eAdd;
        }

        public clsPeople(int PersonID, string NationalNo, string firstName, string secondName, string thirdName, string lastName,
           DateTime DateOfBirth, string gendor, string address, string phone, string email, int nationalityCountryID, string imagePath)
        {
            this.PersonID = PersonID;
            this.NationalNo = NationalNo;
            this.FirstName = firstName;
            this.SecondName = secondName;
            this.ThirdName = thirdName;
            this.LastName = lastName;
            this.DateOfBirth = DateOfBirth;
            this.Gendor = gendor;
            this.Address = address;
            this.Phone = phone;
            this.Email = email;
            this.NationalityCountryID = nationalityCountryID;
            this.ImagePath = imagePath;
            mode = enMode.eUpdate;
        }

        public static DataTable ListAll()
        {
            return clsPeopleData.ListAllPeople();
        }


        private bool _AddPerson()
        {
            int ID = clsPeopleData.AddPerson(this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath);
            PersonID = ID;
            return (ID != -1);
        }

        private bool _UpdatePerson()
        {
            return (clsPeopleData.UpdatePerson(this.PersonID, this.NationalNo, this.FirstName, this.SecondName, this.ThirdName, this.LastName, this.DateOfBirth,
                this.Gendor, this.Address, this.Phone, this.Email, this.NationalityCountryID, this.ImagePath));
        }

        public static clsPeople Find(int ID)
        {
            string NationalNo = "";
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            string Gendor = "";
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if (clsPeopleData.FindByID(ID, ref NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth,
                ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth,
                Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else { return null; }
        }

        public static clsPeople Find(string NationalNo)
        {
            int ID = -1;
            string FirstName = "";
            string SecondName = "";
            string ThirdName = "";
            string LastName = "";
            DateTime DateOfBirth = DateTime.Now;
            string Gendor = "";
            string Address = "";
            string Phone = "";
            string Email = "";
            int NationalityCountryID = -1;
            string ImagePath = "";

            if (clsPeopleData.FindByNationalNo(ref ID, NationalNo, ref FirstName, ref SecondName, ref ThirdName, ref LastName, ref DateOfBirth,
                ref Gendor, ref Address, ref Phone, ref Email, ref NationalityCountryID, ref ImagePath))
            {
                return new clsPeople(ID, NationalNo, FirstName, SecondName, ThirdName, LastName, DateOfBirth,
                Gendor, Address, Phone, Email, NationalityCountryID, ImagePath);
            }
            else { return null; }
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.eAdd:
                    {
                        if (_AddPerson())
                        {
                            mode = enMode.eUpdate;
                            return true;
                        }
                        else { return false; }
                    }

                case enMode.eUpdate:
                    {
                        if (_UpdatePerson())
                        {
                            return true;
                        }
                        else { return false; }
                    }
            }
            return false;
        }

        public static bool Delete(int ID)
        {
            return (clsPeopleData.DeletePerson(ID));
        }

    }
    public class clsCountries
    {
        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountries(int countryID, string countryName)
        {
            CountryID = countryID;
            CountryName = countryName;
        }

        public static DataTable GetAllCountries()
        {
            return (clsCountryData.GetAllCountries());
        }

        public static clsCountries Find(int ID)
        {
            string CountryName = "";
            if (clsCountryData.FindByID(ID, ref CountryName))
            {
                return new clsCountries(ID, CountryName);
            }
            else { return null; }
        }

        public static clsCountries Find(string CountryName)
        {
            int ID = -1;
            if (clsCountryData.FindByName(ref ID, CountryName))
            {
                return new clsCountries(ID, CountryName);
            }
            else { return null; }
        }

    }
    public class clsUsers
    {
        public enum enMode
        {
            eAdd,
            eUpdate
        }
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool isActive { get; set; }

        public enMode mode { get; set; }

        public clsUsers()
        {
            this.UserID = -1;
            this.PersonID = -1;
            this.Username = "";
            this.Password = "";
            this.isActive = false;
            this.mode = enMode.eAdd;
        }
        public clsUsers(int UserID, int PersonID, string Username, string Password, bool isActive)
        {
            this.UserID = UserID;
            this.PersonID = PersonID;
            this.Username = Username;
            this.Password = Password;
            this.isActive = isActive;
            this.mode = enMode.eUpdate;
        }

        private bool _AddUser()
        {
            int ID = clsUsersData.AddUser(this.PersonID, this.Username, this.Password, this.isActive);
            UserID = ID;
            return (ID != -1);
        }

        private bool _UpdateUser()
        {
            return (clsUsersData.UpdateUser(this.UserID, this.PersonID, this.Username, this.Password, this.isActive));
        }

        public bool Save()
        {
            switch (this.mode)
            {
                case enMode.eAdd:
                    if (_AddUser())
                    {
                        mode = enMode.eUpdate;
                        return true;
                    }
                    else { return false; }

                case enMode.eUpdate:
                    if (_UpdateUser())
                    {
                        return true;
                    }
                    else { return false; }

                default:
                    return false;

            }
        }

        public static bool isUserExist(int PersonID)
        {
            return (clsUsersData.isUserExist(PersonID));
        }

        public static clsUsers Find(int UserID)
        {
            int PersonID = -1;
            string Username = "";
            string Password = "";
            bool isActive = false;

            if (clsUsersData.FindByUserID(UserID, ref PersonID, ref Username, ref Password, ref isActive))
            {
                return new clsUsers(UserID, PersonID, Username, Password, isActive);
            }
            else { return null; }
        }

        public static clsUsers Find(string UserName, string Password)
        {
            int UserID = -1;
            int PersonID = -1;
            bool isActive = false;

            if (clsUsersData.FindByUsernamAndPassword(ref UserID, ref PersonID, UserName, Password, ref isActive))
            {
                return new clsUsers(UserID, PersonID, UserName, Password, isActive);
            }
            else { return null; }
        }

        public static DataTable ListAllUsers()
        {
            return clsUsersData.GetAllUsers();
        }
    }
    public class clsApplicationType
    {
        public int ID { get; set; }

        public string AppTitle { get; set; }

        public decimal fee { get; set; }

        clsApplicationType()
        {
            int ID = -1;
            string AppTitle = "";
            decimal fee = -1;
        }

        clsApplicationType(int ID, string AppTitle, decimal fee)
        {
            this.ID = ID;
            this.AppTitle = AppTitle;
            this.fee = fee;
        }
        public static DataTable ListAllApplicationsTypes()
        {
            return clsApplicationTypeData.GetAllApplications();
        }

        public bool Edit()
        {
            return (clsApplicationTypeData.UpdateApplicationType(this.ID, this.AppTitle, this.fee));
        }

        public static clsApplicationType Find(int ID)
        {
            string AppTitle = "";
            decimal fee = -1;

            if (clsApplicationTypeData.FindApp(ID, ref AppTitle, ref fee))
            {
                return (new clsApplicationType(ID, AppTitle, fee));
            }
            else { return null; }
        }

    }
    public class clsTestTypes
    {
        public int ID { get; set; }

        public string TestTitle { get; set; }

        public string TestDescrption { get; set; }

        public decimal fee { get; set; }

        clsTestTypes()
        {
            int ID = -1;
            string TestTitle = "";
            string TestDescrption = "";
            decimal fee = -1;
        }

        clsTestTypes(int ID, string TestTitle, string TestDescrption, decimal fee)
        {
            this.ID = ID;
            this.TestTitle = TestTitle;
            this.TestDescrption = TestDescrption;
            this.fee = fee;
        }
        public static DataTable ListAllTestTypes()
        {
            return clsTestTypesData.GetAllTests();
        }

        public bool Edit()
        {
            return (clsTestTypesData.UpdateTestTypes(this.ID, this.TestTitle, this.TestDescrption, this.fee));
        }

        public static clsTestTypes Find(int ID)
        {
            string TestTitle = "";
            string TestDescrption = "";
            decimal fee = -1;

            if (clsTestTypesData.FindTest(ID, ref TestTitle, ref TestDescrption, ref fee))
            {
                return (new clsTestTypes(ID, TestTitle, TestDescrption, fee));
            }
            else { return null; }
        }
    }
    public class clsLDLA
    {
        public int LDLA_ID { get; set; }

        public int AppID { get; set; }

        public int LicenseClassID { get; set; }

        public static DataTable ListAll_LDLA()
        {
            return clsLDLA_Data.GetAll_LDLA();
        }

       public clsLDLA()
        {
            int LDLA_ID = -1;
            int AppID = -1;
            int LicenseClassID = -1;
        }

        clsLDLA(int LDLA_ID, int AppID, int LicenseClassID)
        {
            this.LDLA_ID = LDLA_ID;
            this.AppID = AppID;
            this.LicenseClassID = LicenseClassID;
        }
        public bool Save()
        {
            int ID = clsLDLA_Data.AddLicenseClass(this.AppID,this.LicenseClassID);

            if(ID != -1)
            {
                this.LDLA_ID = ID;
                return true;
            }
            return false;
        }

        public static clsLDLA Find(int LDLA_ID) 
        {
            int AppID = -1;
            int LicenseClassID = -1;

            if(clsLDLA_Data.Find(LDLA_ID, ref AppID, ref LicenseClassID))
            {
                return new clsLDLA(LDLA_ID, AppID, LicenseClassID);
            }
            else { return null; }
        }

        public static bool Delete(int LDLA_ID)
        {
            return (clsLDLA_Data.Delete(LDLA_ID));
        }
    }
    public class clsLicenseClasses
    {
        public int LicenseClassID { get; set; }

        public string ClassName { get; set; }

        public string ClassDescription { get; set; }

        public int MinimumAllowedAge { get; set; }

        public int DefaultValidityLength { get; set; }

        public decimal ClassFee { get; set; }

        clsLicenseClasses(int licenseClassesID, string className, string classDescription, int minimumAllowedAge, int defaultValidityLength, decimal classFee)
        {
            this.LicenseClassID = licenseClassesID;
            this.ClassName = className;
            this.ClassDescription = classDescription;
            this.MinimumAllowedAge = minimumAllowedAge;
            this.DefaultValidityLength = defaultValidityLength;
            this.ClassFee = classFee;
        }

        clsLicenseClasses()
        {
             this.LicenseClassID = -1;

            this.ClassName = "";

            this.ClassDescription = "";

            this.MinimumAllowedAge = -1;

            this.DefaultValidityLength = -1;

            this.ClassFee = -1;
        }

        public static DataTable ListAllClasses()
        {
            return clsLicenseClassesData.GetAllClasses();
        }

        public static clsLicenseClasses Find(string ClassName)
        {
            int LicenseClassesID = -1;

            string ClassDescription = "";

            byte MinimumAllowedAge = 0;

            byte DefaultValidityLength = 0;

            decimal ClassFee = -1;



            if (clsLicenseClassesData.FindByName(ref LicenseClassesID, ClassName, ref ClassDescription,
                ref MinimumAllowedAge, ref DefaultValidityLength, ref ClassFee))
            {
                return (new clsLicenseClasses(LicenseClassesID, ClassName, ClassDescription, MinimumAllowedAge,
                    DefaultValidityLength, ClassFee));
            }
            else 
            { 
                return null;
            }
        }

    }
    public class clsApplications
    {
       public enum enMode
        {
            eAdd = 0,
            eUpdate = 1
        }
        public int AppID { get; set; }
        public int ApplicantPersonID { get; set; }
        public DateTime AppDate { get; set; }
        public int AppTypeID { get; set; }
        public byte AppStatus { get; set; }
        public DateTime LastStatusDate { get; set; }
        public decimal PaidFees { get; set; }
        public int CreatedByUserID { get; set; }

        enMode mode { get; set; }

        clsApplications(int appID, int applicantPersonID, DateTime appDate, int appTypeID,
            byte appStatus, DateTime lastStatusDate, decimal paidFees, int createdByUserID)
        {
            this.AppID = appID;
            this.ApplicantPersonID = applicantPersonID;
            this.AppDate = appDate;
            this.AppTypeID = appTypeID;
            this.AppStatus = appStatus;
            this.LastStatusDate = lastStatusDate;
            this.PaidFees = paidFees;
            this.CreatedByUserID = createdByUserID;
            this.mode = enMode.eUpdate;
        }

        public clsApplications()
        {
            this.AppID = -1;
            this.ApplicantPersonID = -1;
            this.AppDate = DateTime.Now;
            this.AppTypeID = -1;
            this.AppStatus = 0;
            this.LastStatusDate = DateTime.Now;
            this.PaidFees = -1;
            this.CreatedByUserID = -1;
            this.mode = enMode.eAdd;
        }

        private bool AddApp()
        {
            int ID = clsApplicationsData.AddApplication(this.ApplicantPersonID, this.AppDate, this.AppTypeID,
                this.AppStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);

            if(ID != -1)
            {
                this.AppID = ID;
                return true;
            }
            return false;
        }

        private bool EditApp()
        {
            return clsApplicationsData.UpdateApp(this.AppID, this.ApplicantPersonID, this.AppDate, this.AppTypeID,
                this.AppStatus, this.LastStatusDate, this.PaidFees, this.CreatedByUserID);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.eAdd:
                    if(AddApp())
                    {                       
                        mode = enMode.eUpdate;
                        return true;
                    }
                    else { return false; }
                    

                case enMode.eUpdate:
                    if (EditApp())
                    {
                        return true;
                    }
                    else { return false; }
                default:
                    return false;
            }
           
        }
        public static bool Exists(int LicenseID,string NationalNo)
        {
            return (clsApplicationsData.isAppExist(LicenseID, NationalNo));
        }

        public static clsApplications Find(int AppID)
        {
            int ApplicantPersonID = -1;
            DateTime AppDate = DateTime.Now;
            int AppTypeID = -1;
            byte AppStatus = 0;
            DateTime LastStatusDate = DateTime.Now;
            decimal PaidFees = -1;
            int CreatedByUserID = -1;

            if (clsApplicationsData.FindByID(AppID, ref ApplicantPersonID, ref AppDate, ref AppTypeID, ref AppStatus,
               ref LastStatusDate, ref PaidFees, ref CreatedByUserID))
            {
                return new clsApplications(AppID, ApplicantPersonID, AppDate, AppTypeID, AppStatus,
               LastStatusDate, PaidFees, CreatedByUserID);
            }
            else
            {
                return null;
            }
            
        }
    }
}
