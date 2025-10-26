using System;
using System.Drawing;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.IO;
using System.Text.Json; //  لحفظ وتحميل JSON

namespace StudentRegistrationForm
{
    public partial class frmRegistration : Form
    {
        public frmRegistration()
        {
            InitializeComponent();

            cmbCountry.Items.Add("Yemen");
            cmbCountry.Items.Add("Egypt");
            cmbCountry.Items.Add("Oman");
            cmbCountry.Items.Add("Qatar");
            cmbCountry.Items.Add("Palestine");
            cmbCountry.Items.Add("Syria");

            // يمكنك تعديل خصائص العناصر من هنا إذا أردت
            // lblName.Location = new Point(30, 30);
            // lblName.Font = new Font("Arial", 12, FontStyle.Regular);
        }

        private void frmRegistration_Load(object sender, EventArgs e)
        {
            this.BackColor = Color.LightBlue;
            this.Width = 700;
            this.Height = 600;
        }

        private void btnPickColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                LblSelectedColor.Text = $"Selected Color: {colorDialog1.Color.Name}";
                LblSelectedColor.BackColor = colorDialog1.Color;
            }
        }

        //  كائن يمثل بيانات الطالب
        public class StudentData
        {
            public string Name { get; set; }
            public string Email { get; set; }
            public string Password { get; set; }
            public string Gender { get; set; }
            public string Birthdate { get; set; }
            public string Country { get; set; }
            public string FavoriteColor { get; set; }
            public string PicturePath { get; set; }
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            // التحقق من صحة المدخلات
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Name is required!");
                return;
            }

            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email address!");
                return;
            }

            // جمع البيانات
            string gender = rdoMale.Checked ? "Male" :
                            rdoFemale.Checked ? "Female" : "Other";

            string color = LblSelectedColor.Text.Replace("Selected Color:", "").Trim();

            Result.Text =
                $"Name: {txtName.Text}\n" +
                $"Email: {txtEmail.Text}\n" +
                $"Gender: {gender}\n" +
                $"Birthdate: {dtpBirthdate.Value.ToShortDateString()}\n" +
                $"Country: {cmbCountry.SelectedItem}\n" +
                $"Favorite Color: {color}";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtName.Text = "";
            txtEmail.Text = "";
            txtPassword.Text = "";
            rdoMale.Checked = rdoFemale.Checked = rdoOther.Checked = false;
            cmbCountry.SelectedIndex = -1;
            dtpBirthdate.Value = DateTime.Now;
            LblSelectedColor.Text = "No Color Selected";
            LblSelectedColor.BackColor = SystemColors.Control;
            lblResult.Text = "";
            picStudent.Image = null;
            txtName.Focus();
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Image Files|.jpg;.jpeg;.png;.bmp;*.gif;.jpg";
            openFileDialog.Title = "اختر صورة الطالب";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                picStudent.Image = Image.FromFile(openFileDialog.FileName);

            }


        }

        //  حفظ البيانات إلى JSON
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Please fill in at least Name and Email before saving!");
                return;
            }

            // إعداد البيانات
            StudentData data = new StudentData
            {
                Name = txtName.Text,
                Email = txtEmail.Text,
                Password = txtPassword.Text,
                Gender = rdoMale.Checked ? "Male" : rdoFemale.Checked ? "Female" : "Other",
                Birthdate = dtpBirthdate.Value.ToShortDateString(),
                Country = cmbCountry.SelectedItem?.ToString(),
                FavoriteColor = LblSelectedColor.Text.Replace("Selected Color:", "").Trim(),
                PicturePath = picStudent.Tag?.ToString() ?? ""
            };

            // تحويل إلى JSON
            string json = JsonSerializer.Serialize(data, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText("student_data.json", json);

            // حفظ الصورة (اختياري)
            if (picStudent.Image != null)
            {
                picStudent.Image.Save("student_picture.jpg");
            }

            MessageBox.Show("Data saved successfully!");
        }

        //  تحميل البيانات من JSON
        private void btnLoad_Click(object sender, EventArgs e)
        {
            if (!File.Exists("student_data.json"))
            {
                MessageBox.Show("No saved data found!");
                return;
            }

            string json = File.ReadAllText("student_data.json");
            StudentData data = JsonSerializer.Deserialize<StudentData>(json);

            // تعبئة الحقول
            txtName.Text = data.Name;
            txtEmail.Text = data.Email;
            txtPassword.Text = data.Password;
            dtpBirthdate.Value = DateTime.Parse(data.Birthdate);
            cmbCountry.SelectedItem = data.Country;
            LblSelectedColor.Text = "Selected Color: " + data.FavoriteColor;

            if (data.Gender == "Male") rdoMale.Checked = true;
            else if (data.Gender == "Female") rdoFemale.Checked = true;
            else rdoOther.Checked = true;

            // تحميل الصورة إن وجدت
            if (File.Exists("student_picture.jpg"))
                picStudent.Image = Image.FromFile("student_picture.jpg");

            MessageBox.Show("Data loaded successfully!");
        }

        
    }
}