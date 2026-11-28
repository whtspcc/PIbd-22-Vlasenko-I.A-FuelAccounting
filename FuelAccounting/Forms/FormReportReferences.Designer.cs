namespace FuelAccounting.Forms
{
    partial class FormReportReferences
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
            labelCaption = new Label();
            checkBoxCars = new CheckBox();
            checkBoxDrivers = new CheckBox();
            checkBoxFuels = new CheckBox();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelCaption
            // 
            labelCaption.AutoSize = true;
            labelCaption.Location = new Point(40, 30);
            labelCaption.Name = "labelCaption";
            labelCaption.Size = new Size(190, 20);
            labelCaption.TabIndex = 0;
            labelCaption.Text = "Выберите справочники:";
            // 
            // checkBoxCars
            // 
            checkBoxCars.AutoSize = true;
            checkBoxCars.Location = new Point(60, 70);
            checkBoxCars.Name = "checkBoxCars";
            checkBoxCars.Size = new Size(118, 24);
            checkBoxCars.TabIndex = 1;
            checkBoxCars.Text = "Автомобили";
            checkBoxCars.UseVisualStyleBackColor = true;
            // 
            // checkBoxDrivers
            // 
            checkBoxDrivers.AutoSize = true;
            checkBoxDrivers.Location = new Point(60, 110);
            checkBoxDrivers.Name = "checkBoxDrivers";
            checkBoxDrivers.Size = new Size(104, 24);
            checkBoxDrivers.TabIndex = 2;
            checkBoxDrivers.Text = "Водители";
            checkBoxDrivers.UseVisualStyleBackColor = true;
            // 
            // checkBoxFuels
            // 
            checkBoxFuels.AutoSize = true;
            checkBoxFuels.Location = new Point(60, 150);
            checkBoxFuels.Name = "checkBoxFuels";
            checkBoxFuels.Size = new Size(79, 24);
            checkBoxFuels.TabIndex = 3;
            checkBoxFuels.Text = "Топливо";
            checkBoxFuels.UseVisualStyleBackColor = true;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(60, 210);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(160, 40);
            buttonCreate.TabIndex = 4;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(280, 210);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(160, 40);
            buttonCancel.TabIndex = 5;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormReportReferences
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 280);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(checkBoxFuels);
            Controls.Add(checkBoxDrivers);
            Controls.Add(checkBoxCars);
            Controls.Add(labelCaption);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportReferences";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Справочники в Word";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelCaption;
        private CheckBox checkBoxCars;
        private CheckBox checkBoxDrivers;
        private CheckBox checkBoxFuels;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}