#nullable disable

namespace StudentPerformance.Forms;

partial class GradesChartReportForm
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        this.reportDateLabel = new Label();
        this.reportDatePicker = new DateTimePicker();
        this.generateButton = new Button();
        this.cancelButton = new Button();
        this.saveFileDialog = new SaveFileDialog();
        this.SuspendLayout();
        //
        // reportDateLabel
        //
        this.reportDateLabel.AutoSize = true;
        this.reportDateLabel.Location = new Point(12, 18);
        this.reportDateLabel.Size = new Size(84, 15);
        this.reportDateLabel.Text = "Дата оценок:";
        this.reportDateLabel.Name = "reportDateLabel";
        this.reportDateLabel.TabIndex = 0;
        //
        // reportDatePicker
        //
        this.reportDatePicker.Format = DateTimePickerFormat.Short;
        this.reportDatePicker.Location = new Point(150, 15);
        this.reportDatePicker.Size = new Size(120, 23);
        this.reportDatePicker.Name = "reportDatePicker";
        this.reportDatePicker.TabIndex = 1;
        //
        // generateButton
        //
        this.generateButton.Location = new Point(196, 57);
        this.generateButton.Size = new Size(110, 32);
        this.generateButton.Text = "Сформировать";
        this.generateButton.UseVisualStyleBackColor = true;
        this.generateButton.Name = "generateButton";
        this.generateButton.TabIndex = 2;
        this.generateButton.Click += new EventHandler(this.generateButton_Click);
        //
        // cancelButton
        //
        this.cancelButton.Location = new Point(312, 57);
        this.cancelButton.Size = new Size(90, 32);
        this.cancelButton.Text = "Закрыть";
        this.cancelButton.DialogResult = DialogResult.Cancel;
        this.cancelButton.UseVisualStyleBackColor = true;
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.TabIndex = 3;
        //
        // saveFileDialog
        //
        this.saveFileDialog.DefaultExt = "pdf";
        this.saveFileDialog.FileName = "Распределение оценок.pdf";
        this.saveFileDialog.Filter = "Документ PDF (*.pdf)|*.pdf";
        this.saveFileDialog.Title = "Сохранение отчёта «Распределение оценок»";
        //
        // GradesChartReportForm
        //
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(420, 101);
        this.Controls.Add(this.reportDateLabel);
        this.Controls.Add(this.reportDatePicker);
        this.Controls.Add(this.generateButton);
        this.Controls.Add(this.cancelButton);
        this.AcceptButton = this.generateButton;
        this.CancelButton = this.cancelButton;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Отчёт: распределение оценок (PDF)";
        this.Name = "GradesChartReportForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label reportDateLabel;
    private DateTimePicker reportDatePicker;
    private Button generateButton;
    private Button cancelButton;
    private SaveFileDialog saveFileDialog;
}
