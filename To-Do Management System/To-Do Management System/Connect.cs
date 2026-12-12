using System;
using System.Collections.Generic;
using System.Windows.Forms;
using To_Do_Management_System.Entities;
using To_Do_Management_System.Repositories;
using To_Do_Management_System.Services;
using To_Do_Management_System.Utilities;

namespace To_Do_Management_System
{
    public partial class Todo_App : Form
    {
        private TaskRepository _taskRepository;
        private AuthService _authService;

        public Todo_App()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.loginPanel.Visible = false;
        }

        private void button2_Click(object sender, EventArgs e)
        {

            string connectionString = DbConnectionHelper.GetConnectionString(textBoxDbServer.Text, textBoxDbUsername.Text, textBoxDbPassword.Text);
            var result = DbConnectionHelper.TestConnection(connectionString);

            if (!result.connected)
            {
                MessageBox.Show("Something went wrong during database connection. Please check your information and try again\n\n" + result.message);
                return;
            }

            UserRepository userRepository = new UserRepository(connectionString);
            _taskRepository = new TaskRepository(connectionString);

            _authService = new AuthService(userRepository, _taskRepository);

            this.loginPanel.Visible = true;
        }

        private void loginbtn_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxLoginUsername.Text) || string.IsNullOrEmpty(textBoxLoginPassword.Text))
            {
                MessageBox.Show("Please provide all the required information");
                return;
            }

            User user = new User(textBoxLoginUsername.Text, textBoxLoginPassword.Text);

            var result = _authService.Login(user);

            if (!result.message.Equals(""))
            {
                MessageBox.Show("Error During login process: " + result.message);
                return;
            }

            List<TaskItem> userData = result.tasks;

            this.Hide();
            new Tasks(userData, user.Username, _taskRepository).Show();
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxRegisterUsername.Text) || string.IsNullOrEmpty(textBoxRegisterPassword.Text) || string.IsNullOrEmpty(textBoxRegisterPassword2.Text))
            {
                MessageBox.Show("Please provide all the required information");
                return;
            }

            var result = _authService.Register(textBoxRegisterUsername.Text, textBoxRegisterPassword.Text, textBoxRegisterPassword2.Text);

            if (!result.success)
                MessageBox.Show("Error During register process: " + result.message);
            else
                MessageBox.Show(result.message);
        }

        private void Todo_App_VisibleChanged(object sender, EventArgs e)
        {
            textBoxLoginPassword.Text = "";
        }
    }

}
