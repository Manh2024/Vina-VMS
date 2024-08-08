using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing.Imaging;
using System.Drawing;
using System.Runtime.Remoting.Channels;

namespace AKC.VMS.AI
{
    public class Common
    {
        /// <summary>
        /// Convert Bitmap to Tensor 4D
        /// </summary>
        /// <param name="bmp"></param>
        /// <param name="is_normalize"></param>
        /// <returns></returns>
        public static DenseTensor<float> ImageToTensor(List<Bitmap> bmp_list, bool is_normalize=false)
        {
            int index = 0;
            DenseTensor<float> pixelTensor = new DenseTensor<float>(new[] { bmp_list.Count, bmp_list[0].Height, bmp_list[0].Width, 3 });

            foreach (Bitmap bmp in bmp_list)
            {
                int bytesPerPixel = System.Drawing.Image.GetPixelFormatSize(bmp.PixelFormat) / 8;
                int val = is_normalize ? 255 : 1;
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
                        pixelTensor[index, y, x, 0] = (float)bytes[offset + 2] / val; // red
                        pixelTensor[index, y, x, 1] = (float)bytes[offset + 1] / val; // green
                        pixelTensor[index, y, x, 2] = (float)bytes[offset + 0] / val; // blue
                    }
                }
                index++;
            }

            return pixelTensor;
        }

        /// <summary>
        /// Convert Tensor 4D to Bitmap
        /// </summary>
        /// <param name="pixelArray"></param>
        /// <returns></returns>
        public static List<Bitmap> TensorToImage(DenseTensor<float> TensorInput, bool is_normalize)
        {
            List<Bitmap> bmp_list = new List<Bitmap>();
            int[] shape = TensorInput.Dimensions.ToArray(); // (N, 300, 300, 3)

            int count = shape[0];
            int height = shape[1];
            int width = shape[2];

            for (int i = 0; i < count; i++)
            {
                int val = is_normalize ? 255 : 1;

                var pixelTensor = clip_tensor(multiplication_tensor(TensorInput, val), 0, 255);

                int stride = (width % 4 == 0) ? width : width + 4 - width % 4;
                int bytesPerPixel = 3;
                byte[] bytes = new byte[stride * height * bytesPerPixel];
                for (int y = 0; y < height; y++)
                {
                    for (int x = 0; x < width; x++)
                    {
                        int offset = (y * stride + x) * bytesPerPixel;
                        bytes[offset + 0] = (byte)pixelTensor[i, y, x, 2]; // blue
                        bytes[offset + 1] = (byte)pixelTensor[i, y, x, 1]; // green
                        bytes[offset + 2] = (byte)pixelTensor[i, y, x, 0]; // red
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

                bmp_list.Add(bmp2);
            }

            return bmp_list;
        }
        /// <summary>
        /// Clip tensor 4D
        /// </summary>
        /// <param name="array"></param>
        /// <param name="min"></param>
        /// <param name="max"></param>
        /// <returns></returns>
        public static DenseTensor<float> clip_tensor(DenseTensor<float> TensorInput, int min, int max)
        {
            int[] shape = TensorInput.Dimensions.ToArray(); // (N, 300, 300, 3)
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

        /// <summary>
        /// multiplication tensor with value
        /// </summary>
        /// <param name="TensorInput"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static DenseTensor<float> multiplication_tensor(DenseTensor<float> TensorInput, int value)
        {
            int[] shape = TensorInput.Dimensions.ToArray(); // (N, 300, 300, 3)
            DenseTensor<float> result = new DenseTensor<float>(TensorInput.Dimensions);
            for (int i = 0; i < shape[0]; i++)
            {
                for (int y = 0; y < shape[1]; y++)
                {
                    for (int x = 0; x < shape[2]; x++)
                    {
                        for (int c = 0; c < shape[3]; c++)
                        {
                            result[i, y, x, c] = TensorInput[i, y, x, c] * value;
                        }
                    }
                }
            }
            return result;
        }
    }
}
