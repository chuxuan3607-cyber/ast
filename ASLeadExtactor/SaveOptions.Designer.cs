public partial class SaveOptions : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::SaveOptions));
		this.checkBoxSaveContact = new global::System.Windows.Forms.CheckBox();
		this.checkBoxSaveWebsiteURL = new global::System.Windows.Forms.CheckBox();
		this.checkBoxSaveSr = new global::System.Windows.Forms.CheckBox();
		this.groupBoxSaveOptions = new global::System.Windows.Forms.GroupBox();
		this.checkBoxPageTitle = new global::System.Windows.Forms.CheckBox();
		this.buttonSaveEmails = new global::System.Windows.Forms.Button();
		this.buttonCancelEmailOptions = new global::System.Windows.Forms.Button();
		this.checkBoxUnicode = new global::System.Windows.Forms.CheckBox();
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.chkWhatsapp = new global::System.Windows.Forms.CheckBox();
		this.chkEmail = new global::System.Windows.Forms.CheckBox();
		this.chkPhone = new global::System.Windows.Forms.CheckBox();
		this.groupBoxSaveOptions.SuspendLayout();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.checkBoxSaveContact.AutoSize = true;
		this.checkBoxSaveContact.Checked = true;
		this.checkBoxSaveContact.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.checkBoxSaveContact.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.checkBoxSaveContact.ForeColor = global::System.Drawing.Color.Black;
		this.checkBoxSaveContact.Location = new global::System.Drawing.Point(22, 48);
		this.checkBoxSaveContact.Name = "checkBoxSaveContact";
		this.checkBoxSaveContact.Size = new global::System.Drawing.Size(68, 17);
		this.checkBoxSaveContact.TabIndex = 0;
		this.checkBoxSaveContact.Text = "Contacts";
		this.checkBoxSaveContact.UseVisualStyleBackColor = true;
		this.checkBoxSaveWebsiteURL.AutoSize = true;
		this.checkBoxSaveWebsiteURL.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.checkBoxSaveWebsiteURL.ForeColor = global::System.Drawing.Color.Black;
		this.checkBoxSaveWebsiteURL.Location = new global::System.Drawing.Point(150, 48);
		this.checkBoxSaveWebsiteURL.Name = "checkBoxSaveWebsiteURL";
		this.checkBoxSaveWebsiteURL.Size = new global::System.Drawing.Size(90, 17);
		this.checkBoxSaveWebsiteURL.TabIndex = 1;
		this.checkBoxSaveWebsiteURL.Text = "Website URL";
		this.checkBoxSaveWebsiteURL.UseVisualStyleBackColor = true;
		this.checkBoxSaveSr.AutoSize = true;
		this.checkBoxSaveSr.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.checkBoxSaveSr.ForeColor = global::System.Drawing.Color.Black;
		this.checkBoxSaveSr.Location = new global::System.Drawing.Point(22, 21);
		this.checkBoxSaveSr.Name = "checkBoxSaveSr";
		this.checkBoxSaveSr.Size = new global::System.Drawing.Size(92, 17);
		this.checkBoxSaveSr.TabIndex = 2;
		this.checkBoxSaveSr.Text = "Serial Number";
		this.checkBoxSaveSr.UseVisualStyleBackColor = true;
		this.groupBoxSaveOptions.Controls.Add(this.checkBoxPageTitle);
		this.groupBoxSaveOptions.Controls.Add(this.checkBoxSaveWebsiteURL);
		this.groupBoxSaveOptions.Controls.Add(this.checkBoxSaveSr);
		this.groupBoxSaveOptions.Controls.Add(this.checkBoxSaveContact);
		this.groupBoxSaveOptions.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.groupBoxSaveOptions.ForeColor = global::System.Drawing.Color.Blue;
		this.groupBoxSaveOptions.Location = new global::System.Drawing.Point(4, 3);
		this.groupBoxSaveOptions.Name = "groupBoxSaveOptions";
		this.groupBoxSaveOptions.Size = new global::System.Drawing.Size(368, 72);
		this.groupBoxSaveOptions.TabIndex = 3;
		this.groupBoxSaveOptions.TabStop = false;
		this.groupBoxSaveOptions.Text = "Save Options";
		this.checkBoxPageTitle.AutoSize = true;
		this.checkBoxPageTitle.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.checkBoxPageTitle.ForeColor = global::System.Drawing.Color.Black;
		this.checkBoxPageTitle.Location = new global::System.Drawing.Point(150, 21);
		this.checkBoxPageTitle.Name = "checkBoxPageTitle";
		this.checkBoxPageTitle.Size = new global::System.Drawing.Size(74, 17);
		this.checkBoxPageTitle.TabIndex = 3;
		this.checkBoxPageTitle.Text = "Page Title";
		this.checkBoxPageTitle.UseVisualStyleBackColor = true;
		this.buttonSaveEmails.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonSaveEmails.BackgroundImage");
		this.buttonSaveEmails.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
		this.buttonSaveEmails.DialogResult = global::System.Windows.Forms.DialogResult.OK;
		this.buttonSaveEmails.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.buttonSaveEmails.Location = new global::System.Drawing.Point(2, 188);
		this.buttonSaveEmails.Name = "buttonSaveEmails";
		this.buttonSaveEmails.Size = new global::System.Drawing.Size(191, 37);
		this.buttonSaveEmails.TabIndex = 4;
		this.buttonSaveEmails.Text = "Save Now";
		this.buttonSaveEmails.UseVisualStyleBackColor = true;
		this.buttonSaveEmails.Click += new global::System.EventHandler(this.buttonSaveEmails_KeyDown);
		this.buttonSaveEmails.KeyDown += new global::System.Windows.Forms.KeyEventHandler(this.buttonSaveEmails_KeyDown);
		this.buttonCancelEmailOptions.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonCancelEmailOptions.BackgroundImage");
		this.buttonCancelEmailOptions.BackgroundImageLayout = global::System.Windows.Forms.ImageLayout.Stretch;
		this.buttonCancelEmailOptions.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.buttonCancelEmailOptions.Location = new global::System.Drawing.Point(207, 188);
		this.buttonCancelEmailOptions.Name = "buttonCancelEmailOptions";
		this.buttonCancelEmailOptions.Size = new global::System.Drawing.Size(165, 37);
		this.buttonCancelEmailOptions.TabIndex = 5;
		this.buttonCancelEmailOptions.Text = "Cancel";
		this.buttonCancelEmailOptions.UseVisualStyleBackColor = true;
		this.buttonCancelEmailOptions.Click += new global::System.EventHandler(this.buttonCancelEmailOptions_Click);
		this.checkBoxUnicode.AutoSize = true;
		this.checkBoxUnicode.ForeColor = global::System.Drawing.Color.Blue;
		this.checkBoxUnicode.Location = new global::System.Drawing.Point(9, 165);
		this.checkBoxUnicode.Name = "checkBoxUnicode";
		this.checkBoxUnicode.Size = new global::System.Drawing.Size(226, 17);
		this.checkBoxUnicode.TabIndex = 5;
		this.checkBoxUnicode.Text = "Would you like to save the file in unicode?";
		this.checkBoxUnicode.UseVisualStyleBackColor = true;
		this.groupBox1.Controls.Add(this.chkWhatsapp);
		this.groupBox1.Controls.Add(this.chkEmail);
		this.groupBox1.Controls.Add(this.chkPhone);
		this.groupBox1.ForeColor = global::System.Drawing.Color.Blue;
		this.groupBox1.Location = new global::System.Drawing.Point(4, 81);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(368, 76);
		this.groupBox1.TabIndex = 6;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "To save specific contacts please check the options";
		this.chkWhatsapp.AutoSize = true;
		this.chkWhatsapp.ForeColor = global::System.Drawing.Color.Black;
		this.chkWhatsapp.Location = new global::System.Drawing.Point(22, 53);
		this.chkWhatsapp.Name = "chkWhatsapp";
		this.chkWhatsapp.Size = new global::System.Drawing.Size(115, 17);
		this.chkWhatsapp.TabIndex = 18;
		this.chkWhatsapp.Text = "Whatsapp Number";
		this.chkWhatsapp.UseVisualStyleBackColor = true;
		this.chkEmail.AutoSize = true;
		this.chkEmail.ForeColor = global::System.Drawing.Color.Black;
		this.chkEmail.ImageAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
		this.chkEmail.Location = new global::System.Drawing.Point(190, 25);
		this.chkEmail.Name = "chkEmail";
		this.chkEmail.Size = new global::System.Drawing.Size(92, 17);
		this.chkEmail.TabIndex = 9;
		this.chkEmail.Text = "Email Address";
		this.chkEmail.UseVisualStyleBackColor = true;
		this.chkPhone.AutoSize = true;
		this.chkPhone.ForeColor = global::System.Drawing.Color.Black;
		this.chkPhone.Location = new global::System.Drawing.Point(22, 25);
		this.chkPhone.Name = "chkPhone";
		this.chkPhone.Size = new global::System.Drawing.Size(97, 17);
		this.chkPhone.TabIndex = 10;
		this.chkPhone.Text = "Phone Number";
		this.chkPhone.UseVisualStyleBackColor = true;
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(215, 239, 251);
		base.ClientSize = new global::System.Drawing.Size(376, 228);
		base.Controls.Add(this.buttonCancelEmailOptions);
		base.Controls.Add(this.groupBox1);
		base.Controls.Add(this.buttonSaveEmails);
		base.Controls.Add(this.checkBoxUnicode);
		base.Controls.Add(this.groupBoxSaveOptions);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "SaveOptions";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Save Options";
		this.groupBoxSaveOptions.ResumeLayout(false);
		this.groupBoxSaveOptions.PerformLayout();
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.CheckBox checkBoxSaveContact;

	private global::System.Windows.Forms.CheckBox checkBoxSaveWebsiteURL;

	private global::System.Windows.Forms.CheckBox checkBoxSaveSr;

	private global::System.Windows.Forms.GroupBox groupBoxSaveOptions;

	private global::System.Windows.Forms.Button buttonSaveEmails;

	private global::System.Windows.Forms.Button buttonCancelEmailOptions;

	private global::System.Windows.Forms.CheckBox checkBoxUnicode;

	private global::System.Windows.Forms.CheckBox checkBoxPageTitle;

	private global::System.Windows.Forms.GroupBox groupBox1;

	private global::System.Windows.Forms.CheckBox chkEmail;

	private global::System.Windows.Forms.CheckBox chkPhone;

	private global::System.Windows.Forms.CheckBox chkWhatsapp;
}
