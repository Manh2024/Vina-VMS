using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Text;

using AKC.VMS.CommonData;
using AKC.CommonTools;

using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using AKC.VMS.CommonData.Info;
using AKC.VMS.common;
using System.Web.UI.WebControls;
using System.Windows.Controls;
using static AKC.VMS.CommonData.ComGlobal;
//using System.Windows.Media;

namespace AKC.VMS.DrillData
{
    public class ComDrillDataUtill
    {
        public Dictionary<string, Mat> imgStripDrawMap = new Dictionary<string, Mat>();

        Rectangle rectangle = new Rectangle();

        private const int sizeCircle = 510000;

        public int stripX = 0;
        public int stripY = 0;
        public int unitX = 0;
        public int unitY = 0;

        private Dictionary<string, Rect> defectIdxMap;
        private Dictionary<string, Color> defectIdxColorMap;
        public Dictionary<string, ComGlobal.DefectType> defectStateMap = new Dictionary<string, ComGlobal.DefectType>();//0: OK 1: Defect 2: SkipData 3: Mirror 4: ManualKill

        public ComDrillDataUtill()
        {
            rectangle.Size = new System.Drawing.Size(28, 28);
        }

        public InspectResultGroup readInspectDrillDataCsv(WorkInfoDtl param)
        {
            InspectResultGroup result = new InspectResultGroup();

            if (string.IsNullOrEmpty(param.HDate))
            {
                MessageBox.Show("DrillData를 불러오기 위한 검사 일자가 존재하지 않습니다.");
                return null;
            }

            if (string.IsNullOrEmpty(param.HTime))
            {
                MessageBox.Show("DrillData를 불러오기 위한 검사 시간이 존재하지 않습니다.");
                return null;
            }
            try
            {
                //string path = ComFormUtill.createInspectCsvPath(ComGlobal.vmsSettingInfo.pathDrillData, param);
                string path = ComFormUtill.createDrillDataCsvPath(ComGlobal.vmsSettingInfo.pathDrillData, param);

                List<HoleImageHistory> holeImageHistoryList = new List<HoleImageHistory>();

                Task TaskReadDrillData = new Task(() =>
                {
                    holeImageHistoryList = readDrillData(path + ".csv");
                });

                TaskReadDrillData.Start();
                Task.WaitAll(TaskReadDrillData);
                //List<HoleImageHistory[]> holeImageHistoryArrayList = new List<HoleImageHistory[]>();

                //Task[] tasks = new Task[3];

                //for (int i = 1; i < 4; i++)
                //{
                //    string OlddrillDataPath = path + "_" + i + ".csv";
                //    string NewdrillDataPath = path + "_" + i + ".insp";
                //    if (File.Exists(OlddrillDataPath))
                //    {
                //        tasks[i - 1] = new Task(() => {

                //            holeImageHistoryArrayList.Add(readIPUInspectCsv(OlddrillDataPath));
                //        });

                //        tasks[i - 1].Start();                        
                //    }
                //    else if(File.Exists(NewdrillDataPath))
                //    {
                //        tasks[i - 1] = new Task(() => {

                //            holeImageHistoryArrayList.Add(readIPUInspectInsp(NewdrillDataPath));
                //        });

                //        tasks[i - 1].Start();
                //    }
                //    else
                //    {
                //        MessageBox.Show(OlddrillDataPath + " 경로에 해당 작업의 검사결과 파일이 존재하지 않습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //        return null;
                //    }
                //}

                //Task.WaitAll(tasks);

                //for (int i = 0; i < holeImageHistoryArrayList.Count; i++)
                //{
                //    if (holeImageHistoryArrayList[i] == null && holeImageHistoryArrayList[i].Count() == 0)
                //    {
                //        MessageBox.Show("IPU 검사 결과 CSV중 HOLE ROW가 존재하지 않는 파일이 있습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                //        return null;
                //    }

                //    holeImageHistoryList.AddRange(holeImageHistoryArrayList[i].ToList());
                //}

                if (createInspectResultGroup(result, holeImageHistoryList) == null)
                {
                    MessageBox.Show("IPU 검사 결과 CSV 데이터 변환중 문제가 발생했습니다.", "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return null;
                }

            }
            catch (Exception ex)
            {
                string msg = "검사결과 Hole Data Load 중 문제가 발생했습니다.";
                MessageBox.Show(msg, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return result;
        }

        public HoleImageHistory[] readIPUInspectCsv(string filePath)
        {
            HoleImageHistory[] result = new HoleImageHistory[0];
            try
            {
                string[] fileContentsArray = File.ReadAllLines(filePath);
                List<HoleImageHistory> TmpListholeImageHistory = new List<HoleImageHistory>();
                //HoleImageHistory[] holeImageHistoryArray = new HoleImageHistory[fileContentsArray.Count() - 1];

                for (int j = 1; j < fileContentsArray.Count(); j++)
                {
                    var token = fileContentsArray[j].Split(new char[] { ',' }, StringSplitOptions.None);
                    if (token.Length < 25)
                    {
                        string msg = "해당 작업의 검사결과 파일 포맷이 맞지 않습니다.\nSW 배포이전(2022-11-17) 검사한 작업이 아니라면 관리자에게 문의해주세요";
                        MessageBox.Show(msg, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

                    HoleImageHistory rowData = new HoleImageHistory();

                    rowData.holeID = int.Parse(token[0]);
                    rowData.PosX = int.Parse(token[4]);
                    rowData.PosY = int.Parse(token[5]);
                    rowData.StripArray_X = int.Parse(token[21]);
                    rowData.StripArray_Y = int.Parse(token[22]);
                    rowData.UnitArray_X = int.Parse(token[23]);
                    rowData.UnitArray_Y = int.Parse(token[24]);
                    rowData.bottomSize = token[14];
                    //holeImageHistoryArray[j - 1] = rowData;
                    TmpListholeImageHistory.Add(rowData);
                }

                result = TmpListholeImageHistory.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public HoleImageHistory[] readIPUInspectInsp(string filePath)
        {
            HoleImageHistory[] result = new HoleImageHistory[0];
            try
            {
                StringBuilder strCompressData = new StringBuilder();
                StringBuilder strDeCompressData = new StringBuilder();
                strCompressData.Append(File.ReadAllText(filePath));
                strDeCompressData.Append(src.common.GeneralFunction.Decompress(strCompressData.ToString()));

                string[] fileContentsArray = strDeCompressData.ToString().Split('\n');//File.ReadAllLines(filePath);

                List<HoleImageHistory> TmpListholeImageHistory = new List<HoleImageHistory>();
                //HoleImageHistory[] holeImageHistoryArray = new HoleImageHistory[fileContentsArray.Count() - 1];

                for (int j = 1; j < fileContentsArray.Count(); j++)
                {
                    fileContentsArray[j] = fileContentsArray[j].Trim();
                    if (fileContentsArray[j] != String.Empty)
                    {
                        var token = fileContentsArray[j].Split(new char[] { ',' }, StringSplitOptions.None);
                        if (token.Length < 25)
                        {
                            string msg = "해당 작업의 검사결과 파일 포맷이 맞지 않습니다.\nSW 배포이전(2022-11-17) 검사한 작업이 아니라면 관리자에게 문의해주세요";
                            MessageBox.Show(msg, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return null;
                        }

                        HoleImageHistory rowData = new HoleImageHistory();

                        rowData.holeID = int.Parse(token[0]);
                        rowData.PosX = int.Parse(token[4]);
                        rowData.PosY = int.Parse(token[5]);
                        rowData.StripArray_X = int.Parse(token[21]);
                        rowData.StripArray_Y = int.Parse(token[22]);
                        rowData.UnitArray_X = int.Parse(token[23]);
                        rowData.UnitArray_Y = int.Parse(token[24]);
                        rowData.bottomSize = token[14];
                        //holeImageHistoryArray[j - 1] = rowData;
                        TmpListholeImageHistory.Add(rowData);
                    }
                }

                result = TmpListholeImageHistory.ToArray();
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public List<HoleImageHistory> readDrillData(string filePath)
        {
            List<HoleImageHistory> result = new List<HoleImageHistory>();
            try
            {
                string[] fileContentsArray = File.ReadAllLines(filePath);

                for (int j = 1; j < fileContentsArray.Count(); j++)
                {
                    var token = fileContentsArray[j].Split(new char[] { ',' }, StringSplitOptions.None);
                    if (token.Length < 9)
                    {
                        string msg = "해당 작업의 검사결과 파일 포맷이 맞지 않습니다.\nSW 배포이전(2022-11-17) 검사한 작업이 아니라면 관리자에게 문의해주세요";
                        MessageBox.Show(msg, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return null;
                    }

                    HoleImageHistory rowData = new HoleImageHistory();

                    if(token[2] != "0" && token[4] != "0" && token[5] != "0")
                    {
                        rowData.holeID = int.Parse(token[0]);
                        rowData.PosX = int.Parse(token[6]);
                        rowData.PosY = int.Parse(token[7]);
                        rowData.StripArray_X = int.Parse(token[2]);
                        rowData.StripArray_Y = int.Parse(token[3]);
                        rowData.UnitArray_X = int.Parse(token[4]);
                        rowData.UnitArray_Y = int.Parse(token[5]);
                        rowData.bottomSize = token[8];
                        //holeImageHistoryArray[j - 1] = rowData;
                        result.Add(rowData);

                        if (stripX < rowData.StripArray_X)
                            stripX = rowData.StripArray_X;
                        if (stripY < rowData.StripArray_Y)
                            stripY = rowData.StripArray_Y;
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public InspectResultGroup createInspectResultGroup(InspectResultGroup result, List<HoleImageHistory> rowDataList)
        {
            try
            {
                if(rowDataList == null)
                {
                    return null;
                }

                if (result == null)
                {
                    result = new InspectResultGroup();
                }

                result.InspectResultList = rowDataList;

                result = setInspectResultGroupPositionData(result, rowDataList);

                var rowDataStripGroup = rowDataList.GroupBy(t => ComFormUtill.createStripNumberingKey(t.StripArray_X, t.StripArray_Y));

                foreach (var rowDataStrip in rowDataStripGroup)
                {
                    if (!result.NumbringChild.ContainsKey(rowDataStrip.Key))
                    {
                        result.NumbringChild.Add(rowDataStrip.Key, new InspectResultGroup());
                    }

                    InspectResultGroup stripGroup = result.NumbringChild[rowDataStrip.Key];

                    stripGroup.InspectResultList = rowDataStrip.ToList();

                    stripGroup = setInspectResultGroupPositionData(stripGroup, stripGroup.InspectResultList);

                    string[] strip_xy = rowDataStrip.Key.Split('.');
                    stripGroup.Strip_x = int.Parse(strip_xy[0]);
                    stripGroup.Strip_y = int.Parse(strip_xy[1]);

                    var rowDataUnitGroup = rowDataStrip.GroupBy(t => ComFormUtill.createUnitNumberingKey(t.StripArray_X, t.StripArray_Y, t.UnitArray_X, t.UnitArray_Y));

                    foreach (var rowDataUnit in rowDataUnitGroup)
                    {

                        if (!stripGroup.NumbringChild.ContainsKey(rowDataUnit.Key))
                        {
                            stripGroup.NumbringChild.Add(rowDataUnit.Key, new InspectResultGroup());
                        }

                        InspectResultGroup unitGroup = stripGroup.NumbringChild[rowDataUnit.Key];

                        unitGroup.InspectResultList = rowDataUnit.ToList();

                        unitGroup = setInspectResultGroupPositionData(unitGroup, unitGroup.InspectResultList);

                        string[] unit_xy = rowDataUnit.Key.Split('.');
                        unitGroup.Strip_x = int.Parse(unit_xy[0]);
                        unitGroup.Strip_y = int.Parse(unit_xy[1]);
                        unitGroup.Unit_x = int.Parse(unit_xy[2]);
                        unitGroup.Unit_y = int.Parse(unit_xy[3]);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message+"\n"+ex.StackTrace, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return result;
        }

        public InspectResultGroup setInspectResultGroupPositionData(InspectResultGroup result, IEnumerable<HoleImageHistory> rowDataList)
        {
            if (result == null || rowDataList == null)
            {
                return null;
            }
            result.Pos_x = rowDataList.Select(t => t.PosX).ToList();
            result.Pos_y = rowDataList.Select(t => t.PosY).ToList();

            return result;
        }

        public Mat createPanelMap(InspectResultGroup drillDataGroup, PictureBox pb)
        {

            if (drillDataGroup == null)
            {
                return null;
            }

            Mat result = new Mat(pb.Height, pb.Width, MatType.CV_8UC3); //FormDrillData에서 Drill Data뿌릴 PictureBox - Image 크기 지정 
            result.SetTo(0);

            double ratio = 1.0;

            var range_x_min = drillDataGroup.Pos_x.Min();
            var range_x_max = drillDataGroup.Pos_x.Max();
            var range_y_min = drillDataGroup.Pos_y.Min();
            var range_y_max = drillDataGroup.Pos_y.Max();

            //Drill Data의 X,Y 중심값의 기준으로 범위를 지정, 출력한다.
            int dataX = (range_x_min + range_x_max) / 2;
            int dataY = (range_y_min + range_y_max) / 2;

            defectIdxMap = new Dictionary<string, Rect>();
            //defectIdxColorMap = new Dictionary<string, Color>();

            Scalar colorWhite = new Scalar(255, 255, 255);

            foreach (var drillDataGroupStrip in drillDataGroup.NumbringChild)
            {
                foreach (var drillDataGroupUnit in drillDataGroupStrip.Value.NumbringChild)
                {
                    var drillDataGroupUnitValue = drillDataGroupUnit.Value;
                    if ((drillDataGroupUnitValue.Strip_x != 0 || drillDataGroupUnitValue.Strip_y != 0) && (drillDataGroupUnitValue.Unit_x != 0 || drillDataGroupUnitValue.Unit_y != 0))
                    {
                        var unit_x_min = drillDataGroupUnitValue.Pos_x.Min();
                        var unit_x_max = drillDataGroupUnitValue.Pos_x.Max();

                        var unit_y_min = drillDataGroupUnitValue.Pos_y.Min();
                        var unit_y_max = drillDataGroupUnitValue.Pos_y.Max();

                        var unit_x_draw_start = (int)((unit_x_min - dataX) * pb.Width / (double)sizeCircle * ratio) + pb.Width / 2;
                        var unit_x_draw_end = (int)((unit_x_max - dataX) * pb.Width / (double)sizeCircle * ratio) + pb.Width / 2;

                        var unit_y_draw_start = (int)((unit_y_min - dataY) * pb.Height / (double)sizeCircle * ratio) + pb.Height / 2;
                        var unit_y_draw_end = (int)((unit_y_max - dataY) * pb.Height / (double)sizeCircle * ratio) + pb.Height / 2;

                        Rect unitRect = new Rect(unit_x_draw_start, unit_y_draw_start, unit_x_draw_end - unit_x_draw_start, unit_y_draw_end - unit_y_draw_start);

                        defectIdxMap.Add(drillDataGroupUnit.Key, unitRect);

                        result.Rectangle(unitRect, colorWhite, 1, LineTypes.AntiAlias, 0);
                    }
                }

            }
            return result;
        }

        public Dictionary<string, Mat> createStripMap(InspectResultGroup drillDataGroup, InspectResultGroup inspectResultGroup, PictureBox pb)
        {
            if (drillDataGroup == null)
            {
                return null;
            }

            if (inspectResultGroup == null)
            {
                return null;
            }

            Dictionary<string, Mat> result = new Dictionary<string, Mat>();
            try
            {
                Scalar whiteColor = new Scalar(255, 255, 255);
                Scalar redColor = new Scalar(0, 0, 255);

                foreach (var strip in drillDataGroup.NumbringChild)
                {
                    if (strip.Value.Strip_x != 0 || strip.Value.Strip_y != 0)
                    {
                        Mat stripImage = new Mat(pb.Height, pb.Width, MatType.CV_8UC3);
                        stripImage.SetTo(0);

                        stripImage = drawHole(strip.Value, strip.Value, stripImage, 1, whiteColor);

                        if (inspectResultGroup.NumbringChild.ContainsKey(strip.Key))
                        {
                            stripImage = drawHole(strip.Value, inspectResultGroup.NumbringChild[strip.Key], stripImage, 2, redColor);
                        }

                        result.Add(strip.Key, stripImage);

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message + "\n" + ex.InnerException.StackTrace, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }

            return result;
        }

        public Dictionary<string, Mat> createUnitMap(InspectResultGroup drillDataGroup, InspectResultGroup inspectResultGroup, PictureBox pb)
        {
            if (drillDataGroup == null)
            {
                return null;
            }

            if (inspectResultGroup == null)
            {
                return null;
            }

            Dictionary<string, Mat> result = new Dictionary<string, Mat>();
            try
            {
                Scalar whiteColor = new Scalar(255, 255, 255);
                Scalar redColor = new Scalar(0, 0, 255);

                foreach (var strip in drillDataGroup.NumbringChild)
                {
                    if (strip.Value.Strip_x != 0 || strip.Value.Strip_y != 0)
                    {
                        foreach (var unit in strip.Value.NumbringChild)
                        {
                            Mat unitImage = new Mat(pb.Height, pb.Width, MatType.CV_8UC3);
                            unitImage.SetTo(0);

                            unitImage = drawHole(unit.Value, unit.Value, unitImage, 1, whiteColor);

                            if (inspectResultGroup.NumbringChild.ContainsKey(strip.Key) && inspectResultGroup.NumbringChild[strip.Key].NumbringChild.ContainsKey(unit.Key))
                            {
                                unitImage = drawHole(unit.Value, inspectResultGroup.NumbringChild[strip.Key].NumbringChild[unit.Key], unitImage, 2, redColor);
                            }

                            result.Add(unit.Key, unitImage);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.InnerException.Message + "\n" + ex.InnerException.StackTrace, "ERROR", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
            return result;
        }

        public Mat drawHole(InspectResultGroup baseDrillData, InspectResultGroup drawData, Mat img, int holeSize, Scalar holeColor)
        {
            Mat result = img;
            try
            {
                var pos_x = baseDrillData.Pos_x;
                var pos_y = baseDrillData.Pos_y;

                int min_x = pos_x.Min() - 1000;
                int min_y = pos_y.Min() - 1000;
                int max_x = pos_x.Max() + 1000;
                int max_y = pos_y.Max() + 1000;

                int range_X = max_x - min_x;
                int range_Y = max_y - min_y;

                double pixelPerInch_X = (double)result.Width / (double)range_X;
                double pixelPerInch_Y = (double)result.Height / (double)range_Y;

                double pixelPerInch = pixelPerInch_X < pixelPerInch_Y ? pixelPerInch_X : pixelPerInch_Y;

                double size_X = range_X * pixelPerInch;
                double size_Y = range_Y * pixelPerInch;

                double imageOffset_X = ((double)result.Width - size_X) * 0.5;
                double imageOffset_Y = ((double)result.Height - size_Y) * 0.5;

                //전체 홀 표시 
                foreach (var hole in drawData.InspectResultList)
                {
                    if (min_x < hole.PosX && hole.PosX < max_x &&
                        min_y < hole.PosY && hole.PosY < max_y)
                    {
                        System.Drawing.Point ptCenter = new System.Drawing.Point(Convert.ToInt32(((hole.PosX - min_x) * pixelPerInch) + imageOffset_X),
                                                    Convert.ToInt32(((hole.PosY - min_y) * pixelPerInch) + imageOffset_Y));

                        Scalar circleColor = holeColor;
                        int circleBorder = holeSize;

                        result.Circle(ptCenter.X, ptCenter.Y, 1, circleColor, circleBorder, LineTypes.AntiAlias, 0);
                    }
                }
            }
            catch (Exception ex)
            {
                return null;
            }

            return result;
        }

        public Mat createPanelDefectMap(InspectResultGroup drillDataGroup, InspectResultGroup inspectResultGroup, InspectResultGroup inspectResultGroupSub, Mat img, 
            bool bLoadSkipData, Dictionary<string, List<System.Drawing.Point>> SkipData, string PanelNo)
        {
            if (drillDataGroup == null)
            {
                return null;
            }

            if (inspectResultGroup == null)
            {
                return null;
            }

            Mat result = img;

            var range_x_min = drillDataGroup.Pos_x.Min();
            var range_x_max = drillDataGroup.Pos_x.Max();
            var range_y_min = drillDataGroup.Pos_y.Min();
            var range_y_max = drillDataGroup.Pos_y.Max();

            //Drill Data의 X,Y 중심값의 기준으로 범위를 지정, 출력한다.
            int dataX = (range_x_min + range_x_max) / 2;
            int dataY = (range_y_min + range_y_max) / 2;

            //defectIdxMap = new Dictionary<string, Rect>();
            defectIdxColorMap = new Dictionary<string, Color>();
            defectStateMap.Clear();

            Scalar colorWhite = new Scalar(255, 255, 255);                        

            foreach (var strip in inspectResultGroup.NumbringChild)
            {
                foreach (var unit in strip.Value.NumbringChild)
                {
                    int defectHoleCnt = 0;
                    int notDefectHoleCnt = 0;
                    int manualKillHoleCnt = 0;
                    ComGlobal.DefectType DefectType = ComGlobal.DefectType.OK;

                    foreach (var hole in unit.Value.InspectResultList)
                    {
                        if (!string.IsNullOrEmpty(hole.defectType))
                        {
                            if ("10".Equals(hole.defectType))
                            {
                                defectHoleCnt++;
                                DefectType = ComGlobal.DefectType.Defect;
                            }
                            else if ("20".Equals(hole.defectType))
                            {
                                notDefectHoleCnt++;
                            }
                            else if ("30".Equals(hole.defectType))
                            {
                                manualKillHoleCnt++;
                                DefectType = ComGlobal.DefectType.ManualKill;
                            }
                        }
                    }

                    if (defectIdxMap.ContainsKey(unit.Key))
                    {
                        Color color;

                        if (manualKillHoleCnt > 0)
                        {
                            string colorName = ComGlobal.vmsSettingInfo.manualKillColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.DarkOrange : Color.FromName(colorName);
                        }
                        else if (defectHoleCnt > 0)
                        {
                            string colorName = ComGlobal.vmsSettingInfo.defectColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.Red : Color.FromName(colorName);
                        }
                        else if (notDefectHoleCnt == unit.Value.InspectResultList.Count())
                        {
                            string colorName = ComGlobal.vmsSettingInfo.notDefectColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.Lime : Color.FromName(colorName);
                        }
                        else
                        {
                            string colorName = ComGlobal.vmsSettingInfo.nomalColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);                            
                        }

                        if (defectStateMap.ContainsKey(unit.Key) == false)
                            defectStateMap.Add(unit.Key, DefectType);

                        if (defectIdxColorMap.ContainsKey(unit.Key) == false)
                            defectIdxColorMap.Add(unit.Key, color);
                        Scalar bgr = new Scalar(color.B, color.G, color.R);
                        result.Rectangle(defectIdxMap[unit.Key], bgr, -1, LineTypes.AntiAlias, 0);
                        result.Rectangle(defectIdxMap[unit.Key], colorWhite, 1, LineTypes.AntiAlias, 0);
                    }
                }
            }

            if (inspectResultGroupSub != null)
            {
                foreach (var strip in inspectResultGroupSub.NumbringChild)
                {
                    foreach (var unit in strip.Value.NumbringChild)
                    {
                        int defectHoleCnt = 0;
                        int manualKillHoleCnt = 0;
                        ComGlobal.DefectType DefectType = ComGlobal.DefectType.OK;

                        foreach (var hole in unit.Value.InspectResultList)
                        {
                            if (!string.IsNullOrEmpty(hole.defectType))
                            {
                                if ("10".Equals(hole.defectType))
                                {
                                    defectHoleCnt++;
                                    DefectType = DefectType.Mirror;
                                }
                                else if ("30".Equals(hole.defectType))
                                {
                                    manualKillHoleCnt++;
                                    DefectType = DefectType.Mirror;
                                }
                            }
                        }

                        if (defectIdxMap.ContainsKey(unit.Key))
                        {
                            Color color = Color.FromName(ComGlobal.vmsSettingInfo.OtherSideColor);
                            if (manualKillHoleCnt > 0)
                            {
                                string colorName = ComGlobal.vmsSettingInfo.OtherSideColor;

                                color = string.IsNullOrEmpty(colorName) ? Color.DarkOrange : Color.FromName(colorName);
                            }
                            else if (defectHoleCnt > 0)
                            {
                                string colorName = ComGlobal.vmsSettingInfo.OtherSideColor;

                                color = string.IsNullOrEmpty(colorName) ? Color.Red : Color.FromName(colorName);
                            }
                            else
                            {
                                if (defectIdxColorMap.ContainsKey(unit.Key))
                                    color = defectIdxColorMap[unit.Key];
                                else
                                    color = Color.Black;
                            }

                            if (defectStateMap.ContainsKey(unit.Key) == false)
                                defectStateMap.Add(unit.Key, DefectType);
                            else
                                defectStateMap[unit.Key] = DefectType;

                            if (defectIdxColorMap.ContainsKey(unit.Key) == false)
                                defectIdxColorMap.Add(unit.Key, color);
                            Scalar bgr = new Scalar(color.B, color.G, color.R);
                            result.Rectangle(defectIdxMap[unit.Key], bgr, -1, LineTypes.AntiAlias, 0);
                            result.Rectangle(defectIdxMap[unit.Key], colorWhite, 1, LineTypes.AntiAlias, 0);
                        }
                    }
                }
            }

            if (bLoadSkipData == true)
            {
                Color color;
                string colorName = ComGlobal.vmsSettingInfo.SkipDataColor;
                color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);

                List<string> strStrip = drillDataGroup.NumbringChild.Keys.ToList();

                for (int i = 0; i < strStrip.Count; i++)
                {
                    string[] strTmpArray = strStrip[i].Split('.');
                    string strSkipDataKey = string.Format("{0:D2}", Convert.ToInt32(PanelNo)) + string.Format("{0:D2}", Convert.ToInt32(strTmpArray[0]));
                    List<System.Drawing.Point> ListSkip = new List<System.Drawing.Point>();
                    if (SkipData.ContainsKey(strSkipDataKey) == true)
                    {
                        ListSkip = SkipData[strSkipDataKey];
                        for (int j = 0; j < ListSkip.Count; j++)
                        {
                            Scalar bgr = new Scalar(color.B, color.G, color.R);
                            string SkipDataUnitKey = strStrip[i] + "." + ListSkip[j].X.ToString() + "." + ListSkip[j].Y.ToString();
                            result.Rectangle(defectIdxMap[SkipDataUnitKey], bgr, -1, LineTypes.AntiAlias, 0);
                            result.Rectangle(defectIdxMap[SkipDataUnitKey], colorWhite, 1, LineTypes.AntiAlias, 0);

                            if (defectStateMap.ContainsKey(SkipDataUnitKey) == false)
                                defectStateMap.Add(SkipDataUnitKey, ComGlobal.DefectType.SkipData);
                            else
                                defectStateMap[SkipDataUnitKey] = ComGlobal.DefectType.SkipData;
                        }
                    }
                }
            }

            return result;
        }

        public Mat getPanelSelectPointImage(InspectResultGroup inspectResultGroup, InspectResultGroup inspectResultGroupSub, HoleImageHistory inspectResult, Mat img, bool selectFlag,
            bool bLoadSkipData, Dictionary<string, List<System.Drawing.Point>> SkipData, string PanelNo)
        {
            if (inspectResult == null)
            {
                return null;
            }

            Mat result = img;

            string stripNumberingKey = ComFormUtill.createStripNumberingKey(inspectResult.StripArray_X, inspectResult.StripArray_Y);
            string unitNumberingKey = ComFormUtill.createUnitNumberingKey(inspectResult.StripArray_X, inspectResult.StripArray_Y, inspectResult.UnitArray_X, inspectResult.UnitArray_Y);

            Color color;

            if (selectFlag)
            {
                string colorName = ComGlobal.vmsSettingInfo.selectColor;

                color = string.IsNullOrEmpty(colorName) ? Color.Yellow : Color.FromName(colorName);
            }
            else
            {
                int defectHoleCnt = 0;
                int notDefectHoleCnt = 0;
                int manualKillHoleCnt = 0;

                var unit = inspectResultGroup.NumbringChild[stripNumberingKey].NumbringChild[unitNumberingKey];
                InspectResultGroup unitSub = null;

                if (inspectResultGroupSub != null)
                {
                    if (inspectResultGroupSub.NumbringChild.ContainsKey(stripNumberingKey))
                    {
                        if (inspectResultGroupSub.NumbringChild[stripNumberingKey].NumbringChild.ContainsKey(unitNumberingKey))
                            unitSub = inspectResultGroupSub.NumbringChild[stripNumberingKey].NumbringChild[unitNumberingKey];
                    }
                }

                foreach (var hole in unit.InspectResultList)
                {
                    if (!string.IsNullOrEmpty(hole.defectType))
                    {
                        if ("10".Equals(hole.defectType))
                        {
                            defectHoleCnt++;
                        }
                        else if ("20".Equals(hole.defectType))
                        {
                            notDefectHoleCnt++;
                        }
                        else if ("30".Equals(hole.defectType))
                        {
                            manualKillHoleCnt++;
                        }
                    }
                }

                if (manualKillHoleCnt > 0)
                {
                    string colorName = ComGlobal.vmsSettingInfo.manualKillColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.DarkOrange : Color.FromName(colorName);
                }
                else if (defectHoleCnt > 0)
                {
                    string colorName = ComGlobal.vmsSettingInfo.defectColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.Red : Color.FromName(colorName);
                }
                else if (notDefectHoleCnt == unit.InspectResultList.Count())
                {
                    string colorName = ComGlobal.vmsSettingInfo.notDefectColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.Lime : Color.FromName(colorName);
                }
                else
                {
                    string colorName = ComGlobal.vmsSettingInfo.nomalColor;

                    color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);
                }

                if (defectIdxColorMap.ContainsKey(unitNumberingKey) == false)
                    defectIdxColorMap.Add(unitNumberingKey, color);
                else
                    defectIdxColorMap[unitNumberingKey] = color;


                if (unitSub != null)
                {
                    defectHoleCnt = 0;
                    manualKillHoleCnt = 0;

                    foreach (var hole in unitSub.InspectResultList)
                    {
                        if (!string.IsNullOrEmpty(hole.defectType))
                        {
                            if ("10".Equals(hole.defectType))
                            {
                                defectHoleCnt++;
                            }
                            else if ("30".Equals(hole.defectType))
                            {
                                manualKillHoleCnt++;
                            }
                        }
                    }

                    if (defectIdxMap.ContainsKey(unitNumberingKey))
                    {
                        if (manualKillHoleCnt > 0)
                        {
                            string colorName = ComGlobal.vmsSettingInfo.OtherSideColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.DarkOrange : Color.FromName(colorName);
                        }
                        else if (defectHoleCnt > 0)
                        {
                            string colorName = ComGlobal.vmsSettingInfo.OtherSideColor;

                            color = string.IsNullOrEmpty(colorName) ? Color.Red : Color.FromName(colorName);
                        }
                        else
                        {
                            if (defectIdxColorMap.ContainsKey(unitNumberingKey))
                                color = defectIdxColorMap[unitNumberingKey];
                            else
                                color = Color.Black;
                        }
                    }
                }

                if (bLoadSkipData == true)
                {
                    string[] strTmpArray = stripNumberingKey.Split('.');
                    string strSkipDataKey = string.Format("{0:D2}", Convert.ToInt32(PanelNo)) + string.Format("{0:D2}", Convert.ToInt32(strTmpArray[0]));
                    List<System.Drawing.Point> ListSkip = new List<System.Drawing.Point>();
                    if (SkipData.ContainsKey(strSkipDataKey) == true)
                    {
                        List<System.Drawing.Point> SkipDataUnit = SkipData[strSkipDataKey];
                        if (SkipDataUnit.Contains(new System.Drawing.Point(inspectResult.UnitArray_X, inspectResult.UnitArray_Y)))
                        {
                            string colorName = ComGlobal.vmsSettingInfo.SkipDataColor;
                            color = string.IsNullOrEmpty(colorName) ? Color.DarkGray : Color.FromName(colorName);
                        }
                    }                    
                }                
            }            

            Scalar bgr = new Scalar(color.B, color.G, color.R);
            Scalar colorWhite = new Scalar(255, 255, 255);

            result.Rectangle(defectIdxMap[unitNumberingKey], bgr, -1, LineTypes.AntiAlias, 0);
            result.Rectangle(defectIdxMap[unitNumberingKey], colorWhite, 1, LineTypes.AntiAlias, 0);

            return result;
        }


        public Bitmap getSelectPointImage(InspectResultGroup baseDrillData, HoleImageHistory inspectResult, Mat img)
        {
            Mat result = img;

            var pos_x = baseDrillData.Pos_x;
            var pos_y = baseDrillData.Pos_y;

            int min_x = pos_x.Min() - 1000;
            int min_y = pos_y.Min() - 1000;
            int max_x = pos_x.Max() + 1000;
            int max_y = pos_y.Max() + 1000;

            int range_X = max_x - min_x;
            int range_Y = max_y - min_y;

            double pixelPerInch_X = (double)result.Width / (double)range_X;
            double pixelPerInch_Y = (double)result.Height / (double)range_Y;

            double pixelPerInch = pixelPerInch_X < pixelPerInch_Y ? pixelPerInch_X : pixelPerInch_Y;

            double size_X = range_X * pixelPerInch;
            double size_Y = range_Y * pixelPerInch;

            double imageOffset_X = ((double)result.Width - size_X) * 0.5;
            double imageOffset_Y = ((double)result.Height - size_Y) * 0.5;

            float currentDftHole_X = (float)(((inspectResult.PosX - min_x) * pixelPerInch) + imageOffset_X);
            float currentDftHole_Y = (float)(((inspectResult.PosY - min_y) * pixelPerInch) + imageOffset_Y);

            //선택한 홀 표시
            int nRadius = 1;
            System.Drawing.Point ptCenter = new System.Drawing.Point(Convert.ToInt32(currentDftHole_X), Convert.ToInt32(currentDftHole_Y));

            Scalar colorLime = new Scalar(69, 255, 69);

            result.Circle(ptCenter.X, ptCenter.Y, nRadius, colorLime, 2, LineTypes.AntiAlias, 0); //선택 홀 표시

            return result.ToBitmap();

        }
    }
}