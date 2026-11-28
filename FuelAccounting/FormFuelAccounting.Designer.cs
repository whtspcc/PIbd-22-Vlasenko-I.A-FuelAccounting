namespace FuelAccounting
{
    partial class FormFuelAccounting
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
            menuStrip = new MenuStrip();
            referencesToolStripMenuItem = new ToolStripMenuItem();
            carsToolStripMenuItem = new ToolStripMenuItem();
            driversToolStripMenuItem = new ToolStripMenuItem();
            fuelToolStripMenuItem = new ToolStripMenuItem();
            operationsToolStripMenuItem = new ToolStripMenuItem();
            fuelingCarsToolStripMenuItem = new ToolStripMenuItem();
            fuelReplenishmentToolStripMenuItem = new ToolStripMenuItem();
            reportsToolStripMenuItem = new ToolStripMenuItem();
            reportReferencesToolStripMenuItem = new ToolStripMenuItem();
            reportOperationsToolStripMenuItem = new ToolStripMenuItem();
            reportPieToolStripMenuItem = new ToolStripMenuItem();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { referencesToolStripMenuItem, operationsToolStripMenuItem, reportsToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(841, 28);
            menuStrip.TabIndex = 0;
            menuStrip.Text = "menuStrip";
            // 
            // referencesToolStripMenuItem
            // 
            referencesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { carsToolStripMenuItem, driversToolStripMenuItem, fuelToolStripMenuItem });
            referencesToolStripMenuItem.Name = "referencesToolStripMenuItem";
            referencesToolStripMenuItem.Size = new Size(117, 24);
            referencesToolStripMenuItem.Text = "Справочники";
            // 
            // carsToolStripMenuItem
            // 
            carsToolStripMenuItem.Name = "carsToolStripMenuItem";
            carsToolStripMenuItem.Size = new Size(180, 26);
            carsToolStripMenuItem.Text = "Автомобили";
            carsToolStripMenuItem.Click += carsToolStripMenuItem_Click;
            // 
            // driversToolStripMenuItem
            // 
            driversToolStripMenuItem.Name = "driversToolStripMenuItem";
            driversToolStripMenuItem.Size = new Size(180, 26);
            driversToolStripMenuItem.Text = "Водители";
            driversToolStripMenuItem.Click += driversToolStripMenuItem_Click;
            // 
            // fuelToolStripMenuItem
            // 
            fuelToolStripMenuItem.Name = "fuelToolStripMenuItem";
            fuelToolStripMenuItem.Size = new Size(180, 26);
            fuelToolStripMenuItem.Text = "Топливо";
            fuelToolStripMenuItem.Click += fuelToolStripMenuItem_Click;
            // 
            // operationsToolStripMenuItem
            // 
            operationsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { fuelingCarsToolStripMenuItem, fuelReplenishmentToolStripMenuItem });
            operationsToolStripMenuItem.Name = "operationsToolStripMenuItem";
            operationsToolStripMenuItem.Size = new Size(95, 24);
            operationsToolStripMenuItem.Text = "Операции";
            // 
            // fuelingCarsToolStripMenuItem
            // 
            fuelingCarsToolStripMenuItem.Name = "fuelingCarsToolStripMenuItem";
            fuelingCarsToolStripMenuItem.Size = new Size(255, 26);
            fuelingCarsToolStripMenuItem.Text = "Заправка автомобилей";
            fuelingCarsToolStripMenuItem.Click += fuelingCarsToolStripMenuItem_Click;
            // 
            // fuelReplenishmentToolStripMenuItem
            // 
            fuelReplenishmentToolStripMenuItem.Name = "fuelReplenishmentToolStripMenuItem";
            fuelReplenishmentToolStripMenuItem.Size = new Size(255, 26);
            fuelReplenishmentToolStripMenuItem.Text = "Пополнение топлива";
            fuelReplenishmentToolStripMenuItem.Click += fuelReplenishmentToolStripMenuItem_Click;
            // 
            // reportsToolStripMenuItem
            // 
            reportsToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { reportReferencesToolStripMenuItem, reportOperationsToolStripMenuItem, reportPieToolStripMenuItem });
            reportsToolStripMenuItem.Name = "reportsToolStripMenuItem";
            reportsToolStripMenuItem.Size = new Size(73, 24);
            reportsToolStripMenuItem.Text = "Отчеты";
            // 
            // reportReferencesToolStripMenuItem
            // 
            reportReferencesToolStripMenuItem.Name = "reportReferencesToolStripMenuItem";
            reportReferencesToolStripMenuItem.Size = new Size(238, 26);
            reportReferencesToolStripMenuItem.Text = "Справочники в Word";
            reportReferencesToolStripMenuItem.Click += reportReferencesToolStripMenuItem_Click;
            // 
            // reportOperationsToolStripMenuItem
            // 
            reportOperationsToolStripMenuItem.Name = "reportOperationsToolStripMenuItem";
            reportOperationsToolStripMenuItem.Size = new Size(238, 26);
            reportOperationsToolStripMenuItem.Text = "Операции в Excel";
            reportOperationsToolStripMenuItem.Click += reportOperationsToolStripMenuItem_Click;
            // 
            // reportPieToolStripMenuItem
            // 
            reportPieToolStripMenuItem.Name = "reportPieToolStripMenuItem";
            reportPieToolStripMenuItem.Size = new Size(238, 26);
            reportPieToolStripMenuItem.Text = "Диаграмма в PDF";
            reportPieToolStripMenuItem.Click += reportPieToolStripMenuItem_Click;
            // 
            // FormFuelAccounting
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = Properties.Resources.bg;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(841, 452);
            Controls.Add(menuStrip);
            MainMenuStrip = menuStrip;
            Name = "FormFuelAccounting";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Учет ГСМ";
            Load += FormFuelAccounting_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip;
        private ToolStripMenuItem referencesToolStripMenuItem;
        private ToolStripMenuItem carsToolStripMenuItem;
        private ToolStripMenuItem driversToolStripMenuItem;
        private ToolStripMenuItem fuelToolStripMenuItem;
        private ToolStripMenuItem operationsToolStripMenuItem;
        private ToolStripMenuItem fuelingCarsToolStripMenuItem;
        private ToolStripMenuItem fuelReplenishmentToolStripMenuItem;
        private ToolStripMenuItem reportsToolStripMenuItem;
        private ToolStripMenuItem reportReferencesToolStripMenuItem;
        private ToolStripMenuItem reportOperationsToolStripMenuItem;
        private ToolStripMenuItem reportPieToolStripMenuItem;
    }
}