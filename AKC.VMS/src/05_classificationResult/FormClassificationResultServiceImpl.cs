using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.mapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;
using System.Web.UI.WebControls;
using System.Xml.Linq;

namespace AKC.VMS.src.service.impl
{
    public class FormClassificationResultServiceImpl : FormClassificationResultService
    {

        FormClassificationResultMapper mapper = new FormClassificationResultMapper(ComGlobal.connectionString);

        public List<ClassificationResultInfo> selectPanelResultList(ClassificationResultInfo param)
        {
            List<ClassificationResultInfo> result = new List<ClassificationResultInfo>();
            try
            {
                result = mapper.selectPanelResultList(param);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public ClassificationResultInfo selectPanelYeildInfo(ClassificationResultInfo param)
        {
            ClassificationResultInfo result = new ClassificationResultInfo();
            try
            {

                ClassificationResultInfo panelInfo = param;

                if (panelInfo == null)
                {
                    throw new Exception("Panel 작업 결과 조회에 실패하였습니다.");
                }

                ClassificationResultInfo totUnitString = mapper.selectTotUnitString(panelInfo);

                if (string.IsNullOrEmpty(totUnitString.UnitXNumString) || string.IsNullOrEmpty(totUnitString.UnitYNumString))
                {
                    throw new Exception("Total Unit Count 조회 데이터가 없습니다.");
                }

                string[] unitXNumArr = totUnitString.UnitXNumString.Split(',');
                string[] unitYNumArr = totUnitString.UnitYNumString.Split(',');

                if (unitXNumArr.Count() != unitYNumArr.Count())
                {
                    throw new Exception("Total Unit Count 조회 데이터 X,Y수량이 일치하지 않습니다.");
                }

                panelInfo.OnePanelStripCnt = unitXNumArr.Count();

                for (int i = 0; i < unitXNumArr.Count(); i++)
                {
                    panelInfo.OnePanelUnitCnt = panelInfo.OnePanelUnitCnt + (int.Parse(unitXNumArr[i]) * int.Parse(unitYNumArr[i]));
                }

                panelInfo.TotalLotUnitCnt = panelInfo.OnePanelUnitCnt;
                panelInfo.TotalLotStripCnt = panelInfo.OnePanelStripCnt;

                panelInfo.ScrUnitCnt = mapper.selectDyingStatusUnitCnt(panelInfo);
                panelInfo.ScrStripCnt = mapper.selectDyingStatusStripCnt(panelInfo);
                panelInfo.ScrPanelCnt = mapper.selectDyingStatusPanelCnt(panelInfo);

                panelInfo.YeildUnit = (int)((1-(double)panelInfo.ScrUnitCnt / (double)panelInfo.TotalLotUnitCnt) * 100) + " %";
                panelInfo.YeildStrip = (int)((1-(double)panelInfo.ScrStripCnt / (double)panelInfo.TotalLotStripCnt) * 100) + " %";


                result = panelInfo;

            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<KccReportInfo> selectKccReportList(ClassificationResultInfo param)
        {
            List<KccReportInfo> result = new List<KccReportInfo>();

            try
            {
                Dictionary<string, KccReportInfo> reportDataMap = mapper.selectDefectClassCodeList();

                if (reportDataMap == null)
                {
                    throw new Exception("분류코드 조회에 실패하였습니다.");
                }

                Dictionary<string, string> reportUnitMap = new Dictionary<string, string>();

                param.HDate = param.TopLayerHDate;
                param.HTime = param.TopLayerHTime;
                param.Layer = param.TopLayer;

                List<ClassificationStatus> topLayerResult = mapper.selectClassificationHoleDataList(param);

                if (topLayerResult != null)
                {
                    var unitGroup = topLayerResult.GroupBy(t => t.StripArray_X + "." + t.StripArray_Y + "." + t.UnitArray_X + "." + t.UnitArray_Y);

                    foreach (var unit in unitGroup)
                    {
                        foreach (var hole in unit)
                        {
                            if ("10".Equals(hole.ClassType) || "30".Equals(hole.ClassType))
                            {
                                if (!reportUnitMap.ContainsKey(unit.Key))
                                {
                                    reportUnitMap.Add(unit.Key, unit.Key);
                                }

                                if (reportDataMap.ContainsKey(hole.ClassNo.ToString()))
                                {
                                    reportDataMap[hole.ClassNo.ToString()].topPcb++;
                                }
                                else
                                {
                                    throw new Exception("현재 관리되고 있는 분류코드와 검사 데이터의 분류코드가 상이합니다.");
                                }

                                break;

                            }
                        }
                    }
                }

                param.HDate = param.BottomLayerHDate;
                param.HTime = param.BottomLayerHTime;
                param.Layer = param.BottomLayer;
                List<ClassificationStatus> bottomLayerResult = mapper.selectClassificationHoleDataList(param);

                if (bottomLayerResult != null)
                {
                    var unitGroup = bottomLayerResult.GroupBy(t => t.StripArray_X + "." + t.StripArray_Y + "." + t.UnitArray_X + "." + t.UnitArray_Y);

                    foreach (var unit in unitGroup)
                    {

                        foreach (var hole in unit)
                        {
                            if ("10".Equals(hole.ClassType) || "30".Equals(hole.ClassType))
                            {

                                if (!reportUnitMap.ContainsKey(unit.Key))
                                {
                                    if (reportDataMap.ContainsKey(hole.ClassNo.ToString()))
                                    {
                                        reportDataMap[hole.ClassNo.ToString()].bottomPcb++;
                                    }
                                    else
                                    {
                                        KccReportInfo rowData = new KccReportInfo();
                                        rowData.ClassNo = hole.ClassNo;
                                        rowData.ClassID = hole.ClassID;
                                        rowData.ClassName = hole.ClassName;
                                        reportDataMap.Add(hole.ClassNo.ToString(), rowData);
                                        reportDataMap[hole.ClassNo.ToString()].bottomPcb++;
                                    }
                                }

                                break;
                            }
                        }
                    }
                }

                KccReportInfo totalRow = new KccReportInfo();
                int no = 1;
                foreach (var reportRow in reportDataMap)
                {
                    reportDataMap[reportRow.Key].no = no;
                    reportDataMap[reportRow.Key].Total = reportDataMap[reportRow.Key].topPcb + reportDataMap[reportRow.Key].bottomPcb;
                    totalRow.topPcb += reportDataMap[reportRow.Key].topPcb;
                    totalRow.topStrip += reportDataMap[reportRow.Key].topStrip;
                    totalRow.topPanel += reportDataMap[reportRow.Key].topPanel;
                    totalRow.bottomPcb += reportDataMap[reportRow.Key].bottomPcb;
                    totalRow.bottomStrip += reportDataMap[reportRow.Key].bottomStrip;
                    totalRow.bottomPanel += reportDataMap[reportRow.Key].bottomPanel;
                    totalRow.Total += reportDataMap[reportRow.Key].Total;
                    result.Add(reportDataMap[reportRow.Key]);
                    no++;
                }
                totalRow.no = no;
                totalRow.ClassName = "Total";
                result.Add(totalRow);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }


        public List<string> selectKccItsDataList(ClassificationResultInfo param)
        {
            List<string> result = new List<string>();
            try
            {
                Dictionary<string, string> reportUnitMap = new Dictionary<string, string>();
                Dictionary<string, List<string>> itsOutputList = new Dictionary<string, List<string>>();

                int defectTotal = 0;

                string layerNm = param.Layer.Equals(param.TopLayer) ? param.TopLayer : (param.Layer.Equals(param.BottomLayer) ? param.BottomLayer : "");
                string layerType = param.Layer.Equals(param.TopLayer) ? "T" : (param.Layer.Equals(param.BottomLayer) ? "B" : "");

                if (string.IsNullOrEmpty(layerNm) || string.IsNullOrEmpty(layerType))
                {
                    throw new Exception("ITS Data 조회를 위한 Layer 정보 파라미터가 잘못되었습니다.");
                }

                for (int i = 0; i < param.OnePanelStripCnt; i++)
                {
                    int unicode = 65 + i;
                    char character = (char)unicode;
                    string stripNoText = character.ToString();

                    itsOutputList.Add(stripNoText, new List<string>());
                }

                List<ClassificationStatus> layerResult = mapper.selectClassificationHoleDataList(param);

                if (layerResult != null)
                {
                    var unitGroup = layerResult.GroupBy(t => t.StripArray_X + "." + t.StripArray_Y + "." + t.UnitArray_X + "." + t.UnitArray_Y);

                    foreach (var unit in unitGroup)
                    {
                        foreach (var hole in unit)
                        {
                            if ("10".Equals(hole.ClassType) || "30".Equals(hole.ClassType))
                            {
                                if (!reportUnitMap.ContainsKey(unit.Key))
                                {
                                    reportUnitMap.Add(unit.Key, unit.Key);
                                }

                                int unicode = 65 + int.Parse(hole.StripArray_X) - 1;
                                char character = (char)unicode;
                                string stripNoText = character.ToString();

                                string itsRow = param.LotNo
                                                    + ","
                                                    + param.PanelNo
                                                    + ","
                                                    + layerType
                                                    + ","
                                                    + stripNoText
                                                    + ","
                                                    + hole.UnitArray_Y
                                                    + ","
                                                    + hole.UnitArray_X
                                                    + ","
                                                    + hole.ClassID
                                                    + ","
                                                    + (double.Parse(hole.PosX) * 0.001)
                                                    + ","
                                                    + (double.Parse(hole.PosY) * 0.001);


                                if (!itsOutputList.ContainsKey(stripNoText))
                                {
                                    //topItsOutputList.Add(stripNoText, new List<string>());
                                    throw new Exception(layerNm + layerType + " Layer의 ITS Numbring 설정이 사양과 상이합니다.");
                                }

                                itsOutputList[stripNoText].Add(itsRow);
                                defectTotal++;
                                break;

                            }
                        }
                    }
                }

                result.Add(defectTotal + "," + param.LotNo + "," + param.PanelNo);

                foreach (var itsStrip in itsOutputList)
                {
                    string stripItsBaseRow = param.LotNo + "," + param.PanelNo + "," + layerType + "," + itsStrip.Key;

                    result.Add(itsOutputList[itsStrip.Key].Count() + "," + stripItsBaseRow);

                    foreach (var itsStripRow in itsOutputList[itsStrip.Key])
                    {
                        result.Add(itsStripRow);
                    }
                    result.Add(stripItsBaseRow + ",EOS");
                }

                result.Add(param.LotNo + "," + param.PanelNo +","+ layerType + ",EOP");
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

        public List<ClassificationStatus> selectClassificationStatusList(ClassificationResultInfo param)
        {
            List<ClassificationStatus> result = new List<ClassificationStatus>();
            try
            {
                result = mapper.selectClassificationStatusPanel(param);

                ClassificationStatus classificationStatusesPanelTotalRow = new ClassificationStatus();

                foreach (var classificationStatusesPanelRow in result)
                {
                    classificationStatusesPanelTotalRow.TotalCnt += classificationStatusesPanelRow.TotalCnt;
                }

                classificationStatusesPanelTotalRow.no = result.Count() + 1;
                classificationStatusesPanelTotalRow.ClassName = "Total";

                result.Add(classificationStatusesPanelTotalRow);
            }
            catch (Exception ex)
            {
                ExceptionDispatchInfo.Capture(ex).Throw();
            }

            return result;
        }

    }
}
