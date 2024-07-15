using System.Collections.Generic;
using System.IO;

namespace AKC.VMS.CommonData
{
    public class HoleImageHistory : UserInfo
    {
        //===Property============================================================================

        #region Column(keys)
        public string HDate { get; set; }                 //PK
        public string HTime { get; set; }                //PK
        public string Tool { get; set; }                   //PK
        public string Layer { get; set; }                 //PK
        public string PanelNo { get; set; }             //PK
        public string LotNo { get; set; }                //PK
        public string Line { get; set; }                  //PK
        public string HRows { get; set; }              //PK
        public int PosX { get; set; }                 //PK
        public int PosY { get; set; }                 //PK
        #endregion

        #region Column(카메라 측정된 이미지 속성값 - Top, Btm, Area, Ratio)
        private string _topSize;
        public string topSize
        {
            get { return _topSize; }
            set { _topSize = value; }
        }

        private string _bottomSize;
        public string bottomSize
        {
            get { return _bottomSize; }
            set { _bottomSize = value; }
        }

        private string _areaHole;
        public string areaHole
        {
            get { return _areaHole; }
            set { _areaHole = value; }
        }

        private string _ratioCircle;
        public string ratioCircle
        {
            get { return _ratioCircle; }
            set { _ratioCircle = value; }
        }
        #endregion

        #region Column(이미지 결과값 - Top, Btm, Area, Ratio)
        //TOP 기준 MIN~MAX 값 벗어나면 NG
        private string _topSizeResult;
        public string topSizeResult
        {
            get { return _topSizeResult; }
            set { _topSizeResult = value; }
        }

        //BTM 기준 MIN~MAX 값 벗어나면 NG
        private string _bottomSizeResult;
        public string bottomSizeResult
        {
            get { return _bottomSizeResult; }
            set { _bottomSizeResult = value; }
        }

        //Outline잡아서 가상의 원을 그린 다음, 그안에서 hole이 기준 퍼센테이지 이상 차지하면 OK
        private string _areaResult;
        public string areaResult
        {
            get { return _areaResult; }
            set { _areaResult = value; }
        }

        //원의 형태를 기준 퍼센테이지 이상 차지하면 OK
        private string _ratioResult;
        public string ratioResult
        {
            get { return _ratioResult; }
            set { _ratioResult = value; }
        }
        #endregion

        #region Column(Hole 이미지 기타 속성 값)
        private string _imagePath;
        public string imagePath
        {
            get { return _imagePath; }
            set { _imagePath = value; }
        }

        private string _imageName;
        public string imageName
        {
            get
            {
                #region 이전시도
                //string[] pathSplit = imagePath.Split(new char[] { '/' });
                //for (int j = 0; j < pathSplit.Length; j++)  // 배열은 0 부터 저장되며, 배열의 길이만큼 순환
                //{
                //    _imageName = pathSplit[pathSplit.Length - 1];
                //} 
                #endregion
                
                _imageName = Path.GetFileName(imagePath);
                return _imageName;
            }
            set { _imageName = value; }
        }

        private int _StripArray_X;
        public int StripArray_X
        {
            get { return _StripArray_X; }
            set { _StripArray_X = value; }
        }

        private int _StripArray_Y;
        public int StripArray_Y
        {
            get { return _StripArray_Y; }
            set { _StripArray_Y = value; }
        }

        private int _UnitArray_X;
        public int UnitArray_X
        {
            get { return _UnitArray_X; }
            set { _UnitArray_X = value; }
        }

        private int _UnitArray_Y;
        public int UnitArray_Y
        {
            get { return _UnitArray_Y; }
            set { _UnitArray_Y = value; }
        }

        private string _defectCode;
        /// <summary> DeepCulus 라이브러리에서 사용하는 Class명 </summary>
        public string defectCode
        {
            get { return _defectCode; }
            set { _defectCode = value; }
        }

        private string _defectID;
        /// <summary> DeepCulus 라이브러리에서 사용하는 Class명 </summary>
        public string defectID
        {
            get { return _defectID; }
            set { _defectID = value; }
        }

