namespace Inventory_System_STI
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
            panelCE = new Panel();
            btnVIEWITEMS = new Button();
            label1 = new Label();
            btnREPISSUE = new Button();
            btnUPDATEITEM = new Button();
            btnADDITEM = new Button();
            panelCE.SuspendLayout();
            SuspendLayout();
            // 
            // panelCE
            // 
            panelCE.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            panelCE.BackColor = Color.MidnightBlue;
            panelCE.Controls.Add(btnVIEWITEMS);
            panelCE.Controls.Add(label1);
            panelCE.Controls.Add(btnREPISSUE);
            panelCE.Controls.Add(btnUPDATEITEM);
            panelCE.Controls.Add(btnADDITEM);
            panelCE.Location = new Point(1, 1);
            panelCE.Name = "panelCE";
            panelCE.Size = new Size(365, 736);
            panelCE.TabIndex = 0;
            // 
            // btnVIEWITEMS
            // 
            btnVIEWITEMS.BackColor = Color.Yellow;
            btnVIEWITEMS.FlatStyle = FlatStyle.Popup;
            btnVIEWITEMS.Font = new Font("Impact", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnVIEWITEMS.Location = new Point(42, 393);
            btnVIEWITEMS.Name = "btnVIEWITEMS";
            btnVIEWITEMS.Size = new Size(267, 46);
            btnVIEWITEMS.TabIndex = 4;
            btnVIEWITEMS.Text = "VIEW EQUIPMENTS";
            btnVIEWITEMS.UseVisualStyleBackColor = false;
            btnVIEWITEMS.Click += btnVIEWITEMS_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.MidnightBlue;
            label1.Font = new Font("Impact", 36F, FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Yellow;
            label1.Location = new Point(20, 48);
            label1.Name = "label1";
            label1.Size = new Size(320, 75);
            label1.TabIndex = 3;
            label1.Text = "DASHBOARD";
            // 
            // btnREPISSUE
            // 
            btnREPISSUE.BackColor = Color.Yellow;
            btnREPISSUE.FlatStyle = FlatStyle.Popup;
            btnREPISSUE.Font = new Font("Impact", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnREPISSUE.Location = new Point(42, 320);
            btnREPISSUE.Name = "btnREPISSUE";
            btnREPISSUE.Size = new Size(267, 46);
            btnREPISSUE.TabIndex = 2;
            btnREPISSUE.Text = "REPORT AN ISSUE";
            btnREPISSUE.UseVisualStyleBackColor = false;
            btnREPISSUE.Click += btnREPISSUE_Click;
            // 
            // btnUPDATEITEM
            // 
            btnUPDATEITEM.BackColor = Color.Yellow;
            btnUPDATEITEM.FlatStyle = FlatStyle.Popup;
            btnUPDATEITEM.Font = new Font("Impact", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnUPDATEITEM.Location = new Point(42, 249);
            btnUPDATEITEM.Name = "btnUPDATEITEM";
            btnUPDATEITEM.Size = new Size(267, 46);
            btnUPDATEITEM.TabIndex = 1;
            btnUPDATEITEM.Text = "UPDATE EQUIPMENTS";
            btnUPDATEITEM.UseVisualStyleBackColor = false;
            btnUPDATEITEM.Click += btnUPDATEITEM_Click;
            // 
            // btnADDITEM
            // 
            btnADDITEM.BackColor = Color.Yellow;
            btnADDITEM.FlatStyle = FlatStyle.Popup;
            btnADDITEM.Font = new Font("Impact", 12F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnADDITEM.ForeColor = SystemColors.Desktop;
            btnADDITEM.Location = new Point(42, 175);
            btnADDITEM.Name = "btnADDITEM";
            btnADDITEM.Size = new Size(267, 46);
            btnADDITEM.TabIndex = 0;
            btnADDITEM.Text = "ADD EQUIPMENTS";
            btnADDITEM.UseVisualStyleBackColor = false;
            btnADDITEM.Click += btnADDITEM_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1845, 738);
            Controls.Add(panelCE);
            Name = "Form1";
            Text = "Campus Equipments";
            WindowState = FormWindowState.Maximized;
            panelCE.ResumeLayout(false);
            panelCE.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelCE;
        private Button btnREPISSUE;
        private Button btnUPDATEITEM;
        private Button btnADDITEM;
        private Label label1;
        private Button btnVIEWITEMS;
    }
}
