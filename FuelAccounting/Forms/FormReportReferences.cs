using FuelAccounting.Reports;

namespace FuelAccounting.Forms;

public partial class FormReportReferences : Form
{
    private readonly ReferenceWordReport _report;

    public FormReportReferences(ReferenceWordReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        buttonCreate.Click += buttonCreate_Click;
        buttonCancel.Click += buttonCancel_Click;
    }

    private void buttonCreate_Click(object sender, EventArgs e)
    {
        if (!checkBoxCars.Checked && !checkBoxDrivers.Checked && !checkBoxFuels.Checked)
        {
            MessageBox.Show("Выберите хотя бы один справочник", "Внимание",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Filter = "Word (*.docx)|*.docx",
            FileName = "Справочники.docx"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(dialog.FileName,
                checkBoxCars.Checked, checkBoxDrivers.Checked, checkBoxFuels.Checked);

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