        private string _defectName;
        public string defectName
        {
            get { return _defectName; }
            set { _defectName = value; }
        }

        private string _defectType;
        public string defectType
        {
            get { return _defectType; }
            set { _defectType = value; }
        }

        private double _defectProbability;
        public double defectProbability
        {
            get { return _defectProbability; }
            set { _defectProbability = value; }
        }

        private List<double> _defectProbabilities;
        public List<double> defectProbabilities
        {
            get { return _defectProbabilities; }
            set { _defectProbabilities = value; }
        }

        private int _holeID;
        public int holeID
        {
            get { return _holeID; }
            set { _holeID = value; }
        }

        private int _imgPositionHeight;
        public int imgPositionHeight
        {
            get { return _imgPositionHeight; }
            set { _imgPositionHeight = value; }
        }

        private int _imgPositionWidth;
        public int imgPositionWidth
        {
            get { return _imgPositionWidth; }
            set { _imgPositionWidth = value; }
        }

        private bool _flagChangedDefectCode;
        public bool flagChangedDefectCode
        {
            get { return _flagChangedDefectCode; }
            set { _flagChangedDefectCode = value; }
        }

        public string JobId { get; set; }
        #endregion

        //====================================================================================

        public HoleImageHistory()
        { }

        public HoleImageHistory(string _HDdate, string _HTime, string _Tool, string _Layer, string _PanelNo, string _LotNo, string _Line, string _HRows, int _PosX, int _PosY)
        {
            HDate = _HDdate;
            HTime = _HTime;
            Tool = _Tool;
            Layer = _Layer;
            PanelNo = _PanelNo;
            LotNo = _LotNo;
            Line = _Line;
            HRows = _HRows;
            PosX = _PosX;
            PosY = _PosY;
        }

        public static string Key(string _Hdate, string _Htime, int _HoleId)
        {
            //return $"{referenceCamera}+{targetCamera}+{targetAxisName}+{unit}";      //다 enum 이니까 인티저로 키를 만들자.
            //return (int)referenceCamera * 1000 + (int)targetCamera * 100 + (int)targetAxisName * 10 + (int)unit;
            return _Hdate + _Htime + _HoleId.ToString();
        }

        #region NOT USE
        public HoleImageHistory(string tmpHDdate, string tmpHTime, string tmpTool, string tmpLayer, string tmpPanelNo, string tmpLotNo, string tmpLine, string tmpHRows
            , string tmpPosX, string tmpPosY, string tmpTopSize, string tmpBottomSize, string tmpAreaHole, string tmpRatioCircle
            , string tmpTopSizeResult, string tmpBottomSizeResult, string tmpAreaResult, string tmpRatioResult, string tmpDefectName, string tmpImagePath, int _holeID)
        {
            HDate = tmpHDdate;
            HTime = tmpHTime;
            Tool = tmpTool;
            Layer = tmpLayer;
            PanelNo = tmpPanelNo;
            LotNo = tmpLotNo;
            Line = tmpLine;
            HRows = tmpHRows;

            PosX = int.Parse(tmpPosX);
            PosY = int.Parse(tmpPosY);

            topSize = tmpTopSize;
            bottomSize = tmpBottomSize;
            areaHole = tmpAreaHole;
            ratioCircle = tmpRatioCircle;

            topSizeResult = tmpTopSizeResult;
            bottomSizeResult = tmpBottomSizeResult;
            areaResult = tmpAreaResult;
            ratioResult = tmpRatioResult;

            defectName = tmpDefectName;
            imagePath = tmpImagePath;
            holeID = _holeID;
        }

        public string Key()
        {
            //return $"{referenceCamera}+{targetCamera}+{targetAxisName}+{unit}";      //다 enum 이니까 인티저로 키를 만들자.
            //return (int)referenceCamera * 1000 + (int)targetCamera * 100 + (int)targetAxisName * 10 + (int)unit;
            return HDate + HTime + Tool + Layer + PanelNo + LotNo + Line + HRows + PosX + PosY;
        }
        #endregion
    }
}
