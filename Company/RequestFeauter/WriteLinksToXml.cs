/*
    namespace Company.RequestFeauter
{
    public class WriteLinksToXml
    {
        private void WriteLinksToXml(string key,object value,XmlWriter xmlWriter)
        {
            xmlWriter.WriteStartElement(key);
            if (value.GetType() == typeof(List<Links>))
            {
                foreach(var val in value as List<Links>)
                {
                    xmlWriter.WriteStartElement(nameof(Links));
                    WriteLinksToXml(nameof(val.Href), val.Href, xmlWriter);
                    WriteLinksToXml(nameof(val.Method), val.Method, xmlWriter);
                    WriteLinksToXml(nameof(val.Rel), val.Rel, xmlWriter);
                    xmlWriter.WriteEndElement();

                }
            }
            else
            {
                xmlWriter.WriteString(value.ToString());
            }
            xmlWriter.WriteEndElement();
        }
    }
}
*/