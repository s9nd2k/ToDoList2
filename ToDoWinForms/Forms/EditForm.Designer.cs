namespace ToDoWinForms.Forms
{
    partial class EditForm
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
            TitleGroup = new GroupBox();
            title = new TextBox();
            DescriptionGroup = new GroupBox();
            descriptions = new TextBox();
            DeadLineGroup = new GroupBox();
            Date = new DateTimePicker();
            ButtonSave = new Button();
            BackButton = new Button();
            TitleGroup.SuspendLayout();
            DescriptionGroup.SuspendLayout();
            DeadLineGroup.SuspendLayout();
            SuspendLayout();
            // 
            // TitleGroup
            // 
            TitleGroup.Controls.Add(title);
            TitleGroup.Location = new Point(9, 12);
            TitleGroup.Name = "TitleGroup";
            TitleGroup.Size = new Size(779, 60);
            TitleGroup.TabIndex = 0;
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
            // DescriptionGroup
            // 
            DescriptionGroup.Controls.Add(descriptions);
            DescriptionGroup.Location = new Point(9, 78);
            DescriptionGroup.Name = "DescriptionGroup";
            DescriptionGroup.Size = new Size(776, 60);
            DescriptionGroup.TabIndex = 1;
            DescriptionGroup.TabStop = false;
            DescriptionGroup.Text = "Description";
            // 
            // descriptions
            // 
            descriptions.Dock = DockStyle.Right;
            descriptions.Location = new Point(6, 19);
            descriptions.Name = "descriptions";
            descriptions.Size = new Size(767, 23);
            descriptions.TabIndex = 0;
            // 
            // DeadLineGroup
            // 
            DeadLineGroup.Controls.Add(Date);
            DeadLineGroup.Location = new Point(9, 144);
            DeadLineGroup.Name = "DeadLineGroup";
            DeadLineGroup.Size = new Size(776, 60);
            DeadLineGroup.TabIndex = 2;
            DeadLineGroup.TabStop = false;
            DeadLineGroup.Text = "DeadLine";
            // 
            // Date
            // 
            Date.Dock = DockStyle.Right;
            Date.Location = new Point(6, 19);
            Date.Name = "Date";
            Date.Size = new Size(767, 23);
            Date.TabIndex = 0;
            // 
            // ButtonSave
            // 
            ButtonSave.BackColor = Color.Green;
            ButtonSave.Font = new Font("Segoe UI", 72F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ButtonSave.ForeColor = Color.FloralWhite;
            ButtonSave.Location = new Point(8, 206);
            ButtonSave.Name = "ButtonSave";
            ButtonSave.Size = new Size(780, 142);
            ButtonSave.TabIndex = 3;
            ButtonSave.Text = "Save Changes";
            ButtonSave.UseVisualStyleBackColor = false;
            ButtonSave.Click += OnSaveCliked;
            // 
            // BackButton
            // 
            BackButton.BackColor = SystemColors.Control;
            BackButton.Font = new Font("Segoe UI", 2.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            BackButton.Location = new Point(313, 600);
            BackButton.Name = "BackButton";
            BackButton.Size = new Size(21, 17);
            BackButton.TabIndex = 4;
            BackButton.Text = "Назад";
            BackButton.UseVisualStyleBackColor = false;
            // 
            // EditForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(795, 354);
            Controls.Add(BackButton);
            Controls.Add(ButtonSave);
            Controls.Add(DeadLineGroup);
            Controls.Add(DescriptionGroup);
            Controls.Add(TitleGroup);
            Name = "EditForm";
            Text = "EditForm";
            TitleGroup.ResumeLayout(false);
            TitleGroup.PerformLayout();
            DescriptionGroup.ResumeLayout(false);
            DescriptionGroup.PerformLayout();
            DeadLineGroup.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox TitleGroup;
        private TextBox title;
        private GroupBox DescriptionGroup;
        private TextBox descriptions;
        private GroupBox DeadLineGroup;
        private DateTimePicker Date;
        private Button ButtonSave;
        private Button BackButton;
    }
}