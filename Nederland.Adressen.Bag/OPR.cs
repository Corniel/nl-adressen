using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Xml.Serialization;

namespace Nederland.Adressen.Bag;

[XmlRoot("bagStand")]
public sealed class OPR
{
	[XmlElement("standBestand")]
	public StandBestand? Bestand { get; set; }

	[Pure]
	public IEnumerable<OpenbareRuimte> OpenbareRuimtes()
	=> Bestand?.Standen.Select(s => s.Object?.OpenbareRuimte)
	.OfType<OpenbareRuimte>() ?? [];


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
		[XmlElement("OpenbareRuimte")]
		public OpenbareRuimte? OpenbareRuimte { get; set; }
	}

	public enum OpenbareRuimtesoort
	{
		[XmlEnum("")]
		None = 0,

		[XmlEnum("Weg")]
		Weg,

		[XmlEnum("Water")]
		Water,

		[XmlEnum("Landschappelijk gebied")]
		LandschappelijkGebied,

		[XmlEnum("Terrein")]
		Terrein,

		[XmlEnum("Kunstwerk")]
		Kunstwerk,

		[XmlEnum("Administratief gebied")]
		AdministratiefGebied,

		[XmlEnum("Spoorbaan")]
		Spoorbaan,
	}

	public sealed class OpenbareRuimte
	{
		[XmlElement("identificatie")]
		public string? Identificatie { get; set; }

		[XmlElement("naam")]
		public string? Naam { get; set; }
		
		[XmlElement("type")]
		public OpenbareRuimtesoort Type { get; set; }

		[XmlElement("ligtIn")]
		public LigtIn? LigtIn { get; set; }
	}

	public sealed class LigtIn
	{
		public string? WoonplaatsRef { get; set; }
	}
}
