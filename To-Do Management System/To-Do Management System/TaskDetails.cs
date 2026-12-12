using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using To_Do_Management_System.Entities;
using To_Do_Management_System.Repositories;

namespace To_Do_Management_System
{
    public partial class TaskDetails : Form
    {
        private readonly TaskRepository _taskRepository;

        private TaskItem _modTask = null;
        private string _userName;
        private List<TaskItem> _userData;

        public TaskDetails(string modId, string userName, List<TaskItem> userData, TaskRepository taskRepository)
        {
            InitializeComponent();

            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            dateTimePickerDeadline.MinDate = DateTime.Today;

            this._userName = userName;
            this._userData = userData;

            this._taskRepository = taskRepository;

            if (!modId.Equals(""))
            {
                // This TaskItem object refers to the list object directly
                this._modTask = _userData.Find(task => task.Id == modId);

                textBoxTitle.Text = this._modTask.Title;
                richTextBoxDescription.Text = this._modTask.Desc;
                numericUpDownPriority.Value = decimal.Parse(this._modTask.Priority);
                DateTime date = DateTime.ParseExact(this._modTask.Deadline, "MM/dd/yyyy", CultureInfo.InvariantCulture);
                DateTime today = DateTime.ParseExact(DateTime.Today.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture), "MM/dd/yyyy", CultureInfo.InvariantCulture);
                dateTimePickerDeadline.Value = date < today ?  today : date;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string taskTitle = textBoxTitle.Text;
            string taskDesc = richTextBoxDescription.Text;
            string taskPriority = numericUpDownPriority.Value.ToString();
            string taskDeadline = dateTimePickerDeadline.Value.ToString("MM/dd/yyyy", CultureInfo.InvariantCulture);

            if (string.IsNullOrWhiteSpace(taskTitle))
            {
                MessageBox.Show("Please provide a title");
                return;
            }

            if(this._modTask != null)
            {
                //update database first and if it succeeds, update the local list as well
                TaskItem newTask = new TaskItem(this._modTask.Id, this._modTask.Pending, taskTitle, taskDesc, taskPriority, taskDeadline);

                var result = _taskRepository.UpdateTaskById(newTask);

                if (!result.message.Equals(""))
                {
                    MessageBox.Show("Could not update task from database: " + result.message);
                    return;
                }
                else if (!result.singleRowChanged)
                {
                    MessageBox.Show("Something unexpected occured during update of task in database");
                    return;
                }

                this._modTask.Title = newTask.Title;
                this._modTask.Desc = newTask.Desc;
                this._modTask.Priority = newTask.Priority;
                this._modTask.Deadline = newTask.Deadline;
            }
            else
            {
                TaskItem task = new TaskItem("", "Pending", taskTitle, taskDesc, taskPriority, taskDeadline);
                var result = _taskRepository.AddTask(task, _userName);

                if (!result.message.Equals(""))
                {
                    MessageBox.Show("An error occured while trying to add task info into database: " + result.message);
                    return;
                }
                else if(result.lastId == null)
                {
                    MessageBox.Show("Could not add task info into database");
                    return;
                }

                _userData.Add(new TaskItem(result.lastId, "Pending", taskTitle, taskDesc, taskPriority, taskDeadline));
            }
            
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form3_FormClosed(object sender, FormClosedEventArgs e)
        {
            new Tasks(_userData, _userName, _taskRepository).Show();
        }
    }
}
