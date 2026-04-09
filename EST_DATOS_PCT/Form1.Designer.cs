namespace EST_DATOS_PCT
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
            label1 = new Label();
            label2 = new Label();
            BoxNum = new TextBox();
            BtnInsertar = new Button();
            BtnEliminar = new Button();
            listBox1 = new ListBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(44, 24);
            label1.Name = "label1";
            label1.Size = new Size(378, 37);
            label1.TabIndex = 0;
            label1.Text = "LISTA ENLAZADA CIRCULAR";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(63, 99);
            label2.Name = "label2";
            label2.Size = new Size(99, 15);
            label2.TabIndex = 1;
            label2.Text = "Ingrese número:";
            // 
            // BoxNum
            // 
            BoxNum.Location = new Point(168, 96);
            BoxNum.Name = "BoxNum";
            BoxNum.Size = new Size(147, 23);
            BoxNum.TabIndex = 2;
            // 
            // BtnInsertar
            // 
            BtnInsertar.Location = new Point(63, 130);
            BtnInsertar.Name = "BtnInsertar";
            BtnInsertar.Size = new Size(99, 42);
            BtnInsertar.TabIndex = 3;
            BtnInsertar.Text = "Insertar";
            BtnInsertar.UseVisualStyleBackColor = true;
            BtnInsertar.Click += BtnInsertar_Click;
            // 
            // BtnEliminar
            // 
            BtnEliminar.Location = new Point(63, 178);
            BtnEliminar.Name = "BtnEliminar";
            BtnEliminar.Size = new Size(99, 43);
            BtnEliminar.TabIndex = 4;
            BtnEliminar.Text = "Eliminar";
            BtnEliminar.UseVisualStyleBackColor = true;
            BtnEliminar.Click += BtnEliminar_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(168, 130);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(147, 184);
            listBox1.TabIndex = 5;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 450);
            Controls.Add(listBox1);
            Controls.Add(BtnEliminar);
            Controls.Add(BtnInsertar);
            Controls.Add(BoxNum);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ListaCircular";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox BoxNum;
        private Button BtnInsertar;
        private Button BtnEliminar;
        private ListBox listBox1;
    }
}
