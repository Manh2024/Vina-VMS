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
using System.Windows.Forms;
using AKC.VMS.Common.DataBase;
using System.Data;
using static System.Windows.Forms.AxHost;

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
        public float threshold;
        public string[] classes;
    }
    public class Classification_Model
    {
        static string model_path;
        static string input_name;
        static Size input_size;
        static int channel;
        static Normalize normalize;
        public float threshold;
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
                var pathConfig = Path.Combine(Directory.GetCurrentDirectory(), "AIModels");
                string rawText = File.ReadAllText(Path.Combine(pathConfig, "ClassifyConfig.json"));

                Classification_Config ClassificationConfig = JsonConvert.DeserializeObject<Classification_Config>(rawText);
                model_path = Path.Combine(pathConfig, ClassificationConfig.modelPath);
                input_name = ClassificationConfig.inputName;
                input_size = new Size(ClassificationConfig.inputHeigh, ClassificationConfig.inputWidth);
                channel = ClassificationConfig.channel;
                normalize = (Normalize)ClassificationConfig.normalize;
                threshold = ClassificationConfig.threshold;
                catalog = ClassificationConfig.classes.ToList();
                //catalog.Add("Unknown Class");

                #region Update Defect Class to DataBase
                // Compare Catalog (Model) with Defect Class (Database)
                List<string> ListDefectClass = new List<string>();
                using (var tb = DbMethod.LoadTableMappingDefectClassCode())
                {
                    foreach (DataRow row in tb.Rows)
                    {
                        ListDefectClass.Add(row[0].NullString());
                    }
                }
                var addMapping =  catalog.Except(ListDefectClass);
                var removeMapping = ListDefectClass.Except(catalog);
                // Update to Database
                bool bResult;
                foreach (var item in addMapping)
                {
                    bResult = DbMethod.InsertMappingDefectClassCode(item, "0");
                    if (!bResult)
                    {
                        MessageBox.Show("Insert MappingDefectClassCode to database Fail!");
                        throw new ArgumentException();
                    }
                }
                foreach (var item in removeMapping)
                {
                    bResult = DbMethod.DeleteMappingDefectClassCode(item);
                    if (!bResult)
                    {
                        MessageBox.Show("Delete MappingDefectClassCode to database Fail!");
                        throw new ArgumentException();
                    }
                }

                bResult = CommonData.LoadMappingDefectClassCode();
                if (!bResult)
                {
                    MessageBox.Show("Load MappingDefectClassCode to database Fail!");
                    throw new ArgumentException();
                }
                #endregion

                // Init Model
                session = new InferenceSession(model_path);
                runOptions = new RunOptions();

                // Init Tensor Processor
                tensorProcessor = new TensorProcessor(normalize);
                ready = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "Classification Model Init Fail!");
                ready = false;
            }
        }

        public string prediction(Bitmap lr_bmp)
        {
            try
            {
                var classes_num = catalog.Count;
                // Resize Image
                Bitmap bmpResize = lr_bmp.ConvertPixelFormat(System.Drawing.Imaging.PixelFormat.Format24bppRgb, input_size);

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
                DenseTensor<float> OutputTensor = new DenseTensor<float>(memory, new[] { 1, classes_num});

                var (maxValue, maxIndex) = OutputTensor.Select((x, i) => (x, i)).Max();

                //if (maxValue >= threshold)
                //    return catalog[maxIndex];
                //else
                //    return catalog.Last(); // Unknown Class

                return catalog[maxIndex];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.StackTrace, "Classification Model Prediction Fail!");
                return null;
            }
        }

        public string[] prediction(List<Bitmap> img_lst)
        {
            if (!try_prediction()) return null;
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
                MessageBox.Show(ex.StackTrace, "Classification Model Prediction Fail!");
                return null;
            }
        }
        private bool try_prediction()
        {
            Bitmap bitmap = new Bitmap(input_size.Width, input_size.Height);
            string output = prediction(bitmap);
            if (output != null) return true;
            else return false;
        }
    }
}
