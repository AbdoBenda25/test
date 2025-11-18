using DataAccessLayerSettings;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics.SymbolStore;
using System.Linq;
using System.Net;
using System.Net.Configuration;
using System.Runtime.Remoting.Messaging;
using System.Runtime.Serialization;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace DVLDDataAccessLayer
{
    public class clsPeopleData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;

        public static bool FindByID(int ID, ref string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
          ref DateTime DateOFBirth, ref string Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            SqlConnection con = new SqlConnection(conString);

            string Query = "Select * from People Where PersonID =@ID";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    NationalNo = (string)reader["NationalNo"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOFBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (string)reader["Gendor"].ToString();
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = (string)reader["Email"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] == System.DBNull.Value)
                    {
                        ImagePath = "";
                    }
                    else
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                }
                else
                {
                    reader.Close();
                    return false;
                }
                reader.Close();
            }
            catch (Exception ex) { return false; }
            finally { con.Close(); }

            return true;
        }

        public static bool FindByNationalNo(ref int ID, string NationalNo, ref string FirstName, ref string SecondName, ref string ThirdName, ref string LastName,
          ref DateTime DateOFBirth, ref string Gendor, ref string Address, ref string Phone, ref string Email, ref int NationalityCountryID, ref string ImagePath)
        {
            SqlConnection con = new SqlConnection(conString);

            string Query = "Select * from People Where NationalNo =@NationalNo";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    ID = (int)reader["PersonID"];
                    FirstName = (string)reader["FirstName"];
                    SecondName = (string)reader["SecondName"];
                    ThirdName = (string)reader["ThirdName"];
                    LastName = (string)reader["LastName"];
                    DateOFBirth = (DateTime)reader["DateOfBirth"];
                    Gendor = (string)reader["Gendor"].ToString();
                    Address = (string)reader["Address"];
                    Phone = (string)reader["Phone"];
                    Email = (string)reader["Email"];
                    NationalityCountryID = (int)reader["NationalityCountryID"];
                    if (reader["ImagePath"] == System.DBNull.Value)
                    {
                        ImagePath = "";
                    }
                    else
                    {
                        ImagePath = (string)reader["ImagePath"];
                    }
                }
                else
                {
                    reader.Close();
                    return false;
                }
                reader.Close();
            }
            catch (Exception ex) { return false; }
            finally { con.Close(); }

            return true;
        }
       
        public static DataTable ListAllPeople()
        {
            DataTable DT = new DataTable();

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"SELECT  PersonID,NationalNo,FirstName,SecondName,ThirdName,
                                     LastName,DateOfBirth,
	
                            CASE 
                            when Gendor = 0
                            then 'Male'
                            else 'Female'
                            end as Gender,
		                            Address,
		                            Phone,
		                            Email,
		                            NationalityCountryID,
		                            ImagePath

                            from People;
                            ";

            SqlCommand cmd = new SqlCommand(Query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    DT.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }

            finally { connection.Close(); }

            return DT;
        }

        public static int AddPerson(string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
           DateTime DateOFBirth, string Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int PersonID = -1;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Insert into People (NationalNo,FirstName,SecondName,ThirdName,LastName,DateOFBirth,Gendor,Address,Phone,Email,NationalityCountryID,ImagePath)
                               Values(@NationalNo,@FirstName,@SecondName,@ThirdName,@LastName,@DateOFBirth,@Gendor,@Address,@Phone,@Email,@NationalityCountryID,@ImagePath)
                                Select Scope_Identity()";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOFBirth", DateOFBirth);
            cmd.Parameters.AddWithValue("@Gendor", Gendor);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            cmd.Parameters.AddWithValue("@ImagePath", @ImagePath);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    PersonID = ID;
                }

            }
            catch (Exception ex) { return -1; }
            finally { connection.Close(); }

            return PersonID;
        }

        public static bool UpdatePerson(int ID, string NationalNo, string FirstName, string SecondName, string ThirdName, string LastName,
           DateTime DateOFBirth, string Gendor, string Address, string Phone, string Email, int NationalityCountryID, string ImagePath)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Update People Set
                            NationalNo = @NationalNo,
                            FirstName = @FirstName,
                            SecondName = @SecondName,
                            ThirdName = @ThirdName,
                            LastName = @LastName,
                            DateOFBirth = @DateOFBirth,
                            Gendor = @Gendor,
                            Address = @Address,
                            Phone = @Phone,
                            Email = @Email,
                            NationalityCountryID = @NationalityCountryID,
                            ImagePath = @ImagePath
                            where PersonID = @ID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@NationalNo", NationalNo);
            cmd.Parameters.AddWithValue("@FirstName", FirstName);
            cmd.Parameters.AddWithValue("@SecondName", SecondName);
            cmd.Parameters.AddWithValue("@ThirdName", ThirdName);
            cmd.Parameters.AddWithValue("@LastName", LastName);
            cmd.Parameters.AddWithValue("@DateOFBirth", DateOFBirth);
            cmd.Parameters.AddWithValue("@Gendor", Gendor);
            cmd.Parameters.AddWithValue("@Address", Address);
            cmd.Parameters.AddWithValue("@Phone", Phone);
            cmd.Parameters.AddWithValue("@Email", Email);
            cmd.Parameters.AddWithValue("@NationalityCountryID", NationalityCountryID);
            if (ImagePath == "")
            {
                cmd.Parameters.AddWithValue("@ImagePath", System.DBNull.Value);
            }
            else
            {
                cmd.Parameters.AddWithValue("@ImagePath", ImagePath);
            }


            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool DeletePerson(int ID)
        {
            int AffectedRows = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = "Delete From People Where PersonID = @ID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                AffectedRows = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return AffectedRows > 0;
        }
    }
    public class clsCountryData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;

        public static DataTable GetAllCountries()
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(conString);

            string Query = "Select CountryName from Countries";

            SqlCommand cmd = new SqlCommand(Query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { conn.Close(); }

            return dt;
        }

        public static bool FindByName(ref int ID, string CountryName)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from Countries Where CountryName = @CountryName";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@CountryName", CountryName);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    ID = (int)reader["CountryID"];
                    isFound = true;
                }
                reader.Close();
            }
            catch { isFound = false; }
            finally { connection.Close(); }
            return isFound;
        }

        public static bool FindByID(int ID, ref string CountryName)
        {
            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from Countries Where CountryID = @ID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();
                if (reader.Read())
                {
                    CountryName = (string)reader["CountryName"];

                }
                reader.Close();
            }
            catch { return false; }
            finally { connection.Close(); }
            return true;
        }
    }
    public class clsUsersData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;

        public static DataTable GetAllUsers()
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(conString);

            string Query = "Select * from Users";

            SqlCommand cmd = new SqlCommand(Query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { conn.Close(); }

            return dt;
        }

        public static bool isUserExist(int PersonID)
        {
            bool isUserExist = false;
            SqlConnection conn = new SqlConnection(conString);

            string Query = "Select * from Users Where PersonID = @PersonID";

            SqlCommand command = new SqlCommand(Query, conn);

            command.Parameters.AddWithValue("@PersonID", PersonID);

            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows)
                {
                   isUserExist = true;
                }
                else {  isUserExist = false; }
                reader.Close();

            }catch (Exception ex) { } 
            finally { conn.Close(); }

            return isUserExist;

        }
        public static int AddUser(int PersonID,string UserName,string Password,bool isActive)
        {
            int UserID = -1;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Insert into Users (PersonID,UserName,Password,isActive)
                               Values(@PersonID,@UserName,@Password,@isActive)
                                Select Scope_Identity()";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@isActive", isActive);

            try
            {
                connection.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    UserID = ID;
                }

            }
            catch (Exception ex) { return -1; }
            finally { connection.Close(); }

            return UserID;
        }

        public static bool UpdateUser(int UserID,int PersonID, string UserName, string Password, bool isActive)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Update Users Set
                            PersonID = @PersonID,
                            UserName = @UserName,
                            Password = @Password,
                            isActive = @isActive
                            where UserID = @UserID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@UserID", UserID);
            cmd.Parameters.AddWithValue("@PersonID", PersonID);
            cmd.Parameters.AddWithValue("@UserName", UserName);
            cmd.Parameters.AddWithValue("@Password", Password);
            cmd.Parameters.AddWithValue("@isActive", isActive);


            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }
        public static bool FindByUserID(int UserID, ref int PersonID, ref string UserName, ref string Password, ref bool isActive)
        {
            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from Users Where UserID = @UserID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserID", UserID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    UserName = (string)reader["UserName"];
                    Password = (string)reader["Password"];
                    isActive = (bool)reader["isActive"];
                }
                reader.Close();

            }
            catch (Exception ex) { return false; }
            finally { connection.Close(); }

            return true;
        }

        public static bool FindByUsernamAndPassword(ref int UserID, ref int PersonID, string UserName, string Password, ref bool isActive)
        {
            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from Users Where UserName = @UserName And Password = @Password";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@UserName", UserName);
            command.Parameters.AddWithValue("@Password", Password);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    PersonID = (int)reader["PersonID"];
                    UserID = (int)reader["UserID"];
                    isActive = (bool)reader["isActive"];
                }
                else 
                { 
                    reader.Close();
                    return false;
                }
                reader.Close();

            }
            catch (Exception ex) { return false; }
            finally { connection.Close(); }

            return true;


        }
    }
    public class clsApplicationTypeData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;

        public static DataTable GetAllApplications()
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(conString);

            string Query = @"select ApplicationTypeID as ID,ApplicationTypeTitle as Title,
                            ApplicationFees as Fees from ApplicationTypes";

            SqlCommand cmd = new SqlCommand(Query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { conn.Close(); }

            return dt;
        }

        public static bool UpdateApplicationType(int ID,string ApplicationTypeTitle, decimal fee) 
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Update ApplicationTypes Set
                            ApplicationTypeTitle = @ApplicationTypeTitle,
                            ApplicationFees = @fee
                            where ApplicationTypeID = @ID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@ApplicationTypeTitle", ApplicationTypeTitle);
            cmd.Parameters.AddWithValue("@fee", fee);



            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }
        public static bool FindApp(int ID,ref string ApplicationTypeTitle,ref decimal fee) 
        { 
            bool isFound = false;

            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from ApplicationTypes Where ApplicationTypeID = @ID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicationTypeTitle = (string)reader["ApplicationTypeTitle"];
                    fee = (decimal)reader["ApplicationFees"];
                    isFound = true;
                }
                reader.Close();
            }
            catch { isFound = false; }
            finally { connection.Close(); }

            return isFound;
        }

    }
    public class clsTestTypesData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;

        public static DataTable GetAllTests()
        {
            DataTable dt = new DataTable();

            SqlConnection conn = new SqlConnection(conString);

            string Query = @"select TestTypeID as ID,TestTypeTitle as Title,
                            TestTypeDescription as Description,TestTypeFees as Fees from TestTypes";

            SqlCommand cmd = new SqlCommand(Query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    dt.Load(reader);
                }
                reader.Close();
            }
            catch (Exception ex) { }
            finally { conn.Close(); }

            return dt;
        }

        public static bool UpdateTestTypes(int ID, string TestTypeTitle,string TestTypeDescription, decimal TestTypeFees)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Update TestTypes Set
                            TestTypeTitle = @TestTypeTitle,
                            TestTypeDescription = @TestTypeDescription,
                            TestTypeFees = @TestTypeFees
                            where TestTypeID = @ID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@ID", ID);
            cmd.Parameters.AddWithValue("@TestTypeTitle", TestTypeTitle);
            cmd.Parameters.AddWithValue("@TestTypeDescription", TestTypeDescription);
            cmd.Parameters.AddWithValue("@TestTypeFees", TestTypeFees);



            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }
        public static bool FindTest(int ID,ref string TestTypeTitle,ref string TestTypeDescription,
            ref decimal TestTypeFees)
        {
            bool isFound = false;

            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from TestTypes Where TestTypeID = @ID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ID", ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    TestTypeTitle = (string)reader["TestTypeTitle"];
                    TestTypeDescription = (string)reader["TestTypeDescription"];
                    TestTypeFees = (decimal)reader["TestTypeFees"];
                    isFound = true;
                }
                reader.Close();
            }
            catch { isFound = false; }
            finally { connection.Close(); }

            return isFound;
        }
    }
    public class clsLicenseClassesData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;
        public static DataTable GetAllClasses()
        {
            DataTable table = new DataTable();

            SqlConnection con = new SqlConnection(conString);

            string Query = "select * from LicenseClasses";

            SqlCommand cmd = new SqlCommand(Query, con);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex) { }
            finally { con.Close(); }

            return table;
        }

        public static bool FindByName(ref int LicenseClassID, string ClassName,ref string ClassDescription,
            ref byte MinimumAllowedAge,ref byte DefaultValidityLength,ref decimal ClassFees) 
        {
            bool isFound = false;

            SqlConnection con = new SqlConnection(conString);

            string Query = "Select * from LicenseClasses Where ClassName =@ClassName";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("@ClassName", ClassName);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read()) 
                {
                    LicenseClassID = (int)reader["LicenseClassID"];
                    ClassDescription = (string)reader["ClassDescription"];
                    MinimumAllowedAge = (byte)reader["MinimumAllowedAge"];
                    DefaultValidityLength = (byte)reader["DefaultValidityLength"];
                    ClassFees = (decimal)reader["ClassFees"];
                    isFound = true;
                }
                reader.Close();
            }
            catch (Exception ex) { isFound = false; }
            finally { con.Close(); }
            return isFound;
        }
    }           
    public class clsLDLA_Data
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;
        public static DataTable GetAll_LDLA()
        {
            DataTable table = new DataTable();

            SqlConnection con = new SqlConnection(conString);

            string Query = @"select LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
	                         LicenseClasses.ClassName,
	                         People.NationalNo,
	                         People.FirstName + ' ' + People.SecondName + ' ' + People.ThirdName + ' ' + People.LastName as 'FullName',
	                         Applications.ApplicationDate,
	                         PassedTests = count(case when Tests.TestResult = 1 then 1 end),

	                         Status = 
	                         case
	                         When Applications.ApplicationStatus = 1 then 'New'
	                         When Applications.ApplicationStatus = 2 then 'Canceled'
	                         When Applications.ApplicationStatus = 3 then 'Completed'
	                         end


                            from LocalDrivingLicenseApplications
                            left join LicenseClasses on LocalDrivingLicenseApplications.LicenseClassID = LicenseClasses.LicenseClassID
                            left join Applications on LocalDrivingLicenseApplications.ApplicationID = Applications.ApplicationID
                            left join People on Applications.ApplicantPersonID = People.PersonID
                            left join TestAppointments on TestAppointments.LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID
                            left join Tests on TestAppointments.TestAppointmentID = Tests.TestAppointmentID
                            
                            Group By LocalDrivingLicenseApplications.LocalDrivingLicenseApplicationID,
	                        LicenseClasses.ClassName,
	                        People.NationalNo,
	                        (People.FirstName + ' ' + People.SecondName + ' ' + People.ThirdName + ' ' + People.LastName), 
	                        Applications.ApplicationStatus,
	                        Applications.ApplicationDate";

            SqlCommand cmd = new SqlCommand(Query, con);

            try
            {
                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    table.Load(reader);
                }
                reader.Close();

            }
            catch (Exception ex) { }
            finally {  con.Close(); }

            return table;
        }

        public static int AddLicenseClass(int AppID, int LicenseClassID)
        {
            int LDLA_ID = -1;

            SqlConnection con = new SqlConnection(conString);

            string Query = @"Insert Into LocalDrivingLicenseApplications
                            (ApplicationID,LicenseClassID)
                            Values(@ApplicationID,@LicenseClassID)
                              Select Scope_Identity()";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("@ApplicationID", AppID);
            cmd.Parameters.AddWithValue("@LicenseClassID", LicenseClassID);
            


            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    AppID = ID;
                }
            }
            catch (Exception ex) { return -1; }

            finally { con.Close(); }

            return AppID;
        }

        public static bool Find(int LDLA_ID,ref int AppID,ref int LicenseClassID) 
        {
            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @LDLA_ID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@LDLA_ID", LDLA_ID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    AppID = (int)reader["ApplicationID"];
                    LicenseClassID = (int)reader["LicenseClassID"];
                }
                reader.Close();

            }
            catch (Exception ex) { return false; }
            finally { connection.Close(); }

            return true;
        }

        public static bool Delete(int ID)
        {
            int affected = 0;

            SqlConnection con = new SqlConnection(conString);

            string Query = "Delete from LocalDrivingLicenseApplications Where LocalDrivingLicenseApplicationID = @ID";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("ID", ID);

            try
            {        
                con.Open();    
                affected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { return false; }
            finally { con.Close(); }
            return affected > 0;
        }

    }
    public class clsApplicationsData
    {
        public static string conString = clsDataAccessLayerSettings.ConnectionString;
        public static int AddApplication(int ApplicantPersonID,DateTime ApplicationDate,int ApplicationTypeID,
            int ApplicationStatus,DateTime LastStatusDate, decimal PaidFees,int CreatedByUserID)
        {

            int AppID = -1;

            SqlConnection con = new SqlConnection(conString);

            string Query = @"Insert Into Applications
                            (ApplicantPersonID,ApplicationDate,ApplicationTypeID,ApplicationStatus,LastStatusDate,
                             PaidFees,CreatedByUserID)
                            Values(@ApplicantPersonID,@ApplicationDate,@ApplicationTypeID,@ApplicationStatus,
                                  @LastStatusDate,@PaidFees,@CreatedByUserID)
                              Select Scope_Identity()";

            SqlCommand cmd = new SqlCommand(Query, con);

            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);
            cmd.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);           
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);

            try
            {
                con.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int ID))
                {
                    AppID = ID;
                }
            }
            catch (Exception ex) { return -1; }

            finally { con.Close(); }

            return AppID;
        }

        public static bool isAppExist(int LicenseID,string NationalNo) 
        { 
            bool isThere = true;

            SqlConnection conn = new SqlConnection(conString);

            string Query = @"select * from LocalDrivingLicenseApplications_View left join LicenseClasses LicenseClasses
                            on LicenseClasses.ClassName = LocalDrivingLicenseApplications_View.ClassName
                            Where Status != 'Cancelled'
                            And LicenseClasses.LicenseClassID = @LicenseID And NationalNo = @NationalNo";

            SqlCommand command = new SqlCommand(Query, conn);

            command.Parameters.AddWithValue("@LicenseID", LicenseID);
            command.Parameters.AddWithValue("@NationalNo", NationalNo);

            try
            {
                conn.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.HasRows) 
                { 
                    isThere = true;
                }
                else
                {
                    isThere = false;
                }
                reader.Close();
            }
            catch (Exception ex) { isThere = true; }
            finally {  conn.Close(); }

            return isThere;
        }

        public static bool UpdateApp(int ApplicationID, int ApplicantPersonID, DateTime ApplicationDate, int ApplicationTypeID,
            byte ApplicationStatus, DateTime LastStatusDate, decimal PaidFees, int CreatedByUserID)
        {
            int rowsAffected = 0;

            SqlConnection connection = new SqlConnection(conString);

            string Query = @"Update Applications Set
                            ApplicantPersonID = @ApplicantPersonID,
                            ApplicationDate = @ApplicationDate,
                            ApplicationTypeID = @ApplicationTypeID,
                            ApplicationStatus = @ApplicationStatus,
                            LastStatusDate = @LastStatusDate,
                            PaidFees = @PaidFees,
                            CreatedByUserID = @CreatedByUserID
                            where ApplicationID = @ApplicationID";

            SqlCommand cmd = new SqlCommand(Query, connection);

            cmd.Parameters.AddWithValue("@ApplicationID", ApplicationID);
            cmd.Parameters.AddWithValue("@ApplicationDate", ApplicationDate);
            cmd.Parameters.AddWithValue("@ApplicationTypeID", ApplicationTypeID);
            cmd.Parameters.AddWithValue("@ApplicationStatus", ApplicationStatus);
            cmd.Parameters.AddWithValue("@LastStatusDate", LastStatusDate);
            cmd.Parameters.AddWithValue("@PaidFees", PaidFees);
            cmd.Parameters.AddWithValue("@CreatedByUserID", CreatedByUserID);
            cmd.Parameters.AddWithValue("@ApplicantPersonID", ApplicantPersonID);

            try
            {
                connection.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex) { }
            finally { connection.Close(); }

            return (rowsAffected > 0);
        }

        public static bool FindByID(int ApplicationID, ref int ApplicantPersonID, ref DateTime ApplicationDate,
           ref int ApplicationTypeID, ref byte ApplicationStatus, ref DateTime LastStatusDate, ref decimal PaidFees, ref int CreatedByUserID)
        {
            SqlConnection connection = new SqlConnection(conString);

            string Query = "Select * from Applications Where ApplicationID = @ApplicationID";

            SqlCommand command = new SqlCommand(Query, connection);

            command.Parameters.AddWithValue("@ApplicationID", ApplicationID);

            try
            {
                connection.Open();
                SqlDataReader reader = command.ExecuteReader();

                if (reader.Read())
                {
                    ApplicantPersonID = (int)reader["ApplicantPersonID"];
                    ApplicationDate = (DateTime)reader["ApplicationDate"];
                    ApplicationTypeID = (int)reader["ApplicationTypeID"];
                    ApplicationStatus = (byte)reader["ApplicationStatus"];
                    LastStatusDate = (DateTime)reader["LastStatusDate"];
                    PaidFees = (decimal)reader["PaidFees"];
                    CreatedByUserID = (int)reader["CreatedByUserID"];
                }
                reader.Close();

            }
            catch (Exception ex) { return false; }
            finally { connection.Close(); }

            return true;
        }
    }


}