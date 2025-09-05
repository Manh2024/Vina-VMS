using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing.Imaging;
using System.Drawing;

namespace AKC.VMS.AI
{
    public enum Normalize
    {
        None,           // Tensor Value: [0:255]
        Rescale_0_1,    // Tensor Value: [0:1]
        Rescale__1_1,   // Tensor Value: [-1:1]
    }
    public static class BitmapExtension
    {
        public static int GetChannelCount(this Bitmap bmp)
        {
            int channel = 0;
            switch (bmp.PixelFormat)
            {
                case PixelFormat.Format1bppIndexed:
                case PixelFormat.Format4bppIndexed:
                case PixelFormat.Format8bppIndexed:
                case PixelFormat.Format16bppGrayScale:
                    channel = 1;
                    break;
                case PixelFormat.Format16bppRgb555:
                case PixelFormat.Format16bppRgb565:
                case PixelFormat.Format24bppRgb:
                case PixelFormat.Format32bppRgb:
                case PixelFormat.Format48bppRgb:
                    channel = 3;
                    break;
                case PixelFormat.Format16bppArgb1555:
                case PixelFormat.Format32bppArgb:
                case PixelFormat.Format32bppPArgb:
                case PixelFormat.Format64bppArgb:
                case PixelFormat.Format64bppPArgb:
                    channel = 4;
                    break;
            }
            return channel;
        }
        public static Bitmap ConvertPixelFormat(this Bitmap src, PixelFormat format, Size? size = null)
        {
            Size targetSize = size ?? src.Size;

            Bitmap newBitmap = new Bitmap(targetSize.Width, targetSize.Height, format);

            using (Graphics g = Graphics.FromImage(newBitmap))
            {
                g.DrawImage(src, new Rectangle(0, 0, newBitmap.Width, newBitmap.Height));
            }

            return newBitmap;
        }
    }
    public class TensorProcessor
    {
        float rescale_val = 1;
        float offset_val = 0;
        public TensorProcessor(Normalize normalize)
        {
            switch (normalize)
            {
                case Normalize.None:
                    break;
                case Normalize.Rescale_0_1:
                    rescale_val = 255;
                    offset_val = 0;
                    break;
                case Normalize.Rescale__1_1:
                    rescale_val = (float)127.5;
                    offset_val = 1;
                    break;
            }
        }
        /// <summary>
        /// Convert Bitmap to Tensor 4D
        /// </summary>
        /// <param name="bmp"></param>
        /// <param name="is_normalize"></param>
        /// <returns></returns>
        public DenseTensor<float> ImageToTensor(Bitmap bmp)
        {
            var channel = bmp.GetChannelCount();
            DenseTensor<float> pixelTensor = new DenseTensor<float>(new[] { 1, bmp.Height, bmp.Width, channel });
            int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;

            Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
            BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, bmp.PixelFormat);
            int byteCount = Math.Abs(bmpData.Stride) * bmp.Height;
            byte[] bytes = new byte[byteCount];
            Marshal.Copy(bmpData.Scan0, bytes, 0, byteCount);
            bmp.UnlockBits(bmpData);

            for (int y = 0; y < bmp.Height; y++)
            {
                for (int x = 0; x < bmp.Width; x++)
                {
                    int offset = (y * bmpData.Stride) + x * bytesPerPixel;
                    if (channel == 3)
                    {
                        pixelTensor[0, y, x, 0] = (float)(bytes[offset + 2] / rescale_val) - offset_val; // red
                        pixelTensor[0, y, x, 1] = (float)(bytes[offset + 1] / rescale_val) - offset_val; // green
                        pixelTensor[0, y, x, 2] = (float)(bytes[offset + 0] / rescale_val) - offset_val; // blue
                    }
                    else if (channel == 1)
                    {
                        pixelTensor[0, y, x, 0] = (float)(bytes[offset] / rescale_val) - offset_val;
                    }
                }
            }

