using System;
using System.Globalization;

namespace Entropy;

internal static class Utils
{
    internal static unsafe double Entropy(byte[] buf)
    {
        int* rgi = stackalloc int[0x100], pi = rgi + 0x100;
        double ent = 0.0, src = buf.Length;

        for (int i = buf.Length; --i >= 0;) rgi[buf[i]]++;
        while (--pi >= rgi)
        {
            if (*pi > 0) ent += *pi * Math.Log(*pi / src, 2.0);
        }

        return -ent / src;
    }

    internal static string StrMsg(string msg, params object[] list)
    {
        return string.Format(CultureInfo.InvariantCulture, msg, list);
    }
}
