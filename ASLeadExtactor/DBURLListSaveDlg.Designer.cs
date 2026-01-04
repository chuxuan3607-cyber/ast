public partial class DBURLListSaveDlg : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::DBURLListSaveDlg));
		this.groupBox1 = new global::System.Windows.Forms.GroupBox();
		this.chkHasbeenCrawled = new global::System.Windows.Forms.CheckBox();
		this.chkTobeCrawled = new global::System.Windows.Forms.CheckBox();
		this.chkAllURL = new global::System.Windows.Forms.CheckBox();
		this.buttonCancel = new global::System.Windows.Forms.Button();
		this.buttonSave = new global::System.Windows.Forms.Button();
		this.groupBox1.SuspendLayout();
		base.SuspendLayout();
		this.groupBox1.Controls.Add(this.chkHasbeenCrawled);
		this.groupBox1.Controls.Add(this.chkTobeCrawled);
		this.groupBox1.Controls.Add(this.chkAllURL);
		this.groupBox1.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.groupBox1.ForeColor = global::System.Drawing.Color.Blue;
		this.groupBox1.Location = new global::System.Drawing.Point(4, 2);
		this.groupBox1.Name = "groupBox1";
		this.groupBox1.Size = new global::System.Drawing.Size(396, 140);
		this.groupBox1.TabIndex = 0;
		this.groupBox1.TabStop = false;
		this.groupBox1.Text = "Select save options";
		this.chkHasbeenCrawled.AutoSize = true;
		this.chkHasbeenCrawled.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkHasbeenCrawled.ForeColor = global::System.Drawing.Color.Black;
		this.chkHasbeenCrawled.Location = new global::System.Drawing.Point(33, 107);
		this.chkHasbeenCrawled.Name = "chkHasbeenCrawled";
		this.chkHasbeenCrawled.Size = new global::System.Drawing.Size(217, 19);
		this.chkHasbeenCrawled.TabIndex = 2;
		this.chkHasbeenCrawled.Text = "Save all the URLs has been crawled";
		this.chkHasbeenCrawled.UseVisualStyleBackColor = true;
		this.chkTobeCrawled.AutoSize = true;
		this.chkTobeCrawled.Checked = true;
		this.chkTobeCrawled.CheckState = global::System.Windows.Forms.CheckState.Checked;
		this.chkTobeCrawled.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkTobeCrawled.ForeColor = global::System.Drawing.Color.Black;
		this.chkTobeCrawled.Location = new global::System.Drawing.Point(33, 62);
		this.chkTobeCrawled.Name = "chkTobeCrawled";
		this.chkTobeCrawled.Size = new global::System.Drawing.Size(195, 19);
		this.chkTobeCrawled.TabIndex = 1;
		this.chkTobeCrawled.Text = "Save all the URLs to be crawled";
		this.chkTobeCrawled.UseVisualStyleBackColor = true;
		this.chkAllURL.AutoSize = true;
		this.chkAllURL.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkAllURL.ForeColor = global::System.Drawing.Color.Black;
		this.chkAllURL.Location = new global::System.Drawing.Point(33, 24);
		this.chkAllURL.Name = "chkAllURL";
		this.chkAllURL.Size = new global::System.Drawing.Size(197, 19);
		this.chkAllURL.TabIndex = 0;
		this.chkAllURL.Text = "Save all the URLs during search";
		this.chkAllURL.UseVisualStyleBackColor = true;
		this.buttonCancel.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonCancel.BackgroundImage");
		this.buttonCancel.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonCancel.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonCancel.Location = new global::System.Drawing.Point(304, 149);
		this.buttonCancel.Name = "buttonCancel";
		this.buttonCancel.Size = new global::System.Drawing.Size(94, 27);
		this.buttonCancel.TabIndex = 2;
		this.buttonCancel.Text = "Cancel";
		this.buttonCancel.UseVisualStyleBackColor = true;
		this.buttonCancel.Click += new global::System.EventHandler(this.buttonCancel_Click);
		this.buttonSave.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("buttonSave.BackgroundImage");
		this.buttonSave.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.buttonSave.Font = new global::System.Drawing.Font("Calibri", 9.75f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.buttonSave.Location = new global::System.Drawing.Point(193, 149);
		this.buttonSave.Name = "buttonSave";
		this.buttonSave.Size = new global::System.Drawing.Size(105, 27);
		this.buttonSave.TabIndex = 1;
		this.buttonSave.Text = "Save Now";
		this.buttonSave.UseVisualStyleBackColor = true;
		this.buttonSave.Click += new global::System.EventHandler(this.buttonSave_Click);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(405, 182);
		base.Controls.Add(this.buttonCancel);
		base.Controls.Add(this.buttonSave);
		base.Controls.Add(this.groupBox1);
		base.FormBorderStyle = global::System.Windows.Forms.FormBorderStyle.FixedSingle;
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "DBURLListSaveDlg";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.SizeGripStyle = global::System.Windows.Forms.SizeGripStyle.Hide;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Search URL List";
		this.groupBox1.ResumeLayout(false);
		this.groupBox1.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.GroupBox groupBox1;

	private global::System.Windows.Forms.CheckBox chkHasbeenCrawled;

	private global::System.Windows.Forms.CheckBox chkTobeCrawled;

	private global::System.Windows.Forms.CheckBox chkAllURL;

	private global::System.Windows.Forms.Button buttonSave;

	private global::System.Windows.Forms.Button buttonCancel;
}
