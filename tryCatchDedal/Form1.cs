using System;
using System.Linq;
using System.Windows.Forms;
using MySql.Data.MySqlClient; 

namespace tryCatchDedal
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            
            this.Load += Form1_Load;
            this.button1.Click += Button1_Click; 
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            
            var listOfProgram = new[]
            {
                "BS Information Technology",
                "BS Computer Science",
                "BS Information Systems",
                "BS in Accountancy",
                "BS in Hospitality Management",
                "BS in Tourism Management"
            };
            comboBox1.Items.Clear();
            comboBox1.Items.AddRange(listOfProgram);
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;

            
            comboBox2.Items.Clear();
            comboBox2.Items.AddRange(new[] { "Male", "Female" });
            comboBox2.DropDownStyle = ComboBoxStyle.DropDownList;

            
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.CustomFormat = "yyyy-MM-dd";
        }

        private void Button1_Click(object sender, EventArgs e)
        {
            try
            {
                
                var mi = string.IsNullOrWhiteSpace(mname.Text) ? string.Empty : $"{char.ToUpper(mname.Text.Trim()[0])}.";
                var fullName = string.IsNullOrWhiteSpace(mi)
                    ? $"{lname.Text.Trim()}, {fname.Text.Trim()}"
                    : $"{lname.Text.Trim()}, {fname.Text.Trim()}, {mi}";

                
                StudentInformationClass.SetFullName = fullName;
                StudentInformationClass.SetProgram = comboBox1.Text;
                StudentInformationClass.SetGender = comboBox2.Text;
                StudentInformationClass.SetBirthday = dateTimePicker1.Value.ToString("yyyy-MM-dd");

                StudentInformationClass.SetStudentNo = ParseStudentNo(stdNo.Text);
                StudentInformationClass.SetAge = ParseAge(age.Text);
                StudentInformationClass.SetContactNo = ParseContactNo(contact.Text);

                
                using (var frm = new Form2())
                {
                    frm.StartPosition = FormStartPosition.CenterParent;
                    frm.ShowDialog(this);
                }
            }
            catch (FormatException ex)
            {
                MessageBox.Show(this, ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show(this, ex.Message, "Missing input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (OverflowException ex)
            {
                MessageBox.Show(this, ex.Message, "Number too large", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (IndexOutOfRangeException ex)
            {
                MessageBox.Show(this, ex.Message, "Input error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                
            }
        }

        private static long ParseStudentNo(string input)
        {
            if (input == null) throw new ArgumentNullException("Student No. is required.");
            var digits = new string(input.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(digits))
                throw new FormatException("Student No. must contain digits.");
            if (!long.TryParse(digits, out var value))
                throw new OverflowException("Student No. is out of range.");
            return value;
        }

        private static int ParseAge(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentNullException("Age is required.");
            if (!int.TryParse(input.Trim(), out var value))
                throw new FormatException("Age must be a whole number.");
            if (value < 0 || value > 150)
                throw new FormatException("Age must be between 0 and 150.");
            return value;
        }

        private static string ParseContactNo(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
                throw new ArgumentNullException("Contact No. is required.");
            var trimmed = input.Trim();
            var hasPlus = trimmed.StartsWith("+");
            var digits = new string(trimmed.Where(char.IsDigit).ToArray());
            if (string.IsNullOrWhiteSpace(digits))
                throw new FormatException("Contact No. must contain digits.");
            
            return hasPlus ? $"+{digits}" : digits;
        }
    }
}
