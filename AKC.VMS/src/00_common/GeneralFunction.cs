using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.IO.Compression;
using System.Drawing;
using AKC.VMS.CommonData;

namespace AKC.VMS.src.common
{
    public static class GeneralFunction
    {
        /// <summary>
        /// Compresses a string and returns a deflate compressed, Base64 encoded string.
        /// </summary>
        /// <param name="uncompressedString">String to compress</param>
        public static string Compress(string uncompressedString)
        {
            byte[] compressedBytes;
            using (var uncompressedStream = new MemoryStream(Encoding.UTF8.GetBytes(uncompressedString)))
            {
                using (var compressedStream = new MemoryStream())
                {
                    // setting the leaveOpen parameter to true to ensure that compressedStream will not be closed when compressorStream is disposed
                    // this allows compressorStream to close and flush its buffers to compressedStream and guarantees that compressedStream.ToArray() can be called afterward
                    // although MSDN documentation states that ToArray() can be called on a closed MemoryStream, I don't want to rely on that very odd behavior should it ever change
                    using (var compressorStream = new DeflateStream(compressedStream, CompressionLevel.Fastest, true))
                    {
                        uncompressedStream.CopyTo(compressorStream);
                    }
                    // call compressedStream.ToArray() after the enclosing DeflateStream has closed and flushed its buffer to compressedStream
                    compressedBytes = compressedStream.ToArray();
                }
            }
            return Convert.ToBase64String(compressedBytes);
        }
        public static byte[] Compress(byte[] uncompressedbyte)
        {
            byte[] compressedBytes;
            using (var uncompressedStream = new MemoryStream(uncompressedbyte))
            {
                using (var compressedStream = new MemoryStream())
                {
                    // setting the leaveOpen parameter to true to ensure that compressedStream will not be closed when compressorStream is disposed
                    // this allows compressorStream to close and flush its buffers to compressedStream and guarantees that compressedStream.ToArray() can be called afterward
                    // although MSDN documentation states that ToArray() can be called on a closed MemoryStream, I don't want to rely on that very odd behavior should it ever change
                    using (var compressorStream = new DeflateStream(compressedStream, CompressionLevel.Fastest, true))
                    {
                        uncompressedStream.CopyTo(compressorStream);
                    }
                    // call compressedStream.ToArray() after the enclosing DeflateStream has closed and flushed its buffer to compressedStream
                    compressedBytes = compressedStream.ToArray();
                }
            }
            return compressedBytes;
        }


        /// <summary>
        /// Decompresses a deflate compressed, Base64 encoded string and returns an uncompressed string.
        /// </summary>
        /// <param name="compressedString">String to decompress.</param>
        public static string Decompress(string compressedString)
        {
            byte[] decompressedBytes;
            var compressedStream = new MemoryStream(Convert.FromBase64String(compressedString));
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return Encoding.UTF8.GetString(decompressedBytes);
        }
        public static byte[] Decompress(byte[] compressedBytes)
        {
            byte[] decompressedBytes;
            var compressedStream = new MemoryStream(compressedBytes);
            using (var decompressorStream = new DeflateStream(compressedStream, CompressionMode.Decompress))
            {
                using (var decompressedStream = new MemoryStream())
                {
                    decompressorStream.CopyTo(decompressedStream);
                    decompressedBytes = decompressedStream.ToArray();
                }
            }
            return decompressedBytes;
        }

        public static string GetUnitNumberingKey()
        {
            string strUnitNumberingKey = "";

            return strUnitNumberingKey;
        }

        public static string GetSkipDataStripID(string strStripID, int nMaxStripNum)
        {
            string strSkipDataStripID = "";
            if (ComGlobal.vmsSettingInfo.SkipDataType == "KCC_P2")
            {
                int nIndex = nMaxStripNum / 2;
                int nStripID = Convert.ToInt32(strStripID);
                int[] KCCP2 = null;
                switch (nMaxStripNum)
                {
                    case 8:
                        KCCP2 = new int[] { 5, 6, 7, 8, 4, 3, 2, 1 };
                        break;
                    case 10:
                        KCCP2 = new int[] { 6, 7, 8, 9, 10, 5, 4, 3, 2, 1 };
                        break;
                }

                int nSkipDataStripID = KCCP2[nStripID - 1];
                strSkipDataStripID = string.Format("{0:D2}", Convert.ToInt32(nSkipDataStripID));
            }
            return strSkipDataStripID;
        }
    }
}
