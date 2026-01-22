namespace ToDoWinForms.Forms
{
    partial class TaskForms
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            TolPanel = new Panel();
            Поиск = new Label();
            SearchBox = new TextBox();
            ReFresh = new Button();
            AddButton = new Button();
            TaskListsCont = new FlowLayoutPanel();
            TolPanel.SuspendLayout();
            SuspendLayout();
            // 
            // TolPanel
            // 
            TolPanel.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TolPanel.BackColor = Color.DarkGoldenrod;
            TolPanel.Controls.Add(Поиск);
            TolPanel.Controls.Add(SearchBox);
            TolPanel.Controls.Add(ReFresh);
            TolPanel.Controls.Add(AddButton);
            TolPanel.Location = new Point(12, 393);
            TolPanel.Name = "TolPanel";
            TolPanel.Size = new Size(1401, 158);
            TolPanel.TabIndex = 0;
            // 
            // Поиск
            // 
            Поиск.AutoSize = true;
            Поиск.Font = new Font("Segoe UI", 12F);
            Поиск.ForeColor = SystemColors.ControlLightLight;
            Поиск.Location = new Point(0, 123);
            Поиск.Name = "Поиск";
            Поиск.Size = new Size(54, 21);
            Поиск.TabIndex = 3;
            Поиск.Text = "Поиск";
            // 
            // SearchBox
            // 
            SearchBox.Location = new Point(60, 123);
            SearchBox.Name = "SearchBox";
            SearchBox.Size = new Size(1322, 23);
            SearchBox.TabIndex = 2;
            // 
            // ReFresh
            // 
            ReFresh.Anchor = AnchorStyles.None;
            ReFresh.Location = new Point(712, 3);
            ReFresh.Name = "ReFresh";
            ReFresh.Size = new Size(686, 100);
            ReFresh.TabIndex = 1;
            ReFresh.Text = "ReFresh";
            ReFresh.UseVisualStyleBackColor = true;
            // 
            // AddButton
            // 
            AddButton.Anchor = AnchorStyles.None;
            AddButton.Location = new Point(3, 3);
            AddButton.Name = "AddButton";
            AddButton.Size = new Size(703, 100);
            AddButton.TabIndex = 0;
            AddButton.Text = "Добавить";
            AddButton.UseVisualStyleBackColor = true;
            AddButton.Click += OnAddClicked;
            // 
            // TaskListsCont
            // 
            TaskListsCont.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TaskListsCont.AutoScroll = true;
            TaskListsCont.BackColor = Color.DarkCyan;
            TaskListsCont.Location = new Point(12, 12);
            TaskListsCont.Name = "TaskListsCont";
            TaskListsCont.Size = new Size(1401, 375);
            TaskListsCont.TabIndex = 1;
            // 
            // TaskForms
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1425, 563);
            Controls.Add(TaskListsCont);
            Controls.Add(TolPanel);
            Name = "TaskForms";
            Text = "ToDo";
            TolPanel.ResumeLayout(false);
            TolPanel.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel TolPanel;
        private FlowLayoutPanel TaskListsCont;
        private Button AddButton;
        private Button ReFresh;
        private TextBox SearchBox;
        private Label Поиск;
    }
}