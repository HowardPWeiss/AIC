using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public static bool bDoTellAIC =  false;
        public static bool bDoTellAICA = false;     // list CellLinkXsorted
        public static bool bDoTellAIC1 = true;
        public static bool bDoTellAIC2 = true; //true;
        public static bool bDoTellAIC2A = true; //true;

        public static bool bDoTellAIC3 = true; //true;
        public static bool bDoTellAIC4 = true;
        public static bool bDoTellAIC5 = false;      // list bilevel cells
        public static bool bDoTellAIC6 = false;      // multilevel cells

        public static bool bAddBilevelCellsToCellLinkXs = false;
        public static bool bAddMultilevelCellsToCellLinkXs = false;
        private static bool bWeakLinkStartsEndwithBilevel = true;

        enum CellLinkClass
        {
            Unknown = 0,
            Bilevel = 1,
            Bilocation = 2,
            Weak = 3,
            Multilevel = 4,
            Strong = 5
        }

        private class CellValue
        {
            private Cell _cell;
            private int _value;
            private CellLinkClass _cellLinkClass;
            public CellValue(Cell cell, int value, CellLinkClass cellLinkClass)
            {
                _cell = cell;
                _value = value;
                _cellLinkClass = cellLinkClass;
            }
            public Cell Cell { get { return _cell; } set { _cell = value; } }
            public int Value { get { return _value; } set { _value = value; } }
            public CellLinkClass CellLinkClass { get { return _cellLinkClass; } set { _cellLinkClass = value; } }

            public override bool Equals(object obj)
            {
                bool ret = Equals(obj as CellValue);
                return ret;
            }

            public bool Equals(CellValue obj)
            {
                bool ret = obj != null;
                ret &= obj.Cell.RowAndCol == this.Cell.RowAndCol;
                ret &= obj.Value == this.Value;
                ret &= obj.CellLinkClass == this.CellLinkClass;
                return ret;
            }

            public static bool operator ==(CellValue item1, CellValue item2)
            {
                if (object.ReferenceEquals(item1, item2)) { return true; }
                if ((object)item1 == null || (object)item2 == null) { return false; }
                return item1.Equals(item2);
            }

            public static bool operator !=(CellValue item1, CellValue item2)
            {
                return !(item1 == item2);
            }

            public override int GetHashCode()
            {
                int hashCode = 81 * Value + Cell.Location;
                return hashCode;
            }
        }

      
        // class CellLinkX extends class CellLink by adding _cellLinkClass
        // to specify whether the link is blevel or not
        //
        // note: a link goes 2 ways
        // from first cell to second cell and from second cell to first cell
        //
        // assign each link a unique code (id) as a function of firstCell, secondCell, Value
        // assign each link a direction 
        //  bilevel cells
        //   direction: 0 => firstValue to secondValue
        //   direction: 1 => secondValue to firstValue  
        //  non-bilevel cells
        //   direction: 0 => firstCell to SecondCell
        //   direction: 1 => secondCell to firstCell
        //

        const int direction0 = 0;
        const int direction1 = 1;

        private class CellLinkX : CellLink
        {
            private CellLinkClass _cellLinkClass;
            private BilocationLinkType _bilocationLinkType;
            private int _value2;
            private int _uniqueCode;
            private int _direction;
#if !NOT_PRE_ENCODE
            private string _indexEncoded;
            private string _descriptionStrongFirstCell;   // notv-[C1-C2]-w
            private string _descriptionWeakFirstCell;     // v-[C1-C2]-notw
            private string _descriptionStrong;            // [C1-C2]-w
            private string _descriptionWeak;              // [C1-C2]-notw
#endif

            public CellLinkX() : base()
            {
                //JWriteLine("CellLinkX constructor no parameters");
                CellLinkClass = CellLinkClass.Unknown;
                BilocationLinkType = BilocationLinkType.Unknown;
                _value2 = -1;
#if !NOT_PRE_ENCODE                
                _indexEncoded = "";
                _descriptionStrongFirstCell = "";
                _descriptionWeakFirstCell = "";
                _descriptionStrong = "";
                _descriptionWeak = "";
#endif
            }

            public CellLinkX(
                Cell firstCell,
                Cell secondCell,
                int value,
                int value2,
                CellLinkType cellLinkType,
                BilocationLinkType bilocationLinkType,
                CellLinkClass cellLinkClass,
                int direction) :
                base(
                    firstCell,
                    secondCell,
                    value,
                    cellLinkType)
            {
                //JWriteLine("CellLinkX constructor 4 parameters");
                CellLinkClass = cellLinkClass;
                BilocationLinkType = bilocationLinkType;
                Value2 = value2;
                UniqueCode =
                    (direction == direction0)
                    ? firstCell.Location + 128 * secondCell.Location + 128 * 128 * Value1
                    : secondCell.Location + 128 * firstCell.Location + 128 * 128 * Value1;
                Direction = direction;
#if !NOT_PRE_ENCODE                
                _indexEncoded = "";
                _descriptionStrongFirstCell = "";
                _descriptionWeakFirstCell = "";
                _descriptionStrong = "";
                _descriptionWeak = "";
#endif
            }

            public CellLinkClass CellLinkClass
            {
                get { return _cellLinkClass; }
                set { _cellLinkClass = value; }
            }

            public BilocationLinkType BilocationLinkType
            {
                get { return _bilocationLinkType; }
                set { _bilocationLinkType = value; }
            }

            public int Value1 { get { return Value; } set { Value = value; } }
            public int Value2 { get { return _value2; } set { _value2 = value; } }
            public int UniqueCode { get { return _uniqueCode; } set { _uniqueCode = value; } }
            public int Direction { get { return _direction; } set { _direction = value; } }
            public bool IsBilevelType
            {
                get
                {
                    return (_cellLinkClass == CellLinkClass.Bilevel) ||
                           (_cellLinkClass == CellLinkClass.Multilevel) ||
                           (_cellLinkClass == CellLinkClass.Strong);
                }
            }
#if !NOT_PRE_ENCODE                
            public string IndexEncoded { get { return _indexEncoded; } set { _indexEncoded = value; } }
            public string DescriptionStrongFirstCell { get { return _descriptionStrongFirstCell; } set { _descriptionStrongFirstCell = value; } } 
            public string DescriptionWeakFirstCell { get { return _descriptionWeakFirstCell; } set { _descriptionWeakFirstCell = value; } } 
            public string DescriptionStrong { get { return _descriptionStrong; } set { _descriptionStrong = value; } } 
            public string DescriptionWeak { get { return _descriptionWeak; } set { _descriptionWeak = value; } } 
                     
#endif
        }

        List<CellLinkX>? cellLinkXs = null;
        public bool ProcessAlternatingInferenceChains()
        {

            
            // string encodedCells = EncodeCellValuesAsText(0, _cells);
            // JWriteLine(encodedCells);
            // NewJournal();
            // DisplayKeysOfInterest();
            // InitializeCallTracker();
            bool bRet = ProcessAlternatingInferenceChainsMethod();
            //ReportCallTracker();
            return bRet;
        }

        public bool ProcessAlternatingInferenceChainsMethod()
        {

          

            TrackCall("ProcessAlternatingInferenceChainsMethod");
            // JWriteLine("ProcessAlternatingInferenceChains");

            cellLinkXs = new List<CellLinkX>();

            InitializeBilevelLinkConnections();

            //TestStrongWeakList();

            // find all bilevel cells
            List<Cell> bilevelCells = FindBilevelCells();

            // chains start at bilevel cells
            // no bilevel cells -> no chains
            if (bilevelCells.Count == 0)
            {
                return false;
            }

            JWriteLine(string.Format("{0} Bilevel Cells", bilevelCells.Count));
           
            for (int ii = 0; ii < bilevelCells.Count; ii++)
            {
                if (bDoTellAIC5)
                {
                    JWriteLine(String.Format("BilevelCell[{0}] {1}",
                        string.Format("{0}", ii).PadLeft(2),
                        EncodeBilevelCell(bilevelCells[ii])));
                }

                if (bAddBilevelCellsToCellLinkXs)
                {
                    int value1 = -1;
                    int value2 = -1;
                    bool bHasTwoValues = ObtainBilevelValues(bilevelCells[ii], ref value1, ref value2);
                    
                    int linkIndex1 = CreateCellLinkX(
                        bilevelCells[ii].Location,
                        bilevelCells[ii].Location,
                        value1,
                        value2,
                        CellLinkType.None,
                        BilocationLinkType.Unknown,
                        CellLinkClass.Bilevel,
                        direction0);

                    int linkIndex2 = CreateCellLinkX(
                        bilevelCells[ii].Location,
                        bilevelCells[ii].Location,
                        value1,
                        value2,
                        CellLinkType.None,
                        BilocationLinkType.Unknown,
                        CellLinkClass.Bilevel, 
                        direction1);
                }
            }
            
            List<Cell> multilevelCells = FindMultilevelCells();

            JWriteLine(string.Format("{0} Multilevel Cells", multilevelCells.Count));
           
            for (int ii = 0; ii < multilevelCells.Count; ii++)
            {
                if (bDoTellAIC6)
                {
                    JWriteLine(String.Format("MultilevelCell[{0}] {1}", 
                        string.Format("{0}", ii).PadLeft(2),
                        EncodeBilevelCell(multilevelCells[ii])));
                }
            

                if (bAddMultilevelCellsToCellLinkXs)
                {
                    for (int vv1 = 0; vv1 < 8; vv1 ++)
                    {
                        if (multilevelCells[ii].Maybe[vv1])
                        {
                            for (int vv2 = vv1 + 1; vv2 < 9; vv2++)
                            {
                            
                                if (multilevelCells[ii].Maybe[vv2])
                                { 
                                    int value1 = vv1;
                                    int value2 = vv2;

                                    if (bDoTellAIC)
                                    {
                                        JWriteLine(string.Format("Cell {0} {1} Value1 {2} Value2 {3}", 
                                            multilevelCells[ii].Location,
                                            multilevelCells[ii].RowAndCol,
                                            value1,
                                            value2));
                                    }
                        
                                    int linkIndex1 = CreateCellLinkX(
                                        multilevelCells[ii].Location,
                                        multilevelCells[ii].Location,
                                        value1,
                                        value2,
                                        CellLinkType.None,
                                        BilocationLinkType.Unknown,
                                        CellLinkClass.Multilevel,
                                        direction0);

                                    int linkIndex2 = CreateCellLinkX(
                                        multilevelCells[ii].Location,
                                        multilevelCells[ii].Location,
                                        value1,
                                        value2,
                                        CellLinkType.None,
                                        BilocationLinkType.Unknown,
                                        CellLinkClass.Multilevel, 
                                        direction1);
                                }
                            }
                        }
                    }
                }
            }

 

            PerformActionUnconditional(HasSharedValue);

            if (bDoTellAIC1)
            {
                JWriteLine(string.Format("{0} SharedValues", cellLinkXs.Count));
            }

            if (bDoTellAIC)
            {
                JWriteLine("\n**** Original CellLinkXs ****\n"); 

                JWriteLine(string.Format("{0} CellLinkXs elements", cellLinkXs.Count));
                for (int ii = 0; ii < cellLinkXs.Count; ii++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format("cellLinkXs[{0}]:", string.Format("{0}", ii).PadLeft(3)));
                    sb.Append(string.Format(" From {0} {1}",
                        string.Format("{0}", cellLinkXs[ii].FirstCell.Location).PadLeft(2),
                        cellLinkXs[ii].FirstCell.RowAndCol));
                    sb.Append(string.Format(" To {0} {1}",
                        string.Format("{0}", cellLinkXs[ii].SecondCell.Location).PadLeft(2),
                        cellLinkXs[ii].SecondCell.RowAndCol));
                    sb.Append(string.Format(" Value1 {0}", cellLinkXs[ii].Value1));
                    sb.Append(string.Format(" Value2 {0}",
                        (cellLinkXs[ii].Value2 == -1) ? "-" : string.Format("{0}", cellLinkXs[ii].Value2)));

                    sb.Append(string.Format(" Direction {0}", (cellLinkXs[ii].Direction == direction0) ? 0 : 1));
                    switch (cellLinkXs[ii].CellLinkClass)
                    {
                        case CellLinkClass.Bilocation:
                            sb.Append(string.Format(
                                " Bilocation {0}",
                                Enum.GetName(
                                    typeof(BilocationLinkType),
                                    cellLinkXs[ii].BilocationLinkType)));
                            if (cellLinkXs[ii].Value2 != -1)
                            {
                                sb.Append(" bilevel/multilevel cells");
                            }
                            break;
                        case CellLinkClass.Bilevel:
                            sb.Append(string.Format(" Bilevel"));
                            break;
                        case CellLinkClass.Weak:
                            sb.Append(string.Format(" Weak"));
                            break;  
                        case CellLinkClass.Strong:
                            sb.Append(string.Format(" Strong"));
                            break;                         
                    }
                    JWriteLine(sb.ToString());
                }
            }

            List<CellLinkX> cellLinkXsorted = cellLinkXs.OrderBy(o => o.FirstCell.RowAndCol).ToList();
            // just in case some method accesses cellLinkXs as a non-parameter
            cellLinkXs = cellLinkXsorted;
            
            if (bDoTellAICA)
            {
                // list CellLinkX elements and count by CellLinkClass
                int bilevelCount = 0;
                int bilocationCount = 0;
                int weakCount = 0;
                int multilevelCount = 0;
                int strongCount = 0;

                JWriteLine(string.Format("{0} CellLinkXsorted elements", cellLinkXs.Count));
                for (int ii = 0; ii < cellLinkXsorted.Count; ii++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format("cellLinkXsorted[{0}]:", string.Format("{0}", ii).PadLeft(3)));
                    sb.Append(string.Format(" From {0} {1}",
                        string.Format("{0}", cellLinkXsorted[ii].FirstCell.Location).PadLeft(2),
                        cellLinkXsorted[ii].FirstCell.RowAndCol));
                    sb.Append(string.Format(" To {0} {1}",
                        string.Format("{0}", cellLinkXsorted[ii].SecondCell.Location).PadLeft(2),
                        cellLinkXsorted[ii].SecondCell.RowAndCol));
                    sb.Append(string.Format(" Value1 {0}", cellLinkXsorted[ii].Value1));
                    sb.Append(string.Format(" Value2 {0}",
                        (cellLinkXs[ii].Value2 == -1) ? "-" : string.Format("{0}", cellLinkXsorted[ii].Value2)));

                    // JWriteLine(string.Format("{0} {1} {2}", 
                    //     cellLinkXs[ii].Value2,
                    //     (cellLinkXs[ii].Value2 == -1),
                    //     (cellLinkXs[ii].Value2 == -1) ? "-" : string.Format("{0}", cellLinkXsorted[ii].Value2)));

                    sb.Append(string.Format(" Direction {0}", (cellLinkXsorted[ii].Direction == direction0) ? 0 : 1));
                    switch (cellLinkXsorted[ii].CellLinkClass)
                    {
                        case CellLinkClass.Bilocation:
                            bilocationCount++;
                            sb.Append(string.Format(
                                " Bilocation {0}",
                                Enum.GetName(
                                    typeof(BilocationLinkType),
                                    cellLinkXsorted[ii].BilocationLinkType)));
                            if (cellLinkXsorted[ii].Value2 != -1)
                            {
                                sb.Append(" bilevel/multilevel cells");
                            }
                            break;
                        case CellLinkClass.Bilevel:
                            bilevelCount++;
                            sb.Append(string.Format(" Bilevel"));
                            break;
                        case CellLinkClass.Weak:
                            weakCount++;
                            sb.Append(string.Format(" Weak"));
                            break;
                        case CellLinkClass.Multilevel:
                            multilevelCount++;
                            sb.Append(string.Format(" Multilevel"));
                            break; 
                        case CellLinkClass.Strong:
                            strongCount++;
                            sb.Append(string.Format(" Strong"));
                            break;                                                     
                    }
                    JWriteLine(sb.ToString());
             
                }
                JWriteLine(string.Format("{0} Bilevel, {1} Bilocation, {2} Weak {3} Multilevel {4} Strong {5} Total",
                        bilevelCount, bilocationCount, weakCount, multilevelCount, strongCount, cellLinkXsorted.Count));
            }

