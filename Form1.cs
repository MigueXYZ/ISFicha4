using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;


namespace ProjectXML
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void buttonEx5_Click(object sender, EventArgs e)
        {
            CreateXML();
        }

        public string CreateXML()
        {
            XmlDocument doc = new XmlDocument();
            // Create the XML Declaration, and append it to XML document
            XmlDeclaration dec = doc.CreateXmlDeclaration("1.0", null, null);
            doc.AppendChild(dec);
            // Create the root element
            XmlElement root = doc.CreateElement("bookstore");
            doc.AppendChild(root);
            // Create Books
            // Note that to set the text inside the element,
            // you use .InnerText
            // You use SetAttribute to set attribute
            root.AppendChild(createBook(doc, "CHILDREN", "Harry Poter", "J K. Rowling", "2005", "29.99"));
            root.AppendChild(createBook(doc, "WEB", "Learning XML", "Erik t. Ray", "2003", "39.95"));

            doc.Save(@"sample.xml");
            //string xmlOutput = doc.OuterXml;
            return doc.OuterXml;
            //return doc.InnerXml;
        }

        public XmlElement createBook(XmlDocument doc, string cat, string t, string au, string y, string p)
        {
            XmlElement book = doc.CreateElement("book");
            book.SetAttribute("category", cat);
            XmlElement title = doc.CreateElement("title");
            title.InnerText = t;
            XmlElement author = doc.CreateElement("author");
            author.InnerText = au;
            XmlElement year = doc.CreateElement("year");
            year.InnerText = y;
            XmlElement price = doc.CreateElement("price");
            price.InnerText = p;
            book.AppendChild(title);
            book.AppendChild(author);
            book.AppendChild(year);
            book.AppendChild(price);
            return book;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Application.StartupPath;
            openFileDialog1.Filter = "xml files (*.xml)|*.xml";

            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBoxXmlFile.Text = openFileDialog1.FileName;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = Application.StartupPath;
            openFileDialog1.Filter = "Schema files (*.xsd)|*.xsd";

            if (openFileDialog1.ShowDialog() == System.Windows.Forms.DialogResult.OK)
            {
                textBoxXsdFile.Text = openFileDialog1.FileName;
            }
        }

        private void buttonEx6_Click(object sender, EventArgs e)
        {
            string xmlFilePath = textBoxXmlFile.Text;
            string xsdFilePath = textBoxXsdFile.Text;

            if(string.IsNullOrWhiteSpace(xmlFilePath) || string.IsNullOrWhiteSpace(xsdFilePath))
            {
                MessageBox.Show("Please select both XML file and XSD file.");
                return;
            }

            HandlerXML handler = new HandlerXML(xmlFilePath,xsdFilePath);

            bool isValid = handler.ValidateXML();

            if (isValid)
            {
                MessageBox.Show("XML is valid.");
            }
            else
            {
                MessageBox.Show("XML is NOT valid.\n" + handler.ValidationMessage);
            }

        }

        private void buttonEx7_Click(object sender, EventArgs e)
        {

            string xmlFilePath = textBoxXmlFile.Text;
            if (string.IsNullOrWhiteSpace(xmlFilePath))
            {
                MessageBox.Show("Please select an XML file.");
                return;
            }
            HandlerXML handler = new HandlerXML(xmlFilePath);
            List<string> titles = handler.GetTitles();
            StringBuilder sb = new StringBuilder();
            foreach (string title in titles)
            {
                listBoxBookTitles.Items.Add(title);
            }

        }
        private void buttonEx8_Click(object sender, EventArgs e)
        {
            string xmlFilePath = textBoxXmlFile.Text;
            if (string.IsNullOrWhiteSpace(xmlFilePath))
            {
                MessageBox.Show("Please select an XML file.");
                return;
            }

            if (listBoxBookTitles.SelectedItem == null)
            {
                MessageBox.Show("Please select a book title from the list.");
                return;
            }

            string title = listBoxBookTitles.SelectedItem.ToString().Trim();
            string author = textBoxNewAuthorName.Text;

            if (string.IsNullOrWhiteSpace(author))
            {
                MessageBox.Show("Please enter a new author name.");
                return;
            }

            try
            {
                HandlerXML handler = new HandlerXML(xmlFilePath);
                bool updated = handler.UpdateAuthorByTitle(title, author);

                if (updated)
                {
                    MessageBox.Show($"Author updated successfully for book: {title}, With author: {author}");
                }
                else
                {
                    MessageBox.Show("Book not found. No changes made.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while updating the author:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void indexChanged(object sender, EventArgs e)
        {
            labelSelectedTitle.Text = listBoxBookTitles.SelectedItem.ToString();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string xmlFilePath = textBoxXmlFile.Text;
            if (string.IsNullOrWhiteSpace(xmlFilePath))
            {
                MessageBox.Show("Please select an XML file.");
                return;
            }
            if (listBoxBookTitles.SelectedItem == null)
            {
                MessageBox.Show("Please select a book title from the list.");
                return;
            }
            string title = listBoxBookTitles.SelectedItem.ToString().Trim();
            string rate = numericUpDown1.Value.ToString().Trim();

            try
            {
                HandlerXML handler = new HandlerXML(xmlFilePath);
                handler.AddRateToBook(title, rate);
                MessageBox.Show($"Rate added successfully for book: {title}, With rate: {rate}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the rate:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void buttonEx10_Click(object sender, EventArgs e)
        {
            string xmlFilePath = textBoxXmlFile.Text;
            if (string.IsNullOrWhiteSpace(xmlFilePath))
            {
                MessageBox.Show("Please select an XML file.");
                return;
            }
            if (listBoxBookTitles.SelectedItem == null)
            {
                MessageBox.Show("Please select a book title from the list.");
                return;
            }
            string title = listBoxBookTitles.SelectedItem.ToString().Trim();
            string isbn = textBoxISBN.Text.Trim();
            try
            {
                HandlerXML handler = new HandlerXML(xmlFilePath);
                handler.AddAttributeISBNToBook(title, isbn);
                MessageBox.Show($"ISBN attribute added successfully for book: {title}, With ISBN: {isbn}");
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while adding the ISBN attribute:\n" + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
