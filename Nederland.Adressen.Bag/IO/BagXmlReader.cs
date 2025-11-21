using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace Nederland.Adressen.Bag.IO;

public sealed class BagXmlReader(Stream stream) : XmlTextReader(stream)
{
	public override string NamespaceURI => string.Empty;

	public NUM ReadNUM() => (NUM)NUM.Deserialize(this)!;

	public OPR ReadOPR() => (OPR)OPR.Deserialize(this)!;

	public WPL ReadWPL() => (WPL)WPL.Deserialize(this)!;

	private static readonly XmlSerializer NUM = new(typeof(NUM));
	private static readonly XmlSerializer OPR = new(typeof(OPR));
	private static readonly XmlSerializer WPL = new(typeof(WPL));
}
