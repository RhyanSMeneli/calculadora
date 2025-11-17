namespace CalcIMCC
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            txtVisorPeso = new TextBox();
            lbPeso = new Label();
            lbtitulo = new Label();
            txtVisorAltura = new TextBox();
            lbAltura = new Label();
            label4 = new Label();
            label5 = new Label();
            pictureBox1 = new PictureBox();
            pictureBox2 = new PictureBox();
            btnCalcular = new Button();
            lbResultado = new Label();
            lbSeuIMC = new Label();
            lbAviso = new Label();
            gpBoximc = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            gpBoximc.SuspendLayout();
            SuspendLayout();
            // 
            // txtVisorPeso
            // 
            txtVisorPeso.BackColor = Color.DimGray;
            txtVisorPeso.BorderStyle = BorderStyle.None;
            txtVisorPeso.Cursor = Cursors.No;
            txtVisorPeso.Font = new Font("Sitka Small", 24F, FontStyle.Regular, GraphicsUnit.Point);
            txtVisorPeso.Location = new Point(16, 152);
            txtVisorPeso.Multiline = true;
            txtVisorPeso.Name = "txtVisorPeso";
            txtVisorPeso.Size = new Size(420, 56);
            txtVisorPeso.TabIndex = 0;
            txtVisorPeso.TextAlign = HorizontalAlignment.Center;
            txtVisorPeso.TextChanged += textBox1_TextChanged;
            // 
            // lbPeso
            // 
            lbPeso.AutoSize = true;
            lbPeso.Font = new Font("Sitka Small", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbPeso.ForeColor = Color.White;
            lbPeso.Location = new Point(16, 126);
            lbPeso.Name = "lbPeso";
            lbPeso.Size = new Size(105, 23);
            lbPeso.TabIndex = 1;
            lbPeso.Text = "Peso em KG";
            lbPeso.Click += label1_Click;
            // 
            // lbtitulo
            // 
            lbtitulo.AutoSize = true;
            lbtitulo.Font = new Font("Sitka Small", 21.75F, FontStyle.Bold, GraphicsUnit.Point);
            lbtitulo.ForeColor = Color.White;
            lbtitulo.ImageAlign = ContentAlignment.BottomCenter;
            lbtitulo.Location = new Point(94, 44);
            lbtitulo.Name = "lbtitulo";
            lbtitulo.Size = new Size(271, 43);
            lbtitulo.TabIndex = 2;
            lbtitulo.Text = "Calculator - IMC";
            // 
            // txtVisorAltura
            // 
            txtVisorAltura.BackColor = Color.DimGray;
            txtVisorAltura.Font = new Font("Sitka Small", 24F, FontStyle.Regular, GraphicsUnit.Point);
            txtVisorAltura.Location = new Point(16, 273);
            txtVisorAltura.Multiline = true;
            txtVisorAltura.Name = "txtVisorAltura";
            txtVisorAltura.Size = new Size(420, 56);
            txtVisorAltura.TabIndex = 3;
            txtVisorAltura.TextAlign = HorizontalAlignment.Center;
            // 
            // lbAltura
            // 
            lbAltura.AutoSize = true;
            lbAltura.Font = new Font("Sitka Small", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbAltura.ForeColor = Color.White;
            lbAltura.Location = new Point(16, 247);
            lbAltura.Name = "lbAltura";
            lbAltura.Size = new Size(152, 23);
            lbAltura.TabIndex = 4;
            lbAltura.Text = "Altura em metros";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.BackColor = Color.DimGray;
            label4.ForeColor = Color.Silver;
            label4.Location = new Point(391, 166);
            label4.Name = "label4";
            label4.Size = new Size(36, 28);
            label4.TabIndex = 5;
            label4.Text = "kg";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.BackColor = Color.DimGray;
            label5.ForeColor = Color.Silver;
            label5.Location = new Point(391, 287);
            label5.Name = "label5";
            label5.Size = new Size(31, 28);
            label5.TabIndex = 6;
            label5.Text = "m";
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Gray;
            pictureBox1.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox1.Image = Properties.Resources.images_removebg_preview;
            pictureBox1.Location = new Point(27, 166);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(38, 28);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.BackColor = Color.Gray;
            pictureBox2.BackgroundImageLayout = ImageLayout.Stretch;
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(27, 287);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(38, 28);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 8;
            pictureBox2.TabStop = false;
            // 
            // btnCalcular
            // 
            btnCalcular.BackColor = Color.Lime;
            btnCalcular.ForeColor = Color.White;
            btnCalcular.Location = new Point(39, 361);
            btnCalcular.Name = "btnCalcular";
            btnCalcular.Size = new Size(383, 44);
            btnCalcular.TabIndex = 9;
            btnCalcular.Text = "Calcular";
            btnCalcular.UseVisualStyleBackColor = false;
            // 
            // lbResultado
            // 
            lbResultado.AutoSize = true;
            lbResultado.Font = new Font("Romantic", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbResultado.ForeColor = Color.Red;
            lbResultado.ImageAlign = ContentAlignment.BottomCenter;
            lbResultado.Location = new Point(27, 425);
            lbResultado.Name = "lbResultado";
            lbResultado.Size = new Size(45, 23);
            lbResultado.TabIndex = 10;
            lbResultado.Text = "21.1";
            lbResultado.Click += lbResultado_Click;
            // 
            // lbSeuIMC
            // 
            lbSeuIMC.AutoSize = true;
            lbSeuIMC.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            lbSeuIMC.ForeColor = Color.White;
            lbSeuIMC.ImageAlign = ContentAlignment.BottomCenter;
            lbSeuIMC.Location = new Point(16, 448);
            lbSeuIMC.Name = "lbSeuIMC";
            lbSeuIMC.Size = new Size(65, 17);
            lbSeuIMC.TabIndex = 11;
            lbSeuIMC.Text = "Seu IMC";
            // 
            // lbAviso
            // 
            lbAviso.AutoSize = true;
            lbAviso.Font = new Font("SansSerif", 11.9999981F, FontStyle.Regular, GraphicsUnit.Point);
            lbAviso.ForeColor = Color.White;
            lbAviso.ImageAlign = ContentAlignment.BottomCenter;
            lbAviso.Location = new Point(94, 426);
            lbAviso.Name = "lbAviso";
            lbAviso.Size = new Size(0, 19);
            lbAviso.TabIndex = 12;
            // 
            // gpBoximc
            // 
            gpBoximc.Controls.Add(lbAviso);
            gpBoximc.Controls.Add(lbSeuIMC);
            gpBoximc.Controls.Add(lbResultado);
            gpBoximc.Controls.Add(btnCalcular);
            gpBoximc.Controls.Add(pictureBox2);
            gpBoximc.Controls.Add(pictureBox1);
            gpBoximc.Controls.Add(label5);
            gpBoximc.Controls.Add(label4);
            gpBoximc.Controls.Add(lbAltura);
            gpBoximc.Controls.Add(txtVisorAltura);
            gpBoximc.Controls.Add(lbtitulo);
            gpBoximc.Controls.Add(lbPeso);
            gpBoximc.Controls.Add(txtVisorPeso);
            gpBoximc.Font = new Font("Sitka Small", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            gpBoximc.ForeColor = Color.Lime;
            gpBoximc.Location = new Point(22, 27);
            gpBoximc.Name = "gpBoximc";
            gpBoximc.Size = new Size(453, 479);
            gpBoximc.TabIndex = 0;
            gpBoximc.TabStop = false;
            gpBoximc.Enter += gpBoximc_Enter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            ClientSize = new Size(499, 535);
            Controls.Add(gpBoximc);
            ForeColor = Color.MediumPurple;
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            gpBoximc.ResumeLayout(false);
            gpBoximc.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox txtVisorPeso;
        private Label lbPeso;
        private Label lbtitulo;
        private TextBox txtVisorAltura;
        private Label lbAltura;
        private Label label4;
        private Label label5;
        private PictureBox pictureBox1;
        private PictureBox pictureBox2;
        private Button btnCalcular;
        private Label lbResultado;
        private Label lbSeuIMC;
        private Label lbAviso;
        private GroupBox gpBoximc;
    }
}