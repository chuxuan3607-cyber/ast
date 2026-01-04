public partial class PrereqDownloader : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::PrereqDownloader));
		this.btnShowDownload = new global::System.Windows.Forms.Button();
		this.labelProgress = new global::System.Windows.Forms.Label();
		this.downloadProgressBar = new global::System.Windows.Forms.ProgressBar();
		this.backgroundWorker_0 = new global::System.ComponentModel.BackgroundWorker();
		this.button1 = new global::System.Windows.Forms.Button();
		this.textBox1 = new global::System.Windows.Forms.TextBox();
		this.label1 = new global::System.Windows.Forms.Label();
		this.button2 = new global::System.Windows.Forms.Button();
		this.ContactSupport = new global::System.Windows.Forms.Button();
		base.SuspendLayout();
		this.btnShowDownload.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnShowDownload.BackgroundImage");
		this.btnShowDownload.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnShowDownload.Location = new global::System.Drawing.Point(228, 135);
		this.btnShowDownload.Name = "btnShowDownload";
		this.btnShowDownload.Size = new global::System.Drawing.Size(142, 35);
		this.btnShowDownload.TabIndex = 6;
		this.btnShowDownload.Text = "Show Download Folder";
		this.btnShowDownload.UseVisualStyleBackColor = true;
		this.btnShowDownload.Click += new global::System.EventHandler(this.btnShowDownload_Click);
		this.labelProgress.AutoSize = true;
		this.labelProgress.ForeColor = global::System.Drawing.Color.Blue;
		this.labelProgress.Location = new global::System.Drawing.Point(5, 71);
		this.labelProgress.Name = "labelProgress";
		this.labelProgress.Size = new global::System.Drawing.Size(40, 13);
		this.labelProgress.TabIndex = 5;
		this.labelProgress.Text = "Prompt";
		this.downloadProgressBar.Location = new global::System.Drawing.Point(5, 92);
		this.downloadProgressBar.Name = "downloadProgressBar";
		this.downloadProgressBar.Size = new global::System.Drawing.Size(512, 22);
		this.downloadProgressBar.TabIndex = 4;
		this.button1.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("button1.BackgroundImage");
		this.button1.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.button1.Location = new global::System.Drawing.Point(375, 135);
		this.button1.Name = "button1";
		this.button1.Size = new global::System.Drawing.Size(142, 35);
		this.button1.TabIndex = 7;
		this.button1.Text = "Cancel";
		this.button1.UseVisualStyleBackColor = true;
		this.button1.Click += new global::System.EventHandler(this.button1_Click);
		this.textBox1.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.textBox1.Location = new global::System.Drawing.Point(5, 28);
		this.textBox1.Name = "textBox1";
		this.textBox1.ReadOnly = true;
		this.textBox1.Size = new global::System.Drawing.Size(379, 20);
		this.textBox1.TabIndex = 8;
		this.textBox1.Text = "https://www.ahmadsoftware.com/download.php?id=98";
		this.label1.AutoSize = true;
		this.label1.ForeColor = global::System.Drawing.Color.Blue;
		this.label1.Location = new global::System.Drawing.Point(5, 8);
		this.label1.Name = "label1";
		this.label1.Size = new global::System.Drawing.Size(309, 13);
		this.label1.TabIndex = 9;
		this.label1.Text = "In case of any issue, download and install prerequisites manually";
		this.button2.FlatStyle = global::System.Windows.Forms.FlatStyle.Flat;
		this.button2.Location = new global::System.Drawing.Point(389, 24);
		this.button2.Margin = new global::System.Windows.Forms.Padding(2);
		this.button2.Name = "button2";
		this.button2.Size = new global::System.Drawing.Size(128, 27);
		this.button2.TabIndex = 10;
		this.button2.Text = "Manullay Install";
		this.button2.UseVisualStyleBackColor = true;
		this.button2.Click += new global::System.EventHandler(this.button2_Click);
		this.ContactSupport.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("ContactSupport.BackgroundImage");
		this.ContactSupport.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.ContactSupport.Location = new global::System.Drawing.Point(5, 135);
		this.ContactSupport.Name = "ContactSupport";
		this.ContactSupport.Size = new global::System.Drawing.Size(142, 35);
		this.ContactSupport.TabIndex = 11;
		this.ContactSupport.Text = "Contact Support";
		this.ContactSupport.UseVisualStyleBackColor = true;
		this.ContactSupport.Click += new global::System.EventHandler(this.ContactSupport_Click);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(96f, 96f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Dpi;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(521, 174);
		base.Controls.Add(this.ContactSupport);
		base.Controls.Add(this.button2);
		base.Controls.Add(this.label1);
		base.Controls.Add(this.textBox1);
		base.Controls.Add(this.button1);
		base.Controls.Add(this.btnShowDownload);
		base.Controls.Add(this.labelProgress);
		base.Controls.Add(this.downloadProgressBar);
		base.Icon = (global::System.Drawing.Icon)componentResourceManager.GetObject("$this.Icon");
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "PrereqDownloader";
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "Prerequisites Downloader";
		base.FormClosed += new global::System.Windows.Forms.FormClosedEventHandler(this.PrereqDownloader_FormClosed);
		base.Shown += new global::System.EventHandler(this.PrereqDownloader_Shown);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Button btnShowDownload;

	private global::System.Windows.Forms.Label labelProgress;

	private global::System.Windows.Forms.ProgressBar downloadProgressBar;

	private global::System.ComponentModel.BackgroundWorker backgroundWorker_0;

	private global::System.Windows.Forms.Button button1;

	private global::System.Windows.Forms.TextBox textBox1;

	private global::System.Windows.Forms.Label label1;

	private global::System.Windows.Forms.Button button2;

	private global::System.Windows.Forms.Button ContactSupport;
}
