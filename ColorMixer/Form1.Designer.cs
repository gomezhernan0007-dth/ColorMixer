namespace ColorMixer
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Button btnPrimary;
        private System.Windows.Forms.Panel pnlPrimary;
        private System.Windows.Forms.TextBox txtPrimary;

        private System.Windows.Forms.Button btnLight;
        private System.Windows.Forms.Panel pnlLight;
        private System.Windows.Forms.TextBox txtLight;

        private System.Windows.Forms.Button btnDark;
        private System.Windows.Forms.Panel pnlDark;
        private System.Windows.Forms.TextBox txtDark;

        private System.Windows.Forms.Panel pnlGen1;
        private System.Windows.Forms.TextBox txtGen1;
        private System.Windows.Forms.Panel pnlGen2;
        private System.Windows.Forms.TextBox txtGen2;
        private System.Windows.Forms.Panel pnlGen3;
        private System.Windows.Forms.TextBox txtGen3;
        private System.Windows.Forms.Panel pnlGen4;
        private System.Windows.Forms.TextBox txtGen4;
            
        // trackbars y etiquetas de intensidad
        private System.Windows.Forms.TrackBar trkGen1;
        private System.Windows.Forms.Label lblGen1;
        private System.Windows.Forms.TrackBar trkGen2;
        private System.Windows.Forms.Label lblGen2;
        private System.Windows.Forms.TrackBar trkGen3;
        private System.Windows.Forms.Label lblGen3;
        private System.Windows.Forms.TrackBar trkGen4;
        private System.Windows.Forms.Label lblGen4;

        private System.Windows.Forms.Button btnResetTracks;
        private System.Windows.Forms.Button btnApplyDefaults;

        // botones para guardar / cargar colores
        private System.Windows.Forms.Button btnSaveColors;
        private System.Windows.Forms.Button btnLoadColors;

        // botones para guardar / cargar intensidades (luminosidad)
        private System.Windows.Forms.Button btnSaveLum;
        private System.Windows.Forms.Button btnLoadLum;

        private System.Windows.Forms.ColorDialog colorDialog1;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;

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
            components = new System.ComponentModel.Container();
            colorDialog1 = new System.Windows.Forms.ColorDialog();
            openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();

            btnPrimary = new System.Windows.Forms.Button();
            pnlPrimary = new System.Windows.Forms.Panel();
            txtPrimary = new System.Windows.Forms.TextBox();

            btnLight = new System.Windows.Forms.Button();
            pnlLight = new System.Windows.Forms.Panel();
            txtLight = new System.Windows.Forms.TextBox();

            btnDark = new System.Windows.Forms.Button();
            pnlDark = new System.Windows.Forms.Panel();
            txtDark = new System.Windows.Forms.TextBox();

            pnlGen1 = new System.Windows.Forms.Panel();
            txtGen1 = new System.Windows.Forms.TextBox();
            pnlGen2 = new System.Windows.Forms.Panel();
            txtGen2 = new System.Windows.Forms.TextBox();
            pnlGen3 = new System.Windows.Forms.Panel();
            txtGen3 = new System.Windows.Forms.TextBox();
            pnlGen4 = new System.Windows.Forms.Panel();
            txtGen4 = new System.Windows.Forms.TextBox();

            trkGen1 = new System.Windows.Forms.TrackBar();
            lblGen1 = new System.Windows.Forms.Label();
            trkGen2 = new System.Windows.Forms.TrackBar();
            lblGen2 = new System.Windows.Forms.Label();
            trkGen3 = new System.Windows.Forms.TrackBar();
            lblGen3 = new System.Windows.Forms.Label();
            trkGen4 = new System.Windows.Forms.TrackBar();
            lblGen4 = new System.Windows.Forms.Label();

            btnResetTracks = new System.Windows.Forms.Button();
            btnApplyDefaults = new System.Windows.Forms.Button();

            btnSaveColors = new System.Windows.Forms.Button();
            btnLoadColors = new System.Windows.Forms.Button();

            btnSaveLum = new System.Windows.Forms.Button();
            btnLoadLum = new System.Windows.Forms.Button();

            SuspendLayout();
            // 
            // btnPrimary
            // 
            btnPrimary.Location = new System.Drawing.Point(12, 12);
            btnPrimary.Name = "btnPrimary";
            btnPrimary.Size = new System.Drawing.Size(100, 28);
            btnPrimary.TabIndex = 0;
            btnPrimary.Text = "Color Principal";
            btnPrimary.UseVisualStyleBackColor = true;
            btnPrimary.Click += BtnPrimary_Click;
            // 
            // pnlPrimary
            // 
            pnlPrimary.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlPrimary.Location = new System.Drawing.Point(12, 46);
            pnlPrimary.Name = "pnlPrimary";
            pnlPrimary.Size = new System.Drawing.Size(100, 50);
            pnlPrimary.TabIndex = 1;
            // 
            // txtPrimary
            // 
            txtPrimary.Location = new System.Drawing.Point(12, 102);
            txtPrimary.Name = "txtPrimary";
            txtPrimary.Size = new System.Drawing.Size(100, 23);
            txtPrimary.TabIndex = 2;
            txtPrimary.Text = "#000000";
            txtPrimary.TextChanged += TxtPrimary_TextChanged;
            // 
            // btnLight
            // 
            btnLight.Location = new System.Drawing.Point(132, 12);
            btnLight.Name = "btnLight";
            btnLight.Size = new System.Drawing.Size(100, 28);
            btnLight.TabIndex = 3;
            btnLight.Text = "Color Claro";
            btnLight.UseVisualStyleBackColor = true;
            btnLight.Click += BtnLight_Click;
            // 
            // pnlLight
            // 
            pnlLight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlLight.Location = new System.Drawing.Point(132, 46);
            pnlLight.Name = "pnlLight";
            pnlLight.Size = new System.Drawing.Size(100, 50);
            pnlLight.TabIndex = 4;
            // 
            // txtLight
            // 
            txtLight.Location = new System.Drawing.Point(132, 102);
            txtLight.Name = "txtLight";
            txtLight.Size = new System.Drawing.Size(100, 23);
            txtLight.TabIndex = 5;
            txtLight.Text = "#000000";
            txtLight.TextChanged += TxtLight_TextChanged;
            // 
            // btnDark
            // 
            btnDark.Location = new System.Drawing.Point(252, 12);
            btnDark.Name = "btnDark";
            btnDark.Size = new System.Drawing.Size(100, 28);
            btnDark.TabIndex = 6;
            btnDark.Text = "Color Obscuro";
            btnDark.UseVisualStyleBackColor = true;
            btnDark.Click += BtnDark_Click;
            // 
            // pnlDark
            // 
            pnlDark.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlDark.Location = new System.Drawing.Point(252, 46);
            pnlDark.Name = "pnlDark";
            pnlDark.Size = new System.Drawing.Size(100, 50);
            pnlDark.TabIndex = 7;
            // 
            // txtDark
            // 
            txtDark.Location = new System.Drawing.Point(252, 102);
            txtDark.Name = "txtDark";
            txtDark.Size = new System.Drawing.Size(100, 23);
            txtDark.TabIndex = 8;
            txtDark.Text = "#000000";
            txtDark.TextChanged += TxtDark_TextChanged;
            // 
            // pnlGen1
            // 
            pnlGen1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlGen1.Location = new System.Drawing.Point(12, 140);
            pnlGen1.Name = "pnlGen1";
            pnlGen1.Size = new System.Drawing.Size(100, 60);
            pnlGen1.TabIndex = 9;
            // 
            // txtGen1
            // 
            txtGen1.Location = new System.Drawing.Point(12, 206);
            txtGen1.Name = "txtGen1";
            txtGen1.Size = new System.Drawing.Size(100, 23);
            txtGen1.TabIndex = 10;
            txtGen1.ReadOnly = true;
            txtGen1.Text = "#000000";
            // 
            // trkGen1
            // 
            trkGen1.Location = new System.Drawing.Point(12, 236);
            trkGen1.Maximum = 100;
            trkGen1.Minimum = 0;
            trkGen1.Name = "trkGen1";
            trkGen1.Size = new System.Drawing.Size(100, 45);
            trkGen1.TabIndex = 11;
            trkGen1.Value = 50; // valor por defecto fuerte = 50%
            trkGen1.Scroll += TrkGen1_Scroll;
            // 
            // lblGen1
            // 
            lblGen1.AutoSize = true;
            lblGen1.Location = new System.Drawing.Point(12, 284);
            lblGen1.Name = "lblGen1";
            lblGen1.Size = new System.Drawing.Size(46, 15);
            lblGen1.TabIndex = 12;
            lblGen1.Text = "50%";
            // 
            // pnlGen2
            // 
            pnlGen2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlGen2.Location = new System.Drawing.Point(132, 140);
            pnlGen2.Name = "pnlGen2";
            pnlGen2.Size = new System.Drawing.Size(100, 60);
            pnlGen2.TabIndex = 13;
            // 
            // txtGen2
            // 
            txtGen2.Location = new System.Drawing.Point(132, 206);
            txtGen2.Name = "txtGen2";
            txtGen2.Size = new System.Drawing.Size(100, 23);
            txtGen2.TabIndex = 14;
            txtGen2.ReadOnly = true;
            txtGen2.Text = "#000000";
            // 
            // trkGen2
            // 
            trkGen2.Location = new System.Drawing.Point(132, 236);
            trkGen2.Maximum = 100;
            trkGen2.Minimum = 0;
            trkGen2.Name = "trkGen2";
            trkGen2.Size = new System.Drawing.Size(100, 45);
            trkGen2.TabIndex = 15;
            trkGen2.Value = 15; // valor por defecto suave = 15%
            trkGen2.Scroll += TrkGen2_Scroll;
            // 
            // lblGen2
            // 
            lblGen2.AutoSize = true;
            lblGen2.Location = new System.Drawing.Point(132, 284);
            lblGen2.Name = "lblGen2";
            lblGen2.Size = new System.Drawing.Size(46, 15);
            lblGen2.TabIndex = 16;
            lblGen2.Text = "15%";
            // 
            // pnlGen3
            // 
            pnlGen3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlGen3.Location = new System.Drawing.Point(252, 140);
            pnlGen3.Name = "pnlGen3";
            pnlGen3.Size = new System.Drawing.Size(100, 60);
            pnlGen3.TabIndex = 17;
            // 
            // txtGen3
            // 
            txtGen3.Location = new System.Drawing.Point(252, 206);
            txtGen3.Name = "txtGen3";
            txtGen3.Size = new System.Drawing.Size(100, 23);
            txtGen3.TabIndex = 18;
            txtGen3.ReadOnly = true;
            txtGen3.Text = "#000000";
            // 
            // trkGen3
            // 
            trkGen3.Location = new System.Drawing.Point(252, 236);
            trkGen3.Maximum = 100;
            trkGen3.Minimum = 0;
            trkGen3.Name = "trkGen3";
            trkGen3.Size = new System.Drawing.Size(100, 45);
            trkGen3.TabIndex = 19;
            trkGen3.Value = 15; // suave obscuro
            trkGen3.Scroll += TrkGen3_Scroll;
            // 
            // lblGen3
            // 
            lblGen3.AutoSize = true;
            lblGen3.Location = new System.Drawing.Point(252, 284);
            lblGen3.Name = "lblGen3";
            lblGen3.Size = new System.Drawing.Size(46, 15);
            lblGen3.TabIndex = 20;
            lblGen3.Text = "15%";
            // 
            // pnlGen4
            // 
            pnlGen4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlGen4.Location = new System.Drawing.Point(372, 140);
            pnlGen4.Name = "pnlGen4";
            pnlGen4.Size = new System.Drawing.Size(100, 60);
            pnlGen4.TabIndex = 21;
            // 
            // txtGen4
            // 
            txtGen4.Location = new System.Drawing.Point(372, 206);
            txtGen4.Name = "txtGen4";
            txtGen4.Size = new System.Drawing.Size(100, 23);
            txtGen4.TabIndex = 22;
            txtGen4.ReadOnly = true;
            txtGen4.Text = "#000000";
            // 
            // trkGen4
            // 
            trkGen4.Location = new System.Drawing.Point(372, 236);
            trkGen4.Maximum = 100;
            trkGen4.Minimum = 0;
            trkGen4.Name = "trkGen4";
            trkGen4.Size = new System.Drawing.Size(100, 45);
            trkGen4.TabIndex = 23;
            trkGen4.Value = 50; // fuerte obscuro
            trkGen4.Scroll += TrkGen4_Scroll;
            // 
            // lblGen4
            // 
            lblGen4.AutoSize = true;
            lblGen4.Location = new System.Drawing.Point(372, 284);
            lblGen4.Name = "lblGen4";
            lblGen4.Size = new System.Drawing.Size(46, 15);
            lblGen4.TabIndex = 24;
            lblGen4.Text = "50%";
            // 
            // btnResetTracks
            // 
            btnResetTracks.Location = new System.Drawing.Point(12, 304);
            btnResetTracks.Name = "btnResetTracks";
            btnResetTracks.Size = new System.Drawing.Size(190, 28);
            btnResetTracks.TabIndex = 25;
            btnResetTracks.Text = "Restablecer intensidades";
            btnResetTracks.UseVisualStyleBackColor = true;
            btnResetTracks.Click += BtnResetTracks_Click;
            // 
            // btnApplyDefaults
            // 
            btnApplyDefaults.Location = new System.Drawing.Point(208, 304);
            btnApplyDefaults.Name = "btnApplyDefaults";
            btnApplyDefaults.Size = new System.Drawing.Size(264, 28);
            btnApplyDefaults.TabIndex = 26;
            btnApplyDefaults.Text = "Aplicar valores por defecto (no cambia colores base)";
            btnApplyDefaults.UseVisualStyleBackColor = true;
            btnApplyDefaults.Click += BtnApplyDefaults_Click;
            // 
            // btnSaveColors
            // 
            btnSaveColors.Location = new System.Drawing.Point(12, 341);
            btnSaveColors.Name = "btnSaveColors";
            btnSaveColors.Size = new System.Drawing.Size(234, 28);
            btnSaveColors.TabIndex = 27;
            btnSaveColors.Text = "Guardar colores (carpeta \"colores\")";
            btnSaveColors.UseVisualStyleBackColor = true;
            btnSaveColors.Click += BtnSaveColors_Click;
            // 
            // btnLoadColors
            // 
            btnLoadColors.Location = new System.Drawing.Point(252, 341);
            btnLoadColors.Name = "btnLoadColors";
            btnLoadColors.Size = new System.Drawing.Size(220, 28);
            btnLoadColors.TabIndex = 28;
            btnLoadColors.Text = "Cargar colores desde carpeta \"colores\"";
            btnLoadColors.UseVisualStyleBackColor = true;
            btnLoadColors.Click += BtnLoadColors_Click;
            // 
            // btnSaveLum
            // 
            btnSaveLum.Location = new System.Drawing.Point(12, 379);
            btnSaveLum.Name = "btnSaveLum";
            btnSaveLum.Size = new System.Drawing.Size(234, 28);
            btnSaveLum.TabIndex = 29;
            btnSaveLum.Text = "Guardar intensidades (carpeta \"luminosidad\")";
            btnSaveLum.UseVisualStyleBackColor = true;
            btnSaveLum.Click += BtnSaveLum_Click;
            // 
            // btnLoadLum
            // 
            btnLoadLum.Location = new System.Drawing.Point(252, 379);
            btnLoadLum.Name = "btnLoadLum";
            btnLoadLum.Size = new System.Drawing.Size(220, 28);
            btnLoadLum.TabIndex = 30;
            btnLoadLum.Text = "Cargar intensidades desde \"luminosidad\"";
            btnLoadLum.UseVisualStyleBackColor = true;
            btnLoadLum.Click += BtnLoadLum_Click;
            // 
            // openFileDialog1 / saveFileDialog1
            // 
            openFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos (*.*)|*.*";
            saveFileDialog1.Filter = "Archivos de texto (*.txt)|*.txt|Todos (*.*)|*.*";
            // 
            // Form1
            // 
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(492, 420);
            Controls.Add(btnLoadLum);
            Controls.Add(btnSaveLum);
            Controls.Add(btnLoadColors);
            Controls.Add(btnSaveColors);
            Controls.Add(btnApplyDefaults);
            Controls.Add(btnResetTracks);
            Controls.Add(lblGen4);
            Controls.Add(trkGen4);
            Controls.Add(txtGen4);
            Controls.Add(pnlGen4);
            Controls.Add(lblGen3);
            Controls.Add(trkGen3);
            Controls.Add(txtGen3);
            Controls.Add(pnlGen3);
            Controls.Add(lblGen2);
            Controls.Add(trkGen2);
            Controls.Add(txtGen2);
            Controls.Add(pnlGen2);
            Controls.Add(lblGen1);
            Controls.Add(trkGen1);
            Controls.Add(txtGen1);
            Controls.Add(pnlGen1);
            Controls.Add(txtDark);
            Controls.Add(pnlDark);
            Controls.Add(btnDark);
            Controls.Add(txtLight);
            Controls.Add(pnlLight);
            Controls.Add(btnLight);
            Controls.Add(txtPrimary);
            Controls.Add(pnlPrimary);
            Controls.Add(btnPrimary);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "Form1";
            Text = "Selector de color";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
    }
}
