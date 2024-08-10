using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;
using AKC.VMS.Common;
using Newtonsoft.Json;

namespace AKC.VMS.AI
{
    class SR_Config
    {
        public string modelPath;
        public string inputName;
        public bool bNormalize;
        public int scale;
    }
    public class SR_Model
    {
        static string model_path;          //rcan.onnx     //esrgan.onnx
        static string input_name;          //input_1       //args_0
        static bool is_normalize;          //true          //false
        static int scale;                  //3             //4

        // Model Value
        static InferenceSession session;
        static RunOptions runOptions;

        public bool ready;

        public SR_Model()
        {
            //model_path = "\\\\akc-vina\\D\\AI\\models\\rcan_3_3_mae_aug_data.onnx";
            //input_name = "input_1";
            //is_normalize = true;
            //scale = 3;
            try
            {
                string rawText = File.ReadAllText(CommonData.ProgSetting.PathModelFile);
                SR_Config SRConfig = JsonConvert.DeserializeObject<SR_Config>(rawText);
                model_path = SRConfig.modelPath;
                input_name = SRConfig.inputName;
                is_normalize = SRConfig.bNormalize;
                scale = SRConfig.scale;

                // Init Model
                session = new InferenceSession(model_path);
                runOptions = new RunOptions();
                ready = true;
            }
            catch (Exception ex)
            {
                ready = false;
                return;
            }
            
        }
        public Bitmap prediction(Bitmap lr_bmp)
        {
            try
            {
                int lr_height = lr_bmp.Height;
                int lr_width = lr_bmp.Width;

                List<Bitmap> lrBmpList = new List<Bitmap>();
                lrBmpList.Add(lr_bmp);

                DenseTensor<float> ImageTensor = Common.ImageToTensor(lrBmpList, is_normalize);
                long[] dimensions = { 1, lr_width, lr_height, 3 };    // and the dimensions of the input is stored here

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
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { 1, lr_height * scale, lr_width * scale, 3 });

                List<Bitmap> srBmpList = Common.TensorToImage(OutputTensor, is_normalize);
                return srBmpList[0];
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        public List<Bitmap> prediction(List<Bitmap> lrBmpList)
        {
            try
            {
                int lr_height = lrBmpList[0].Height;
                int lr_width = lrBmpList[0].Width;

                DenseTensor<float> ImageTensor = Common.ImageToTensor(lrBmpList, is_normalize);
                long[] dimensions = { lrBmpList.Count, lr_width, lr_height, 3 };    // and the dimensions of the input is stored here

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
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { lrBmpList.Count, lr_height * scale, lr_width * scale, 3 });

                List<Bitmap> srBmpList = Common.TensorToImage(OutputTensor, is_normalize);
                return srBmpList;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
