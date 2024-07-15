using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AKC.VMS.CommonData.Info
{
    public class InspectResultGroup
    {
        public int Strip_x { get; set; }
        public int Strip_y { get; set; }
        public int Unit_x { get; set; }
        public int Unit_y { get; set; }

        private List<int> _Pos_x = new List<int>();

        public List<int> Pos_x
        {
            get { return _Pos_x; }
            set { _Pos_x = value; }
        }

        private List<int> _Pos_y = new List<int>();

        public List<int> Pos_y
        {
            get { return _Pos_y; }
            set { _Pos_y = value; }
        }



        private List<HoleImageHistory> _InspectResultList = new List<HoleImageHistory>();

        public List<HoleImageHistory> InspectResultList
        {
            get { return _InspectResultList; }
            set { _InspectResultList = value; }
        }

        private Dictionary<string, InspectResultGroup> _NumbringChild = new Dictionary<string, InspectResultGroup>();
        public Dictionary<string , InspectResultGroup> NumbringChild
        {
            get { return _NumbringChild; }
            set { _NumbringChild = value; }
        }
    }
}
