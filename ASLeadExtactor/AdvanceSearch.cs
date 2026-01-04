using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Windows.Forms;
using ASLeadExtactor.Properties;

public partial class AdvanceSearch : Form
{
	public AdvanceSearch()
	{
		this.InitializeComponent();
		try
		{
			this.cmbPuncSym.Items.Add("No symbol or punctuation");
			this.cmbPuncSym.Items.Add("+");
			this.cmbPuncSym.Items.Add("@");
			this.cmbPuncSym.Items.Add("#");
			this.cmbPuncSym.Items.Add("-");
			this.cmbPuncSym.Items.Add("\"");
			this.cmbPuncSym.SelectedIndex = 0;
			this.cmbSOperators.Items.Add("No Search Operator");
			this.cmbSOperators.Items.Add("allinanchor:");
			this.cmbSOperators.Items.Add("allintext:");
			this.cmbSOperators.Items.Add("allintitle:");
			this.cmbSOperators.Items.Add("allinurl:");
			this.cmbSOperators.Items.Add("cache:");
			this.cmbSOperators.Items.Add("inanchor:");
			this.cmbSOperators.Items.Add("intext:");
			this.cmbSOperators.Items.Add("intitle:");
			this.cmbSOperators.Items.Add("inurl:");
			this.cmbSOperators.Items.Add("link:");
			this.cmbSOperators.Items.Add("related:");
			this.cmbSOperators.Items.Add("site:");
			this.cmbSOperators.SelectedIndex = 2;
			ColumnHeader columnHeader = new ColumnHeader
			{
				Text = "Keywords List [copy: Ctrl+C]",
				Width = 50
			};
			this.listBoxKeywords.Columns.AddRange(new ColumnHeader[] { columnHeader });
			this.listBoxKeywords.View = View.Details;
			this.listBoxKeywords.GridLines = true;
			this.listBoxKeywords.FullRowSelect = true;
			try
			{
				string text = WebLeadExtactor.smethod_22("FontsForm", "FontName", "", 200, WebLeadExtactor.smethod_19("settings.ini"));
				if (text != "")
				{
					string text2 = WebLeadExtactor.smethod_22("FontsForm", "FontSize", "8", 100, WebLeadExtactor.smethod_19("settings.ini"));
					WebLeadExtactor.smethod_24(base.Controls, text, float.Parse(text2, CultureInfo.InvariantCulture.NumberFormat));
				}
			}
			catch
			{
			}
		}
		catch
		{
		}
	}

	private void button1_Click(object sender, EventArgs e)
	{
		try
		{
			Process.Start("https://support.google.com/websearch/answer/2466433?hl=en");
		}
		catch (Exception ex)
		{
			MessageBox.Show("Error:" + ex.Message);
		}
		try
		{
			Process.Start("http://www.googleguide.com/advanced_operators_reference.html");
		}
		catch (Exception ex2)
		{
			MessageBox.Show("Error:" + ex2.Message);
		}
	}

