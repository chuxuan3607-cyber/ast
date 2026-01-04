public partial class CustomMessageWindows : global::System.Windows.Forms.Form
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
		this.panel1 = new global::System.Windows.Forms.Panel();
		this.labelDownloadLink = new global::System.Windows.Forms.Label();
		this.labelMsg = new global::System.Windows.Forms.Label();
		this.buttonClose = new global::System.Windows.Forms.Button();
		this.panel1.SuspendLayout();
		base.SuspendLayout();
		this.panel1.BackColor = global::System.Drawing.Color.White;
		this.panel1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.panel1.Controls.Add(this.labelDownloadLink);
		this.panel1.Controls.Add(this.labelMsg);
		this.panel1.Location = new global::System.Drawing.Point(4, 6);
		this.panel1.Name = "panel1";
		this.panel1.Size = new global::System.Drawing.Size(389, 214);
		this.panel1.TabIndex = 0;
		this.labelDownloadLink.AutoSize = true;
		this.labelDownloadLink.Cursor = global::System.Windows.Forms.Cursors.Hand;
		this.labelDownloadLink.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.labelDownloadLink.ForeColor = global::System.Drawing.Color.Blue;
		this.labelDownloadLink.Location = new global::System.Drawing.Point(56, 167);
		this.labelDownloadLink.Name = "labelDownloadLink";
		this.labelDownloadLink.Size = new global::System.Drawing.Size(240, 20);
		this.labelDownloadLink.TabIndex = 1;
		this.labelDownloadLink.Text = "Click to download VC++ Runtime";
		this.labelDownloadLink.Click += new global::System.EventHandler(this.labelDownloadLink_Click);
		this.labelMsg.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 12f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 178);
		this.labelMsg.ForeColor = global::System.Drawing.Color.Red;
		this.labelMsg.Location = new global::System.Drawing.Point(7, 17);
		this.labelMsg.Name = "labelMsg";
		this.labelMsg.Size = new global::System.Drawing.Size(374, 141);
		this.labelMsg.TabIndex = 0;
		this.labelMsg.Text = "Visual C++ 10 Runtime is not installed on this computer. Please download and install runtime from below link and restart the software otherwise software will not work.";
		this.buttonClose.BackColor = global::System.Drawing.Color.WhiteSmoke;
		this.buttonClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonClose.Location = new global::System.Drawing.Point(242, 224);
		this.buttonClose.Name = "buttonClose";
		this.buttonClose.Size = new global::System.Drawing.Size(152, 37);
		this.buttonClose.TabIndex = 1;
		this.buttonClose.Text = "OK";
		this.buttonClose.UseVisualStyleBackColor = false;
		this.buttonClose.Click += new global::System.EventHandler(this.buttonClose_Click);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(398, 262);
		base.Controls.Add(this.buttonClose);
		base.Controls.Add(this.panel1);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "CustomMessageWindows";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "VC++10 Runtime Error";
		this.panel1.ResumeLayout(false);
		this.panel1.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Panel panel1;

	private global::System.Windows.Forms.Button buttonClose;

	private global::System.Windows.Forms.Label labelMsg;

	private global::System.Windows.Forms.Label labelDownloadLink;
}
