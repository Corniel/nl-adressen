using Qowaiv;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Xml;
using System.Xml.Serialization;

namespace Nederland.Adressen.Bag;

[XmlRoot("bagStand")]
public sealed class NUM
{
	[XmlElement("standBestand")]
	public StandBestand? Bestand { get; set; }

	[Pure]
	public IEnumerable<Nummeraanduiding> Objecten()
		=> Bestand?.Standen.Select(s => s.Object?.Nummeraanduiding)
		.OfType<Nummeraanduiding>() ?? [];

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
		[XmlElement("Nummeraanduiding")]
		public Nummeraanduiding? Nummeraanduiding { get; set; }
	}

	public sealed class Nummeraanduiding
	{
		[XmlElement("huisnummer")]
		public HouseNumber Nummer { get; set; }

		[XmlElement("huisletter")]
		public string? Letter { get; set; }

		[XmlElement("huisnummertoevoeging")]
		public string? Toevoeging { get; set; }

		[XmlElement("postcode")]
		public PostalCode Postcode { get; set; }

		[XmlElement("ligtAan")]
		public ligtAan? LigtAan { get; set; }

		public override string ToString() => $"{Postcode} {Nummer}{Letter}{Toevoeging}, {LigtAan?.StraatRef}";
	}

	public sealed class ligtAan
	{
		[XmlElement("OpenbareRuimteRef")]
		public string? StraatRef { get; set; }
	}
}
