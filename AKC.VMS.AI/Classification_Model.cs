using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;
using AKC.VMS.Common;
using Newtonsoft.Json;
using System.Linq;

namespace AKC.VMS.AI
{
    class Classification_Config
    {
        public string modelPath;
        public string inputName;
        public int inputHeigh;
        public int inputWidth;
        public string[] classes;
    }
    public class Classification_Model
    {
        static string model_path;
        static string input_name;
        static Size input_size;
        static string[] catalog;

        // Model Value
        static InferenceSession session;
        static RunOptions runOptions;

        public bool ready;

        public Classification_Model()
        {
            try
            {
                string rawText = File.ReadAllText(CommonData.ProgSetting.PathTraining);
                Classification_Config ClassificationConfig = JsonConvert.DeserializeObject<Classification_Config>(rawText);
                model_path = ClassificationConfig.modelPath;
                input_name = ClassificationConfig.inputName;
                input_size = new Size(ClassificationConfig.inputHeigh, ClassificationConfig.inputWidth);
                catalog = ClassificationConfig.classes;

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
        public string prediction(Bitmap lr_bmp)
        {
            try
            {
                // Resize Image
                Bitmap bmp = new Bitmap(lr_bmp, input_size);
                List<Bitmap> bmp_lst = new List<Bitmap>();
                bmp_lst.Add(bmp);

                DenseTensor<float> ImageTensor = Common.ImageToTensor(bmp_lst, true);
                long[] dimensions = { bmp_lst.Count, input_size.Width, input_size.Height, 3 };    // and the dimensions of the input is stored here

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
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { bmp_lst.Count, 6 });

                var (maxValue, maxIndex) = OutputTensor.Select((x, i) => (x, i)).Max();

                return catalog[maxIndex];
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
