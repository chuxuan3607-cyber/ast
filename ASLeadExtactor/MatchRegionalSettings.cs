using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

public class MatchRegionalSettings : UserControl
{
	public MatchRegionalSettings(WebLeadExtactor wb)
	{
		this.InitializeComponent();
		this.wb = wb;
	}

	public bool method_0()
	{
		return this.chkMatchLocation.Checked;
	}

	public bool method_1()
	{
		return this.chkMatchCity.Checked;
	}

	public bool method_2()
	{
		return this.chkMatchProvince.Checked;
	}

	public bool method_3()
	{
		return this.chkMatchCountry.Checked;
	}

	public void method_4(bool b)
	{
		this.chkMatchLocation.Checked = b;
	}

	public void method_5(bool b)
	{
		this.chkMatchCity.Checked = b;
	}

	public void method_6(bool b)
	{
		this.chkMatchProvince.Checked = b;
	}

	public void method_7(bool b)
	{
		this.chkMatchCountry.Checked = b;
	}

	private void btnMatchRegionalSettingsOK_Click(object sender, EventArgs e)
	{
		if (this.method_0() || this.method_1() || this.method_2() || this.method_3() || !string.IsNullOrEmpty(this.method_8()))
		{
			this.wb.method_129();
			base.Visible = false;
		}
		else
		{
			MessageBox.Show("Atleast one option should be checked. Please check anyone option.");
		}
	}

	public string method_8()
	{
		return this.txtKeywords.Text;
	}

	public void method_9(string b)
	{
		this.txtKeywords.Text = b;
	}

