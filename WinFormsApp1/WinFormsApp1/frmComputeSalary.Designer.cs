namespace WinFormsApp1
{
    partial class conputeSalary_btn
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
            first_name = new Label();
            last_name = new Label();
            department = new Label();
            job_title = new Label();
            ratePerHour = new Label();
            hoursWorked = new Label();
            firstname_txt = new TextBox();
            lastname_txt = new TextBox();
            dept_txt = new TextBox();
            jobtitle_txt = new TextBox();
            thw_txt = new TextBox();
            rph_txt = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            button1 = new Button();
            firstname_compute = new Label();
            lastname_compute = new Label();
            salary_compute = new Label();
            SuspendLayout();
            // 
            // first_name
            // 
            first_name.AutoSize = true;
            first_name.Location = new Point(245, 89);
            first_name.Name = "first_name";
            first_name.Size = new Size(64, 15);
            first_name.TabIndex = 0;
            first_name.Text = "First Name";
            // 
            // last_name
            // 
            last_name.AutoSize = true;
            last_name.Location = new Point(398, 89);
            last_name.Name = "last_name";
            last_name.Size = new Size(63, 15);
            last_name.TabIndex = 1;
            last_name.Text = "Last Name";
            // 
            // department
            // 
            department.AutoSize = true;
            department.Location = new Point(246, 155);
            department.Name = "department";
            department.Size = new Size(70, 15);
            department.TabIndex = 2;
            department.Text = "Department";
            // 
            // job_title
            // 
            job_title.AutoSize = true;
            job_title.Location = new Point(398, 155);
            job_title.Name = "job_title";
            job_title.Size = new Size(51, 15);
            job_title.TabIndex = 3;
            job_title.Text = "Job Title";
            // 
            // ratePerHour
            // 
            ratePerHour.AutoSize = true;
            ratePerHour.Location = new Point(245, 232);
            ratePerHour.Name = "ratePerHour";
            ratePerHour.Size = new Size(78, 15);
            ratePerHour.TabIndex = 4;
            ratePerHour.Text = "Rate per hour";
            // 
            // hoursWorked
            // 
            hoursWorked.AutoSize = true;
            hoursWorked.Location = new Point(398, 232);
            hoursWorked.Name = "hoursWorked";
            hoursWorked.Size = new Size(112, 15);
            hoursWorked.TabIndex = 5;
            hoursWorked.Text = "Total Hours Worked";
            // 
            // firstname_txt
            // 
            firstname_txt.Location = new Point(246, 107);
            firstname_txt.Name = "firstname_txt";
            firstname_txt.Size = new Size(100, 23);
            firstname_txt.TabIndex = 6;
            // 
            // lastname_txt
            // 
            lastname_txt.Location = new Point(398, 107);
            lastname_txt.Name = "lastname_txt";
            lastname_txt.Size = new Size(100, 23);
            lastname_txt.TabIndex = 7;
            // 
            // dept_txt
            // 
            dept_txt.Location = new Point(246, 173);
            dept_txt.Name = "dept_txt";
            dept_txt.Size = new Size(100, 23);
            dept_txt.TabIndex = 8;
            // 
            // jobtitle_txt
            // 
            jobtitle_txt.Location = new Point(398, 173);
            jobtitle_txt.Name = "jobtitle_txt";
            jobtitle_txt.Size = new Size(100, 23);
            jobtitle_txt.TabIndex = 9;
            // 
            // thw_txt
            // 
            thw_txt.Location = new Point(398, 250);
            thw_txt.Name = "thw_txt";
            thw_txt.Size = new Size(100, 23);
            thw_txt.TabIndex = 10;
            // 
            // rph_txt
            // 
            rph_txt.Location = new Point(245, 250);
            rph_txt.Name = "rph_txt";
            rph_txt.Size = new Size(100, 23);
            rph_txt.TabIndex = 11;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(245, 321);
            label1.Name = "label1";
            label1.Size = new Size(67, 15);
            label1.TabIndex = 12;
            label1.Text = "First Name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(245, 346);
            label2.Name = "label2";
            label2.Size = new Size(66, 15);
            label2.TabIndex = 13;
            label2.Text = "Last Name:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(245, 382);
            label3.Name = "label3";
            label3.Size = new Size(71, 15);
            label3.TabIndex = 14;
            label3.Text = "Basic Salary:";
            // 
            // button1
            // 
            button1.Location = new Point(318, 279);
            button1.Name = "button1";
            button1.Size = new Size(102, 23);
            button1.TabIndex = 15;
            button1.Text = "Compute Salary";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // firstname_compute
            // 
            firstname_compute.AutoSize = true;
            firstname_compute.Location = new Point(318, 321);
            firstname_compute.Name = "firstname_compute";
            firstname_compute.Size = new Size(38, 15);
            firstname_compute.TabIndex = 16;
            firstname_compute.Text = "label4";
            // 
            // lastname_compute
            // 
            lastname_compute.AutoSize = true;
            lastname_compute.Location = new Point(318, 346);
            lastname_compute.Name = "lastname_compute";
            lastname_compute.Size = new Size(38, 15);
            lastname_compute.TabIndex = 17;
            lastname_compute.Text = "label4";
            // 
            // salary_compute
            // 
            salary_compute.AutoSize = true;
            salary_compute.Location = new Point(322, 382);
            salary_compute.Name = "salary_compute";
            salary_compute.Size = new Size(38, 15);
            salary_compute.TabIndex = 18;
            salary_compute.Text = "label4";
            // 
            // conputeSalary_btn
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(salary_compute);
            Controls.Add(lastname_compute);
            Controls.Add(firstname_compute);
            Controls.Add(button1);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(rph_txt);
            Controls.Add(thw_txt);
            Controls.Add(jobtitle_txt);
            Controls.Add(dept_txt);
            Controls.Add(lastname_txt);
            Controls.Add(firstname_txt);
            Controls.Add(hoursWorked);
            Controls.Add(ratePerHour);
            Controls.Add(job_title);
            Controls.Add(department);
            Controls.Add(last_name);
            Controls.Add(first_name);
            Name = "conputeSalary_btn";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label first_name;
        private Label last_name;
        private Label department;
        private Label job_title;
        private Label ratePerHour;
        private Label hoursWorked;
        private TextBox firstname_txt;
        private TextBox lastname_txt;
        private TextBox dept_txt;
        private TextBox jobtitle_txt;
        private TextBox thw_txt;
        private TextBox rph_txt;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button button1;
        private Label firstname_compute;
        private Label lastname_compute;
        private Label salary_compute;
    }
}
