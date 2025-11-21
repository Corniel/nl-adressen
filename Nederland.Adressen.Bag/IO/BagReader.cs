using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;

namespace Nederland.Adressen.Bag.IO;

public sealed class BagReader(Stream stream) : IDisposable
{
	public Stream InnerStream { get; } = stream ?? Stream.Null;


	public void Read()
	{
		using var archive = new ZipArchive(InnerStream, ZipArchiveMode.Read);

		Process(archive, nameof(WPL));
	}

	private void Process(ZipArchive archive, string entryName)
	{
		foreach (var entry in archive.Entries)
		{
		}
	}

	public IEnumerable<NUM> ReadNUM()
	{
		var rootEntry = Archive.Entries.Single(e => e.Name.Contains(nameof(NUM)));
		using var archive = new ZipArchive(rootEntry.Open(), ZipArchiveMode.Read);
		
		foreach (var entry in archive.Entries)
		{
			using var reader = new BagXmlReader(entry.Open());
			yield return reader.ReadNUM();
		}
	}

	public IEnumerable<OPR> ReadOPR()
	{
		var rootEntry = Archive.Entries.Single(e => e.Name.Contains(nameof(OPR)));
		using var archive = new ZipArchive(rootEntry.Open(), ZipArchiveMode.Read);

		foreach (var entry in archive.Entries)
		{
			using var reader = new BagXmlReader(entry.Open());
			yield return reader.ReadOPR();
		}
	}

	public IEnumerable<WPL> ReadWPL()
	{
		var rootEntry = Archive.Entries.First(e => e.Name.StartsWith("9999WPL"));
		using var archive = new ZipArchive(rootEntry.Open(), ZipArchiveMode.Read);

		foreach (var entry in archive.Entries)
		{
			using var reader = new BagXmlReader(entry.Open());
			yield return reader.ReadWPL();
		}
	}

	private ZipArchive Archive => field ??= new(InnerStream, ZipArchiveMode.Read);

	/// <inheritdoc />
	public void Dispose() => Archive.Dispose();
}
