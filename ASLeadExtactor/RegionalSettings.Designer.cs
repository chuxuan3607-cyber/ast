public partial class RegionalSettings : global::System.Windows.Forms.Form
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
		global::System.ComponentModel.ComponentResourceManager componentResourceManager = new global::System.ComponentModel.ComponentResourceManager(typeof(global::RegionalSettings));
		this.groupBoxRegion = new global::System.Windows.Forms.GroupBox();
		this.chkShowAdvanceQueryFilters = new global::System.Windows.Forms.CheckBox();
		this.labelSelectWarning = new global::System.Windows.Forms.Label();
		this.labelSelectState = new global::System.Windows.Forms.Label();
		this.chkOnlyTopLevelDomainWebsites = new global::System.Windows.Forms.CheckBox();
		this.checkedListBoxCities = new global::System.Windows.Forms.CheckedListBox();
		this.labelWriteArea = new global::System.Windows.Forms.Label();
		this.txtRegion = new global::System.Windows.Forms.TextBox();
		this.lblState = new global::System.Windows.Forms.Label();
		this.lblCountry = new global::System.Windows.Forms.Label();
		this.chkKeywordMustExist = new global::System.Windows.Forms.CheckBox();
		this.cmbState = new global::System.Windows.Forms.ComboBox();
		this.cmbCountry = new global::System.Windows.Forms.ComboBox();
		this.btnClose = new global::System.Windows.Forms.Button();
		this.btnApply = new global::System.Windows.Forms.Button();
		this.groupBoxRegion.SuspendLayout();
		base.SuspendLayout();
		this.groupBoxRegion.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.groupBoxRegion.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		this.groupBoxRegion.Controls.Add(this.chkShowAdvanceQueryFilters);
		this.groupBoxRegion.Controls.Add(this.labelSelectWarning);
		this.groupBoxRegion.Controls.Add(this.labelSelectState);
		this.groupBoxRegion.Controls.Add(this.chkOnlyTopLevelDomainWebsites);
		this.groupBoxRegion.Controls.Add(this.checkedListBoxCities);
		this.groupBoxRegion.Controls.Add(this.labelWriteArea);
		this.groupBoxRegion.Controls.Add(this.txtRegion);
		this.groupBoxRegion.Controls.Add(this.lblState);
		this.groupBoxRegion.Controls.Add(this.lblCountry);
		this.groupBoxRegion.Controls.Add(this.chkKeywordMustExist);
		this.groupBoxRegion.Controls.Add(this.cmbState);
		this.groupBoxRegion.Controls.Add(this.cmbCountry);
		this.groupBoxRegion.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.groupBoxRegion.ForeColor = global::System.Drawing.Color.Green;
		this.groupBoxRegion.Location = new global::System.Drawing.Point(2, 2);
		this.groupBoxRegion.Name = "groupBoxRegion";
		this.groupBoxRegion.Size = new global::System.Drawing.Size(657, 393);
		this.groupBoxRegion.TabIndex = 4;
		this.groupBoxRegion.TabStop = false;
		this.groupBoxRegion.Text = "Select the desired country, province/state, cities, and other available regional options";
		this.chkShowAdvanceQueryFilters.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.chkShowAdvanceQueryFilters.AutoSize = true;
		this.chkShowAdvanceQueryFilters.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkShowAdvanceQueryFilters.ForeColor = global::System.Drawing.Color.Gray;
		this.chkShowAdvanceQueryFilters.Location = new global::System.Drawing.Point(12, 140);
		this.chkShowAdvanceQueryFilters.Name = "chkShowAdvanceQueryFilters";
		this.chkShowAdvanceQueryFilters.Size = new global::System.Drawing.Size(191, 17);
		this.chkShowAdvanceQueryFilters.TabIndex = 28;
		this.chkShowAdvanceQueryFilters.Text = "Show Advanced Regional Settings";
		this.chkShowAdvanceQueryFilters.UseVisualStyleBackColor = true;
		this.chkShowAdvanceQueryFilters.Visible = false;
		this.labelSelectWarning.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.labelSelectWarning.ForeColor = global::System.Drawing.Color.Red;
		this.labelSelectWarning.Location = new global::System.Drawing.Point(9, 119);
		this.labelSelectWarning.Name = "labelSelectWarning";
		this.labelSelectWarning.Size = new global::System.Drawing.Size(638, 38);
		this.labelSelectWarning.TabIndex = 27;
		this.labelSelectWarning.Text = componentResourceManager.GetString("labelSelectWarning.Text");
		this.labelSelectWarning.TextAlign = global::System.Drawing.ContentAlignment.MiddleLeft;
		this.labelSelectState.AutoSize = true;
		this.labelSelectState.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.labelSelectState.ForeColor = global::System.Drawing.Color.Blue;
		this.labelSelectState.Location = new global::System.Drawing.Point(12, 164);
		this.labelSelectState.Name = "labelSelectState";
		this.labelSelectState.Size = new global::System.Drawing.Size(118, 13);
		this.labelSelectState.TabIndex = 26;
		this.labelSelectState.Text = "Select up to three cities";
		this.chkOnlyTopLevelDomainWebsites.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.chkOnlyTopLevelDomainWebsites.AutoSize = true;
		this.chkOnlyTopLevelDomainWebsites.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkOnlyTopLevelDomainWebsites.ForeColor = global::System.Drawing.Color.Blue;
		this.chkOnlyTopLevelDomainWebsites.Location = new global::System.Drawing.Point(11, 364);
		this.chkOnlyTopLevelDomainWebsites.Name = "chkOnlyTopLevelDomainWebsites";
		this.chkOnlyTopLevelDomainWebsites.Size = new global::System.Drawing.Size(392, 17);
		this.chkOnlyTopLevelDomainWebsites.TabIndex = 25;
		this.chkOnlyTopLevelDomainWebsites.Text = "Only Extract from Websites Having Country-Level Top Domains (e.g., .us, .uk)";
		this.chkOnlyTopLevelDomainWebsites.UseVisualStyleBackColor = true;
		this.checkedListBoxCities.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.checkedListBoxCities.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.checkedListBoxCities.CheckOnClick = true;
		this.checkedListBoxCities.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.checkedListBoxCities.FormattingEnabled = true;
		this.checkedListBoxCities.Location = new global::System.Drawing.Point(11, 184);
		this.checkedListBoxCities.Name = "checkedListBoxCities";
		this.checkedListBoxCities.Size = new global::System.Drawing.Size(636, 92);
		this.checkedListBoxCities.TabIndex = 23;
		this.labelWriteArea.AutoSize = true;
		this.labelWriteArea.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.labelWriteArea.ForeColor = global::System.Drawing.Color.Blue;
		this.labelWriteArea.Location = new global::System.Drawing.Point(9, 284);
		this.labelWriteArea.Name = "labelWriteArea";
		this.labelWriteArea.Size = new global::System.Drawing.Size(176, 13);
		this.labelWriteArea.TabIndex = 22;
		this.labelWriteArea.Text = "Specific Area / Town within the City";
		this.txtRegion.Anchor = global::System.Windows.Forms.AnchorStyles.Top | global::System.Windows.Forms.AnchorStyles.Left | global::System.Windows.Forms.AnchorStyles.Right;
		this.txtRegion.BorderStyle = global::System.Windows.Forms.BorderStyle.FixedSingle;
		this.txtRegion.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.txtRegion.Location = new global::System.Drawing.Point(11, 304);
		this.txtRegion.Name = "txtRegion";
		this.txtRegion.Size = new global::System.Drawing.Size(636, 20);
		this.txtRegion.TabIndex = 21;
		this.lblState.AutoSize = true;
		this.lblState.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblState.ForeColor = global::System.Drawing.Color.Blue;
		this.lblState.Location = new global::System.Drawing.Point(13, 74);
		this.lblState.Name = "lblState";
		this.lblState.Size = new global::System.Drawing.Size(106, 13);
		this.lblState.TabIndex = 20;
		this.lblState.Text = "Select state/provice:";
		this.lblCountry.AutoSize = true;
		this.lblCountry.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.lblCountry.ForeColor = global::System.Drawing.Color.Blue;
		this.lblCountry.Location = new global::System.Drawing.Point(13, 27);
		this.lblCountry.Name = "lblCountry";
		this.lblCountry.Size = new global::System.Drawing.Size(79, 13);
		this.lblCountry.TabIndex = 19;
		this.lblCountry.Text = "Select Country:";
		this.chkKeywordMustExist.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.chkKeywordMustExist.AutoSize = true;
		this.chkKeywordMustExist.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.chkKeywordMustExist.ForeColor = global::System.Drawing.Color.Blue;
		this.chkKeywordMustExist.Location = new global::System.Drawing.Point(11, 337);
		this.chkKeywordMustExist.Name = "chkKeywordMustExist";
		this.chkKeywordMustExist.Size = new global::System.Drawing.Size(404, 17);
		this.chkKeywordMustExist.TabIndex = 18;
		this.chkKeywordMustExist.Text = "Force the Search Engine to Match the Selected Regional Settings in the Search";
		this.chkKeywordMustExist.UseVisualStyleBackColor = true;
		this.cmbState.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbState.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.cmbState.FormattingEnabled = true;
		this.cmbState.Location = new global::System.Drawing.Point(11, 94);
		this.cmbState.Name = "cmbState";
		this.cmbState.Size = new global::System.Drawing.Size(640, 21);
		this.cmbState.TabIndex = 17;
		this.cmbState.SelectedIndexChanged += new global::System.EventHandler(this.cmbState_SelectedIndexChanged);
		this.cmbCountry.DropDownStyle = global::System.Windows.Forms.ComboBoxStyle.DropDownList;
		this.cmbCountry.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Regular, global::System.Drawing.GraphicsUnit.Point, 0);
		this.cmbCountry.FormattingEnabled = true;
		this.cmbCountry.Location = new global::System.Drawing.Point(11, 46);
		this.cmbCountry.Name = "cmbCountry";
		this.cmbCountry.Size = new global::System.Drawing.Size(640, 21);
		this.cmbCountry.TabIndex = 16;
		this.cmbCountry.SelectedIndexChanged += new global::System.EventHandler(this.cmbCountry_SelectedIndexChanged);
		this.btnClose.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Right;
		this.btnClose.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnClose.BackgroundImage");
		this.btnClose.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnClose.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnClose.ForeColor = global::System.Drawing.Color.Black;
		this.btnClose.Location = new global::System.Drawing.Point(507, 408);
		this.btnClose.Name = "btnClose";
		this.btnClose.Size = new global::System.Drawing.Size(148, 39);
		this.btnClose.TabIndex = 5;
		this.btnClose.Text = "Close";
		this.btnClose.UseVisualStyleBackColor = true;
		this.btnClose.Click += new global::System.EventHandler(this.btnClose_Click);
		this.btnApply.Anchor = global::System.Windows.Forms.AnchorStyles.Bottom | global::System.Windows.Forms.AnchorStyles.Left;
		this.btnApply.BackgroundImage = (global::System.Drawing.Image)componentResourceManager.GetObject("btnApply.BackgroundImage");
		this.btnApply.FlatStyle = global::System.Windows.Forms.FlatStyle.Popup;
		this.btnApply.Font = new global::System.Drawing.Font("Microsoft Sans Serif", 8.25f, global::System.Drawing.FontStyle.Bold, global::System.Drawing.GraphicsUnit.Point, 0);
		this.btnApply.ForeColor = global::System.Drawing.Color.Black;
		this.btnApply.Location = new global::System.Drawing.Point(9, 408);
		this.btnApply.Name = "btnApply";
		this.btnApply.Size = new global::System.Drawing.Size(148, 39);
		this.btnApply.TabIndex = 3;
		this.btnApply.Text = "Apply Settings";
		this.btnApply.UseVisualStyleBackColor = true;
		this.btnApply.Click += new global::System.EventHandler(this.btnApply_Click);
		base.AutoScaleDimensions = new global::System.Drawing.SizeF(6f, 13f);
		base.AutoScaleMode = global::System.Windows.Forms.AutoScaleMode.Font;
		this.BackColor = global::System.Drawing.Color.FromArgb(251, 252, 252);
		base.ClientSize = new global::System.Drawing.Size(662, 455);
		base.Controls.Add(this.btnClose);
		base.Controls.Add(this.groupBoxRegion);
		base.Controls.Add(this.btnApply);
		base.MaximizeBox = false;
		base.MinimizeBox = false;
		base.Name = "RegionalSettings";
		base.ShowIcon = false;
		base.ShowInTaskbar = false;
		base.StartPosition = global::System.Windows.Forms.FormStartPosition.CenterParent;
		this.Text = "RegionalSettings";
		base.Load += new global::System.EventHandler(this.RegionalSettings_Load);
		this.groupBoxRegion.ResumeLayout(false);
		this.groupBoxRegion.PerformLayout();
		base.ResumeLayout(false);
	}

	private global::System.ComponentModel.IContainer icontainer_0 = null;

	private global::System.Windows.Forms.Button btnClose;

	private global::System.Windows.Forms.GroupBox groupBoxRegion;

	private global::System.Windows.Forms.CheckBox chkShowAdvanceQueryFilters;

	private global::System.Windows.Forms.Label labelSelectWarning;

	private global::System.Windows.Forms.Label labelSelectState;

	private global::System.Windows.Forms.CheckBox chkOnlyTopLevelDomainWebsites;

	private global::System.Windows.Forms.CheckedListBox checkedListBoxCities;

	private global::System.Windows.Forms.Label labelWriteArea;

	private global::System.Windows.Forms.TextBox txtRegion;

	private global::System.Windows.Forms.Label lblState;

	private global::System.Windows.Forms.Label lblCountry;

	private global::System.Windows.Forms.CheckBox chkKeywordMustExist;

	private global::System.Windows.Forms.ComboBox cmbState;

	private global::System.Windows.Forms.ComboBox cmbCountry;

	private global::System.Windows.Forms.Button btnApply;
}
