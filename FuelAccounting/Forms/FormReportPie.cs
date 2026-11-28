using FuelAccounting.Reports;

namespace FuelAccounting.Forms;

public partial class FormReportPie : Form
{
    private readonly PieChartPdfReport _report;

    public FormReportPie(PieChartPdfReport report)
    {
        InitializeComponent();
        _report = report ?? throw new ArgumentNullException(nameof(report));

        dateTimePickerDate.Value = DateTime.Today;

        buttonCreate.Click += buttonCreate_Click;
        buttonCancel.Click += buttonCancel_Click;
    }

    private void buttonCreate_Click(object sender, EventArgs e)
    {
        using var dialog = new SaveFileDialog
        {
            Filter = "PDF (*.pdf)|*.pdf",
            FileName = $"Диаграмма_{dateTimePickerDate.Value:dd.MM.yyyy}.pdf"
        };
        if (dialog.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        try
        {
            _report.Create(dialog.FileName, dateTimePickerDate.Value);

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