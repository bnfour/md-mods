using System.Text;

namespace Bnfour.MuseDashMods.SongInfo.Data;

internal static class Constants
{
    /// <summary>
    /// String to base the search on. Actual m_Length field's data is 20 bytes
    /// before this.
    /// </summary>
    internal static readonly byte[] Pattern = Encoding.ASCII.GetBytes("archive:/");

    internal static class ClsId
    {
        internal const int AudioClip = 83;

        internal const int MonoBehavior = 114;
    }

    internal const int NodeSize = 32;
}
