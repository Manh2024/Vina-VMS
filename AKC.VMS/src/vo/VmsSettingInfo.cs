namespace AKC.VMS.CommonData
{
    public class VmsSettingInfo
    {
        //세팅탭에서 지정할 수 있는 파라미터들 설정
        public bool flagUseAI = false;

        private int _delayTime = 0;
        public int delayTime
        {
            get { return _delayTime; }
            set { _delayTime = value; }
        }


        private string _pathTrainig = "";
        /// <summary> Drill Data(csv file) 불러오는 경로 </summary>
        public string pathTraining
        {
            get { return _pathTrainig; }
            set { _pathTrainig = value; }
        }

        private string _pathDrillData = "";
        /// <summary> Drill Data(csv file) 불러오는 경로 </summary>
        public string pathDrillData
        {
            get { return _pathDrillData; }
            set { _pathDrillData = value; }
        }

        private string _pathImage = "";
        /// <summary> Image 저장하는 경로 </summary>
        public string pathImage
        {
            get { return _pathImage; }
            set { _pathImage = value; }
        }

        private string _pathSkipData = "";
        /// <summary> Image 저장하는 경로 </summary>
        public string pathSkipData
        {
            get { return _pathSkipData; }
            set { _pathSkipData = value; }
        }

        private string _pathImageDownload = "";
        /// <summary> 게더링 파일 경로 </summary>
        public string pathImageDownload
        {
            get { return _pathImageDownload; }
            set { _pathImageDownload = value; }
        }

        private string _pathLatestModelFile = "";
        public string pathLatestModelFile
        {
            get { return _pathLatestModelFile; }
            set { _pathLatestModelFile = value; }
        }

        private string _pathExcelDownload = "";
        public string pathExcelDownload
        {
            get { return _pathExcelDownload; }
            set { _pathExcelDownload = value; }
        }

        private string _pathItsDownload = "";
        public string pathItsDownload
        {
            get { return _pathItsDownload; }
            set { _pathItsDownload = value; }
        }

        private int _defectUnitPass = -1;
        public int defectUnitPass
        {
            get { return _defectUnitPass; }
            set { _defectUnitPass = value; }
        }

        private int _Unit1defect1 = -1;
        public int Unit1defect1
        {
            get { return _Unit1defect1; }
            set { _Unit1defect1 = value; }
        }       

        private string _nomalColor = "";
        public string nomalColor
        {
            get { return _nomalColor; }
            set { _nomalColor = value; }
        }

        private string _defectColor = "";
        public string defectColor
        {
            get { return _defectColor; }
            set { _defectColor = value; }
        }

        private string _notDefectColor = "";
        public string notDefectColor
        {
            get { return _notDefectColor; }
            set { _notDefectColor = value; }
        }

        private string _manualKillColor = "";
        public string manualKillColor
        {
            get { return _manualKillColor; }
            set { _manualKillColor = value; }
        }

        private string _selectColor = "";
        public string selectColor
        {
            get { return _selectColor; }
            set { _selectColor = value; }
        }

        private string _SkipDataColor = "";
        public string SkipDataColor
        {
            get { return _SkipDataColor; }
            set { _SkipDataColor = value; }
        }

        private string _OtherSideColor = "";
        public string OtherSideColor
        {
            get { return _OtherSideColor; }
            set { _OtherSideColor = value; }
        }

        private string _SkipDataType = "";
        public string SkipDataType
        {
            get { return _SkipDataType; }
            set { _SkipDataType = value; }
        }
    }
}
