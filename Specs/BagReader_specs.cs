using System.IO;
using Nederland.Adressen.Bag.IO;

namespace Specs.BagReader_specs;

public class Reads
{
	[Test]
	public void BAG_archief()
	{
		using var stream = new FileStream("../../../Data/lvbag-extract-nl.zip", FileMode.Open, FileAccess.Read);
		using var reader = new BagReader(stream);

		//var plaatsen = reader.ReadWPL().SelectMany(w => w.Plaatsen()).ToList();
		var straten = reader.ReadOPR()
			.SelectMany(w => w.OpenbareRuimtes())
			.Select(w => w.Type)
			.Distinct()
			.ToList();

		foreach(var t in straten)
			Console.WriteLine(t);

		//var adressen = reader.ReadNUM().SelectMany(w => w.Objecten()).ToList();
	}
}
