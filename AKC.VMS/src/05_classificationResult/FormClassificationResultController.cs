using AKC.VMS.CommonData;
using AKC.VMS.CommonData.Info;
using AKC.VMS.src.common;
using AKC.VMS.src.service;
using AKC.VMS.src.service.impl;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.src.controller
{
    public class FormClassificationResultController
    {

        private FormClassificationResultService formClassificationResultService = new ComServiceAop<FormClassificationResultService>(typeof(FormClassificationResultService), new FormClassificationResultServiceImpl()).Create();

        public Dictionary<string, object> selectPanelResultListKcc(ClassificationResultInfo param)
        {
            Dictionary<string,object> result = new Dictionary<string, object>();
            try
            {
                ClassificationResultInfo lotTotalYeildInfo = new ClassificationResultInfo();

                List<ClassificationResultInfo> panelResultListKcc = formClassificationResultService.selectPanelResultList(param);

                if(panelResultListKcc == null)
                {
                    return null;
                }

                for (int i=0; i< panelResultListKcc.Count; i++)
                {
                    ClassificationResultInfo panelYeildInfo = formClassificationResultService.selectPanelYeildInfo(panelResultListKcc[i]);

                    if (panelYeildInfo == null)
                    {
                        return null;
                    }

                    lotTotalYeildInfo.TotalLotUnitCnt += panelYeildInfo.TotalLotUnitCnt;
                    lotTotalYeildInfo.TotalLotStripCnt += panelYeildInfo.TotalLotStripCnt;
                    lotTotalYeildInfo.ScrUnitCnt += panelYeildInfo.ScrUnitCnt;
                    lotTotalYeildInfo.ScrStripCnt += panelYeildInfo.ScrStripCnt;
                    lotTotalYeildInfo.ScrPanelCnt += panelYeildInfo.ScrPanelCnt;

                    List<KccReportInfo> reportDataList = formClassificationResultService.selectKccReportList(panelYeildInfo);

                    if (reportDataList == null)
                    {
                        return null;
                    }

                    panelYeildInfo.HDate = panelYeildInfo.TopLayerHDate;
                    panelYeildInfo.HTime = panelYeildInfo.TopLayerHTime;
                    panelYeildInfo.Layer = panelYeildInfo.TopLayer;
                    List<string> topItsDataList = formClassificationResultService.selectKccItsDataList(panelYeildInfo);

                    if (topItsDataList == null)
                    {
                        return null;
                    }

                    panelYeildInfo.HDate = panelYeildInfo.BottomLayerHDate;
                    panelYeildInfo.HTime = panelYeildInfo.BottomLayerHTime;
                    panelYeildInfo.Layer = panelYeildInfo.BottomLayer;
                    List<string> bottomItsDataList = formClassificationResultService.selectKccItsDataList(panelYeildInfo);

                    if (bottomItsDataList == null)
                    {
                        return null;
                    }

                    List<ClassificationStatus> classificationStatusList = formClassificationResultService.selectClassificationStatusList(panelYeildInfo);

                    if(classificationStatusList == null)
                    {
                        return null;
                    }

                    panelYeildInfo.KccReportDataList = reportDataList;
                    panelYeildInfo.topItsDataList = topItsDataList;
                    panelYeildInfo.BottomItsDataList = bottomItsDataList;
                    panelYeildInfo.ClassificationStatusesList = classificationStatusList;

                    panelResultListKcc[i] = panelYeildInfo;
                }

                if (panelResultListKcc.Count != 0)
                {
                    lotTotalYeildInfo.YeildUnit = (int)((1 - (double)lotTotalYeildInfo.ScrUnitCnt / (double)lotTotalYeildInfo.TotalLotUnitCnt) * 100) + " %";
                    lotTotalYeildInfo.YeildStrip = (int)((1 - (double)lotTotalYeildInfo.ScrStripCnt / (double)lotTotalYeildInfo.TotalLotStripCnt) * 100) + " %";
                }
                else
                {
                    lotTotalYeildInfo.YeildUnit = "";
                    lotTotalYeildInfo.YeildStrip = "";
                }

                result.Add(nameof(panelResultListKcc), panelResultListKcc);
                result.Add(nameof(lotTotalYeildInfo), lotTotalYeildInfo);
            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }

        public Dictionary<string, object> selectPanelResultList(ClassificationResultInfo param)
        {
            Dictionary<string, object> result = new Dictionary<string, object>();

            try
            {
                ClassificationResultInfo lotTotalYeildInfo = new ClassificationResultInfo();

                List<ClassificationResultInfo> panelResultListKcc = formClassificationResultService.selectPanelResultList(param);

                if (panelResultListKcc == null)
                {
                    return null;
                }

                for (int i = 0; i < panelResultListKcc.Count; i++)
                {
                    ClassificationResultInfo panelYeildInfo = formClassificationResultService.selectPanelYeildInfo(panelResultListKcc[i]);

                    if (panelYeildInfo == null)
                    {
                        return null;
                    }

                    lotTotalYeildInfo.TotalLotUnitCnt += panelYeildInfo.TotalLotUnitCnt;
                    lotTotalYeildInfo.TotalLotStripCnt += panelYeildInfo.TotalLotStripCnt;
                    lotTotalYeildInfo.ScrUnitCnt += panelYeildInfo.ScrUnitCnt;
                    lotTotalYeildInfo.ScrStripCnt += panelYeildInfo.ScrStripCnt;
                    lotTotalYeildInfo.ScrPanelCnt += panelYeildInfo.ScrPanelCnt;

                    List<ClassificationStatus> classificationStatusList = formClassificationResultService.selectClassificationStatusList(panelYeildInfo);

                    if (classificationStatusList == null)
                    {
                        return null;
                    }

                    panelYeildInfo.ClassificationStatusesList = classificationStatusList;

                    panelResultListKcc[i] = panelYeildInfo;
                }

                if (panelResultListKcc.Count != 0)
                {
                    lotTotalYeildInfo.YeildUnit = (int)((1 - (double)lotTotalYeildInfo.ScrUnitCnt / (double)lotTotalYeildInfo.TotalLotUnitCnt) * 100) + " %";
                    lotTotalYeildInfo.YeildStrip = (int)((1 - (double)lotTotalYeildInfo.ScrStripCnt / (double)lotTotalYeildInfo.TotalLotStripCnt) * 100) + " %";
                }
                else
                {
                    lotTotalYeildInfo.YeildUnit = "";
                    lotTotalYeildInfo.YeildStrip = "";
                }

                result.Add(nameof(panelResultListKcc), panelResultListKcc);
                result.Add(nameof(lotTotalYeildInfo), lotTotalYeildInfo);

            }
            catch (Exception ex)
            {
                return null;
            }
            return result;
        }
    }
}
