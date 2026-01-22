using System;
using System.ComponentModel;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using OperationResults;
using ToDo.Application.Abstachens.Features;

namespace ToDoWinForms.Forms
{
    public partial class AddForm : Form
    {
        private readonly IServiceScope _scope;
        private readonly IServiceProvider _serviceProvider;

        public AddForm(IServiceProvider serviceProvider)
        {
            InitializeComponent();

            _scope = serviceProvider.CreateScope();
            _serviceProvider = _scope.ServiceProvider;
        }

        private void OnAddClicked(object? sender, EventArgs e)
        {
            ITaskCreateFeature taskCreateFeature =
                _serviceProvider.GetRequiredService<ITaskCreateFeature>();

            string titl = title.Text;
            string description = Description.Text;
            long? deadline = ((DateTimeOffset)DeadLine.Value).ToUnixTimeSeconds();

            Result createResult = taskCreateFeature.Create(
                titl,
                description,
                deadline
            );

            if (createResult.IsFailure)
            {
                MessageBox.Show(
                    createResult.Error.Message,
                    "Create error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
            else
            {
                MessageBox.Show(
                    "Creation completed",
                    "Create error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );


            }
            Close();
        }

        protected override void OnClosing(CancelEventArgs e)
        {
            _scope.Dispose();
            base.OnClosing(e);
        }
    }
}
