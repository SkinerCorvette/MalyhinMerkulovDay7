namespace MalyhinMerkulovDay7
{
    partial class ClientForm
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
            this.labelCurrentUser = new System.Windows.Forms.Label();
            this.dateTimePickerStartDate = new System.Windows.Forms.DateTimePicker();
            this.comboBoxTechType = new System.Windows.Forms.ComboBox();
            this.textBoxTechModel = new System.Windows.Forms.TextBox();
            this.textBoxProblemDescription = new System.Windows.Forms.TextBox();
            this.buttonCreateRequest = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // labelCurrentUser
            // 
            this.labelCurrentUser.AutoSize = true;
            this.labelCurrentUser.Location = new System.Drawing.Point(128, 21);
            this.labelCurrentUser.Name = "labelCurrentUser";
            this.labelCurrentUser.Size = new System.Drawing.Size(35, 13);
            this.labelCurrentUser.TabIndex = 0;
            this.labelCurrentUser.Text = "label1";
            // 
            // dateTimePickerStartDate
            // 
            this.dateTimePickerStartDate.Location = new System.Drawing.Point(120, 136);
            this.dateTimePickerStartDate.Name = "dateTimePickerStartDate";
            this.dateTimePickerStartDate.Size = new System.Drawing.Size(200, 20);
            this.dateTimePickerStartDate.TabIndex = 1;
            // 
            // comboBoxTechType
            // 
            this.comboBoxTechType.FormattingEnabled = true;
            this.comboBoxTechType.Location = new System.Drawing.Point(162, 180);
            this.comboBoxTechType.Name = "comboBoxTechType";
            this.comboBoxTechType.Size = new System.Drawing.Size(121, 21);
            this.comboBoxTechType.TabIndex = 2;
            // 
            // textBoxTechModel
            // 
            this.textBoxTechModel.Location = new System.Drawing.Point(162, 220);
            this.textBoxTechModel.Name = "textBoxTechModel";
            this.textBoxTechModel.Size = new System.Drawing.Size(121, 20);
            this.textBoxTechModel.TabIndex = 3;
            // 
            // textBoxProblemDescription
            // 
            this.textBoxProblemDescription.Location = new System.Drawing.Point(162, 258);
            this.textBoxProblemDescription.Name = "textBoxProblemDescription";
            this.textBoxProblemDescription.Size = new System.Drawing.Size(121, 20);
            this.textBoxProblemDescription.TabIndex = 4;
            // 
            // buttonCreateRequest
            // 
            this.buttonCreateRequest.Location = new System.Drawing.Point(189, 298);
            this.buttonCreateRequest.Name = "buttonCreateRequest";
            this.buttonCreateRequest.Size = new System.Drawing.Size(75, 23);
            this.buttonCreateRequest.TabIndex = 5;
            this.buttonCreateRequest.Text = "Создать заявку";
            this.buttonCreateRequest.UseVisualStyleBackColor = true;
            this.buttonCreateRequest.Click += new System.EventHandler(this.buttonCreateRequest_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(87, 180);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(69, 13);
            this.label1.TabIndex = 6;
            this.label1.Text = "Тип техники";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(67, 223);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(89, 13);
            this.label2.TabIndex = 7;
            this.label2.Text = "Модель техники";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(44, 261);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(112, 13);
            this.label3.TabIndex = 8;
            this.label3.Text = "Описание проблемы";
            // 
            // ClientForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(482, 429);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttonCreateRequest);
            this.Controls.Add(this.textBoxProblemDescription);
            this.Controls.Add(this.textBoxTechModel);
            this.Controls.Add(this.comboBoxTechType);
            this.Controls.Add(this.dateTimePickerStartDate);
            this.Controls.Add(this.labelCurrentUser);
            this.Name = "ClientForm";
            this.Text = "ClientForm";
            this.Load += new System.EventHandler(this.ClientForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label labelCurrentUser;
        private System.Windows.Forms.DateTimePicker dateTimePickerStartDate;
        private System.Windows.Forms.ComboBox comboBoxTechType;
        private System.Windows.Forms.TextBox textBoxTechModel;
        private System.Windows.Forms.TextBox textBoxProblemDescription;
        private System.Windows.Forms.Button buttonCreateRequest;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
    }
}