using System;
using System.Collections.Generic;
using System.IO;
using System.Windows.Forms;
using Newtonsoft.Json;

namespace TelebeSiyahisi
{
    public partial class Form1 : Form
    {
        private List<string> _emails = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            lblStatus.Text = "Yüklənir...";
            dgvStudents.DataSource = null;
            lstErrors.Items.Clear();
            _emails.Clear();

            try
            {
                string json = File.ReadAllText("students.json");
                List<StudentDto> items = JsonConvert.DeserializeObject<List<StudentDto>>(json);
                if (items == null)
                {
                    items = new List<StudentDto>();
                }

                List<Student> students = new List<Student>();
                for (int i = 0; i < items.Count; i++)
                {
                    int elementNo = i + 1;
                    try
                    {
                        Student student = Validate(items[i]);
                        students.Add(student);
                    }
                    catch (InvalidAgeException ex)
                    {
                        ShowError(elementNo, ex.Message);
                    }
                    catch (DuplicateEmailException ex)
                    {
                        ShowError(elementNo, ex.Message);
                    }
                    catch (ArgumentException ex)
                    {
                        ShowError(elementNo, ex.Message);
                    }
                }

                dgvStudents.DataSource = students;
                int errorCount = lstErrors.Items.Count;
                lblStatus.Text = $"Hazırdır: {students.Count} düzgün, {errorCount} xətalı element";
            }
            catch (FileNotFoundException)
            {
                lblStatus.Text = "Xəta";
                MessageBox.Show("students.json faylı tapılmadı.", "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (JsonException ex)
            {
                lblStatus.Text = "Xəta";
                MessageBox.Show("JSON faylı düzgün deyil: " + ex.Message, "Xəta",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                lblStatus.Text += " (əməliyyat bitdi)";
            }
        }

        private Student Validate(StudentDto dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Email))
            {
                throw new ArgumentException("E-poçt boşdur");
            }

            if (!int.TryParse(dto.Age, out int age))
            {
                throw new InvalidAgeException($"Yaş ədəd deyil: {dto.Age}");
            }

            if (age < 16 || age > 60)
            {
                throw new InvalidAgeException($"Yaş 16–60 aralığında olmalıdır: {age}");
            }

            string email = dto.Email.Trim();
            if (_emails.Contains(email))
            {
                throw new DuplicateEmailException(email);
            }

            _emails.Add(email);
            return new Student
            {
                Name = dto.Name,
                Age = age,
                Email = email
            };
        }

        private void ShowError(int elementNo, string message)
        {
            lstErrors.Items.Add($"Element {elementNo}: {message}");
        }
    }
}
