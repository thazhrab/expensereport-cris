using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Xml;
using System.Xml.Schema;
namespace crisapp
{
    class XInterface
    {
        private XmlDocument m_doc;
        public XInterface(string fileName)
        {
            m_doc = new XmlDocument();
            m_doc.Load(fileName);
        }
        public XmlNode getNodeHead()
        {
            XmlNode lobNode = null;
            if (m_doc != null)
            {
                lobNode = m_doc.FirstChild;
            }
            return lobNode;
        }
        public XmlNode getNode(string xpath)
        {
          
            return m_doc.SelectSingleNode(xpath);
         
        }
       
    }
}
