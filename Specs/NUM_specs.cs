using System.IO;
using Nederland.Adressen.Bag;
using Nederland.Adressen.Bag.IO;
using System.Xml.Linq;
using System.Xml.Serialization;

namespace Specs.NUM_specs;

public class Reads
{
	[Test]
	public void Opr()
	{
		using var read = new FileStream("C:\\code\\nl-bag\\9999OPR08112025\\9999OPR08112025-000005.xml", FileMode.Open, FileAccess.Read);
		
		var seralizer = new XmlSerializer(typeof(OPR));

		using var xml = new BagXmlReader(read);

		var x = (OPR)seralizer.Deserialize(xml)!;

		var ruimtes = x.OpenbareRuimtes().ToList();

		var types = ruimtes.Select(r  => r.Type).Distinct().ToList();
	}

	[Test]
	public void Num()
	{
		using var read = new FileStream("C:/code/nl-bag/9999NUM08112025/9999NUM08112025-000002.xml", FileMode.Open, FileAccess.Read);
		using var writ = new FileStream("C:/TEMP/bag.xml", FileMode.Create, FileAccess.Write);
		var bag = XDocument.Load(read);
		bag.Save(writ);

		var seralizer = new XmlSerializer(typeof(NUM));
		
		read.Position = 0;
		using var xml = new BagXmlReader(read);

		var x = (NUM)seralizer.Deserialize(xml)!;

		var adressen = x.Objecten().ToList();
	}


	[Test]
	public void Wpl()
	{
		using var read = new FileStream("C:\\code\\nl-bag\\9999WPL08112025\\9999WPL08112025-000001.xml", FileMode.Open, FileAccess.Read);

		var seralizer = new XmlSerializer(typeof(WPL));

		using var xml = new BagXmlReader(read);

		var x = (WPL)seralizer.Deserialize(xml)!;

		var ruimtes = x.Plaatsen().ToList();
	}
}
