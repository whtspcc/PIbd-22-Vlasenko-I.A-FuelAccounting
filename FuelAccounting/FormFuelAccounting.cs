using FuelAccounting.Forms;
using Unity;

namespace FuelAccounting;

public partial class FormFuelAccounting : Form
{
    private readonly IUnityContainer _container;

    public FormFuelAccounting(IUnityContainer container)
    {
        InitializeComponent();
        _container = container ?? throw new ArgumentNullException(nameof(container));
    }

    private void carsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormCars>().ShowDialog();
    }

    private void driversToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormDrivers>().ShowDialog();
    }

    private void fuelToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormFuels>().ShowDialog();
    }

    private void fuelingCarsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormFuelingCars>().ShowDialog();
    }

    private void fuelReplenishmentToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormFuelReplenishments>().ShowDialog();
    }

    private void reportReferencesToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormReportReferences>().ShowDialog();
    }

    private void reportOperationsToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormReportOperations>().ShowDialog();
    }

    private void reportPieToolStripMenuItem_Click(object sender, EventArgs e)
    {
        _container.Resolve<FormReportPie>().ShowDialog();
    }

    private void FormFuelAccounting_Load(object sender, EventArgs e)
    {

    }
}