namespace ToDoWinForms.Forms
{
    partial class AddForm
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
            ButtonAdd = new Button();
            DeadLineGroup = new GroupBox();
            DeadLine = new DateTimePicker();
            DescriptionGroup = new GroupBox();
            Description = new TextBox();
            TitleGroup = new GroupBox();
            title = new TextBox();
            BackButton = new Button();
            DeadLineGroup.SuspendLayout();
            DescriptionGroup.SuspendLayout();
            TitleGroup.SuspendLayout();
            SuspendLayout();
            // 
            // ButtonAdd
            // 
            ButtonAdd.BackColor = Color.Green;
            ButtonAdd.Font = new Font("Segoe UI", 72F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ButtonAdd.ForeColor = Color.FloralWhite;
            ButtonAdd.Location = new Point(10, 212);
            ButtonAdd.Name = "ButtonAdd";
            ButtonAdd.Size = new Size(780, 133);
            ButtonAdd.TabIndex = 7;
            ButtonAdd.Text = "ADD";
            ButtonAdd.UseVisualStyleBackColor = false;
            ButtonAdd.Click += OnAddClicked;
            // 
            // DeadLineGroup
            // 
            DeadLineGroup.Controls.Add(DeadLine);
            DeadLineGroup.Location = new Point(11, 150);
            DeadLineGroup.Name = "DeadLineGroup";
            DeadLineGroup.Size = new Size(776, 60);
            DeadLineGroup.TabIndex = 6;
            DeadLineGroup.TabStop = false;
            DeadLineGroup.Text = "DeadLine";
            // 
            // DeadLine
            // 
            DeadLine.Dock = DockStyle.Right;
            DeadLine.Location = new Point(6, 19);
            DeadLine.Name = "DeadLine";
            DeadLine.Size = new Size(767, 23);
            DeadLine.TabIndex = 0;
            // 
            // DescriptionGroup
            // 
            DescriptionGroup.Controls.Add(Description);
            DescriptionGroup.Location = new Point(11, 84);
            DescriptionGroup.Name = "DescriptionGroup";
            DescriptionGroup.Size = new Size(776, 60);
            DescriptionGroup.TabIndex = 5;
            DescriptionGroup.TabStop = false;
            DescriptionGroup.Text = "Description";
            // 
            // Description
            // 
            Description.Dock = DockStyle.Right;
            Description.Location = new Point(6, 19);
            Description.Name = "Description";
            Description.Size = new Size(767, 23);
            Description.TabIndex = 0;
            // 
            // TitleGroup
            // 
            TitleGroup.Controls.Add(title);
            TitleGroup.Location = new Point(11, 18);
            TitleGroup.Name = "TitleGroup";
            TitleGroup.Size = new Size(779, 60);
            TitleGroup.TabIndex = 4;
            TitleGroup.TabStop = false;
            TitleGroup.Text = "Title";
            // 
            // title
            // 
            title.Dock = DockStyle.Right;
            title.Location = new Point(6, 19);
            title.Name = "title";
            title.Size = new Size(770, 23);
            title.TabIndex = 0;
            // 
            // BackButton
            // 
            BackButton.BackColor = SystemColors.Control;
            BackButton.Font = new Font("Segoe UI", 2.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            BackButton.Location = new Point(392, 638);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(21, 17);
            BackButton.TabIndex = 8;
            BackButton.Text = "Назад";
            BackButton.UseVisualStyleBackColor = false;
            // 
            // AddForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 353);
            Controls.Add(BackButton);
            Controls.Add(ButtonAdd);
            Controls.Add(DeadLineGroup);
            Controls.Add(DescriptionGroup);
            Controls.Add(TitleGroup);
            Name = "AddForm";
            Text = "AddForm";
            DeadLineGroup.ResumeLayout(false);
            DescriptionGroup.ResumeLayout(false);
            DescriptionGroup.PerformLayout();
            TitleGroup.ResumeLayout(false);
            TitleGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Button ButtonAdd;
        private GroupBox DeadLineGroup;
        private DateTimePicker DeadLine;
        private GroupBox DescriptionGroup;
        private TextBox Description;
        private GroupBox TitleGroup;
        private TextBox title;
        private Button BackButton;
    }
}