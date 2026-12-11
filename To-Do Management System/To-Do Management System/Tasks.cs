using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using To_Do_Management_System.Entities;
using To_Do_Management_System.Repositories;

namespace To_Do_Management_System
{
    public partial class Tasks : Form
    {
        private readonly TaskRepository _taskRepository;

        private List<TaskItem> _userData;
        private List<TaskItem> _sortedUserData;
        private string _userName;
        private bool _allowClose = true;

        public Tasks(List<TaskItem> _userData, string _userName, TaskRepository _taskRepository)
        {
            this._userData = _userData;
            this._sortedUserData = _userData.Select(task => new TaskItem(task.Id, task.Pending, task.Title, task.Desc, task.Priority, task.Deadline)).ToList();

            this._userName = _userName;

            this._taskRepository = _taskRepository;

            InitializeComponent();

            panel1.AutoScroll = true;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;

            label2.Text = _userName + "'s to-do tasks";
            label2.Location = new Point(this.Width / 2 - label2.Width / 2, label2.Location.Y);

            InitTable();
        }

        private void InitTable()
        {
            if (_userData.Count == 0)
            {
                tableLayoutPanel1.Visible = false;
                label1.Visible = true;
            }

            //Initial row and columns
            tableLayoutPanel1.RowCount = 1;
            tableLayoutPanel1.ColumnCount = 7;

            //Styles
            // Set each column to equal percent, apply autosize and set border style
            tableLayoutPanel1.ColumnStyles.Clear();
            for (int i = 0; i < tableLayoutPanel1.ColumnCount; i++)
            {
                tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / tableLayoutPanel1.ColumnCount));
            }
            tableLayoutPanel1.AutoSize = true;
            tableLayoutPanel1.CellBorderStyle = TableLayoutPanelCellBorderStyle.Single;

