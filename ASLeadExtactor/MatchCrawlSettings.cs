using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class MatchCrawlSettings : UserControl
{
	public MatchCrawlSettings(WebLeadExtactor wb)
	{
		this.InitializeComponent();
		this.wb = wb;
	}

	private void btnMatchCrawlSettingsOK_Click(object sender, EventArgs e)
	{
		if (!string.IsNullOrEmpty(this.method_0()))
		{
			this.wb.method_130();
			base.Visible = false;
		}
		else
		{
			MessageBox.Show("Enter keywords in the text box.");
			this.txtKeywords.Focus();
		}
	}

	public string method_0()
	{
		return this.txtKeywords.Text;
	}

	public void method_1(string b)
	{
		this.txtKeywords.Text = b;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.wb.method_132();
		base.Visible = false;
	}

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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MatchCrawlSettings));
		this.label3 = new Label();
		this.txtKeywords = new TextBox();
		this.label2 = new Label();
		this.btnMatchCrawlSettingsOK = new Button();
		this.btnCancel = new Button();
		this.lblLinksWordsFilter = new Label();
		this.label4 = new Label();
		base.SuspendLayout();
		this.label3.AutoSize = true;
		this.label3.Font = new Font("Calibri", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		this.label3.ForeColor = Color.Blue;
		this.label3.Location = new Point(2, 103);
		this.label3.Name = "label3";
		this.label3.Size = new Size(198, 14);
		this.label3.TabIndex = 9;
		this.label3.Text = "Enter each word or phrase per line.";
		this.txtKeywords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.txtKeywords.BorderStyle = BorderStyle.FixedSingle;
		this.txtKeywords.Location = new Point(2, 120);
		this.txtKeywords.Multiline = true;
		this.txtKeywords.Name = "txtKeywords";
		this.txtKeywords.Size = new Size(591, 167);
		this.txtKeywords.TabIndex = 8;
		this.label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		this.label2.Font = new Font("Calibri", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		this.label2.ForeColor = Color.FromArgb(0, 64, 0);
		this.label2.Location = new Point(2, 36);
		this.label2.Name = "label2";
		this.label2.Size = new Size(592, 59);
		this.label2.TabIndex = 7;
		this.label2.Text = componentResourceManager.GetString("label2.Text");
		this.label2.TextAlign = ContentAlignment.BottomLeft;
		this.btnMatchCrawlSettingsOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		this.btnMatchCrawlSettingsOK.BackColor = Color.FromArgb(251, 255, 252);
		this.btnMatchCrawlSettingsOK.BackgroundImage = (Image)componentResourceManager.GetObject("btnMatchCrawlSettingsOK.BackgroundImage");
		this.btnMatchCrawlSettingsOK.FlatStyle = FlatStyle.Flat;
		this.btnMatchCrawlSettingsOK.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.btnMatchCrawlSettingsOK.ForeColor = Color.Teal;
		this.btnMatchCrawlSettingsOK.Location = new Point(140, 293);
		this.btnMatchCrawlSettingsOK.Name = "btnMatchCrawlSettingsOK";
		this.btnMatchCrawlSettingsOK.Size = new Size(152, 31);
		this.btnMatchCrawlSettingsOK.TabIndex = 5;
		this.btnMatchCrawlSettingsOK.Text = "Apply Settings";
		this.btnMatchCrawlSettingsOK.UseVisualStyleBackColor = false;
		this.btnMatchCrawlSettingsOK.Click += this.btnMatchCrawlSettingsOK_Click;
		this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		this.btnCancel.BackColor = Color.FromArgb(251, 255, 252);
		this.btnCancel.BackgroundImage = (Image)componentResourceManager.GetObject("btnCancel.BackgroundImage");
		this.btnCancel.FlatStyle = FlatStyle.Flat;
		this.btnCancel.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = Color.Teal;
		this.btnCancel.Location = new Point(301, 293);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new Size(152, 31);
		this.btnCancel.TabIndex = 32;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = false;
		this.btnCancel.Click += this.btnCancel_Click;
		this.lblLinksWordsFilter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.lblLinksWordsFilter.BackColor = Color.Gainsboro;
		this.lblLinksWordsFilter.BorderStyle = BorderStyle.FixedSingle;
		this.lblLinksWordsFilter.Font = new Font("Calibri", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.lblLinksWordsFilter.ForeColor = Color.Black;
		this.lblLinksWordsFilter.Location = new Point(-1, -1);
		this.lblLinksWordsFilter.Name = "lblLinksWordsFilter";
		this.lblLinksWordsFilter.Size = new Size(598, 35);
		this.lblLinksWordsFilter.TabIndex = 39;
		this.lblLinksWordsFilter.Text = "Page Links Crawl Filters";
		this.lblLinksWordsFilter.TextAlign = ContentAlignment.MiddleCenter;
		this.label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		this.label4.AutoSize = true;
		this.label4.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.label4.ForeColor = Color.SlateGray;
		this.label4.Location = new Point(222, 103);
		this.label4.Name = "label4";
		this.label4.Size = new Size(214, 14);
		this.label4.TabIndex = 40;
		this.label4.Text = "Examples: marketing, software, banks, etc";
		base.AutoScaleDimensions = new SizeF(96f, 96f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		this.BackColor = Color.FromArgb(251, 255, 253);
		base.BorderStyle = BorderStyle.FixedSingle;
		base.Controls.Add(this.label4);
		base.Controls.Add(this.lblLinksWordsFilter);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.txtKeywords);
		base.Controls.Add(this.btnMatchCrawlSettingsOK);
		base.Controls.Add(this.label2);
		base.Name = "MatchCrawlSettings";
		base.Size = new Size(596, 328);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private WebLeadExtactor wb;

	private IContainer icontainer_0 = null;

	private Button btnMatchCrawlSettingsOK;

	private Label label2;

	private TextBox txtKeywords;

	private Label label3;

	private Button btnCancel;

	private Label lblLinksWordsFilter;

	private Label label4;
}
