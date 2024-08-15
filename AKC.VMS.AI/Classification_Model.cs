using System;
using System.IO;
using System.Collections.Generic;
using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
using System.Drawing;
using AKC.VMS.Common;
using Newtonsoft.Json;
using System.Linq;
using System.Threading.Tasks;

namespace AKC.VMS.AI
{
    struct Classification_Config
    {
        public string modelPath;
        public string inputName;
        public int inputHeigh;
        public int inputWidth;
        public int channel;
        public int normalize;
        public string[] classes;
    }
    public class Classification_Model
    {
        public const float threshold = (float)0.7;

        static string model_path;
        static string input_name;
        static Size input_size;
        static int channel;
        static Normalize normalize;
        public List<string> catalog;

        // Model Value
        static InferenceSession session;
        static RunOptions runOptions;

        // Tensor Processor
        private TensorProcessor tensorProcessor;

        public bool ready;

        public Classification_Model()
        {
            try
            {
                var jsonText = File.ReadAllText(CommonData.ProgSetting.PathModelFile);
                string[] AiModelPaths = JsonConvert.DeserializeObject<string[]>(jsonText);

                string rawText = File.ReadAllText(AiModelPaths[(int)AIModels.Classification]);
                Classification_Config ClassificationConfig = JsonConvert.DeserializeObject<Classification_Config>(rawText);
                model_path = ClassificationConfig.modelPath;
                input_name = ClassificationConfig.inputName;
                input_size = new Size(ClassificationConfig.inputHeigh, ClassificationConfig.inputWidth);
                channel = ClassificationConfig.channel;
                normalize = (Normalize)ClassificationConfig.normalize;
                catalog = ClassificationConfig.classes.ToList();
                catalog.Add("Unknown Class");

                // Init Model
                session = new InferenceSession(model_path);
                runOptions = new RunOptions();
                ready = true;

                // Init Tensor Processor
                tensorProcessor = new TensorProcessor(normalize);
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
                var classes_num = catalog.Count;
                // Resize Image
                Bitmap bmpResize = new Bitmap(lr_bmp, input_size);

                DenseTensor<float> ImageTensor = tensorProcessor.ImageToTensor(bmpResize);
                bmpResize.Dispose();

                long[] dimensions = { 1, input_size.Width, input_size.Height, channel };    // and the dimensions of the input is stored here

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
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { 1, classes_num - 1 });

                var (maxValue, maxIndex) = OutputTensor.Select((x, i) => (x, i)).Max();

                if (maxValue >= threshold) 
                    return catalog[maxIndex];
                else 
                    return catalog.Last(); // Unknown Class
            }
            catch (Exception ex)
            {
                return null;
            }
        }

        public string[] prediction(List<Bitmap> img_lst)
        {
            try
            {
                string[] index_outputs = new string[img_lst.Count];

                var option = new ParallelOptions();
                //option.MaxDegreeOfParallelism = 2;
                Parallel.For(0, img_lst.Count, index =>
                {
                    var output = prediction(img_lst[index]);
                    index_outputs[index] = output;
                });

                return index_outputs;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
    }
}
