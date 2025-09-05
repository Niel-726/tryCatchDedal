using System;
using System.Configuration;
using System.Globalization;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace tryCatchDedal
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();

            this.Load += Form2_Load;
            this.button1.Click += Button1_Click;
            this.AcceptButton = this.button1;
        }

        private void Form2_Load(object sender, EventArgs e)
        {
            label8.Text  = StudentInformationClass.SetStudentNo == 0 ? string.Empty : StudentInformationClass.SetStudentNo.ToString();
            label9.Text  = StudentInformationClass.SetFullName;
            label10.Text = StudentInformationClass.SetProgram;
            label11.Text = StudentInformationClass.SetAge == 0 ? string.Empty : StudentInformationClass.SetAge.ToString();
            label12.Text = StudentInformationClass.SetBirthday;
            label13.Text = StudentInformationClass.SetGender;
            label14.Text = StudentInformationClass.SetContactNo;
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                SaveRegistration();
                MessageBox.Show(this, "Registration saved.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (MySqlException ex)
            {
                MessageBox.Show(this, $"Database error: {ex.Message}", "MySQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void SaveRegistration()
        {
            var cs = ConfigurationManager.ConnectionStrings["OrgDb"]?.ConnectionString;
            if (string.IsNullOrWhiteSpace(cs))
                throw new InvalidOperationException("Missing connection string 'OrgDb' in App.config.");

            
            if (!DateTime.TryParseExact(
                StudentInformationClass.SetBirthday,
                "yyyy-MM-dd",
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var birthDate))
            {
                throw new FormatException("Birthday has an invalid format.");
            }

            using (var conn = new MySqlConnection(cs))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"
INSERT INTO registrations
    (student_no, full_name, program, age, birthday, gender, contact_no, created_at)
VALUES
    (@student_no, @full_name, @program, @age, @birthday, @gender, @contact_no, NOW());";

                cmd.Parameters.AddWithValue("@student_no", StudentInformationClass.SetStudentNo);
                cmd.Parameters.AddWithValue("@full_name", StudentInformationClass.SetFullName);
                cmd.Parameters.AddWithValue("@program", StudentInformationClass.SetProgram);
                cmd.Parameters.AddWithValue("@age", StudentInformationClass.SetAge);
                cmd.Parameters.AddWithValue("@birthday", birthDate);
                cmd.Parameters.AddWithValue("@gender", StudentInformationClass.SetGender);
                cmd.Parameters.AddWithValue("@contact_no", StudentInformationClass.SetContactNo);

                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }
}
