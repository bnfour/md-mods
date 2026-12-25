namespace Bnfour.MuseDashMods.SongInfo.Exceptions;

/// <summary>
/// Thrown when there's an error decompressing a block from a bundle.
/// Distinct from <see cref="BundleParseException"/> because bundle name is not
/// accessible at this level.
/// </summary>
/// <remarks>
/// Only exists to be rethrown as <see cref="BundleParseException"/> on a higher level
/// where bundle filename data is available.
/// </remarks>
public class BlockParseException : System.Exception { }
