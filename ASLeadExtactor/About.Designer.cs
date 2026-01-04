public partial class About : global::System.Windows.Forms.Form
{
	protected override void Dispose(bool disposing)
	{
		if (disposing && this.icontainer_0 != null)
		{
			this.icontainer_0.Dispose();
		}
		base.Dispose(disposing);
	}

	private void InitializeComponent()
	{
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::About));
		this.button1 = new global::System.Windows.Forms.Button();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.label11 = new global::System.Windows.Forms.Label();
		this.label10 = new global::System.Windows.Forms.Label();
		this.label9 = new global::System.Windows.Forms.Label();
		this.label8 = new global::System.Windows.Forms.Label();
		this.label7 = new global::System.Windows.Forms.Label();
		this.label6 = new global::System.Windows.Forms.Label();
		this.label5 = new global::System.Windows.Forms.Label();
		this.label4 = new global::System.Windows.Forms.Label();
		this.labelTitle = new global::System.Windows.Forms.Label();
		this.label3 = new global::System.Windows.Forms.Label();
		this.labelVersion = new global::System.Windows.Forms.Label();
		this.panel2 = new global::System.Windows.Forms.Panel();
		this.TopLead = new global::System.Windows.Forms.Label();
		this.SMSGadgetAndroid = new global::System.Windows.Forms.Label();
		this.SMSGadget = new global::System.Windows.Forms.Label();
		this.MissingData = new global::System.Windows.Forms.Label();
		this.PhoneExtractor = new global::System.Windows.Forms.Label();
		this.EmailExtractor = new global::System.Windows.Forms.Label();
		this.LinkedInComp = new global::System.Windows.Forms.Label();
		this.LinkedInSales = new global::System.Windows.Forms.Label();
		this.LinkedInRec = new global::System.Windows.Forms.Label();
		this.label16 = new global::System.Windows.Forms.Label();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		this.button1.Location = new global::System.Drawing.Point(374, 386);
		this.button1.Name = "button1";
		this.button1.Size = new global::System.Drawing.Size(124, 31);
		this.button1.TabIndex = 7;
		this.button1.Text = "OK";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new global::System.EventHandler(this.button1_Click);
		this.panel1.BackColor = global::System.Drawing.Color.White;
		this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.label11);
		this.panel1.Controls.Add(this.label10);
		this.panel1.Controls.Add(this.label9);
		this.panel1.Controls.Add(this.label8);
		this.panel1.Controls.Add(this.label7);
		this.panel1.Controls.Add(this.label6);
		this.panel1.Controls.Add(this.label5);
		this.panel1.Controls.Add(this.label4);
		this.panel1.Controls.Add(this.labelTitle);
		this.panel1.Controls.Add(this.label3);
		this.panel1.Controls.Add(this.labelVersion);
		this.panel1.Font = new global::System.Drawing.Font("Palatino Linotype", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.panel1.Location = new global::System.Drawing.Point(0, 0);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(505, 210);
		this.panel1.TabIndex = 6;
		this.label11.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
		this.label11.AutoSize = true;
		this.label11.Location = new global::System.Drawing.Point(20, 40);
		this.label11.Name = "label11";
		this.label11.Size = new global::System.Drawing.Size(110, 17);
		this.label11.TabIndex = 11;
		this.label11.Text = "Software Version: ";
		this.label10.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
		this.label10.AutoSize = true;
		this.label10.Location = new global::System.Drawing.Point(20, 10);
		this.label10.Name = "label10";
		this.label10.Size = new global::System.Drawing.Size(101, 17);
		this.label10.TabIndex = 10;
		this.label10.Text = "Software Name: ";
		this.label9.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
		this.label9.AutoSize = true;
		this.label9.Location = new global::System.Drawing.Point(20, 89);
		this.label9.Name = "label9";
		this.label9.Size = new global::System.Drawing.Size(106, 17);
		this.label9.TabIndex = 9;
		this.label9.Text = "For more details: ";
		this.label8.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Right;
		this.label8.AutoSize = true;
		this.label8.Location = new global::System.Drawing.Point(20, 65);
		this.label8.Name = "label8";
		this.label8.Size = new global::System.Drawing.Size(58, 17);
		this.label8.TabIndex = 8;
		this.label8.Text = "Support: ";
		this.label7.AutoSize = true;
		this.label7.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.label7.ForeColor = global::System.Drawing.Color.Blue;
		this.label7.Location = new global::System.Drawing.Point(139, 89);
		this.label7.Name = "label7";
		this.label7.Size = new global::System.Drawing.Size(153, 17);
		this.label7.TabIndex = 7;
		this.label7.Text = "www.ahmadsoftware.com";
		this.label7.Click += new global::System.EventHandler(this.label7_Click);
		this.label6.AutoSize = true;
		this.label6.ForeColor = global::System.Drawing.Color.Blue;
		this.label6.Location = new global::System.Drawing.Point(139, 65);
		this.label6.Name = "label6";
		this.label6.Size = new global::System.Drawing.Size(174, 17);
		this.label6.TabIndex = 6;
		this.label6.Text = "support@ahmadsoftware.com";
		this.label5.Font = new global::System.Drawing.Font("Palatino Linotype", 9f, global::System.Drawing.FontStyle.Italic, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label5.Location = new global::System.Drawing.Point(59, 149);
		this.label5.Name = "label5";
		this.label5.Size = new global::System.Drawing.Size(419, 55);
		this.label5.TabIndex = 5;
		this.label5.Text = componentResourceManager.GetString("label5.Text");
		this.label4.AutoSize = true;
		this.label4.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label4.ForeColor = global::System.Drawing.Color.Blue;
		this.label4.Location = new global::System.Drawing.Point(7, 151);
		this.label4.Name = "label4";
		this.label4.Size = new global::System.Drawing.Size(46, 13);
		this.label4.TabIndex = 4;
		this.label4.Text = "Note: -";
		this.labelTitle.AutoSize = true;
		this.labelTitle.Font = new global::System.Drawing.Font("Palatino Linotype", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.labelTitle.Location = new global::System.Drawing.Point(139, 11);
		this.labelTitle.Name = "labelTitle";
		this.labelTitle.Size = new global::System.Drawing.Size(103, 16);
		this.labelTitle.TabIndex = 0;
		this.labelTitle.Text = "Top Lead Extractor";
		this.label3.AutoSize = true;
		this.label3.Location = new global::System.Drawing.Point(22, 118);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(419, 17);
		this.label3.TabIndex = 3;
		this.label3.Text = "Copyright @ Ahmad Software Technologies 2015-2025. All rights reserved. ";
		this.labelVersion.AutoSize = true;
		this.labelVersion.Font = new global::System.Drawing.Font("Palatino Linotype", 9f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.labelVersion.ForeColor = global::System.Drawing.Color.Red;
		this.labelVersion.Location = new global::System.Drawing.Point(139, 41);
		this.labelVersion.Name = "labelVersion";
		this.labelVersion.Size = new global::System.Drawing.Size(38, 17);
		this.labelVersion.TabIndex = 2;
		this.labelVersion.Text = "3.1.81";
		this.panel2.BackColor = global::System.Drawing.Color.White;
		this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel2.Controls.Add(this.TopLead);
		this.panel2.Controls.Add(this.SMSGadgetAndroid);
		this.panel2.Controls.Add(this.SMSGadget);
		this.panel2.Controls.Add(this.MissingData);
		this.panel2.Controls.Add(this.PhoneExtractor);
		this.panel2.Controls.Add(this.EmailExtractor);
		this.panel2.Controls.Add(this.LinkedInComp);
		this.panel2.Controls.Add(this.LinkedInSales);
		this.panel2.Controls.Add(this.LinkedInRec);
		this.panel2.Controls.Add(this.label16);
		this.panel2.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.panel2.Location = new global::System.Drawing.Point(0, 216);
		this.panel2.Name = "panel2";
		this.panel2.Size = new global::System.Drawing.Size(505, 164);
		this.panel2.TabIndex = 12;
		this.TopLead.AutoSize = true;
		this.TopLead.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.TopLead.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.TopLead.ForeColor = global::System.Drawing.Color.Maroon;
		this.TopLead.Location = new global::System.Drawing.Point(141, 37);
		this.TopLead.Name = "TopLead";
		this.TopLead.Size = new global::System.Drawing.Size(173, 13);
		this.TopLead.TabIndex = 16;
		this.TopLead.Text = "Cute Web Email Extractor";
		this.TopLead.Click += new global::System.EventHandler(this.TopLead_Click);
		this.SMSGadgetAndroid.AutoSize = true;
		this.SMSGadgetAndroid.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.SMSGadgetAndroid.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.SMSGadgetAndroid.ForeColor = global::System.Drawing.Color.DarkGreen;
		this.SMSGadgetAndroid.Location = new global::System.Drawing.Point(258, 117);
		this.SMSGadgetAndroid.Name = "SMSGadgetAndroid";
		this.SMSGadgetAndroid.Size = new global::System.Drawing.Size(139, 13);
		this.SMSGadgetAndroid.TabIndex = 15;
		this.SMSGadgetAndroid.Text = "United Lead Scraper";
		this.SMSGadgetAndroid.Click += new global::System.EventHandler(this.SMSGadgetAndroid_Click);
		this.SMSGadget.AutoSize = true;
		this.SMSGadget.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.SMSGadget.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.SMSGadget.ForeColor = global::System.Drawing.Color.DarkGreen;
		this.SMSGadget.Location = new global::System.Drawing.Point(258, 142);
		this.SMSGadget.Name = "SMSGadget";
		this.SMSGadget.Size = new global::System.Drawing.Size(111, 13);
		this.SMSGadget.TabIndex = 14;
		this.SMSGadget.Text = "Anysite Scraper";
		this.SMSGadget.Click += new global::System.EventHandler(this.SMSGadget_Click);
		this.MissingData.AutoSize = true;
		this.MissingData.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.MissingData.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.MissingData.ForeColor = global::System.Drawing.Color.Black;
		this.MissingData.Location = new global::System.Drawing.Point(19, 142);
		this.MissingData.Name = "MissingData";
		this.MissingData.Size = new global::System.Drawing.Size(147, 13);
		this.MissingData.TabIndex = 13;
		this.MissingData.Text = "Google Map Extractor";
		this.MissingData.Click += new global::System.EventHandler(this.MissingData_Click);
		this.PhoneExtractor.AutoSize = true;
		this.PhoneExtractor.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.PhoneExtractor.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.PhoneExtractor.ForeColor = global::System.Drawing.Color.Maroon;
		this.PhoneExtractor.Location = new global::System.Drawing.Point(258, 67);
		this.PhoneExtractor.Name = "PhoneExtractor";
		this.PhoneExtractor.Size = new global::System.Drawing.Size(232, 13);
		this.PhoneExtractor.TabIndex = 12;
		this.PhoneExtractor.Text = "Cute Web Phone Number Extractor";
		this.PhoneExtractor.Click += new global::System.EventHandler(this.PhoneExtractor_Click);
		this.EmailExtractor.AutoSize = true;
		this.EmailExtractor.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.EmailExtractor.Font = new global::System.Drawing.Font("Verdana", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.EmailExtractor.ForeColor = global::System.Drawing.Color.Black;
		this.EmailExtractor.Location = new global::System.Drawing.Point(258, 92);
		this.EmailExtractor.Name = "EmailExtractor";
		this.EmailExtractor.Size = new global::System.Drawing.Size(193, 13);
		this.EmailExtractor.TabIndex = 11;
		this.EmailExtractor.Text = "LinkedIn Company Extractor";
		this.EmailExtractor.Click += new global::System.EventHandler(this.EmailExtractor_Click);
		this.LinkedInComp.AutoSize = true;
		this.LinkedInComp.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.LinkedInComp.ForeColor = global::System.Drawing.Color.Blue;
		this.LinkedInComp.Location = new global::System.Drawing.Point(19, 117);
		this.LinkedInComp.Name = "LinkedInComp";
		this.LinkedInComp.Size = new global::System.Drawing.Size(143, 13);
		this.LinkedInComp.TabIndex = 10;
		this.LinkedInComp.Text = "LinkedIn Lead Extractor";
		this.LinkedInComp.Click += new global::System.EventHandler(this.LinkedInComp_Click);
		this.LinkedInSales.AutoSize = true;
		this.LinkedInSales.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.LinkedInSales.ForeColor = global::System.Drawing.Color.Blue;
		this.LinkedInSales.Location = new global::System.Drawing.Point(19, 67);
		this.LinkedInSales.Name = "LinkedInSales";
		this.LinkedInSales.Size = new global::System.Drawing.Size(206, 13);
		this.LinkedInSales.TabIndex = 8;
		this.LinkedInSales.Text = "LinkedIn Sales Navigator Extractor";
		this.LinkedInSales.Click += new global::System.EventHandler(this.LinkedInSales_Click);
		this.LinkedInRec.AutoSize = true;
		this.LinkedInRec.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.LinkedInRec.ForeColor = global::System.Drawing.Color.Blue;
		this.LinkedInRec.Location = new global::System.Drawing.Point(19, 92);
		this.LinkedInRec.Name = "LinkedInRec";
		this.LinkedInRec.Size = new global::System.Drawing.Size(168, 13);
		this.LinkedInRec.TabIndex = 7;
		this.LinkedInRec.Text = "LinkedIn Recruiter Extractor";
		this.LinkedInRec.Click += new global::System.EventHandler(this.LinkedInRec_Click);
		this.label16.AutoSize = true;
		this.label16.Font = new global::System.Drawing.Font("Palatino Linotype", 14f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.label16.Location = new global::System.Drawing.Point(114, 5);
		this.label16.Name = "label16";
		this.label16.Size = new global::System.Drawing.Size(233, 26);
		this.label16.TabIndex = 0;
		this.label16.Text = "Other Software Products";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		base.ClientSize = new global::System.Drawing.Size(506, 421);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.panel1);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "About";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "About Top Lead Extractor";
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Button button1;

	private global::System.Windows.Forms.Panel panel1;

	private global::System.Windows.Forms.Label label9;

	private global::System.Windows.Forms.Label label8;

	private global::System.Windows.Forms.Label label7;

	private global::System.Windows.Forms.Label label6;

	private global::System.Windows.Forms.Label label5;

	private global::System.Windows.Forms.Label label4;

	private global::System.Windows.Forms.Label label3;

	private global::System.Windows.Forms.Label labelVersion;

	private global::System.Windows.Forms.Label label11;

	private global::System.Windows.Forms.Label label10;

	private global::System.Windows.Forms.Label labelTitle;

	private global::System.Windows.Forms.Panel panel2;

	private global::System.Windows.Forms.Label TopLead;

	private global::System.Windows.Forms.Label SMSGadgetAndroid;

	private global::System.Windows.Forms.Label SMSGadget;

	private global::System.Windows.Forms.Label MissingData;

	private global::System.Windows.Forms.Label PhoneExtractor;

	private global::System.Windows.Forms.Label EmailExtractor;

	private global::System.Windows.Forms.Label LinkedInComp;

	private global::System.Windows.Forms.Label LinkedInSales;

	private global::System.Windows.Forms.Label LinkedInRec;

	private global::System.Windows.Forms.Label label16;
}
