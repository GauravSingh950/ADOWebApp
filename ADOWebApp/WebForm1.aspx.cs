using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services.Description;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ADOWebApp
{
    public partial class WebForm1 : System.Web.UI.Page
    {
    
        string ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
        protected void Page_Load(object sender, EventArgs e)
        {
            PopulateCities();
            PopulateStatus();
            PopulateGender();
            GetCountOfEmployees();

        }
        protected void btnAddClick(object sender, EventArgs e)
        {
            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection.Open();
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    // Show an error message or alert
                    lblMessage.Text = "First Name and Last Name cannot be empty!";
                    lblMessage.ForeColor = System.Drawing.Color.Red; // Op
                    return;
                }

                string addEmpSql = "INSERT INTO [dbo].[Users] VALUES (@FirstName,@LastName,@Gender,@City,@IsActive)";

                SqlCommand cmd = new SqlCommand(addEmpSql, sqlConnection);
                cmd.Parameters.AddWithValue("@FirstName", txtFirstName.Text);
                cmd.Parameters.AddWithValue("@LastName", txtLastName.Text);
                cmd.Parameters.AddWithValue("@Gender", ddlGender.SelectedValue);
                cmd.Parameters.AddWithValue("@City", ddlCity.SelectedValue);
                cmd.Parameters.AddWithValue("@IsActive", ddlStatus.SelectedValue);
                int rowsAffected = cmd.ExecuteNonQuery();
                if (rowsAffected > 0)
                {
                    lblMessage.Text = "Record Insertion Successful";
                }
                else
                {
                    lblMessage.Text = "Error in Insertion";
                }
            }
            catch(Exception ex)
            {
                lblMessage.Text = "Error:" + ex.Message;
            }
            finally
            {
                sqlConnection.Close();
            }
            
        }
        private void FillDataGridView() 
        {
            SqlConnection con = new SqlConnection(ConStr);
            try
            {
                //string getAllEmployeeSql = "SELECT * FROM Employees";
                //SqlDataAdapter da = new SqlDataAdapter(getAllEmployeeSql, ConStr);
                //DataSet ds = new DataSet();
                //da.Fill(ds);
                //dataGridView1.DataSource = ds.Tables[0];
                //dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                //dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;

                string getAllEmployeeSql = "[dbo].[Employees]";
                SqlCommand cmd = new SqlCommand(getAllEmployeeSql, con);
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandText = getAllEmployeeSql;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataSet ds = new DataSet();
                da.Fill(ds);
                dataGridView1.DataSource = ds.Tables[0];
                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None;



            }
            catch (Exception ex)
            {

                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
            
        }

        protected void PopulateGender()
        {
            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection.Open();
                List<string> genders = new List<string>();
                genders.Add("Male");
                genders.Add("Female");
                genders.Add("Others");
                ddlGender.DataSource = genders;
                ddlGender.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
            }
            finally
            {
                sqlConnection.Close();
            }
        }
        //ExecuteReader
        protected void PopulateCities()
        {
            SqlConnection Conn = new SqlConnection(ConnectionString);
            try
            {
                List<string> listOfCities = new List<string>();
                Conn.Open();
                string getCities = "Select * from [dbo].[Cities]";
                SqlCommand cmd = new SqlCommand(getCities, Conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    listOfCities.Add(reader["City"].ToString());
                }
                ddlCity.DataSource = listOfCities;
                ddlCity.DataBind();

            }
            catch(Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                Conn.Close();
            }
        }
        //ExecuteReader
        protected void PopulateStatus()
        {
            SqlConnection Conn = new SqlConnection(ConnectionString);
            try
            {
                List<string> listOfActiveStatus = new List<string>();
                Conn.Open();
                string getStatus = "Select * from [dbo].[Status]";
                SqlCommand cmd = new SqlCommand(getStatus, Conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    listOfActiveStatus.Add(reader["Status"].ToString());
                }
                ddlStatus.DataSource = listOfActiveStatus;
                ddlStatus.DataBind();

            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                Conn.Close();
            }
        }
        //ExecuteScaler
        protected void GetCountOfEmployees()
        {
            int count = 0;
            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection.Open();
                SqlCommand cmd = new SqlCommand("Select COUNT(*) from [dbo].[Users]", sqlConnection);
                count = (int)cmd.ExecuteScalar();
                lblCount.Text = "Count Of Employees is: " + count.ToString();
                
            }
            catch(Exception ex)
            {

                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                sqlConnection.Close();
            }
        }

        protected void onSelectButton(object sender, EventArgs e)
        {
            
            SqlConnection sqlConnection = new SqlConnection(ConnectionString);
            try
            {
                sqlConnection.Open();
                SqlCommand cmd = new SqlCommand("Select * from [dbo].[Users]", sqlConnection);
                SqlDataReader reader = cmd.ExecuteReader();
                gvUsers.DataSource = reader; // Bind the data to the GridView
                gvUsers.DataBind();
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Error: " + ex.Message;
                lblMessage.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                sqlConnection.Close();
            }
        }
    }
}