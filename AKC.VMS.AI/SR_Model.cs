using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;
using Newtonsoft.Json;
using System.Windows.Forms;
using System.Drawing.Imaging;

namespace AKC.VMS.AI
{
    struct SR_Config
    {
        public string modelPath;
        public string inputName;
        public int normalize;
        public int scale;
        public int channel;
    }
    public class SR_Model
    {
        private string model_path;
        private string input_name;
        private Normalize normalize;
        private int scale;
        private int channel;

        // Model Value
        private InferenceSession session;
        private RunOptions runOptions;

        // Tensor Processor
        private TensorProcessor tensorProcessor;

        public bool ready;

        public SR_Model()
        {
            try
            {
                var pathConfig = Path.Combine(Directory.GetCurrentDirectory(), "AIModels");
                string rawText = File.ReadAllText(Path.Combine(pathConfig, "SRConfig.json"));
                SR_Config SRConfig = JsonConvert.DeserializeObject<SR_Config>(rawText);
                model_path = Path.Combine(pathConfig, SRConfig.modelPath);
                input_name = SRConfig.inputName;
                normalize = (Normalize)SRConfig.normalize;
                scale = SRConfig.scale;
                channel = SRConfig.channel;

                // Init Model
                session = new InferenceSession(model_path);
                runOptions = new RunOptions();

                // Init Tensor Processor
                tensorProcessor = new TensorProcessor(normalize);
                ready = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "SR Model Init Fail!");
                ready = false;
            }
        }
        public Bitmap prediction(Bitmap lr_bmp)
        {
            try
            {
                int lr_height = lr_bmp.Height;
                int lr_width = lr_bmp.Width;

                var bmp_cvt = lr_bmp.ConvertPixelFormat(PixelFormat.Format24bppRgb);

                DenseTensor<float> ImageTensor = tensorProcessor.ImageToTensor(bmp_cvt);
                bmp_cvt.Dispose();

                long[] dimensions = { 1, lr_width, lr_height, channel };    // and the dimensions of the input is stored here

                // Pin tensor buffer and create a OrtValue with native tensor that makes use of
                // DenseTensor buffer directly. This avoids extra data copy within OnnxRuntime.
                // It will be unpinned on ortValue disposal
                var inputOrtValue = OrtValue.CreateTensorValueFromMemory(OrtMemoryInfo.DefaultInstance, ImageTensor.Buffer, dimensions);

                var inputs = new Dictionary<string, OrtValue>
                {
                    { input_name, inputOrtValue }
                };

                IDisposableReadOnlyCollection<OrtValue> results = session.Run(runOptions, inputs, session.OutputNames);

                // Assuming the output contains a tensor of float data, you can access it as follows
                // Returns Span<float> which points directly to native memory.

                var output = results[0].GetTensorDataAsSpan<float>().ToArray();

                Memory<float> memory = new Memory<float>(output);
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { 1, lr_height * scale, lr_width * scale, channel });

                List<Bitmap> srBmpList = tensorProcessor.TensorToImage(OutputTensor);


                return srBmpList[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "SR Model Prediction Fail!");
                return null;
            }
        }
        public List<Bitmap> prediction(List<Bitmap> lrBmpList)
        {
            try
            {
                int lr_height = lrBmpList[0].Height;
                int lr_width = lrBmpList[0].Width;

                List<Bitmap> cvtBmpList = new List<Bitmap>();
                foreach (var bmp in lrBmpList)
                {
                    cvtBmpList.Add(bmp.ConvertPixelFormat(PixelFormat.Format24bppRgb));
                }

                DenseTensor<float> ImageTensor = tensorProcessor.ImageToTensor(cvtBmpList);

                long[] dimensions = { lrBmpList.Count, lr_width, lr_height, channel };    // and the dimensions of the input is stored here

                // Pin tensor buffer and create a OrtValue with native tensor that makes use of
                // DenseTensor buffer directly. This avoids extra data copy within OnnxRuntime.
                // It will be unpinned on ortValue disposal
                var inputOrtValue = OrtValue.CreateTensorValueFromMemory(OrtMemoryInfo.DefaultInstance, ImageTensor.Buffer, dimensions);

                var inputs = new Dictionary<string, OrtValue>
                {
                    { input_name, inputOrtValue }
                };

                IDisposableReadOnlyCollection<OrtValue> results = session.Run(runOptions, inputs, session.OutputNames);

                // Assuming the output contains a tensor of float data, you can access it as follows
                // Returns Span<float> which points directly to native memory.

                var output = results[0].GetTensorDataAsSpan<float>().ToArray();

                Memory<float> memory = new Memory<float>(output);
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { lrBmpList.Count, lr_height * scale, lr_width * scale, channel });

                List<Bitmap> srBmpList = tensorProcessor.TensorToImage(OutputTensor);

                // Dispose Bitmap and free memory 
                foreach (var bmp in cvtBmpList)
                    bmp.Dispose();
                cvtBmpList.Clear();

                return srBmpList;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "SR Model Prediction Fail!");
                return null;
            }
        }
    }
}
