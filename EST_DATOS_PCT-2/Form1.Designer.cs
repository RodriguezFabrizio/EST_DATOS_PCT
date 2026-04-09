namespace EST_DATOS_PCT_2
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            listBox1 = new ListBox();
            BtnEliminar = new Button();
            BtnInsertar = new Button();
            BoxNum = new TextBox();
            label2 = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(183, 153);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(147, 184);
            listBox1.TabIndex = 11;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Location = new Point(78, 201);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(99, 43);
            BtnEliminar.TabIndex = 10;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseVisualStyleBackColor = true;
            // 
            // BtnInsertar
            // 
            BtnInsertar.Location = new Point(78, 153);
            BtnInsertar.Name = "BtnInsertar";
            BtnInsertar.Size = new Size(99, 42);
            BtnInsertar.TabIndex = 9;
            BtnInsertar.Text = "Insertar";
            BtnInsertar.UseVisualStyleBackColor = true;
            BtnInsertar.Click += BtnInsertar_Click;
            // 
            // BoxNum
            // 
            BoxNum.Location = new Point(183, 119);
            BoxNum.Name = "BoxNum";
            BoxNum.Size = new Size(147, 23);
            BoxNum.TabIndex = 8;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(78, 122);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 7;
            label2.Text = "Ingrese número:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(59, 47);
            label1.Name = "label1";
            label1.Size = new Size(330, 37);
            label1.TabIndex = 6;
            label1.Text = "LISTA ENLAZADA DOBLE";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(457, 450);
            Controls.Add(listBox1);
            Controls.Add(BtnEliminar);
            Controls.Add(BtnInsertar);
            Controls.Add(BoxNum);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListBox listBox1;
        private Button BtnEliminar;
        private Button BtnInsertar;
        private TextBox BoxNum;
        private Label label2;
        private Label label1;
    }
}