            // Create titles
            Label status = new Label
            {
                Text = "Status\n(Click to set)",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            Label title = new Label
            {
                Text = "Title",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            Label desc = new Label
            {
                Text = "Description",MinimumSize = new Size(0, 30),
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,

            };

            Label prioritry = new Label
            {
                Text = "Priority",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label deadline = new Label
            {
                Text = "Deadline\n(M/D/Y)",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label modify = new Label
            {
                Text = "Modify",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label delete = new Label
            {
                Text = "Delete",
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            tableLayoutPanel1.Controls.Add(status, 0, 0);
            tableLayoutPanel1.Controls.Add(title, 1, 0);
            tableLayoutPanel1.Controls.Add(desc, 2, 0);
            tableLayoutPanel1.Controls.Add(prioritry, 3, 0);
            tableLayoutPanel1.Controls.Add(deadline, 4, 0);
            tableLayoutPanel1.Controls.Add(modify, 5, 0);
            tableLayoutPanel1.Controls.Add(delete, 6, 0);

            // Add tasks as rows
            foreach(TaskItem task in _userData)
            {
                AddTask(task);
            }
        }

        private void AddTask(TaskItem task)
        {
            //Make table visible and get style data
            label1.Visible = false;
            tableLayoutPanel1.RowCount += 1;
            tableLayoutPanel1.Visible = true;
            int rows = tableLayoutPanel1.RowCount;
            int colWidth = tableLayoutPanel1.GetColumnWidths()[0];
            int rowHeight = 60;

            // Create a status label with click event
            Label pendingLabel = new Label
            {
                Tag = task.Id,
                Text = task.Pending,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                MinimumSize = new Size(0, rowHeight),
                ForeColor = task.Pending.Equals("Pending") ? Color.DarkOrange : Color.Green
        };

            pendingLabel.Click += StatusChange;

            // Create a task name label
            Label titleLabel = new Label
            {
                Tag = task.Id,
                Text = task.Title,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                MaximumSize = new Size(colWidth - 5, 0),
            };

            // Create a task description label
            Label descLabel = new Label 
            {
                Tag = task.Id,
                Text = task.Desc,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                MaximumSize = new Size(colWidth - 5, 0)

            };  

            // Create a task label indicating priority
            Label prioritryLabel = new Label
            {
                Tag = task.Id,
                Text = task.Priority,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                ForeColor = ReturnPriorityColor(int.Parse(task.Priority))
            };

            // Create a task label for the deadline
            Label deadlineLabel = new Label
            {
                Tag = task.Id,
                Text = task.Deadline,
                AutoSize = true,
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
            };

            //Create the icons for delete/modify
            PictureBox delete = new PictureBox
            {
                Tag = task.Id,
                Image = Properties.Resources.delete,
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = colWidth - 8,
                Height = rowHeight - 8,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.None
            };

            delete.Click += DeleteTaskEvent;

            PictureBox modify = new PictureBox
            {
                Tag = task.Id,
                Image = Properties.Resources.modify,
                SizeMode = PictureBoxSizeMode.Zoom,
                Width = colWidth - 8,
                Height = rowHeight - 8,
                Cursor = Cursors.Hand,
                Anchor = AnchorStyles.None
            };

            modify.Click += ModifyTaskEvent;

            //Add the controls
            tableLayoutPanel1.Controls.Add(pendingLabel, 0, rows - 1);
            tableLayoutPanel1.Controls.Add(titleLabel, 1, rows - 1);
            tableLayoutPanel1.Controls.Add(descLabel, 2, rows - 1);
            tableLayoutPanel1.Controls.Add(prioritryLabel, 3, rows - 1);
            tableLayoutPanel1.Controls.Add(deadlineLabel, 4, rows - 1);
            tableLayoutPanel1.Controls.Add(modify, 5, rows - 1);
            tableLayoutPanel1.Controls.Add(delete, 6, rows - 1);

        }

        private Color ReturnPriorityColor(int priority)
        {
            Color color;

            if (priority >= 1 && priority <= 4) 
            {
                color = Color.Green;
            }
            else if(priority >= 5 && priority <= 8)
            {
                color = Color.DarkOrange;
            }
            else
            {
                color = Color.Red;
            }

            return color;
        }

        private void StatusChange(object sender, EventArgs e)
        {
            //modify status from database first and only if succeeds, update UI and list
            string selectedId = ((Label)sender).Tag.ToString();

            string text = ((Label)sender).Text;
            string newText = text.Equals("Pending") ? "Completed" : "Pending";

            var result = _taskRepository.UpdateTaskStatusById(selectedId, newText);

            if (!result.message.Equals(""))
            {
                MessageBox.Show("Could not update task status from database: " + result.message);
                return;
            }     
            else if (!result.singleRowChanged)
            {
                MessageBox.Show("Something unexpected occured during update of task status in database");
                return;
            }

            Color newColor = newText.Equals("Pending") ? Color.DarkOrange : Color.Green;
            ((Label)sender).Text = newText;
            ((Label)sender).ForeColor = newColor;

            _sortedUserData.Find(task => task.Id == selectedId).Pending = newText;
            _userData.Find(task => task.Id == selectedId).Pending = newText;
           
        }

        private void DeleteTaskEvent(object sender, EventArgs e)
        { 
            //delete from database first and only if succeeds, update UI and list
            string selectedId = ((PictureBox)sender).Tag.ToString();

            var result = _taskRepository.DeleteTaskById(selectedId);

            if (!result.message.Equals(""))
            {
                MessageBox.Show("Could not delete task from database: " + result.message);
                return;
            }
            else if (!result.singleRowChanged)
            {
                MessageBox.Show("Something unexpected occured during deletion of task in database");
                return;
            }

            this.Hide();

            int taskRow = tableLayoutPanel1.GetRow((PictureBox)sender);

            // 1. Remove all controls in the row
            for (int i = 0; i <= tableLayoutPanel1.ColumnCount - 1; i++)
            {
                var control = tableLayoutPanel1.GetControlFromPosition(i, taskRow);
                tableLayoutPanel1.Controls.Remove(control);
                control.Dispose();
            }

            // 2. Move all rows below up by one
            for (int row = taskRow + 1; row <= tableLayoutPanel1.RowCount - 1; row++)
            {
                for (int col = 0; col <= tableLayoutPanel1.ColumnCount - 1; col++)
                {
                    var control = tableLayoutPanel1.GetControlFromPosition(col, row);
                    tableLayoutPanel1.SetRow(control, row - 1);
                }
            }

            // 3. Decrease RowCount (also removes last remaining row)
            tableLayoutPanel1.RowCount -= 1;

            if (tableLayoutPanel1.RowCount == 1)
            {
                tableLayoutPanel1.Visible = false;
                label1.Visible = true;
            }

            _sortedUserData.Remove(_sortedUserData.Find(task => task.Id == selectedId));
            _userData.Remove(_userData.Find(task => task.Id == selectedId));

            this.Show();
        }

        private void ModifyTaskEvent(object sender, EventArgs e)
        {
            _allowClose = false;
            string modId = ((PictureBox)sender).Tag.ToString();
            this.Close();
            new TaskDetails(modId, _userName, _userData, _taskRepository).Show();
        }


        private void addTodoTaskToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _allowClose = false;
            this.Close();
            new TaskDetails("", _userName, _userData, _taskRepository).Show();    
        }

        private void prioriyToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

            TableLayoutPanel dataTable = tableLayoutPanel1;
            string sortBy = ((ToolStripMenuItem)sender).Text;

            this.Hide();

            // Apply chosen sort
            if (sortBy.Equals("Priority") && ((ToolStripMenuItem)sender).Checked)
            {
                dateToolStripMenuItem.Checked = false;
                _sortedUserData = _sortedUserData.OrderBy(task => int.Parse(task.Priority)).ToList();
            }
            else if(sortBy.Equals("Priority") && !((ToolStripMenuItem)sender).Checked)
            {
                _sortedUserData = _userData.Select(task => new TaskItem(task.Id, task.Pending, task.Title, task.Desc, task.Priority, task.Deadline)).ToList();
            }
            else if(sortBy.Equals("Date") && ((ToolStripMenuItem)sender).Checked)
            {
                prioriyToolStripMenuItem.Checked = false;
                _sortedUserData = _sortedUserData.OrderBy(task => DateTime.ParseExact(task.Deadline, "MM/dd/yyyy", CultureInfo.InvariantCulture)).ToList();
            }
            else if(sortBy.Equals("Date") && !((ToolStripMenuItem)sender).Checked)
            {
                _sortedUserData = _userData.Select(task => new TaskItem(task.Id, task.Pending, task.Title, task.Desc, task.Priority, task.Deadline)).ToList();
            }
          
            //Remove old and add new sorted text with correct format
            //Also change the ids to the pictureboxes
            for (int row = 1; row <= dataTable.RowCount - 1; row++)
            {
                for (int col = 0; col <= dataTable.ColumnCount - 1; col++)
                {
                    Control ctrl = dataTable.GetControlFromPosition(col, row);
                    ctrl.Tag = _sortedUserData[row - 1].Id;

                    switch (col)
                    {
                        case 0:
                            ctrl.Text = _sortedUserData[row - 1].Pending;
                            ctrl.ForeColor = ctrl.Text.Equals("Pending") ? Color.DarkOrange : Color.Green;
                            break;
                        case 1:
                            ctrl.Text = _sortedUserData[row - 1].Title;
                            break;
                        case 2:
                            ctrl.Text = _sortedUserData[row - 1].Desc;
                            break;
                        case 3:
                            ctrl.Text = _sortedUserData[row - 1].Priority;
                            ctrl.ForeColor = ReturnPriorityColor(int.Parse(_sortedUserData[row - 1].Priority));
                            break;
                        case 4:
                            ctrl.Text = _sortedUserData[row - 1].Deadline;
                            break;
                    }   
                }
            }

            this.Show();
        }


        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            if(_allowClose)
                Application.OpenForms[0].Show();
        }
    }
}