	private void btnCancel_Click(object sender, EventArgs e)
	{
		this.wb.method_131();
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
		ComponentResourceManager componentResourceManager = new ComponentResourceManager(typeof(MatchRegionalSettings));
		this.label2 = new Label();
		this.btnMatchRegionalSettingsOK = new Button();
		this.txtKeywords = new TextBox();
		this.label3 = new Label();
		this.btnCancel = new Button();
		this.lblMatchRegion = new Label();
		this.chkMatchCountry = new CheckBox();
		this.chkMatchLocation = new CheckBox();
		this.chkMatchCity = new CheckBox();
		this.chkMatchProvince = new CheckBox();
		this.lblEmailWordsFilter = new Label();
		this.label4 = new Label();
		base.SuspendLayout();
		this.label2.Anchor = AnchorStyles.Left | AnchorStyles.Right;
		this.label2.Font = new Font("Calibri", 9.75f, FontStyle.Regular, GraphicsUnit.Point, 0);
		this.label2.ForeColor = Color.FromArgb(0, 64, 0);
		this.label2.Location = new Point(3, 39);
		this.label2.Name = "label2";
		this.label2.Size = new Size(594, 59);
		this.label2.TabIndex = 7;
		this.label2.Text = componentResourceManager.GetString("label2.Text");
		this.label2.TextAlign = ContentAlignment.BottomLeft;
		this.btnMatchRegionalSettingsOK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		this.btnMatchRegionalSettingsOK.BackgroundImage = (Image)componentResourceManager.GetObject("btnMatchRegionalSettingsOK.BackgroundImage");
		this.btnMatchRegionalSettingsOK.FlatStyle = FlatStyle.Flat;
		this.btnMatchRegionalSettingsOK.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.btnMatchRegionalSettingsOK.ForeColor = Color.Teal;
		this.btnMatchRegionalSettingsOK.Location = new Point(140, 308);
		this.btnMatchRegionalSettingsOK.Name = "btnMatchRegionalSettingsOK";
		this.btnMatchRegionalSettingsOK.Size = new Size(152, 36);
		this.btnMatchRegionalSettingsOK.TabIndex = 5;
		this.btnMatchRegionalSettingsOK.Text = "Apply Settings";
		this.btnMatchRegionalSettingsOK.UseVisualStyleBackColor = true;
		this.btnMatchRegionalSettingsOK.Click += this.btnMatchRegionalSettingsOK_Click;
		this.txtKeywords.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.txtKeywords.BorderStyle = BorderStyle.FixedSingle;
		this.txtKeywords.Location = new Point(5, 124);
		this.txtKeywords.Multiline = true;
		this.txtKeywords.Name = "txtKeywords";
		this.txtKeywords.Size = new Size(586, 125);
		this.txtKeywords.TabIndex = 8;
		this.label3.AutoSize = true;
		this.label3.Font = new Font("Calibri", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		this.label3.ForeColor = Color.Blue;
		this.label3.Location = new Point(5, 106);
		this.label3.Name = "label3";
		this.label3.Size = new Size(415, 14);
		this.label3.TabIndex = 9;
		this.label3.Text = "Enter each word or phrase per line. To skip this option leave the box empty.";
		this.btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
		this.btnCancel.BackgroundImage = (Image)componentResourceManager.GetObject("btnCancel.BackgroundImage");
		this.btnCancel.FlatStyle = FlatStyle.Flat;
		this.btnCancel.Font = new Font("Microsoft Sans Serif", 8.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.btnCancel.ForeColor = Color.Teal;
		this.btnCancel.Location = new Point(301, 308);
		this.btnCancel.Name = "btnCancel";
		this.btnCancel.Size = new Size(152, 36);
		this.btnCancel.TabIndex = 32;
		this.btnCancel.Text = "Cancel";
		this.btnCancel.UseVisualStyleBackColor = true;
		this.btnCancel.Click += this.btnCancel_Click;
		this.lblMatchRegion.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.lblMatchRegion.AutoSize = true;
		this.lblMatchRegion.Font = new Font("Calibri", 9f, FontStyle.Regular, GraphicsUnit.Point, 0);
		this.lblMatchRegion.ForeColor = Color.Blue;
		this.lblMatchRegion.Location = new Point(2, 255);
		this.lblMatchRegion.Name = "lblMatchRegion";
		this.lblMatchRegion.Size = new Size(491, 14);
		this.lblMatchRegion.TabIndex = 37;
		this.lblMatchRegion.Text = "To match any location field on the crawled page please check one or more location fields:";
		this.chkMatchCountry.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.chkMatchCountry.AutoSize = true;
		this.chkMatchCountry.Checked = true;
		this.chkMatchCountry.CheckState = CheckState.Checked;
		this.chkMatchCountry.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.chkMatchCountry.ForeColor = Color.Maroon;
		this.chkMatchCountry.Location = new Point(498, 278);
		this.chkMatchCountry.Name = "chkMatchCountry";
		this.chkMatchCountry.Size = new Size(63, 18);
		this.chkMatchCountry.TabIndex = 36;
		this.chkMatchCountry.Text = "Country";
		this.chkMatchCountry.UseVisualStyleBackColor = true;
		this.chkMatchLocation.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.chkMatchLocation.AutoSize = true;
		this.chkMatchLocation.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.chkMatchLocation.ForeColor = Color.Maroon;
		this.chkMatchLocation.Location = new Point(7, 278);
		this.chkMatchLocation.Name = "chkMatchLocation";
		this.chkMatchLocation.Size = new Size(60, 18);
		this.chkMatchLocation.TabIndex = 33;
		this.chkMatchLocation.Text = "Region";
		this.chkMatchLocation.UseVisualStyleBackColor = true;
		this.chkMatchCity.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.chkMatchCity.AutoSize = true;
		this.chkMatchCity.Checked = true;
		this.chkMatchCity.CheckState = CheckState.Checked;
		this.chkMatchCity.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.chkMatchCity.ForeColor = Color.Maroon;
		this.chkMatchCity.Location = new Point(165, 278);
		this.chkMatchCity.Name = "chkMatchCity";
		this.chkMatchCity.Size = new Size(44, 18);
		this.chkMatchCity.TabIndex = 35;
		this.chkMatchCity.Text = "City";
		this.chkMatchCity.UseVisualStyleBackColor = true;
		this.chkMatchProvince.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.chkMatchProvince.AutoSize = true;
		this.chkMatchProvince.Checked = true;
		this.chkMatchProvince.CheckState = CheckState.Checked;
		this.chkMatchProvince.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.chkMatchProvince.ForeColor = Color.Maroon;
		this.chkMatchProvince.Location = new Point(302, 278);
		this.chkMatchProvince.Name = "chkMatchProvince";
		this.chkMatchProvince.Size = new Size(97, 18);
		this.chkMatchProvince.TabIndex = 34;
		this.chkMatchProvince.Text = "State/Province";
		this.chkMatchProvince.UseVisualStyleBackColor = true;
		this.lblEmailWordsFilter.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
		this.lblEmailWordsFilter.BackColor = Color.Snow;
		this.lblEmailWordsFilter.BorderStyle = BorderStyle.FixedSingle;
		this.lblEmailWordsFilter.Font = new Font("Calibri", 14.25f, FontStyle.Bold, GraphicsUnit.Point, 0);
		this.lblEmailWordsFilter.ForeColor = Color.Black;
		this.lblEmailWordsFilter.Location = new Point(-1, -1);
		this.lblEmailWordsFilter.Name = "lblEmailWordsFilter";
		this.lblEmailWordsFilter.Size = new Size(598, 35);
		this.lblEmailWordsFilter.TabIndex = 38;
		this.lblEmailWordsFilter.Text = "Email/Phone Filters";
		this.lblEmailWordsFilter.TextAlign = ContentAlignment.MiddleCenter;
		this.label4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
		this.label4.AutoSize = true;
		this.label4.Font = new Font("Calibri", 9f, FontStyle.Italic, GraphicsUnit.Point, 0);
		this.label4.ForeColor = Color.SlateGray;
		this.label4.Location = new Point(426, 107);
		this.label4.Name = "label4";
		this.label4.Size = new Size(145, 14);
		this.label4.TabIndex = 41;
		this.label4.Text = "e.g: marketing, software etc";
		base.AutoScaleDimensions = new SizeF(96f, 96f);
		base.AutoScaleMode = AutoScaleMode.Dpi;
		this.BackColor = Color.FromArgb(251, 252, 252);
		base.BorderStyle = BorderStyle.FixedSingle;
		base.Controls.Add(this.label4);
		base.Controls.Add(this.lblEmailWordsFilter);
		base.Controls.Add(this.lblMatchRegion);
		base.Controls.Add(this.chkMatchCountry);
		base.Controls.Add(this.chkMatchLocation);
		base.Controls.Add(this.chkMatchCity);
		base.Controls.Add(this.chkMatchProvince);
		base.Controls.Add(this.label3);
		base.Controls.Add(this.btnCancel);
		base.Controls.Add(this.txtKeywords);
		base.Controls.Add(this.label2);
		base.Controls.Add(this.btnMatchRegionalSettingsOK);
		base.Name = "MatchRegionalSettings";
		base.Size = new Size(596, 348);
		base.ResumeLayout(false);
		base.PerformLayout();
	}

	private WebLeadExtactor wb;

	private IContainer icontainer_0 = null;

	private Button btnMatchRegionalSettingsOK;

	private Label label2;

	private TextBox txtKeywords;

	private Label label3;

	private Button btnCancel;

	private Label lblMatchRegion;

	private CheckBox chkMatchCountry;

	private CheckBox chkMatchLocation;

	private CheckBox chkMatchCity;

	private CheckBox chkMatchProvince;

	private Label lblEmailWordsFilter;

	private Label label4;
}
