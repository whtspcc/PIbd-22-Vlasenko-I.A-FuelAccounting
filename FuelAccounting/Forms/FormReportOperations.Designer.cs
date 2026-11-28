namespace FuelAccounting.Forms
{
    partial class FormReportOperations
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
            labelDriver = new Label();
            labelFrom = new Label();
            labelTo = new Label();
            comboBoxDriver = new ComboBox();
            dateTimePickerFrom = new DateTimePicker();
            dateTimePickerTo = new DateTimePicker();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelDriver
            // 
            labelDriver.AutoSize = true;
            labelDriver.Location = new Point(40, 40);
            labelDriver.Name = "labelDriver";
            labelDriver.Size = new Size(74, 20);
            labelDriver.TabIndex = 0;
            labelDriver.Text = "Водитель";
            // 
            // comboBoxDriver
            // 
            comboBoxDriver.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxDriver.FormattingEnabled = true;
            comboBoxDriver.Location = new Point(180, 37);
            comboBoxDriver.Name = "comboBoxDriver";
            comboBoxDriver.Size = new Size(260, 28);
            comboBoxDriver.TabIndex = 1;
            // 
            // labelFrom
            // 
            labelFrom.AutoSize = true;
            labelFrom.Location = new Point(40, 100);
            labelFrom.Name = "labelFrom";
            labelFrom.Size = new Size(108, 20);
            labelFrom.TabIndex = 2;
            labelFrom.Text = "Начало периода";
            // 
            // dateTimePickerFrom
            // 
            dateTimePickerFrom.Format = DateTimePickerFormat.Short;
            dateTimePickerFrom.Location = new Point(180, 96);
            dateTimePickerFrom.Name = "dateTimePickerFrom";
            dateTimePickerFrom.Size = new Size(260, 27);
            dateTimePickerFrom.TabIndex = 3;
            // 
            // labelTo
            // 
            labelTo.AutoSize = true;
            labelTo.Location = new Point(40, 160);
            labelTo.Name = "labelTo";
            labelTo.Size = new Size(102, 20);
            labelTo.TabIndex = 4;
            labelTo.Text = "Конец периода";
            // 
            // dateTimePickerTo
            // 
            dateTimePickerTo.Format = DateTimePickerFormat.Short;
            dateTimePickerTo.Location = new Point(180, 156);
            dateTimePickerTo.Name = "dateTimePickerTo";
            dateTimePickerTo.Size = new Size(260, 27);
            dateTimePickerTo.TabIndex = 5;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(60, 230);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(160, 40);
            buttonCreate.TabIndex = 6;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(280, 230);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(160, 40);
            buttonCancel.TabIndex = 7;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormReportOperations
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 300);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(dateTimePickerTo);
            Controls.Add(labelTo);
            Controls.Add(dateTimePickerFrom);
            Controls.Add(labelFrom);
            Controls.Add(comboBoxDriver);
            Controls.Add(labelDriver);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportOperations";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Операции в Excel";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDriver;
        private Label labelFrom;
        private Label labelTo;
        private ComboBox comboBoxDriver;
        private DateTimePicker dateTimePickerFrom;
        private DateTimePicker dateTimePickerTo;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}