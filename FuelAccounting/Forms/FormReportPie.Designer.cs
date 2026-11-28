namespace FuelAccounting.Forms
{
    partial class FormReportPie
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
            labelDate = new Label();
            dateTimePickerDate = new DateTimePicker();
            buttonCreate = new Button();
            buttonCancel = new Button();
            SuspendLayout();
            // 
            // labelDate
            // 
            labelDate.AutoSize = true;
            labelDate.Location = new Point(40, 40);
            labelDate.Name = "labelDate";
            labelDate.Size = new Size(54, 20);
            labelDate.TabIndex = 0;
            labelDate.Text = "Дата";
            // 
            // dateTimePickerDate
            // 
            dateTimePickerDate.Format = DateTimePickerFormat.Short;
            dateTimePickerDate.Location = new Point(180, 37);
            dateTimePickerDate.Name = "dateTimePickerDate";
            dateTimePickerDate.Size = new Size(260, 27);
            dateTimePickerDate.TabIndex = 1;
            // 
            // buttonCreate
            // 
            buttonCreate.Location = new Point(60, 130);
            buttonCreate.Name = "buttonCreate";
            buttonCreate.Size = new Size(160, 40);
            buttonCreate.TabIndex = 2;
            buttonCreate.Text = "Сформировать";
            buttonCreate.UseVisualStyleBackColor = true;
            // 
            // buttonCancel
            // 
            buttonCancel.Location = new Point(280, 130);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(160, 40);
            buttonCancel.TabIndex = 3;
            buttonCancel.Text = "Отмена";
            buttonCancel.UseVisualStyleBackColor = true;
            // 
            // FormReportPie
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 200);
            Controls.Add(buttonCancel);
            Controls.Add(buttonCreate);
            Controls.Add(dateTimePickerDate);
            Controls.Add(labelDate);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormReportPie";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Диаграмма в PDF";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelDate;
        private DateTimePicker dateTimePickerDate;
        private Button buttonCreate;
        private Button buttonCancel;
    }
}