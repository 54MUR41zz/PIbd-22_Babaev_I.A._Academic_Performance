#nullable disable

namespace StudentPerformance.Forms;

partial class ReferencesReportForm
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
        this.referencesLabel = new Label();
        this.departmentsCheckBox = new CheckBox();
        this.subjectsCheckBox = new CheckBox();
        this.teachersCheckBox = new CheckBox();
        this.generateButton = new Button();
        this.cancelButton = new Button();
        this.saveFileDialog = new SaveFileDialog();
        this.SuspendLayout();
        //
        // referencesLabel
        //
        this.referencesLabel.AutoSize = true;
        this.referencesLabel.Location = new Point(12, 18);
        this.referencesLabel.Size = new Size(84, 15);
        this.referencesLabel.Text = "Справочники:";
        this.referencesLabel.Name = "referencesLabel";
        this.referencesLabel.TabIndex = 0;
        //
        // departmentsCheckBox
        //
        this.departmentsCheckBox.AutoSize = true;
        this.departmentsCheckBox.Checked = true;
        this.departmentsCheckBox.CheckState = CheckState.Checked;
        this.departmentsCheckBox.Location = new Point(150, 15);
        this.departmentsCheckBox.Size = new Size(73, 19);
        this.departmentsCheckBox.Text = "Кафедры";
        this.departmentsCheckBox.UseVisualStyleBackColor = true;
        this.departmentsCheckBox.Name = "departmentsCheckBox";
        this.departmentsCheckBox.TabIndex = 1;
        //
        // subjectsCheckBox
        //
        this.subjectsCheckBox.AutoSize = true;
        this.subjectsCheckBox.Checked = true;
        this.subjectsCheckBox.CheckState = CheckState.Checked;
        this.subjectsCheckBox.Location = new Point(150, 41);
        this.subjectsCheckBox.Size = new Size(94, 19);
        this.subjectsCheckBox.Text = "Дисциплины";
        this.subjectsCheckBox.UseVisualStyleBackColor = true;
        this.subjectsCheckBox.Name = "subjectsCheckBox";
        this.subjectsCheckBox.TabIndex = 2;
        //
        // teachersCheckBox
        //
        this.teachersCheckBox.AutoSize = true;
        this.teachersCheckBox.Checked = true;
        this.teachersCheckBox.CheckState = CheckState.Checked;
        this.teachersCheckBox.Location = new Point(150, 67);
        this.teachersCheckBox.Size = new Size(115, 19);
        this.teachersCheckBox.Text = "Преподаватели";
        this.teachersCheckBox.UseVisualStyleBackColor = true;
        this.teachersCheckBox.Name = "teachersCheckBox";
        this.teachersCheckBox.TabIndex = 3;
        //
        // generateButton
        //
        this.generateButton.Location = new Point(196, 103);
        this.generateButton.Size = new Size(110, 32);
        this.generateButton.Text = "Сформировать";
        this.generateButton.UseVisualStyleBackColor = true;
        this.generateButton.Name = "generateButton";
        this.generateButton.TabIndex = 4;
        this.generateButton.Click += new EventHandler(this.generateButton_Click);
        //
        // cancelButton
        //
        this.cancelButton.Location = new Point(312, 103);
        this.cancelButton.Size = new Size(90, 32);
        this.cancelButton.Text = "Закрыть";
        this.cancelButton.DialogResult = DialogResult.Cancel;
        this.cancelButton.UseVisualStyleBackColor = true;
        this.cancelButton.Name = "cancelButton";
        this.cancelButton.TabIndex = 5;
        //
        // saveFileDialog
        //
        this.saveFileDialog.DefaultExt = "docx";
        this.saveFileDialog.FileName = "Справочники.docx";
        this.saveFileDialog.Filter = "Документ Word (*.docx)|*.docx";
        this.saveFileDialog.Title = "Сохранение отчёта «Справочники»";
        //
        // ReferencesReportForm
        //
        this.AutoScaleDimensions = new SizeF(7F, 15F);
        this.AutoScaleMode = AutoScaleMode.Font;
        this.ClientSize = new Size(420, 147);
        this.Controls.Add(this.referencesLabel);
        this.Controls.Add(this.departmentsCheckBox);
        this.Controls.Add(this.subjectsCheckBox);
        this.Controls.Add(this.teachersCheckBox);
        this.Controls.Add(this.generateButton);
        this.Controls.Add(this.cancelButton);
        this.AcceptButton = this.generateButton;
        this.CancelButton = this.cancelButton;
        this.FormBorderStyle = FormBorderStyle.FixedDialog;
        this.MaximizeBox = false;
        this.MinimizeBox = false;
        this.ShowInTaskbar = false;
        this.StartPosition = FormStartPosition.CenterParent;
        this.Text = "Отчёт: справочники (Word)";
        this.Name = "ReferencesReportForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }

    #endregion

    private Label referencesLabel;
    private CheckBox departmentsCheckBox;
    private CheckBox subjectsCheckBox;
    private CheckBox teachersCheckBox;
    private Button generateButton;
    private Button cancelButton;
    private SaveFileDialog saveFileDialog;
}
