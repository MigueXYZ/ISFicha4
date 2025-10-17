using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Schema;

namespace ProjectXML
{
    class HandlerXML
    {
        public HandlerXML(string xmlFile)
        {
            XmlFilePath = xmlFile;
        }

        public HandlerXML(string xmlFile, string xsdFile)
        {
            XmlFilePath = xmlFile;
            XsdFilePath = xsdFile;
        }

        public string XmlFilePath { get; set; }
        public string XsdFilePath { get; set; }

        private bool isValid = true;
        private string validationMessage;
        public string ValidationMessage
        {
            get { return validationMessage; }
        }

        //**********************************************
        // Ex. 7
        //**********************************************
        public List<string> GetTitles()
        {
            List<string> titles = new List<string>();
            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(XmlFilePath);
            XmlNodeList titleNodes = xmlDocument.GetElementsByTagName("title");
            foreach (XmlNode titleNode in titleNodes)
            {
                titles.Add(titleNode.InnerText);
            }
            return titles;
        }
        //**********************************************
        // Ex. 8
        //**********************************************       
        public bool UpdateAuthorByTitle(string title, string author)
        {
            if (string.IsNullOrWhiteSpace(author))
                throw new ArgumentException("Author name cannot be null or empty.", nameof(author));

            try
            {
                XmlDocument xmlDocument = new XmlDocument();
                xmlDocument.Load(XmlFilePath);

                XmlNodeList bookNodes = xmlDocument.GetElementsByTagName("book");
                MessageBox.Show("A atualizar ficheiro: " + XmlFilePath);

                foreach (XmlNode bookNode in bookNodes)
                {
                    XmlNode titleNode = bookNode.SelectSingleNode("title");

                    if (titleNode != null)
                    {
                        string titleInXml = titleNode.InnerText.Trim();
                        string titleInput = title.Trim();

                        MessageBox.Show($"Comparando:\nXML: '{titleInXml}'\nInput: '{titleInput}'");

                        if (string.Equals(titleInXml, titleInput, StringComparison.OrdinalIgnoreCase))
                        {
                            XmlNode authorNode = bookNode.SelectSingleNode("author");

                            if (authorNode != null)
                            {
                                authorNode.InnerText = author;
                                xmlDocument.Save(XmlFilePath);
                                return true;
                            }
                        }
                    }
                }

                return false; // Nenhum livro com o título especificado foi encontrado
            }
            catch (Exception ex)
            {
                // Logar ou relançar a exceção conforme necessidade
                throw new ApplicationException("Failed to update the author.", ex);
            }
        }



        //**********************************************
        // Ex. 9
        //**********************************************  
        public void AddRateToBook(string title, string rate)
        {
            if(string.IsNullOrEmpty(rate))
                throw new ArgumentException("Rate cannot be null or empty.", nameof(rate));

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(XmlFilePath);

            XmlNodeList bookNodes = xmlDocument.GetElementsByTagName("book");
            foreach (XmlNode bookNode in bookNodes)
            {
                XmlNode titleNode = bookNode.SelectSingleNode("title");
                if (titleNode != null && string.Equals(titleNode.InnerText.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    XmlElement rateElement = xmlDocument.CreateElement("rate");
                    rateElement.InnerText = rate;
                    bookNode.AppendChild(rateElement);
                    xmlDocument.Save(XmlFilePath);
                    return;
                }
            }
            ValidateXML();

        }
        //**********************************************
        // Ex. 10 Add Attribute
        //**********************************************  
        public void AddAttributeISBNToBook(string title, string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                throw new ArgumentException("ISBN cannot be null or empty.", nameof(isbn));
            if (string.IsNullOrWhiteSpace(title))
                throw new ArgumentException("Title cannot be null or empty.", nameof(title));

            // Validar formato do ISBN
            if (!IsValidISBN(isbn))
                throw new ArgumentException("Invalid ISBN format. ISBN must be 10 or 13 digits, optionally ending with 'X' for ISBN-10.", nameof(isbn));

            XmlDocument xmlDocument = new XmlDocument();
            xmlDocument.Load(XmlFilePath);

            XmlNodeList bookNodes = xmlDocument.GetElementsByTagName("book");

            // Verificar se já existe o ISBN em outro livro
            foreach (XmlNode bookNode in bookNodes)
            {
                if (bookNode is XmlElement existingBook)
                {
                    string existingISBN = existingBook.GetAttribute("ISBN");
                    if (!string.IsNullOrWhiteSpace(existingISBN) && string.Equals(existingISBN.Trim(), isbn.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        throw new InvalidOperationException($"ISBN '{isbn}' already exists in another book.");
                    }
                }
            }

            // Procurar o livro com o título indicado e adicionar o atributo
            foreach (XmlNode bookNode in bookNodes)
            {
                XmlNode titleNode = bookNode.SelectSingleNode("title");
                if (titleNode != null && string.Equals(titleNode.InnerText.Trim(), title.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    if (bookNode is XmlElement bookElement)
                    {
                        bookElement.SetAttribute("ISBN", isbn);
                        xmlDocument.Save(XmlFilePath);
                        return;
                    }
                }
            }

            throw new InvalidOperationException("Book with the specified title was not found.");
        }
        private bool IsValidISBN(string isbn)
        {
            // Remove espaços e hifens
            string cleaned = isbn.Replace("-", "").Trim();

            // ISBN-10: 9 dígitos + 1 dígito ou 'X'
            if (cleaned.Length == 10)
            {
                return System.Text.RegularExpressions.Regex.IsMatch(cleaned, @"^\d{9}[\dXx]$");
            }

            // ISBN-13: exatamente 13 dígitos
            if (cleaned.Length == 13)
            {
                return System.Text.RegularExpressions.Regex.IsMatch(cleaned, @"^\d{13}$");
            }

            return false;
        }


        #region Ex. 6 - Validate XML with XML Schema (xsd)
        public bool ValidateXML()
        {
            isValid = true;
            XmlDocument doc = new XmlDocument();
            try
            {
                doc.Load(XmlFilePath);
                ValidationEventHandler eventHandler = new ValidationEventHandler(MyValidateMethod);
                doc.Schemas.Add(null, XsdFilePath);
                doc.Validate(eventHandler);
            }
            catch (XmlException ex)
            {
                isValid = false;
                validationMessage = string.Format("ERROR: {0}", ex.ToString());
            }
            return isValid;
        }

        private void MyValidateMethod(object sender, ValidationEventArgs args)
        {
            isValid = false;
            switch (args.Severity)
            {
                case XmlSeverityType.Error:
                    validationMessage = string.Format("ERROR: {0}", args.Message);
                    break;
                case XmlSeverityType.Warning:
                    validationMessage = string.Format("WARNING: {0}", args.Message);
                    break;
                default:
                    break;
            }
        }
        #endregion


    }
}