#if !NOT_PRE_ENCODE
            for (int ii = 0; ii < cellLinkXsorted.Count; ii++)
            {
                cellLinkXsorted[ii].IndexEncoded = string.Format("{0}", ii).PadLeft(4);
                EncodeCellLinkXDescriptions(cellLinkXsorted[ii]);
                // JWriteLine(string.Format("Encodings for cellLinkx[{0}] {1}",
                //     string.Format("{0}", ii).PadLeft(4),
                //     EncodeCellLinkXByDirection(cellLinkXsorted[ii])));
                // DisplayCellLinkXDescriptions(cellLinkXsorted[ii]);
            }
#endif

            List<int> cellXLinksBilevel = new List<int>();
            List<int> cellXLinksBilocation = new List<int>();
            List<int> cellXLinksWeak = new List<int>();
            List<int> cellXLinksMultilevel = new List<int>();
            List<int> cellXLinksStrong = new List<int>();


            for (int ii = 0; ii < cellLinkXsorted.Count; ii++)
                {
                    switch (cellLinkXsorted[ii].CellLinkClass)
                    {
                        case CellLinkClass.Bilocation:
                            cellXLinksBilocation.Add(ii);
                            break;
                        case CellLinkClass.Bilevel:
                            cellXLinksBilevel.Add(ii);
                            break;
                        case CellLinkClass.Weak:
                            cellXLinksWeak.Add(ii);
                            break;
                        case CellLinkClass.Multilevel:
                            cellXLinksMultilevel.Add(ii);
                            break;
                        case CellLinkClass.Strong:
                            cellXLinksStrong.Add(ii);
                            break;
                    }

                }    

            JWriteLine(string.Format("{0} Bilevel, {1} Bilocation, {2} Weak {3} Multilevel {4} Strong" ,
                        cellXLinksBilevel.Count,
                        cellXLinksBilocation.Count,
                        cellXLinksWeak.Count,
                        cellXLinksMultilevel.Count,
                        cellXLinksStrong.Count
                        ));

            PrepChainFinding();

            List<Contradiction> contradictions = FindChains(
                cellXLinksBilevel, 
                cellXLinksBilocation, 
                cellXLinksWeak, 
                cellXLinksMultilevel,
                cellLinkXsorted);

            return (contradictions.Count != 0);   
        }             

  
        // do cells in set share a value

        private bool HasSharedValue(int[] cellSet)
        {
            TrackCall("HasSharedValue");

            if (bDoTellAIC)
            {
                JWriteLine(string.Format("HasSharedValue {0}", CellSetToString(cellSet)));
            }

            // count # of cells with each value
            for (int vv = 0; vv < 9; vv++)
            {
                List<int> cellsForValue = new List<int>();
                for (int ii = 0; ii < 9; ii++)
                {
                    if (_cells[cellSet[ii]].Maybe[vv])
                    {
                        cellsForValue.Add(ii);
                    }
                }

//#if NEW                
             
                // if there are only 2 cells with a given value, we have a strong link
                if (cellsForValue.Count == 2)
                {
                    // only 2 cells have the same value
                    CreateLinkForSharedValue(
                        cellSet[cellsForValue[0]],
                        cellSet[cellsForValue[1]],
                        vv,
                        CellLinkClass.Bilocation); 
                }
                else
                {
                    // more than 2 cells have the same value
                    for (int ii = 0;  ii < cellsForValue.Count - 1; ii++)
                    {
                        for (int jj = ii + 1; jj < cellsForValue.Count; jj++)
                        {
                            // Add Weak link only if it starts/ends in a bilevel cell   
                            if (!bWeakLinkStartsEndwithBilevel)
                            {
                                // no
                                CreateLinkForSharedValue(
                                    cellSet[cellsForValue[ii]],
                                    cellSet[cellsForValue[jj]],
                                    vv,
                                    CellLinkClass.Weak);
                            }
                            else
                            {
                                // yes
                                // is either the starting of ending cell a bilevel cell
                                if ((_cells[cellSet[cellsForValue[ii]]].ValueCount == 2) ||
                                    (_cells[cellSet[cellsForValue[jj]]].ValueCount == 2))
                                {
                                    // yes
                                    CreateLinkForSharedValue(
                                        cellSet[cellsForValue[ii]],
                                        cellSet[cellsForValue[jj]],
                                        vv,
                                        CellLinkClass.Weak);
                                }
                            }
                        }
                    } 
                }
//#endif 
#if OLD
                if (cellsForValue.Count == 2)
                {
                    CreateLinkForSharedValue(
                        cellSet[cellsForValue[0]],
                        cellSet[cellsForValue[1]],
                        vv,
                        CellLinkClass.Bilocation); 
                }
                else
                {
                    for (int ii = 0;  ii < cellsForValue.Count - 1; ii++)
                    {
                        for (int jj = ii + 1; jj < cellsForValue.Count; jj++)
                        {
                            CreateLinkForSharedValue(
                                cellSet[cellsForValue[ii]],
                                cellSet[cellsForValue[jj]],
                                vv,
                                CellLinkClass.Weak);
                        }
                    } 
                }
#endif                
            }
            return false;       // to continue to nextHasShared cellSet
        }

        private void CreateLinkForSharedValue(int index1, int index2, int value, CellLinkClass cellLinkClass)
        {
            TrackCall("CreateLinkForSharedValue");
            // determine BilocationLinkType
            Cell firstCell = _cells[index1];
            Cell secondCell = _cells[index2];

            BilocationLinkType bilocationLinkType = BilocationLinkType.Unknown;

            if (firstCell.Row == secondCell.Row)
            {
                // rows match, do boxes match
                if (firstCell.Box == secondCell.Box)
                {
                    bilocationLinkType = BilocationLinkType.BoxRow;
                }
                else
                {
                    bilocationLinkType = BilocationLinkType.Row;
                }
            }
            else if (firstCell.Column == secondCell.Column)
            {
                if (firstCell.Box == secondCell.Box)
                {   // columns match, do boxes
                    bilocationLinkType = BilocationLinkType.BoxColumn;
                }
                else
                {
                    bilocationLinkType = BilocationLinkType.Column;
                }
            }
            else
            {
                // column and row not match
                bilocationLinkType = BilocationLinkType.Box;
            }

            // if the start and end cells are both bilevel cells, then there will be two 
            // bilocation connection on both values in the cell

            int startValue1 = -1;
            int startValue2 = -1;
            bool bStartHasTwo = ObtainBilevelValues(
                _cells[index1], 
                ref startValue1, 
                ref startValue2);
            int endValue1 = -1;
            int endValue2 = -1;
            bool bEndHasTwo = ObtainBilevelValues(
                _cells[index2], 
                ref endValue1, 
                ref endValue2);

            bool bTwoConnections =
                (_cells[index1].ValueCount == 2) &&
                (_cells[index2].ValueCount == 2) &&
                (startValue1 == startValue2) &&
                (endValue1 == endValue2);

            int linkIndex1 = CreateCellLinkX(
                index1,
                index2,
                bTwoConnections ? startValue1 : value,
                bTwoConnections ? startValue2 : -1,
                CellLinkType.None,
                bilocationLinkType,
                cellLinkClass,
                direction0);

            int linkIndex2 = CreateCellLinkX(
                index1,
                index2,
                bTwoConnections ? startValue1 : value,
                bTwoConnections ? startValue2 : -1,
                CellLinkType.None,
                bilocationLinkType,
                cellLinkClass,
                direction1);

            if (bDoTellAIC)
            {
                JWriteLine(string.Format("Cells {0} and {1} share {2} {3}",
                    EncodeBilevelCell(_cells[index1]), EncodeBilevelCell(_cells[index2]),
                    cellLinkXs[cellLinkXs.Count - 1].Value1,
                    (cellLinkXs[cellLinkXs.Count - 1].Value2 < 0) ? "-" :
                        string.Format("{0}", cellLinkXs[cellLinkXs.Count - 1].Value2)));
            }
        }

        private int DoesCellLinkXExist(
            int firstIndex,
            int secondIndex,
            int value1,
            int value2,
            CellLinkType cellLinkType,
            BilocationLinkType bilicationLinkType,
            CellLinkClass cellLinkClass,
            int direction
        )
        {
            TrackCall("DoesCellLinkXExist");
            if (cellLinkXs == null)
            {
                return -1;
            }
            for (int ii = 0; ii < cellLinkXs.Count; ii++)
            {
                CellLinkX test = cellLinkXs[ii];
                if (
                    (test.FirstCell.Location == firstIndex) &&
                    (test.SecondCell.Location == secondIndex) &&
                    (test.Value1 == value1) &&
                    (test.Value2 == value2) &&
                    (test.CellLinkType == cellLinkType) &&
                    (test.BilocationLinkType == bilicationLinkType) &&
                    (test.CellLinkClass == cellLinkClass) &&
                    (test.Direction == direction)
                )
                {
                    return ii;
                }
            }
            return -1;
        }

        private int CreateCellLinkX(
            int firstIndex,
            int secondIndex,
            int value1,
            int value2,
            CellLinkType cellLinkType,
            BilocationLinkType bilicationLinkType,
            CellLinkClass cellLinkClass,
            int direction
        )
        {
            TrackCall("CreateCellLinkX");

            if (cellLinkXs == null)
            {
                return -1;
            }
            int cellLinkXindex = DoesCellLinkXExist(
                firstIndex,
                secondIndex,
                value1,
                value2,
                cellLinkType,
                bilicationLinkType,
                cellLinkClass,
                direction);
            if (cellLinkXindex != -1)
            {
                if (bDoTellAIC)
                {
                    JWriteLine(string.Format(
                        "CellLinkX From {0} To {1} Values {2}] {3} Direction {4} already exists {5}",
                        _cells[firstIndex].RowAndCol,
                        _cells[secondIndex].RowAndCol,
                        value1,
                        value2,
                        direction,
                        cellLinkXindex));
                }
                return cellLinkXindex;
            }

            CellLinkX newCellLinkX = new CellLinkX(
                _cells[firstIndex],
                _cells[secondIndex],
                value1,
                value2,
                cellLinkType,
                bilicationLinkType,
                cellLinkClass,
                direction);

            cellLinkXs.Add(newCellLinkX);


            if (bDoTellAIC)
            {
                JWriteLine(string.Format(
                    "CellLinkX[{5}] From {0} To {1} Values {2}] {3} Direction {4}",
                    _cells[firstIndex].RowAndCol,
                    _cells[secondIndex].RowAndCol,
                    value1,
                    value2,
                    direction,
                    cellLinkXs.Count - 1));
            }
            return cellLinkXs.Count - 1;
        }
     
        private string CellSetToString(int[] cellSet)
        {
            TrackCall("CellSetToString");
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < 9; ii++)
            {
                sb.Append(string.Format(" {0}", _cells[cellSet[ii]].RowAndCol));
            }
            return sb.ToString();
        }

        private string EncodeCellLinkX(CellLinkX cellLinkX)
        {
            TrackCall("EncodeCellLinkX");
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("From {0} {1} ", cellLinkX.FirstCell.Location, cellLinkX.FirstCell.RowAndCol));
            sb.Append(string.Format("To {0} {1} ", cellLinkX.SecondCell.Location, cellLinkX.SecondCell.RowAndCol));
            sb.Append(string.Format("Value1 {0} Value2 {1} ", cellLinkX.Value1, cellLinkX.Value2));
            sb.Append(string.Format("{0} {1} {2} ",
                Enum.GetName(typeof(CellLinkType), cellLinkX.CellLinkType),
                Enum.GetName(typeof(BilocationLinkType), cellLinkX.BilocationLinkType),
                Enum.GetName(typeof(CellLinkClass), cellLinkX.CellLinkClass)));
            sb.Append(string.Format("Direction {0}", cellLinkX.Direction));
            return sb.ToString();
        }      
    }
}
