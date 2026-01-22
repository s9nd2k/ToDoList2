using System;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using OperationResults;
using ToDo.Application.Abstractions.Features;

namespace ToDoWinForms.Forms
{
    public partial class EditForm : Form
    {
        private readonly IServiceScope _scope;
        private readonly IServiceProvider _provider;

        public Guid _id;
        public string _title;
        public string _description;
        public long? _deadline;

        public EditForm(IServiceProvider provider)
        {
            _scope = provider.CreateScope();
            _provider = _scope.ServiceProvider;

            InitializeComponent();
            // ButtonSave.Click += OnSaveCliked;
        }

        private void OnSaveCliked(object? sender, EventArgs e)
        {
            ITaskUpdateFeature taskUpdateFeature =
                _provider.GetRequiredService<ITaskUpdateFeature>();

            string titl = title.Text;
            string description = descriptions.Text;
            long? deadline = ((DateTimeOffset)Date.Value).ToUnixTimeSeconds();

            Result SaveRes = taskUpdateFeature.ReWriteTask(
                _id,
                titl,
                description,
                deadline
            );

            if (SaveRes.IsFailure)
            {
                MessageBox.Show(
                    SaveRes.Error.Message,
                    "Create Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "Creation Complited",
                    "Create Succes",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
            Close();
        }

        public void Get(Guid id, string titl, string desc, long? deadline)
        {
            _id = id;
            _title = titl;
            _description = desc;
            _deadline = deadline;

            title.Text = titl;
            descriptions.Text = desc;

            if (deadline != null)
            {
                Date.Value = DateTimeOffset
                    .FromUnixTimeSeconds((long)deadline)
                    .LocalDateTime;
            }
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            _scope.Dispose();
            base.OnClosing(e);
        }
    }
}