            return pixelTensor;
        }
        public DenseTensor<float> ImageToTensor(List<Bitmap> bmp_lst)
        {
            int index = 0;
            int channel = bmp_lst[0].GetChannelCount();
            DenseTensor<float> pixelTensor = new DenseTensor<float>(new[] { bmp_lst.Count, bmp_lst[0].Height, bmp_lst[0].Width, channel });
            Parallel.ForEach<Bitmap>(bmp_lst, (bmp) =>
            {
                int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
                Rectangle rect = new Rectangle(0, 0, bmp.Width, bmp.Height);
                BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadWrite, bmp.PixelFormat);
                int byteCount = Math.Abs(bmpData.Stride) * bmp.Height;
                byte[] bytes = new byte[byteCount];
                Marshal.Copy(bmpData.Scan0, bytes, 0, byteCount);
                bmp.UnlockBits(bmpData);

                for (int y = 0; y < bmp.Height; y++)
                {
                    for (int x = 0; x < bmp.Width; x++)
                    {
                        int offset = (y * bmpData.Stride) + x * bytesPerPixel;
                        if (channel == 3)
                        {
                            pixelTensor[index, y, x, 0] = (float)(bytes[offset + 2] / rescale_val) - offset_val; // red
                            pixelTensor[index, y, x, 1] = (float)(bytes[offset + 1] / rescale_val) - offset_val; // green
                            pixelTensor[index, y, x, 2] = (float)(bytes[offset + 0] / rescale_val) - offset_val; // blue
                        }
                        else if (channel == 1)
                        {
                            pixelTensor[index, y, x, 0] = (float)(bytes[offset] / rescale_val) - offset_val;
                        }
                    }
                }
                index++;
            });

            return pixelTensor;
        }

        /// <summary>
        /// Convert Tensor 4D to Bitmap
        /// </summary>
        /// <param name="pixelArray"></param>
        /// <returns></returns>
        public List<Bitmap> TensorToImage(DenseTensor<float> TensorInput)
        {
            int[] shape = TensorInput.Dimensions.ToArray(); // (N, H, W, C)

            int count = shape[0];
            int height = shape[1];
            int width = shape[2];
            int channel = shape[3];

            Bitmap[] bitmaps = new Bitmap[count];

            Parallel.For(0, count, index =>
            {
                DenseTensor<float> tmp_tensor = new DenseTensor<float>(new[] { 1, height, width, channel });

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        for (int c = 0; c < channel; c++)
                        {
                            tmp_tensor[0, y, x, c] = (TensorInput[index, y, x, c] + offset_val) * rescale_val;
                        }
                    }
                }

                var pixelTensor = clip_tensor(tmp_tensor, 0, 255);

                int stride = (width % 4 == 0) ? width : width + 4 - width % 4;
                int bytesPerPixel = channel;
                byte[] bytes = new byte[stride * height * bytesPerPixel];

                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int offset = (y * stride + x) * bytesPerPixel;
                        if (channel == 3)
                        {
                            bytes[offset + 0] = (byte)pixelTensor[0, y, x, 2]; // blue
                            bytes[offset + 1] = (byte)pixelTensor[0, y, x, 1]; // green
                            bytes[offset + 2] = (byte)pixelTensor[0, y, x, 0]; // red
                        }
                        else if (channel == 1)
                        {
                            bytes[offset] = (byte)pixelTensor[0, y, x, 0];
                        }
                    }
                }

                PixelFormat formatOutput = PixelFormat.Format24bppRgb;
                Rectangle rect = new Rectangle(0, 0, width, height);
                Bitmap bmp = new Bitmap(stride, height, formatOutput);
                BitmapData bmpData = bmp.LockBits(rect, ImageLockMode.ReadOnly, formatOutput);
                Marshal.Copy(bytes, 0, bmpData.Scan0, bytes.Length);
                bmp.UnlockBits(bmpData);

                Bitmap bmp2 = new Bitmap(width, height, PixelFormat.Format32bppPArgb);
                Graphics gfx2 = Graphics.FromImage(bmp2);
                gfx2.DrawImage(bmp, 0, 0);

                bitmaps[index] = bmp2;
            });

            return bitmaps.ToList();
        }

        /// <summary>
        /// Clip tensor 4D
        /// </summary>
        /// <param name="array"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public DenseTensor<float> clip_tensor(DenseTensor<float> TensorInput, int min, int max)
        {
            int[] shape = TensorInput.Dimensions.ToArray(); // (N, H, W, C)
            DenseTensor<float> result = new DenseTensor<float>(TensorInput.Dimensions);
            for (int i = 0; i < shape[0]; i++)
            {
                for (int y = 0; y < shape[1]; y++)
                {
                    for (int x = 0; x < shape[2]; x++)
                    {
                        for (int c = 0; c < shape[3]; c++)
                        {
                            if (TensorInput[i, y, x, c] < min)
                                result[i, y, x, c] = 0;
                            else if (TensorInput[0, y, x, c] > max)
                                result[i, y, x, c] = max;
                            else result[i, y, x, c] = TensorInput[i, y, x, c];
                        }
                    }
                }
            }
            return result;
        }
    }
}
