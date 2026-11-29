namespace Bnfour.MuseDashMods.SongInfo.Exceptions;

/// <summary>
/// Exception to throw when something went wrong with the bundle parsing with all
/// the new failsafes in place. Should never be thrown in theory.
/// </summary>
/// <param name="message">Specifies what improbable thing happened.</param>
/// <param name="bundleName">Name of the bundle file that cannot be processed.</param>
public class VeryUnluckyException(string message, string bundleName) : System.Exception(message)
{
    /// <summary>
    /// Name of the file bundle that is generated that unlucky.
    /// </summary>
    public string BundleName => bundleName;
}