	private void cmbPuncSym_SelectedIndexChanged(object sender, EventArgs e)
	{
		if (this.cmbSOperators.SelectedItem != null)
		{
			Control control = this.lblKeywordExample;
			object selectedItem = this.cmbSOperators.SelectedItem;
			control.Text = ((selectedItem == null) ? null : selectedItem.ToString()) + "UK Banks";
		}
		if (this.cmbPuncSym.SelectedItem != null)
		{
			string text = this.cmbPuncSym.SelectedItem.ToString();
			string text2 = text;
			if (text2 == "+")
			{
				this.lblSymbolMeaning.Text = "+ :- Search for Google+ pages or blood types" + Environment.NewLine + "Examples: +Chrome or  AB+";
			}
			else if (text2 == "@")
			{
				this.lblSymbolMeaning.Text = "@ :- Find social tags" + Environment.NewLine + "Example: @agoogler";
			}
			else if (text2 == "#")
			{
				this.lblSymbolMeaning.Text = "# :- Find popular hashtags for trending topics" + Environment.NewLine + "Example: #throwbackthursday";
			}
			else if (text2 == "-")
			{
				this.lblSymbolMeaning.Text = "- :- When you use a dash before a word or site, it excludes sites with that info from your results. This is useful for words with multiple meanings, like Jaguar the car brand and jaguar the animal." + Environment.NewLine + "Examples: jaguar speed -car or pandas -site:wikipedia.org";
			}
			else if (text2 == "\"")
			{
				this.lblSymbolMeaning.Text = "\" :- When you put a word or phrase in quotes, the results will only include pages with the same words in the same order as the ones inside the quotes. Only use this if you're looking for an exact word or phrase, otherwise you'll exclude many helpful results by mistake." + Environment.NewLine + "Example: \"imagine all the people\"";
			}
			else if (text2 == "No symbol or punctuation")
			{
				this.lblSymbolMeaning.Text = "No symbol or punctuation :- No symbol or punctuation will be used in the keyword.";
			}
		}
		if (this.cmbSOperators.SelectedItem != null)
		{
			string text3 = this.cmbSOperators.SelectedItem.ToString();
			string text4 = text3;
			uint num = <PrivateImplementationDetails>.ComputeStringHash(text4);
			if (num > 1148967949U)
			{
				if (num > 2420951603U)
				{
					if (num != 2574702082U)
					{
						if (num != 3268308674U)
						{
							if (num == 4005191836U)
							{
								if (text4 == "site:")
								{
									this.lblOperatorMeaning.Text = "site: If you include site: in your query, Google will restrict your search results to the site or domain you specify. For example, [ admissions site:www.lse.ac.uk ] will show admissions information from London School of EconomicsἚ site and [ peace site:gov ] will find pages about peace within the .gov domain. You can specify a domain with or without a period, e.g., either as .gov or gov.";
								}
							}
						}
						else if (text4 == "allintext:")
						{
							this.lblOperatorMeaning.Text = "allintext: If you start your query with allintext:, Google restricts results to those containing all the query terms you specify in the text of the page. For example, [ allintext: travel packing list ] will return only pages in which the words Ἕtravel,\u1f1e Ἕpacking,\u1f1e and Ἕlist\u1f1e appear in the text of the page. This functionality can also be obtained through the Advanced Web Search page, under Occurrences.";
						}
					}
					else if (text4 == "allinurl:")
					{
						this.lblOperatorMeaning.Text = "allinurl: If you start your query with allinurl:, Google restricts results to those containing all the query terms you specify in the URL. For example, [ allinurl: google faq ] will return only documents that contain the words Ἕgoogle\u1f1e and Ἕfaq\u1f1e in the URL, such as Ἕwww.google.com/help/faq.html\u1f1e. This functionality can also be obtained through the Advanced Web Search page, under Occurrences.";
					}
				}
				else if (num != 1826841544U)
				{
					if (num != 2404506735U)
					{
						if (num == 2420951603U)
						{
							if (text4 == "allintitle:")
							{
								this.lblOperatorMeaning.Text = "allintitle: If you start your query with allintitle:, Google restricts results to those containing all the query terms you specify in the title. For example, [ allintitle: detect plagiarism ] will return only documents that contain the words Ἕdetect\u1f1e and Ἕplagiarism\u1f1e in the title. This functionality can also be obtained through the Advanced Web Search page, under Occurrences." + Environment.NewLine + "The title of a webpage is usually displayed at the top of the browser window and in the first line of GoogleἚs search results for a page. The author of a website specifies the title of a page with the HTML TITLE element. ThereἚs only one title in a webpage.";
							}
						}
					}
					else if (text4 == "inanchor:")
					{
						this.lblOperatorMeaning.Text = "inanchor: If you include inanchor: in your query, Google will restrict the results to pages containing the query terms you specify in the anchor text or links to the page. For example, [ restaurants inanchor:gourmet ] will return pages in which the anchor text on links to the pages contain the word Ἕgourmet\u1f1e and the page contains the word Ἕrestaurants.\u1f1e";
					}
				}
				else if (text4 == "allinanchor:")
				{
					this.lblOperatorMeaning.Text = "allinanchor: If you start your query with allinanchor:, Google restricts results to pages containing all query terms you specify in the anchor text on links to the page. For example, [ allinanchor: best museums sydney ] will return only pages in which the anchor text on links to the pages contain the words Ἕbest,\u1f1e Ἕmuseums,\u1f1e and Ἕsydney.\u1f1e" + Environment.NewLine + "Anchor text is the text on a page that is linked to another web page or a different place on the current page. When you click on anchor text, you will be taken to the page or place on the page to which it is linked.";
				}
			}
			else if (num > 493230789U)
			{
				if (num != 583726249U)
				{
					if (num != 1013456166U)
					{
						if (num == 1148967949U)
						{
							if (text4 == "cache:")
							{
								this.lblOperatorMeaning.Text = "cache: The query cache:url will display GoogleἚs cached version of a web page, instead of the current version of the page. For example, [ cache:www.eff.org ] will show GoogleἚs cached version of the Electronic Frontier Foundation home page.";
							}
						}
					}
					else if (text4 == "intitle:")
					{
						this.lblOperatorMeaning.Text = "intitle: The query intitle:term restricts results to documents containing term in the title. For instance, [ flu shot intitle:help ] will return documents that mention the word Ἕhelp\u1f1e in their titles, and mention the words Ἕflu\u1f1e and Ἕshot\u1f1e anywhere in the document (title or not).";
					}
				}
				else if (text4 == "link:")
				{
					this.lblOperatorMeaning.Text = "link: The query link:URL shows pages that point to that URL. For example, to find pages that point to Google GuideἚs home page, enter:" + Environment.NewLine + Environment.NewLine + "[ link:www.googleguide.com ]";
				}
			}
			else if (num != 187961638U)
			{
				if (num != 310940591U)
				{
					if (num == 493230789U)
					{
						if (text4 == "intext:")
						{
							this.lblOperatorMeaning.Text = "intext: The query intext:term restricts results to documents containing term in the text. For instance, [ Hamish Reid intext:pandemonia ] will return documents that mention the word Ἕpandemonia\u1f1e in the text, and mention the names ἝHamish\u1f1e and ἝReid\u1f1e anywhere in the document (text or not).";
						}
					}
				}
				else if (text4 == "inurl:")
				{
					this.lblOperatorMeaning.Text = "inurl: If you include inurl: in your query, Google will restrict the results to documents containing that word in the URL. For instance, [ inurl:print site:www.googleguide.com ] searches for pages on Google Guide in which the URL contains the word Ἕprint.\u1f1e It finds pdf files that are in the directory or folder named Ἕprint\u1f1e on the Google Guide website. The query [ inurl:healthy eating ] will return documents that mention the words Ἕhealthy\u1f1e in their URL, and mention the word Ἕeating\u1f1e anywhere in the document.";
				}
			}
			else if (text4 == "related:")
			{
				this.lblOperatorMeaning.Text = "related: The query related:URL will list web pages that are similar to the web page you specify. For instance, [ related:www.consumerreports.org ] will list web pages that are similar to the Consumer Reports home page.";
			}
		}
	}

