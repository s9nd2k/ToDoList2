namespace ToDoWinForms.Control
{
    partial class TaskControl
    {
        /// <summary> 
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором компонентов

        /// <summary> 
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            TaskGroup = new GroupBox();
            EditButton = new Button();
            DelitButton = new Button();
            DescriptionLable = new Label();
            TaskIsComplited = new CheckBox();
            TaskGroup.SuspendLayout();
            SuspendLayout();
            // 
            // TaskGroup
            // 
            TaskGroup.Controls.Add(EditButton);
            TaskGroup.Controls.Add(DelitButton);
            TaskGroup.Controls.Add(DescriptionLable);
            TaskGroup.Controls.Add(TaskIsComplited);
            TaskGroup.Dock = DockStyle.Fill;
            TaskGroup.Location = new Point(0, 0);
            TaskGroup.Name = "TaskGroup";
            TaskGroup.Size = new Size(1382, 278);
            TaskGroup.TabIndex = 0;
            TaskGroup.TabStop = false;
            TaskGroup.Text = "Title";
            // 
            // EditButton
            // 
            EditButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            EditButton.Location = new Point(1000, 223);
            EditButton.Name = "EditButton";
            EditButton.Size = new Size(155, 47);
            EditButton.TabIndex = 3;
            EditButton.Text = "Edit";
            EditButton.UseVisualStyleBackColor = true;
            // 
            // DelitButton
            // 
            DelitButton.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            DelitButton.Location = new Point(1161, 223);
            DelitButton.Name = "DelitButton";
            DelitButton.Size = new Size(211, 47);
            DelitButton.TabIndex = 2;
            DelitButton.Text = "Delete";
            DelitButton.UseVisualStyleBackColor = true;
            // 
            // DescriptionLable
            // 
            DescriptionLable.AutoSize = true;
            DescriptionLable.Location = new Point(36, 137);
            DescriptionLable.Name = "DescriptionLable";
            DescriptionLable.Size = new Size(67, 15);
            DescriptionLable.TabIndex = 1;
            DescriptionLable.Text = "Description";
            // 
            // TaskIsComplited
            // 
            TaskIsComplited.AutoSize = true;
            TaskIsComplited.Location = new Point(15, 138);
            TaskIsComplited.Name = "TaskIsComplited";
            TaskIsComplited.Size = new Size(15, 14);
            TaskIsComplited.TabIndex = 0;
            TaskIsComplited.UseVisualStyleBackColor = true;
            // 
            // TaskControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(TaskGroup);
            Name = "TaskControl";
            Size = new Size(1382, 278);
            TaskGroup.ResumeLayout(false);
            TaskGroup.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox TaskGroup;
        private Button EditButton;
        private Button DelitButton;
        private Label DescriptionLable;
        private CheckBox TaskIsComplited;
    }
}
