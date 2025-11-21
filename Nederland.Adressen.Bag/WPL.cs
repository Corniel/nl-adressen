using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Xml.Serialization;

namespace Nederland.Adressen.Bag;

[XmlRoot("bagStand")]
public sealed class WPL
{
	[XmlElement("standBestand")]
	public StandBestand? Bestand { get; set; }

	[Pure]
	public IEnumerable<Woonplaats> Plaatsen()
	=> Bestand?.Standen.Select(s => s.Object?.Woonplaats)
	.OfType<Woonplaats>() ?? [];


	public sealed class StandBestand
	{
		[XmlElement("dataset")]
		public string Dataset { get; set; } = string.Empty;

		[XmlElement("stand")]
		public Stand[] Standen { get; set; } = [];
	}

	public sealed class Stand
	{
		[XmlElement("bagObject")]
		public BagObject? Object { get; set; }
	}

	public sealed class BagObject
	{
		public Woonplaats? Woonplaats { get; set; }
	}

	public sealed class Woonplaats
	{
		[XmlElement("identificatie")]
		public string? Identificatie { get; set; }

		[XmlElement("naam")]
		public string? Naam { get; set; }

		public override string ToString() => $"{Naam}, {Identificatie}";
	}

	public sealed class LigtIn
	{
		public string? WoonplaatsRef { get; set; }
	}
}