	private void button2_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.OK;
		base.Close();
	}

	private void button3_Click(object sender, EventArgs e)
	{
		base.DialogResult = DialogResult.Cancel;
		base.Close();
	}

	private void AdvanceSearch_Resize(object sender, EventArgs e)
	{
		this.listBoxKeywords.Columns[0].Width = this.listBoxKeywords.Width - 20;
	}

	private void AdvanceSearch_Load(object sender, EventArgs e)
	{
		this.listBoxKeywords.Columns[0].Width = this.listBoxKeywords.Width - 20;
	}

	private void btnAddKeyword_Click(object sender, EventArgs e)
	{
		string text = this.txtKeyWordBox.Text.Trim();
		if (text.Length > 0)
		{
			string[] array = text.Split(new char[] { '\n' });
			foreach (string text2 in array)
			{
				string text3 = "";
				string text4 = this.cmbPuncSym.SelectedItem.ToString();
				string text5 = text4;
				if (text5 == "+")
				{
					text3 = text2 + "+";
				}
				else if (text5 == "@")
				{
					text3 = "@" + text2;
				}
				else if (text5 == "#")
				{
					text3 = "#" + text2;
				}
				else if (text5 == "-")
				{
					text3 = "-" + text2;
				}
				else if (text5 == "\"")
				{
					text3 = "\"" + text2 + "\"";
				}
				else if (text5 == "No symbol or punctuation")
				{
					text3 = text2;
				}
				if ((string)this.cmbSOperators.SelectedItem != "No Search Operator")
				{
					object selectedItem = this.cmbSOperators.SelectedItem;
					text3 = ((selectedItem == null) ? null : selectedItem.ToString()) + text3;
				}
				ListViewItem listViewItem = this.listBoxKeywords.FindItemWithText(text3);
				if (listViewItem != null && this.listBoxKeywords.Items.Contains(listViewItem))
				{
					MessageBox.Show("Item already exists in keywords list.");
				}
				else
				{
					this.listBoxKeywords.Items.Add(new ListViewItem(text3));
				}
			}
			this.txtKeyWordBox.Text = "";
		}
	}

	private void btnRemove_Click(object sender, EventArgs e)
	{
		for (int i = this.listBoxKeywords.SelectedItems.Count - 1; i >= 0; i--)
		{
			ListViewItem listViewItem = this.listBoxKeywords.SelectedItems[i];
			string text = listViewItem.SubItems[0].Text;
			IEnumerable<object> enumerable = this.cmbSOperators.Items.Cast<object>();
			string text2 = text;
			Func<string, object, string> func;
			if ((func = AdvanceSearch.Class63.func_0) == null)
			{
				func = (AdvanceSearch.Class63.func_0 = new Func<string, object, string>(AdvanceSearch.Class63.class63_0.method_0));
			}
			text = enumerable.Aggregate(text2, func);
			IEnumerable<object> enumerable2 = this.cmbPuncSym.Items.Cast<object>();
			string text3 = text;
			Func<string, object, string> func2;
			if ((func2 = AdvanceSearch.Class63.func_1) == null)
			{
				func2 = (AdvanceSearch.Class63.func_1 = new Func<string, object, string>(AdvanceSearch.Class63.class63_0.method_1));
			}
			text = enumerable2.Aggregate(text3, func2);
			if (!(this.txtKeyWordBox.Text.Trim() != ""))
			{
				RichTextBox richTextBox = this.txtKeyWordBox;
				richTextBox.Text += text;
			}
			else
			{
				RichTextBox richTextBox2 = this.txtKeyWordBox;
				richTextBox2.Text = richTextBox2.Text + Environment.NewLine + text;
			}
			this.listBoxKeywords.Items.Remove(listViewItem);
		}
	}

	public string method_0()
	{
		string text = "";
		foreach (object obj in this.listBoxKeywords.Items)
		{
			if (!(text == ""))
			{
				text = text + "\n" + ((ListViewItem)obj).SubItems[0].Text;
			}
			else
			{
				text = ((ListViewItem)obj).SubItems[0].Text;
			}
		}
		return text;
	}

	private void listBoxKeywords_KeyDown(object sender, KeyEventArgs e)
	{
		if (e.Control && e.KeyCode == Keys.C)
		{
			ListView.SelectedListViewItemCollection selectedItems = ((ListView)sender).SelectedItems;
			IEnumerable<ListViewItem> enumerable = selectedItems.Cast<ListViewItem>();
			string text = "";
			Func<string, ListViewItem, string> func;
			if ((func = AdvanceSearch.Class63.func_2) == null)
			{
				func = (AdvanceSearch.Class63.func_2 = new Func<string, ListViewItem, string>(AdvanceSearch.Class63.class63_0.method_2));
			}
			string text2 = enumerable.Aggregate(text, func);
			Clipboard.SetText(text2);
		}
	}

	private void btnDelSelected_Click(object sender, EventArgs e)
	{
		for (int i = this.listBoxKeywords.SelectedItems.Count - 1; i >= 0; i--)
		{
			ListViewItem listViewItem = this.listBoxKeywords.SelectedItems[i];
			this.listBoxKeywords.Items.Remove(listViewItem);
		}
	}

	[CompilerGenerated]
	[Serializable]
	private sealed class Class63
	{
		internal string method_0(string current, object soper)
		{
			return current.Replace(soper.ToString(), "");
		}

		internal string method_1(string current, object symb)
		{
			return current.Replace(symb.ToString(), "");
		}

		internal string method_2(string current, ListViewItem item)
		{
			return current + item.SubItems[0].Text;
		}

		public static readonly AdvanceSearch.Class63 class63_0 = new AdvanceSearch.Class63();

		public static Func<string, object, string> func_0;

		public static Func<string, object, string> func_1;

		public static Func<string, ListViewItem, string> func_2;
	}
}
