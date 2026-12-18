#nullable disable

namespace StudentPerformance.Forms;

partial class OperationsReportForm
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
        this.teacherLabel = new Label();
        this.teacherComboBox = new ComboBox();
        this.dateFromLabel = new Label();
        this.dateFromPicker = new DateTimePicker();
        this.dateToLabel = new Label();
        this.dateToPicker = new DateTimePicker();
        this.generateButton = new Button();
        this.cancelButton = new Button();
        this.saveFileDialog = new SaveFileDialog();
        this.SuspendLayout();
        //
        // teacherLabel
        //
        this.teacherLabel.AutoSize = true;
        this.teacherLabel.Location = new Point(12, 18);
        this.teacherLabel.Size = new Size(98, 15);
        this.teacherLabel.Text = "Преподаватель:";
        this.teacherLabel.Name = "teacherLabel";
        this.teacherLabel.TabIndex = 0;
        //
        // teacherComboBox
        //
        this.teacherComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        this.teacherComboBox.FormattingEnabled = true;
        this.teacherComboBox.Location = new Point(150, 15);
        this.teacherComboBox.Size = new Size(250, 23);
        this.teacherComboBox.Name = "teacherComboBox";
        this.teacherComboBox.TabIndex = 1;
        //
        // dateFromLabel
        //
        this.dateFromLabel.AutoSize = true;
        this.dateFromLabel.Location = new Point(12, 54);
        this.dateFromLabel.Size = new Size(63, 15);
        this.dateFromLabel.Text = "Период с:";
        this.dateFromLabel.Name = "dateFromLabel";
        this.dateFromLabel.TabIndex = 2;
        //
        // dateFromPicker
        //
        this.dateFromPicker.Format = DateTimePickerFormat.Short;
        this.dateFromPicker.Location = new Point(150, 51);
        this.dateFromPicker.Size = new Size(120, 23);
        this.dateFromPicker.Name = "dateFromPicker";
        this.dateFromPicker.TabIndex = 3;
        //
        // dateToLabel
        //
        this.dateToLabel.AutoSize = true;
        this.dateToLabel.Location = new Point(12, 90);
        this.dateToLabel.Size = new Size(70, 15);
        this.dateToLabel.Text = "Период по:";
        this.dateToLabel.Name = "dateToLabel";
        this.dateToLabel.TabIndex = 4;
        //
        // dateToPicker
        //
        this.dateToPicker.Format = DateTimePickerFormat.Short;
        this.dateToPicker.Location = new Point(150, 87);
        this.dateToPicker.Size = new Size(120, 23);
        this.dateToPicker.Name = "dateToPicker";
        this.dateToPicker.TabIndex = 5;
        //
        // generateButton
        //
        this.generateButton.Location = new Point(196, 129);
        this.generateButton.Size = new Size(110, 32);
        this.generateButton.Text = "Сформировать";
        this.generateButton.UseVisualStyleBackColor = true;
        this.generateButton.Name = "generateButton";
        this.generateButton.TabIndex = 6;
        this.generateButton.Click += new EventHandler(this.generateButton_Click);
        //
        // cancelButton
        //
        this.cancelButton.Location = new Point(312, 129);
        this.cancelButton.Size = new Size(90, 32);
        this.cancelButton.Text = "Закрыть";
        this.cancelButton.DialogResult = DialogResult.Cancel;
        this.cancelButton.UseVisualStyleBackColor = true;
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.TabIndex = 7;
        //
        // saveFileDialog
        //
        this.saveFileDialog.DefaultExt = "xlsx";
        this.saveFileDialog.FileName = "Операции преподавателя.xlsx";
        this.saveFileDialog.Filter = "Книга Excel (*.xlsx)|*.xlsx";
        this.saveFileDialog.Title = "Сохранение отчёта «Операции преподавателя»";
        //
        // OperationsReportForm
        //
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(420, 173);
        this.Controls.Add(this.teacherLabel);
        this.Controls.Add(this.teacherComboBox);
        this.Controls.Add(this.dateFromLabel);
        this.Controls.Add(this.dateFromPicker);
        this.Controls.Add(this.dateToLabel);
        this.Controls.Add(this.dateToPicker);
        this.Controls.Add(this.generateButton);
        this.Controls.Add(this.cancelButton);
        this.AcceptButton = this.generateButton;
        this.CancelButton = this.cancelButton;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Отчёт: операции преподавателя (Excel)";
        this.Name = "OperationsReportForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label teacherLabel;
    private ComboBox teacherComboBox;
    private Label dateFromLabel;
    private DateTimePicker dateFromPicker;
    private Label dateToLabel;
    private DateTimePicker dateToPicker;
    private Button generateButton;
    private Button cancelButton;
    private SaveFileDialog saveFileDialog;
}
