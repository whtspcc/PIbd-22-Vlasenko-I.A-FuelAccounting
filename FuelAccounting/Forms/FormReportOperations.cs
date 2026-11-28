using FuelAccounting.Entities;
using FuelAccounting.Repositories;
using FuelAccounting.Reports;

namespace FuelAccounting.Forms;

public partial class FormReportOperations : Form
{
    private readonly OperationsExcelReport _report;

    public FormReportOperations(OperationsExcelReport report, IDriverRepository driverRepository)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        comboBoxDriver.DataSource = driverRepository.ReadDrivers().ToList();
        comboBoxDriver.DisplayMember = "LastName";

        dateTimePickerFrom.Value = DateTime.Today.AddMonths(-1);
        dateTimePickerTo.Value = DateTime.Today;

        buttonCreate.Click += buttonCreate_Click;
        buttonCancel.Click += buttonCancel_Click;
    }

    private void buttonCreate_Click(object sender, EventArgs e)
    {
        if (comboBoxDriver.SelectedItem is not Driver driver)
        {
            MessageBox.Show("Выберите водителя", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Excel (*.xlsx)|*.xlsx",
            FileName = $"Операции_{driver.LastName}.xlsx"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(dialog.FileName, driver.Id,
                dateTimePickerFrom.Value, dateTimePickerTo.Value);

            MessageBox.Show("Отчет сохранен", "Готово",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "Ошибка при формировании отчета",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void buttonCancel_Click(object sender, EventArgs e)
    {
        Close();
    }
}