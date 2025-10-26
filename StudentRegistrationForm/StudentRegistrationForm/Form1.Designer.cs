namespace StudentRegistrationForm
{
    partial class frmRegistration
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblName = new Label();
            lblEmail = new Label();
            lblGender = new Label();
            lblPassword = new Label();
            lblResult = new Label();
            lblCountry = new Label();
            lblBirthdate = new Label();
            lblColor = new Label();
            txtName = new TextBox();
            txtPassword = new TextBox();
            txtEmail = new TextBox();
            prgGenderr = new GroupBox();
            rdoOther = new RadioButton();
            rdoFemale = new RadioButton();
            radioButton1 = new RadioButton();
            rdoMale = new RadioButton();
            btnPickColor = new Button();
            LblSelectedColor = new Label();
            colorDialog1 = new ColorDialog();
            dtpBirthdate = new DateTimePicker();
            cmbCountry = new ComboBox();
            btnSubmit = new Button();
            Result = new Label();
            btnReset = new Button();
            picStudent = new PictureBox();
            btnUpload = new Button();
            btnLoad = new Button();
            btnSave = new Button();
            prgGenderr.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).BeginInit();
            SuspendLayout();
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblName.Location = new Point(30, 30);
            lblName.Name = "lblName";
            lblName.Size = new Size(52, 21);
            lblName.TabIndex = 0;
            lblName.Text = "Name";
            // 
            // lblEmail
            // 
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 12F);
            lblEmail.Location = new Point(30, 70);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(48, 21);
            lblEmail.TabIndex = 1;
            lblEmail.Text = "Email";
            // 
            // lblGender
            // 
            lblGender.AutoSize = true;
            lblGender.FlatStyle = FlatStyle.System;
            lblGender.Font = new Font("Segoe UI", 12F);
            lblGender.Location = new Point(30, 150);
            lblGender.Name = "lblGender";
            lblGender.Size = new Size(61, 21);
            lblGender.TabIndex = 2;
            lblGender.Text = "Gender";
        
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.Font = new Font("Segoe UI", 12F);
            lblPassword.Location = new Point(30, 110);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(76, 21);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Password";
            // 
            // lblResult
            // 
            lblResult.AutoSize = true;
            lblResult.Font = new Font("Segoe UI", 12F);
            lblResult.Location = new Point(30, 400);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(54, 21);
            lblResult.TabIndex = 4;
            lblResult.Text = "empty";
            // 
            // lblCountry
            // 
            lblCountry.AutoSize = true;
            lblCountry.Font = new Font("Segoe UI", 12F);
            lblCountry.Location = new Point(30, 270);
            lblCountry.Name = "lblCountry";
            lblCountry.Size = new Size(114, 21);
            lblCountry.TabIndex = 5;
            lblCountry.Text = "Select_Country";
            // 
            // lblBirthdate
            // 
            lblBirthdate.AutoSize = true;
            lblBirthdate.Font = new Font("Segoe UI", 12F);
            lblBirthdate.Location = new Point(30, 230);
            lblBirthdate.Name = "lblBirthdate";
            lblBirthdate.Size = new Size(73, 21);
            lblBirthdate.TabIndex = 6;
            lblBirthdate.Text = "Birthdate";
            // 
            // lblColor
            // 
            lblColor.AutoSize = true;
            lblColor.Font = new Font("Segoe UI", 12F);
            lblColor.Location = new Point(30, 190);
            lblColor.Name = "lblColor";
            lblColor.Size = new Size(110, 21);
            lblColor.TabIndex = 7;
            lblColor.Text = "Favorite_Color";
            // 
            // txtName
            // 
            txtName.Location = new Point(150, 30);
            txtName.Name = "txtName";
            txtName.Size = new Size(200, 23);
            txtName.TabIndex = 8;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(150, 110);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(200, 25);
            txtPassword.TabIndex = 10;
            // 
            // txtEmail
            // 
            txtEmail.Location = new Point(150, 70);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(200, 23);
            txtEmail.TabIndex = 11;
            // 
            // prgGenderr
            // 
            prgGenderr.Controls.Add(rdoOther);
            prgGenderr.Controls.Add(rdoFemale);
            prgGenderr.Controls.Add(radioButton1);
            prgGenderr.Controls.Add(rdoMale);
            prgGenderr.Location = new Point(150, 140);
            prgGenderr.Name = "prgGenderr";
            prgGenderr.Size = new Size(200, 50);
            prgGenderr.TabIndex = 17;
            prgGenderr.TabStop = false;
            prgGenderr.Text = "Gender";
            // 
            // rdoOther
            // 
            rdoOther.AutoSize = true;
            rdoOther.Location = new Point(140, 20);
            rdoOther.Name = "rdoOther";
            rdoOther.Size = new Size(55, 19);
            rdoOther.TabIndex = 3;
            rdoOther.TabStop = true;
            rdoOther.Text = "Other";
            rdoOther.UseVisualStyleBackColor = true;
            // 
            // rdoFemale
            // 
            rdoFemale.AutoSize = true;
            rdoFemale.Location = new Point(70, 20);
            rdoFemale.Name = "rdoFemale";
            rdoFemale.Size = new Size(63, 19);
            rdoFemale.TabIndex = 2;
            rdoFemale.TabStop = true;
            rdoFemale.Text = "Feamle";
            rdoFemale.UseVisualStyleBackColor = true;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(20, 140);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(55, 19);
            radioButton1.TabIndex = 1;
            radioButton1.TabStop = true;
            radioButton1.Text = "Other";
            radioButton1.UseVisualStyleBackColor = true;
            // 
            // rdoMale
            // 
            rdoMale.AutoSize = true;
            rdoMale.Location = new Point(10, 20);
            rdoMale.Name = "rdoMale";
            rdoMale.Size = new Size(51, 19);
            rdoMale.TabIndex = 0;
            rdoMale.TabStop = true;
            rdoMale.Text = "Male";
            rdoMale.UseVisualStyleBackColor = true;
            // 
            // btnPickColor
            // 
            btnPickColor.Location = new Point(150, 190);
            btnPickColor.Name = "btnPickColor";
            btnPickColor.Size = new Size(75, 23);
            btnPickColor.TabIndex = 18;
            btnPickColor.Text = "Choose Color";
            btnPickColor.UseVisualStyleBackColor = true;
            btnPickColor.Click += btnPickColor_Click;
            // 
            // LblSelectedColor
            // 
            LblSelectedColor.AutoSize = true;
            LblSelectedColor.Location = new Point(300, 190);
            LblSelectedColor.Name = "LblSelectedColor";
            LblSelectedColor.Size = new Size(102, 15);
            LblSelectedColor.TabIndex = 19;
            LblSelectedColor.Text = "No Color Selected";
            // 
            // dtpBirthdate
            // 
            dtpBirthdate.Format = DateTimePickerFormat.Short;
            dtpBirthdate.Location = new Point(150, 230);
            dtpBirthdate.Name = "dtpBirthdate";
            dtpBirthdate.Size = new Size(200, 23);
            dtpBirthdate.TabIndex = 20;
            // 
            // cmbCountry
            // 
            cmbCountry.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCountry.FormattingEnabled = true;
            cmbCountry.Location = new Point(150, 270);
            cmbCountry.Name = "cmbCountry";
            cmbCountry.Size = new Size(121, 23);
            cmbCountry.TabIndex = 21;
            // 
            // btnSubmit
            // 
            btnSubmit.Location = new Point(150, 320);
            btnSubmit.Name = "btnSubmit";
            btnSubmit.Size = new Size(100, 30);
            btnSubmit.TabIndex = 22;
            btnSubmit.Text = "Register";
            btnSubmit.UseVisualStyleBackColor = true;
            btnSubmit.Click += btnSubmit_Click;
            // 
            // Result
            // 
            Result.BorderStyle = BorderStyle.FixedSingle;
            Result.Location = new Point(30, 400);
            Result.Name = "Result";
            Result.Size = new Size(500, 50);
            Result.TabIndex = 23;
            Result.Text = "empty,will be used to show results";
            // 
            // btnReset
            // 
            btnReset.Location = new Point(260, 320);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(100, 30);
            btnReset.TabIndex = 24;
            btnReset.Text = "Reset ";
            btnReset.UseVisualStyleBackColor = true;
            btnReset.Click += btnReset_Click;
            // 
            // picStudent
            // 
            picStudent.BorderStyle = BorderStyle.FixedSingle;
            picStudent.Location = new Point(400, 30);
            picStudent.Name = "picStudent";
            picStudent.Size = new Size(120, 120);
            picStudent.SizeMode = PictureBoxSizeMode.StretchImage;
            picStudent.TabIndex = 25;
            picStudent.TabStop = false;
            // 
            // btnUpload
            // 
            btnUpload.Location = new Point(400, 160);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(120, 30);
            btnUpload.TabIndex = 26;
            btnUpload.Text = "Upload Picture";
            btnUpload.UseVisualStyleBackColor = true;
            btnUpload.Click += btnUpload_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(150, 360);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(100, 30);
            btnLoad.TabIndex = 27;
            btnLoad.Text = "Load Data";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(260, 360);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 30);
            btnSave.TabIndex = 28;
            btnSave.Text = "Save Data";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // frmRegistration
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(584, 461);
            Controls.Add(btnSave);
            Controls.Add(btnLoad);
            Controls.Add(btnUpload);
            Controls.Add(picStudent);
            Controls.Add(btnReset);
            Controls.Add(Result);
            Controls.Add(btnSubmit);
            Controls.Add(cmbCountry);
            Controls.Add(dtpBirthdate);
            Controls.Add(LblSelectedColor);
            Controls.Add(btnPickColor);
            Controls.Add(prgGenderr);
            Controls.Add(txtEmail);
            Controls.Add(txtPassword);
            Controls.Add(txtName);
            Controls.Add(lblColor);
            Controls.Add(lblBirthdate);
            Controls.Add(lblCountry);
            Controls.Add(lblResult);
            Controls.Add(lblPassword);
            Controls.Add(lblGender);
            Controls.Add(lblEmail);
            Controls.Add(lblName);
            Name = "frmRegistration";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "StudentRegistration";
            Load += frmRegistration_Load;
            prgGenderr.ResumeLayout(false);
            prgGenderr.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picStudent).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblName;
        private Label lblEmail;
        private Label lblGender;
        private Label lblPassword;
        private Label lblResult;
        private Label lblCountry;
        private Label lblBirthdate;
        private Label lblColor;
        private TextBox txtName;
        private TextBox txtPassword;
        private TextBox txtEmail;
        private GroupBox prgGenderr;
        private RadioButton rdoMale;
        private RadioButton radioButton1;
        private RadioButton rdoOther;
        private RadioButton rdoFemale;
        private Button btnPickColor;
        private Label LblSelectedColor;
        private ColorDialog colorDialog1;
        private DateTimePicker dtpBirthdate;
        private ComboBox cmbCountry;
        private Button btnSubmit;
        private Label Result;
        private Button btnReset;
        private PictureBox picStudent;
        private Button btnUpload;
        private Button btnLoad;
        private Button btnSave;
    }
}
