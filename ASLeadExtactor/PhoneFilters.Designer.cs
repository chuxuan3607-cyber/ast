public partial class PhoneFilters : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PhoneFilters));
		this.txtEmailFilter = new global::System.Windows.Forms.TextBox();
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.chkEmail = new global::System.Windows.Forms.CheckBox();
		this.chkWebsite = new global::System.Windows.Forms.CheckBox();
		this.chkPageTitle = new global::System.Windows.Forms.CheckBox();
		this.cmbBoxFilterDontShowMatchSide = new global::System.Windows.Forms.ComboBox();
		this.label4 = new global::System.Windows.Forms.Label();
		this.label1 = new global::System.Windows.Forms.Label();
		this.comboBoxFilterRemoveCharMatchSide = new global::System.Windows.Forms.ComboBox();
		this.label5 = new global::System.Windows.Forms.Label();
		this.label3 = new global::System.Windows.Forms.Label();
		this.label2 = new global::System.Windows.Forms.Label();
		this.txtBoxFilterChars = new global::System.Windows.Forms.TextBox();
		this.btnApply = new global::System.Windows.Forms.Button();
		this.btnCancel = new global::System.Windows.Forms.Button();
		this.panel2 = new global::System.Windows.Forms.Panel();
		this.panel1.SuspendLayout();
		this.panel2.SuspendLayout();
		base.SuspendLayout();
		this.txtEmailFilter.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.txtEmailFilter.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtEmailFilter.Location = new global::System.Drawing.Point(5, 34);
		this.txtEmailFilter.Multiline = true;
		this.txtEmailFilter.Name = "txtEmailFilter";
		this.txtEmailFilter.Size = new global::System.Drawing.Size(575, 136);
		this.txtEmailFilter.TabIndex = 0;
		this.panel1.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.chkEmail);
		this.panel1.Controls.Add(this.chkWebsite);
		this.panel1.Controls.Add(this.chkPageTitle);
		this.panel1.Controls.Add(this.cmbBoxFilterDontShowMatchSide);
		this.panel1.Controls.Add(this.label4);
		this.panel1.Controls.Add(this.label1);
		this.panel1.Controls.Add(this.txtEmailFilter);
		this.panel1.Location = new global::System.Drawing.Point(4, 6);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(589, 256);
		this.panel1.TabIndex = 1;
		this.chkEmail.AutoSize = true;
		this.chkEmail.Checked = true;
		this.chkEmail.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.chkEmail.Location = new global::System.Drawing.Point(5, 178);
		this.chkEmail.Name = "chkEmail";
		this.chkEmail.Size = new global::System.Drawing.Size(188, 17);
		this.chkEmail.TabIndex = 11;
		this.chkEmail.Text = "Apply the filters on contact column";
		this.chkEmail.UseVisualStyleBackColor = true;
		this.chkWebsite.AutoSize = true;
		this.chkWebsite.Location = new global::System.Drawing.Point(5, 226);
		this.chkWebsite.Name = "chkWebsite";
		this.chkWebsite.Size = new global::System.Drawing.Size(170, 17);
		this.chkWebsite.TabIndex = 10;
		this.chkWebsite.Text = "Apply filers on Website column";
		this.chkWebsite.UseVisualStyleBackColor = true;
		this.chkPageTitle.AutoSize = true;
		this.chkPageTitle.Location = new global::System.Drawing.Point(5, 202);
		this.chkPageTitle.Name = "chkPageTitle";
		this.chkPageTitle.Size = new global::System.Drawing.Size(200, 17);
		this.chkPageTitle.TabIndex = 9;
		this.chkPageTitle.Text = "Apply the filters on Page Title column";
		this.chkPageTitle.UseVisualStyleBackColor = true;
		this.cmbBoxFilterDontShowMatchSide.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbBoxFilterDontShowMatchSide.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.cmbBoxFilterDontShowMatchSide.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.cmbBoxFilterDontShowMatchSide.ForeColor = global::System.Drawing.Color.Black;
		this.cmbBoxFilterDontShowMatchSide.FormattingEnabled = true;
		this.cmbBoxFilterDontShowMatchSide.Location = new global::System.Drawing.Point(391, 7);
		this.cmbBoxFilterDontShowMatchSide.Name = "cmbBoxFilterDontShowMatchSide";
		this.cmbBoxFilterDontShowMatchSide.Size = new global::System.Drawing.Size(187, 21);
		this.cmbBoxFilterDontShowMatchSide.TabIndex = 8;
		this.label4.AutoSize = true;
		this.label4.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
		this.label4.Location = new global::System.Drawing.Point(273, 10);
		this.label4.Name = "label4";
		this.label4.Size = new global::System.Drawing.Size(115, 13);
		this.label4.TabIndex = 7;
		this.label4.Text = "Filter must match from: ";
		this.label1.AutoSize = true;
		this.label1.ForeColor = global::System.Drawing.Color.Blue;
		this.label1.Location = new global::System.Drawing.Point(4, 10);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(215, 13);
		this.label1.TabIndex = 1;
		this.label1.Text = "Don't show Contacts with(One filter per line):";
		this.comboBoxFilterRemoveCharMatchSide.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.comboBoxFilterRemoveCharMatchSide.FlatStyle = global::System.Windows.Forms.FlatStyle.System;
		this.comboBoxFilterRemoveCharMatchSide.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.comboBoxFilterRemoveCharMatchSide.ForeColor = global::System.Drawing.Color.Black;
		this.comboBoxFilterRemoveCharMatchSide.FormattingEnabled = true;
		this.comboBoxFilterRemoveCharMatchSide.Location = new global::System.Drawing.Point(392, 20);
		this.comboBoxFilterRemoveCharMatchSide.Name = "comboBoxFilterRemoveCharMatchSide";
		this.comboBoxFilterRemoveCharMatchSide.Size = new global::System.Drawing.Size(187, 21);
		this.comboBoxFilterRemoveCharMatchSide.TabIndex = 10;
		this.label5.AutoSize = true;
		this.label5.ForeColor = global::System.Drawing.Color.FromArgb(192, 0, 0);
		this.label5.Location = new global::System.Drawing.Point(312, 24);
		this.label5.Name = "label5";
		this.label5.Size = new global::System.Drawing.Size(76, 13);
		this.label5.TabIndex = 9;
		this.label5.Text = "Remove from: ";
		this.label3.AutoSize = true;
		this.label3.ForeColor = global::System.Drawing.Color.Blue;
		this.label3.Location = new global::System.Drawing.Point(5, 20);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(193, 13);
		this.label3.TabIndex = 4;
		this.label3.Text = "Like: +44, 00, 0 +, -, ' ', 'm', 'com', 'stv') :";
		this.label2.AutoSize = true;
		this.label2.ForeColor = global::System.Drawing.Color.Blue;
		this.label2.Location = new global::System.Drawing.Point(5, 5);
		this.label2.Name = "label2";
		this.label2.Size = new global::System.Drawing.Size(460, 13);
		this.label2.TabIndex = 3;
		this.label2.Text = "Remove Invalid part of contact, character (Each character or combination of characters per line)";
		this.txtBoxFilterChars.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.txtBoxFilterChars.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtBoxFilterChars.Location = new global::System.Drawing.Point(6, 44);
		this.txtBoxFilterChars.Multiline = true;
		this.txtBoxFilterChars.Name = "txtBoxFilterChars";
		this.txtBoxFilterChars.Size = new global::System.Drawing.Size(575, 132);
		this.txtBoxFilterChars.TabIndex = 2;
		this.btnApply.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnApply.BackgroundImage");
		this.btnApply.DialogResult = global::System.Windows.Forms.DialogResult.OK;
		this.btnApply.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnApply.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnApply.Location = new global::System.Drawing.Point(266, 453);
		this.btnApply.Name = "btnApply";
		this.btnApply.Size = new global::System.Drawing.Size(161, 34);
		this.btnApply.TabIndex = 2;
		this.btnApply.Text = "Apply";
		this.btnApply.UseVisualStyleBackColor = true;
		this.btnApply.Click += new global::System.EventHandler(this.btnApply_Click);
		this.btnCancel.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnCancel.BackgroundImage");
		this.btnCancel.DialogResult = global::System.Windows.Forms.DialogResult.Cancel;
		this.btnCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnCancel.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnCancel.Location = new global::System.Drawing.Point(432, 453);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new global::System.Drawing.Size(161, 34);
		this.btnCancel.TabIndex = 3;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += new global::System.EventHandler(this.btnCancel_Click);
		this.panel2.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel2.Controls.Add(this.comboBoxFilterRemoveCharMatchSide);
		this.panel2.Controls.Add(this.label2);
		this.panel2.Controls.Add(this.label5);
		this.panel2.Controls.Add(this.txtBoxFilterChars);
		this.panel2.Controls.Add(this.label3);
		this.panel2.Location = new global::System.Drawing.Point(4, 265);
		this.panel2.Name = "panel2";
		this.panel2.Size = new global::System.Drawing.Size(589, 184);
		this.panel2.TabIndex = 4;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(597, 490);
		base.Controls.Add(this.panel2);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.btnApply);
		base.Controls.Add(this.panel1);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "PhoneFilters";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Contact Filters";
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		this.panel2.ResumeLayout(false);
		this.panel2.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.TextBox txtEmailFilter;

	private global::System.Windows.Forms.Panel panel1;

	private global::System.Windows.Forms.Label label1;

	private global::System.Windows.Forms.Button btnApply;

	private global::System.Windows.Forms.Button btnCancel;

	private global::System.Windows.Forms.Label label2;

	private global::System.Windows.Forms.TextBox txtBoxFilterChars;

	private global::System.Windows.Forms.Label label3;

	private global::System.Windows.Forms.ComboBox cmbBoxFilterDontShowMatchSide;

	private global::System.Windows.Forms.Label label4;

	private global::System.Windows.Forms.ComboBox comboBoxFilterRemoveCharMatchSide;

	private global::System.Windows.Forms.Label label5;

	private global::System.Windows.Forms.CheckBox chkEmail;

	private global::System.Windows.Forms.CheckBox chkWebsite;

	private global::System.Windows.Forms.CheckBox chkPageTitle;

	private global::System.Windows.Forms.Panel panel2;
}
