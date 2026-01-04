public partial class Encryption : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::Encryption));
		this.panelRegistration = new global::System.Windows.Forms.Panel();
		this.textBoxSerialKey = new global::System.Windows.Forms.TextBox();
		this.label3 = new global::System.Windows.Forms.Label();
		this.lblRemainingDays = new global::System.Windows.Forms.Label();
		this.buttonBuySubscription = new global::System.Windows.Forms.Button();
		this.buttonCancel = new global::System.Windows.Forms.Button();
		this.btnRegister = new global::System.Windows.Forms.Button();
		this.labelMessage = new global::System.Windows.Forms.Label();
		this.textBoxOrderID = new global::System.Windows.Forms.TextBox();
		this.label1 = new global::System.Windows.Forms.Label();
		this.panelRegistration.SuspendLayout();
		base.SuspendLayout();
		this.panelRegistration.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.panelRegistration.BackColor = global::System.Drawing.Color.Transparent;
		this.panelRegistration.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panelRegistration.Controls.Add(this.textBoxSerialKey);
		this.panelRegistration.Controls.Add(this.label3);
		this.panelRegistration.Controls.Add(this.lblRemainingDays);
		this.panelRegistration.Controls.Add(this.buttonBuySubscription);
		this.panelRegistration.Controls.Add(this.buttonCancel);
		this.panelRegistration.Controls.Add(this.btnRegister);
		this.panelRegistration.Controls.Add(this.labelMessage);
		this.panelRegistration.Controls.Add(this.textBoxOrderID);
		this.panelRegistration.Controls.Add(this.label1);
		this.panelRegistration.Location = new global::System.Drawing.Point(1, 0);
		this.panelRegistration.Name = "panelRegistration";
		this.panelRegistration.Size = new global::System.Drawing.Size(489, 234);
		this.panelRegistration.TabIndex = 3;
		this.textBoxSerialKey.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.textBoxSerialKey.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxSerialKey.ForeColor = global::System.Drawing.SystemColors.Control;
		this.textBoxSerialKey.Location = new global::System.Drawing.Point(3, 161);
		this.textBoxSerialKey.Name = "textBoxSerialKey";
		this.textBoxSerialKey.ReadOnly = true;
		this.textBoxSerialKey.Size = new global::System.Drawing.Size(481, 20);
		this.textBoxSerialKey.TabIndex = 8;
		this.label3.AutoSize = true;
		this.label3.ForeColor = global::System.Drawing.Color.FromArgb(64, 64, 64);
		this.label3.Location = new global::System.Drawing.Point(2, 144);
		this.label3.Name = "label3";
		this.label3.Size = new global::System.Drawing.Size(102, 13);
		this.label3.TabIndex = 7;
		this.label3.Text = "Software Serial Key:";
		this.lblRemainingDays.AutoSize = true;
		this.lblRemainingDays.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblRemainingDays.ForeColor = global::System.Drawing.Color.FromArgb(0, 64, 0);
		this.lblRemainingDays.Location = new global::System.Drawing.Point(161, 67);
		this.lblRemainingDays.Name = "lblRemainingDays";
		this.lblRemainingDays.Size = new global::System.Drawing.Size(41, 13);
		this.lblRemainingDays.TabIndex = 6;
		this.lblRemainingDays.Text = "label3";
		this.buttonBuySubscription.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.buttonBuySubscription.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonBuySubscription.BackgroundImage");
		this.buttonBuySubscription.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.buttonBuySubscription.ForeColor = global::System.Drawing.Color.Maroon;
		this.buttonBuySubscription.Location = new global::System.Drawing.Point(3, 196);
		this.buttonBuySubscription.Name = "buttonBuySubscription";
		this.buttonBuySubscription.Size = new global::System.Drawing.Size(137, 34);
		this.buttonBuySubscription.TabIndex = 5;
		this.buttonBuySubscription.Text = "Buy Subscription";
		this.buttonBuySubscription.UseVisualStyleBackColor = true;
		this.buttonBuySubscription.Click += new global::System.EventHandler(this.buttonBuySubscription_Click);
		this.buttonCancel.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
		this.buttonCancel.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonCancel.BackgroundImage");
		this.buttonCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.buttonCancel.ForeColor = global::System.Drawing.Color.Maroon;
		this.buttonCancel.Location = new global::System.Drawing.Point(347, 196);
		this.buttonCancel.Name = "buttonCancel";
		this.buttonCancel.Size = new global::System.Drawing.Size(137, 34);
		this.buttonCancel.TabIndex = 4;
		this.buttonCancel.Text = "Close";
		this.buttonCancel.UseVisualStyleBackColor = true;
		this.buttonCancel.Click += new global::System.EventHandler(this.buttonCancel_Click);
		this.btnRegister.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
		this.btnRegister.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnRegister.BackgroundImage");
		this.btnRegister.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnRegister.ForeColor = global::System.Drawing.Color.Maroon;
		this.btnRegister.Location = new global::System.Drawing.Point(204, 196);
		this.btnRegister.Name = "btnRegister";
		this.btnRegister.Size = new global::System.Drawing.Size(137, 34);
		this.btnRegister.TabIndex = 3;
		this.btnRegister.Text = "Register Now";
		this.btnRegister.UseVisualStyleBackColor = true;
		this.btnRegister.Click += new global::System.EventHandler(this.btnRegister_Click);
		this.labelMessage.ForeColor = global::System.Drawing.Color.Black;
		this.labelMessage.Location = new global::System.Drawing.Point(2, 7);
		this.labelMessage.Name = "labelMessage";
		this.labelMessage.Size = new global::System.Drawing.Size(481, 49);
		this.labelMessage.TabIndex = 2;
		this.labelMessage.Text = componentResourceManager.GetString("labelMessage.Text");
		this.textBoxOrderID.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.textBoxOrderID.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBoxOrderID.Location = new global::System.Drawing.Point(3, 115);
		this.textBoxOrderID.Name = "textBoxOrderID";
		this.textBoxOrderID.Size = new global::System.Drawing.Size(481, 20);
		this.textBoxOrderID.TabIndex = 1;
		this.label1.AutoSize = true;
		this.label1.ForeColor = global::System.Drawing.Color.FromArgb(0, 0, 192);
		this.label1.Location = new global::System.Drawing.Point(2, 97);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(150, 13);
		this.label1.TabIndex = 0;
		this.label1.Text = "Enter Purchase Order number:";
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(491, 234);
		base.Controls.Add(this.panelRegistration);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "Encryption";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Software Registration";
		this.panelRegistration.ResumeLayout(false);
		this.panelRegistration.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Panel panelRegistration;

	private global::System.Windows.Forms.Button buttonCancel;

	private global::System.Windows.Forms.Button btnRegister;

	private global::System.Windows.Forms.Label labelMessage;

	private global::System.Windows.Forms.TextBox textBoxOrderID;

	private global::System.Windows.Forms.Label label1;

	private global::System.Windows.Forms.Button buttonBuySubscription;

	private global::System.Windows.Forms.Label lblRemainingDays;

	private global::System.Windows.Forms.TextBox textBoxSerialKey;

	private global::System.Windows.Forms.Label label3;
}
