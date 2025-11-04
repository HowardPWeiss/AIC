using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private static bool bDoTellMedusa = false;
        private string color1 = "LightGreen";
        private string color2 = "LightBlue";


        private static bool bDoTellME = false;
        private static bool bDoTellFind = false;
        private static bool bDoTellMatch = false;
        private static bool bDoTellCombine = false;
        private static bool bDoTellFindStart = false;
        // perform routine for given cell set
        // return to continue processing next cellset
        private bool HasBilocationPair(int[] cellSet)
        {   
            // StringBuilder sb = new StringBuilder();
            // for (int ii = 0; ii < 9; ii++)
            // {
            //     sb.Append(string.Format(" {0}", _cells[cellSet[ii]].RowAndCol));
            // }
            // Debug.WriteLine(string.Format("cellSet {0}", sb.ToString()));

            for (int vv = 0; vv < 9; vv++)
            {
                int countForValue  = 0;
                int firstCellWithValue = -1;
                int secondCellWithValue = -1;

                for (int ii = 0; ii < 9; ii++)
                {
                    int cellIndex = cellSet[ii];
                    if (_cells[cellIndex].Maybe[vv])
                    {
                        countForValue++;
                        if (firstCellWithValue == -1)
                        {
                            firstCellWithValue = cellSet[ii];
                        }
                        else
                        {
                            secondCellWithValue = cellSet[ii];
                        }
                    }
                }

                // Debug.WriteLine(string.Format(" Value {0} first {1} {2}",
                //         vv,
                //         (firstCellWithValue == -1) ? "<>" : _cells[firstCellWithValue].RowAndCol,
                //         (secondCellWithValue == -1) ? "<>" : _cells[secondCellWithValue].RowAndCol));

                if (countForValue == 2)
                {
                    // exclude the case where both the start and end cells are
                    // bilevel cells with the same values

                    bool bMatchValues = true;
                    for (int qq = 0; (qq < 9) && bMatchValues; qq++)
                    {
                        bMatchValues = 
                            _cells[firstCellWithValue].Maybe[qq] ==
                            _cells[secondCellWithValue].Maybe[qq];
                    }

                    bool bDuplicateCells = bMatchValues &&
                        (_cells[firstCellWithValue].ValueCount == 2) &&
                        (_cells[secondCellWithValue].ValueCount == 2);

                    if (!bMatchValues && !bDuplicateCells)
                    {
                        if (bDoTellFindStart)
                        {
                            StringBuilder sb1 = new StringBuilder();
                            for (int ii = 0; ii < 9; ii++)
                            {
                                sb1.Append(string.Format(" {0}", _cells[cellSet[ii]].RowAndCol));
                            }
                            string cellSetDescriptor = sb1.ToString();

                            Debug.WriteLine(string.Format("cellSet{0} Value {1} at {2} {3}",
                                cellSetDescriptor, vv, 
                                _cells[firstCellWithValue].RowAndCol,
                                _cells[secondCellWithValue].RowAndCol));
                        }
        
                        BilocationPair bp =  new BilocationPair(
                            firstCellWithValue, 
                            secondCellWithValue, 
                            vv);
                        bilocationPairs.Add(bp);
                    }
                }
            }
            return false;
        }

        public bool ProcessMedusa3D()
        {
            List<Cell> bilevelCells = FindBilevelCells();
            //DisplayBilevelCells(bilevelCells);
            List<CellLink> bilevelStrongLinks = FindStrongBilevelLinks(bilevelCells);
            InitializeBilevelLinkConnections(
                    bilevelCells,
                    bilevelStrongLinks);

#if TEST_COLORING
            // test coloring
            for (int ii = 0; ii < 81; ii++)
            {
                if (_cells[ii].Maybe[0])
                {
                    _cells[ii].Background[0] = "Red";
                }
                if (_cells[ii].Maybe[1])
                {
                    _cells[ii].Background[1] = "Orange";
                }
                if (_cells[ii].Maybe[2])
                {
                    _cells[ii].Background[2] = "Yellow";
                }
                if (_cells[ii].Maybe[3])
                {
                    _cells[ii].Background[3] = "Green";
                }
                if (_cells[ii].Maybe[4])
                {
                    _cells[ii].Background[4] = "Blue";
                }
                if (_cells[ii].Maybe[5])
                {
                    _cells[ii].Background[5] = "Indigo";
                }
                if (_cells[ii].Maybe[6])
                {
                    _cells[ii].Background[6] = "Violet";
                }
                if (_cells[ii].Maybe[7])
                {
                    _cells[ii].Background[7] = "Magenta";
                }
                if (_cells[ii].Maybe[8])
                {
                    _cells[ii].Background[8] = "Cyan";
                }
            }
            return true;
#endif            
            return Medusa3DRules();
        }

        public class FoundCell
        {

            public enum LinkTypeEnum
            {
                Unknown,
                Bicolor,
                BiLocation
            };
            private int _index;
            private int _value;
            private LinkTypeEnum _linkType;
            private string _color;
            private FoundCell? _precursor;
            private bool _edge;
            
            public FoundCell()
            {
                _index = -1;
                _value = -1;
                _linkType = LinkTypeEnum.Unknown;
                _color = "White";
                _precursor = null;
                _edge = false;
            }

            public FoundCell(
                int index, 
                int value, 
                LinkTypeEnum linkType, 
                string color,
                FoundCell precursor,
                bool edge)
            {
                _index = index;
                _value = value;
                _linkType = linkType;
                _color = color;
                _precursor = precursor;
                _edge = edge;
            }

            public int Index {get { return _index; } set { _index = value; } }
            public int Value {get { return _value; } set { _value = value; } }
            public LinkTypeEnum LinkType { get { return _linkType; } set { _linkType = value; } }
            public string Color { get { return _color;} set { _color = value; } }
            public FoundCell? Precursor { get { return _precursor; } set {_precursor = value; } }
            public bool Edge { get  { return _edge; } set { _edge = value;}}
        }

        private bool bVerbose = false;
        
        private string EncodeFoundCell(FoundCell foundCell)
        {
            string ret = "";
            if (bDoTellFind && bVerbose)
            {
                ret = string.Format(
                    "IsDuplicate FoundCell Index {0} {1} Value {2} Color {3} LinkType {4} Precursor {5} {6}",
                    foundCell.Index,
                    _cells[foundCell.Index].RowAndCol,
                    foundCell.Value,
                    foundCell.Color,
                    Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCell.LinkType),
                    (foundCell.Precursor == null) ? "<null>" : foundCell.Precursor.Index,
                    (foundCell.Precursor == null) ? "<null>" : _cells[foundCell.Precursor.Index].RowAndCol);
            }
            return ret;
        }

        private string EncodeFoundCellAndFoundCells(FoundCell foundCell, int ii, List<FoundCell> foundCells)
        {
            string ret ="";
            if (bDoTellFind && bVerbose)
            {
                StringBuilder sb = new StringBuilder();
                sb.AppendLine(string.Format("Compare {0}:", ii));
                sb.AppendLine(string.Format(" foundCell.Value {0} foundCells[{1}].Value {2}",
                    foundCell.Value, ii, foundCells[ii].Value));
                sb.AppendLine(string.Format(" foundCell.Color {0} foundCells[{1}].Color {2}",
                    foundCell.Color, ii, foundCells[ii].Color));
                sb.AppendLine(string.Format(" foundCell.LinkType {0} foundCells[{1}].LinkType {2}",
                    Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCell.LinkType),
                    ii,
                    Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCells[ii].LinkType)));
                sb.AppendLine(string.Format(" foundCell.Index {0} {1} foundCells[{2}].Index {3} {4}",
                    foundCell.Index,
                    _cells[foundCell.Index].RowAndCol,
                    ii,
                        foundCells[ii].Index,
                        _cells[foundCells[ii].Index].RowAndCol));
                
                if (foundCells[ii].Precursor != null)
                {
                    sb.AppendLine(string.Format(" foundCell.Precursor.Index {0} {1} foundCells[{2}].Precursor.Index {3} {4}",
                        foundCell.Precursor.Index,
                        _cells[foundCell.Precursor.Index].RowAndCol,
                        ii, 
                        foundCells[ii].Precursor.Index,
                        _cells[foundCells[ii].Precursor.Index].RowAndCol));
                }
                else
                {
                    sb.AppendLine(string.Format(" foundCells[{0}].Precursor is <null>", ii));
                } 
                ret = sb.ToString();
            }
            return ret;
        }

        private bool IsDuplicateFoundCell(FoundCell foundCell, List<FoundCell> foundCells)
        {
            if (bDoTellCombine)
            {
                string encodedFoundCell = EncodeFoundCell(foundCell);
                if (encodedFoundCell != "")
                {
                    Debug.WriteLine(string.Format(">{0}", encodedFoundCell));
                }
            }
         
            if (foundCells.Count == 0)
            {
                if (bDoTellCombine)
                {
                    Debug.WriteLine(">Unique FoundCell - empty foundCells");
                }
                return false;
            }

            for (int ii = 0; ii < foundCells.Count; ii++)
            {
                bool bDuplicate = true;
              
 
                // foundCell could be a forward or a reverse duplicate
                // forward duplicate has matching Index and Precursor.Index
                // reverse duplicate has reverse Index and Precursor.Index

                int forwardIndex = foundCells[ii].Index;
                int reverseIndex = (foundCells[ii].Precursor != null) ? foundCells[ii].Precursor.Index : -1;

                bool bPossibleForwardDuplicate = 
                    (foundCell.Index == forwardIndex) && (foundCell.Precursor.Index == reverseIndex);
                bool bPossibleReverseDuplicate = 
                    (foundCell.Index == reverseIndex) && (foundCell.Precursor.Index == forwardIndex);
                if (bDoTellCombine && bVerbose)
                {
                    Debug.WriteLine(string.Format(
                        ">Possible: Forward {0} Reverse {1} foundCell Index {2} PrecursorIndex {3} foundCells[{4}] Index {5} Precursor Index {6}",
                        bPossibleForwardDuplicate, 
                        bPossibleReverseDuplicate, 
                        foundCell.Index, 
                        foundCell.Precursor.Index, 
                        ii, 
                        forwardIndex, 
                        reverseIndex));
                }

                if (bPossibleForwardDuplicate || bPossibleReverseDuplicate)
                {
                    if (bDoTellCombine && bVerbose)
                    {
                        Debug.Write(string.Format(">{0}", EncodeFoundCellAndFoundCells(foundCell, ii, foundCells)));
                    }

                    bDuplicate =
                        ((foundCell.Value == foundCells[ii].Value) &&
                         (foundCell.LinkType == foundCells[ii].LinkType));

                    if (bDoTellCombine && bVerbose)
                    {
                        if (bPossibleForwardDuplicate)
                        {
                            Debug.WriteLine(string.Format(">Value and Link match"));
                        }
                    }
            

                    bool bColorsMatch = false;
                    if (bPossibleForwardDuplicate)
                    {
                        bColorsMatch = (foundCell.Color == foundCells[ii].Color);
                        if (bDoTellCombine && bVerbose)
                        {
                            Debug.WriteLine(string.Format(">PossibleForwardDuplicate Match {0} {1} {2}",
                                bColorsMatch, foundCell.Color, foundCells[ii].Color));
                        }
                    }

                    if (bPossibleReverseDuplicate)
                    {
                        string otherColor = (foundCells[ii].Color == color1) ? color2 : color1;
                        bColorsMatch = (foundCell.Color == otherColor);
                        if (bDoTellCombine && bVerbose)
                        {
                            Debug.WriteLine(string.Format(">PossibleReverse Match {0} {1} {2}",
                                bColorsMatch, foundCell.Color, otherColor));
                        }
                    }

                    if (bDoTellCombine && bVerbose)
                    {
                        Debug.WriteLine(string.Format(">Colors {0}Match", bColorsMatch ? "" : "do not "));
                    }
                    
                    bDuplicate &= bColorsMatch;
                }
                else
                {
                    // Indices mismatch  determine whether the index is already in use in foundCells", ii));

                    // check
                    // the connection is a bilocation
                    // the index of the found cell is bicolor
                    // the index of the cell in the found cell list is also bicolor

                    FoundCell.LinkTypeEnum precursorLinkType = (foundCells[ii].Precursor != null) ? foundCells[ii].Precursor.LinkType : FoundCell.LinkTypeEnum.Unknown;
                    int precursorCellIndex = (foundCells[ii].Precursor != null) ? foundCells[ii].Precursor.Index : -1;
                    string precursorCellName = (foundCells[ii].Precursor != null) ? _cells[foundCells[ii].Precursor.Index].RowAndCol : "<unknown>"; 
                    if (bDoTellCombine)
                    {
                        Debug.WriteLine(string.Format(
                            ">foundCell Index {0} {1} Link {2} foundCells[{3}] index {4} {5} Link {6}",
                            foundCell.Index, _cells[foundCell.Index].RowAndCol, foundCell.LinkType,
                            ii,
                            precursorCellIndex, precursorCellName, precursorLinkType));
                    }
                   
                    //if (foundCell.LinkType ==  FoundCell.LinkTypeEnum.BiLocation)
                    {
                        if (precursorLinkType == foundCell.LinkType)
                        {
                            // this should be a duplicate

                            bDuplicate =
                                ((foundCell.Value == foundCells[ii].Value) &&
                                (foundCell.Color == foundCells[ii].Color) && 
                                (foundCell.LinkType == foundCells[ii].LinkType));
                            if (foundCells[ii].Precursor != null)
                            {
                                bDuplicate &=
                                (((foundCell.Index == foundCells[ii].Index) &&
                                (foundCell.Precursor.Index == foundCells[ii].Precursor.Index)) ||
                                ((foundCell.Index == foundCells[ii].Precursor.Index) &&
                                (foundCell.Precursor.Index == foundCells[ii].Index)));
                            }
                            else
                            {
                                bDuplicate &=
                                    (foundCell.Index == foundCells[ii].Index);
                            }  
                        } 
                        else
                        {
                            bDuplicate = false;                                  
                        }
                    }
                }

                if (bDuplicate)
                {
                    if (bDoTellCombine && bVerbose)
                    {
                        Debug.WriteLine(">Duplicate FoundCell");
                    }
                    return true;
                }        
            }


            if (bDoTellCombine && bVerbose)
            {
                Debug.WriteLine(">Unique FoundCell");
            }
            return false;
        }

        private bool AddUniqueFoundCell(FoundCell foundCell, List<FoundCell> foundCells)
        {
            if (!IsDuplicateFoundCell(foundCell, foundCells))
            {
                foundCells.Add(foundCell);
                if (bDoTellCombine)
                {
                    if (foundCell.Precursor != null)
                    {
                        Debug.WriteLine(string.Format(
                            ">Added {0} {1} to {2} {3} {4} value {5} color {6}{7}",
                            foundCell.Index,
                            _cells[foundCell.Index].RowAndCol,
                            foundCell.Precursor.Index,
                            _cells[foundCell.Precursor.Index].RowAndCol,
                            Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCell.LinkType),
                            foundCell.Value,
                            foundCell.Color,
                            string.Format(" previous color {0}", foundCell.Precursor.Color)));
                    }
                    else
                    {
                        Debug.WriteLine(string.Format(
                            ">Added {0} {1} to {2} {3} {4} value {5} color {6}{7}",
                            foundCell.Index,
                            _cells[foundCell.Index].RowAndCol,
                            "<null>",
                            "<unknown>",
                            Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCell.LinkType),
                            foundCell.Value,
                            foundCell.Color,
                            string.Format(" previous color \"<unknown>\"")));

                    }
                }
                return true;
            
            }
            return false;
        }

        public bool bThisCase = false;

        enum BilocationLinkType
        {
            Unknown,
            Box,
            Column,
            Row,
            BoxColumn,
            BoxRow
        };
      

        private class BilocationCell
        {
            private int _index;    // index of the found bilocation cell
            private int _origin;   // index of other cell in the bilocation pair
            private BilocationLinkType _linkType;  // row, column, box, boxrow,  boxcolumn
            private int _value;     // shared value
            public BilocationCell()
            {
                _index = -1;
                _origin = -1;
                _linkType = BilocationLinkType.Unknown;
                _value = -1;
            }
            public BilocationCell(int index, int origin, BilocationLinkType linkType, int value)
            {
                _index = index;
                _origin = origin;
                _linkType = linkType;
                _value = value;
            }
            public int Index { get { return _index; } set { _index = value; } }
            public int Origin { get { return _origin; } set { _origin = value; } }
            public BilocationLinkType LinkType { get { return _linkType; } set { _linkType = value; } }
            public int Value { get { return _value;} set { _value = value; } }
        }

        // find bilocation cells for bicolor cell with index cellIndex and value value
        // a bilocation cell can be in the same row, column or box and the origin
        // and is the only cell in the row, column or box with the same value
        // as the origin cellreturn null;
        // a cell in the same box can also be in the same row or column 
        private List<BilocationCell> FindBilocationCells(FoundCell foundCell, bool bExcludeBilevel)
        {
            if (bDoTellMatch)
            {
                Debug.WriteLine(string.Format("START FindBilocationCells found Cell {0} {1} ExcludeBilevel {2}",
                    foundCell.Index, _cells[foundCell.Index].RowAndCol, bExcludeBilevel));
            }
            List<BilocationCell> ret = new List<BilocationCell>();

            string foundCellColor = foundCell.Color;
            
            int matchingBoxCount = 0;
            int matchingRowCount = 0;
            int matchingColumnCount = 0;
            int matchingBoxIndex = -1;
            int matchingRowIndex = -1;
            int matchingColumnIndex = -1;

            int row = _cells[foundCell.Index].Row;
            int column = _cells[foundCell.Index].Column;
            int boxRow = row / 3;
            int boxCol = column / 3;

            if (bDoTellMatch)
            {
                Debug.WriteLine(string.Format("row {0} column {1} boxRow {2} boxColumn {3}",
                    row, column, boxRow, boxCol));
            }
             if(bDoTellMatch)
            {
                Debug.WriteLine(string.Format("FoundCell {0} {1}", foundCell.Index, EncodeBilevelCell(_cells[foundCell.Index])));
            }

            for (int idx = 0; idx < 9; idx++)
            {
                int index = 9 * row + idx ;
                if (index != foundCell.Index)
                {
                    if (!(bExcludeBilevel && (_cells[index].ValueCount == 2)))
                    {
                        if (bDoTellMatch)
                        {
                            Debug.WriteLine(string.Format("Row idx {0} index {1} {2} Row {3}", 
                                idx, index, EncodeBilevelCell(_cells[index]), _cells[index].Row));
                            Debug.WriteLine(string.Format("Matching Row {0} {1} {1}.Matching[{2}] {3}",
                                index, 
                                _cells[index].RowAndCol, 
                                foundCell.Value, 
                                _cells[index].Maybe[foundCell.Value]));
                        }
                        if (_cells[index].Maybe[foundCell.Value])
                        {
                            if (bDoTellMatch)
                            {
                                Debug.WriteLine(string.Format("Matching Row: Row idx {0} index {1} {2} has value {3} {4}",
                                    idx, index, EncodeBilevelCell(_cells[index]), foundCell.Value, _cells[index].Maybe[foundCell.Value]));
                            }
                            matchingRowCount++;
                            matchingRowIndex = index;
                        } 
                    }
                }
                index = 9 * idx + column;
                if (index != foundCell.Index)
                {
                    if (!(bExcludeBilevel && (_cells[index].ValueCount == 2)))
                    {
                        if (bDoTellMatch)
                        {
                            Debug.WriteLine(string.Format("Column idx {0} index {1} {2} Column {3}", 
                            idx, index, EncodeBilevelCell(_cells[index]), _cells[index].Column));
                            Debug.WriteLine(string.Format("Matching Column {0} {1} {1}.Matching[{2}] {3}",
                                index, 
                                _cells[index].RowAndCol, 
                                foundCell.Value, 
                                _cells[index].Maybe[foundCell.Value]));
                        }
                        if (_cells[index].Maybe[foundCell.Value])
                        {
                            if (bDoTellMatch)
                            {
                                Debug.WriteLine(string.Format("Matching Column: Column idx {0} index {1} {2} has value {3} {4}",
                                    idx, index, EncodeBilevelCell(_cells[index]), foundCell.Value, _cells[index].Maybe[foundCell.Value]));
                            }
        
                            matchingColumnCount++;
                            matchingColumnIndex = index;
                        }
                    }
                }
                int inBoxCol = idx % 3;
                int inBoxRow = idx / 3;
                index = 9 * ( 3 * boxRow +  inBoxRow) + 3 * boxCol + inBoxCol;
                if (index != foundCell.Index)
                {
                    if (!(bExcludeBilevel && (_cells[index].ValueCount == 2)))
                    {
                        if (bDoTellMatch)
                        {
                            Debug.WriteLine(string.Format("Box idx {0} index {1} {2} Box {3}", 
                                idx, index, EncodeBilevelCell(_cells[index]), _cells[index].Box));
                            Debug.WriteLine(string.Format("Matching Box {0} {1} {1}.Matching[{2}] {3}",
                                index, 
                                _cells[index].RowAndCol, 
                                foundCell.Value, 
                                _cells[index].Maybe[foundCell.Value]));
                        }
                        if (_cells[index].Maybe[foundCell.Value])
                        {
                            if (bDoTellMatch)
                            {
                                Debug.WriteLine(string.Format("Box idx {0} index {1} {2} has value {3} {4}",
                                    idx, index, EncodeBilevelCell(_cells[index]), foundCell.Value, _cells[index].Maybe[foundCell.Value]));
                            }
        
                            matchingBoxCount++;
                            matchingBoxIndex = index;
                        }
                    }
                }
            }
            
            if (bDoTellMatch)
            {
                Debug.WriteLine(string.Format(
                    "Origin {0} {1} Value {2} Counts Row {3} Column {4} Box {5} Indices Row {6} {7} Column {8} {9} Box {10} {11}",
                    foundCell.Index,
                    EncodeBilevelCell(_cells[foundCell.Index]),
                    foundCell.Value,
                    matchingRowCount,
                    matchingColumnCount,
                    matchingBoxCount,
                    matchingRowIndex,
                    (matchingRowIndex != -1) ? _cells[matchingRowIndex].RowAndCol : "",
                    matchingColumnIndex,
                    (matchingColumnIndex != -1) ? _cells[matchingColumnIndex].RowAndCol : "",
                    matchingBoxIndex,
                    (matchingBoxIndex != -1) ? _cells[matchingBoxIndex].RowAndCol : ""));
            }

            // do we have a single bilocation pair
            BilocationLinkType linkType = BilocationLinkType.Unknown;
            int bilocationIndex = -1;
            if ((matchingRowCount == 1) && (matchingColumnCount != 1) && (matchingBoxCount != 1)) 
            {
                linkType = BilocationLinkType.Row;
                bilocationIndex = matchingRowIndex;
            } 
            if ((matchingRowCount != 1) && (matchingColumnCount == 1) && (matchingBoxCount != 1)) 
            {
                linkType = BilocationLinkType.Column;
                bilocationIndex = matchingColumnIndex;
            }
            if ((matchingRowCount != 1) && (matchingColumnCount != 1) && (matchingBoxCount == 1)) 
            {
                linkType = BilocationLinkType.Box;
                bilocationIndex = matchingBoxIndex;
            } 
            if ((matchingRowCount == 1) && (matchingColumnCount != 1) && (matchingBoxCount == 1)) 
            {
                if (matchingRowIndex == matchingBoxIndex)
                {
                    linkType = BilocationLinkType.BoxRow;
                    bilocationIndex = matchingBoxIndex;
                }
            }
            if ((matchingRowCount != 1) && (matchingColumnCount == 1) && (matchingBoxCount == 1)) 
            {
                if (matchingColumnIndex == matchingBoxIndex)
                {
                    linkType = BilocationLinkType.BoxColumn;
                    bilocationIndex = matchingBoxIndex;
                }
            } 


            if (linkType != BilocationLinkType.Unknown)
            {
                BilocationCell bilocationCell = new BilocationCell(
                    bilocationIndex,
                    foundCell.Index,
                    linkType,
                    foundCell.Value);
                ret.Add(bilocationCell);
                if (bDoTellMatch)
                {
                    Debug.WriteLine(string.Format("Add single {0}", EncodeBilocationCell(bilocationCell)));
                }                  
            }

            // do we have two bilocation pairs
            BilocationLinkType linkType1 = BilocationLinkType.Unknown;
            int bilocationIndex1 = -1;
            BilocationLinkType linkType2 = BilocationLinkType.Unknown;
            int bilocationIndex2 = -1;
            if ((matchingRowCount == 1) && (matchingColumnCount == 1) && (matchingBoxCount != 1)) 
            {
                linkType1 = BilocationLinkType.Row;
                bilocationIndex1 = matchingRowIndex;
                linkType2 = BilocationLinkType.Column;
                bilocationIndex2 = matchingColumnIndex;
            } 
            if ((matchingRowCount == 1) && (matchingColumnCount != 1) && (matchingBoxCount == 1)) 
            {
                if (matchingRowIndex != matchingBoxIndex)
                {
                    linkType1 = BilocationLinkType.Row;
                    bilocationIndex1 = matchingRowIndex;
                    linkType2 = BilocationLinkType.Box;
                    bilocationIndex2 = matchingBoxIndex;
                }
            }
            if ((matchingRowCount != 1) && (matchingColumnCount == 1) && (matchingBoxCount == 1)) 
            {
                if (matchingColumnIndex != matchingBoxIndex)
                {
                    linkType1 = BilocationLinkType.Column;
                    bilocationIndex1 = matchingColumnIndex;
                    linkType2 = BilocationLinkType.Box;
                    bilocationIndex2 = matchingBoxIndex;
                }
            } 
            
            if ((linkType1 != BilocationLinkType.Unknown) &&
                (linkType2 != BilocationLinkType.Unknown))
            {
                BilocationCell bilocationCell1 = new BilocationCell(
                    bilocationIndex1,
                    foundCell.Index,
                    linkType1,
                    foundCell.Value);
                ret.Add(bilocationCell1); 
                if (bDoTellMatch)
                {
                    Debug.WriteLine(string.Format("Add double {0}", EncodeBilocationCell(bilocationCell1)));                  
                }
                BilocationCell bilocationCell2 = new BilocationCell(
                    bilocationIndex2,
                    foundCell.Index,
                    linkType2,
                    foundCell.Value);
                ret.Add(bilocationCell2);  
                if (bDoTellMatch)
                {
                    Debug.WriteLine(string.Format("Add double {0}", EncodeBilocationCell(bilocationCell2)));
                }                                                         
            }

            // do we have three indices
            if ((matchingRowCount == 1) && (matchingColumnCount == 1) && (matchingBoxCount == 1)) 
            {
                if ((matchingRowIndex != matchingColumnIndex) &&
                     (matchingRowIndex != matchingBoxIndex) &&
                     (matchingColumnIndex != matchingBoxIndex))
                {
                    // all 3 indices are different
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine("Row Column and Box");
                    }
                    BilocationCell bilocationCell1 = new BilocationCell(
                        matchingRowIndex,
                        foundCell.Index,
                        BilocationLinkType.Row,
                        foundCell.Value);
                    ret.Add(bilocationCell1); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format("Add triple {0}", EncodeBilocationCell(bilocationCell1)));         
                    }
                    BilocationCell bilocationCell2 = new BilocationCell(
                        matchingColumnIndex,
                        foundCell.Index,
                        BilocationLinkType.Column,
                        foundCell.Value);
                    ret.Add(bilocationCell2); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format("Add triple {0}", EncodeBilocationCell(bilocationCell2)));   
                    }
                    BilocationCell bilocationCell3 = new BilocationCell(
                        matchingBoxIndex,
                        foundCell.Index,
                        BilocationLinkType.Box,
                        foundCell.Value);
                    ret.Add(bilocationCell3);
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format("Add triple {0}", EncodeBilocationCell(bilocationCell3)));                                  
                    }
                }
                if ((matchingRowIndex != matchingColumnIndex) &&
                     (matchingColumnIndex == matchingBoxIndex))
                {
                    // column and box are the same
                    // we have a Row and a BoxColumn
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine("Row and BoxColumn");
                    }
                    BilocationCell bilocationCell1 = new BilocationCell(
                        matchingRowIndex,
                        foundCell.Index,
                        BilocationLinkType.Row,
                        foundCell.Value);
                    ret.Add(bilocationCell1); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format(
                            "Add double Row and BoxColumn {0}", EncodeBilocationCell(bilocationCell1))); 
                    }        
                    BilocationCell bilocationCell2 = new BilocationCell(
                        matchingColumnIndex,
                        foundCell.Index,
                        BilocationLinkType.BoxColumn,
                        foundCell.Value);
                    ret.Add(bilocationCell2); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format(
                            "Add double Row and BoxColumn {0}", EncodeBilocationCell(bilocationCell2)));   
                    }
                }
                if ((matchingRowIndex != matchingColumnIndex) &&
                     (matchingRowIndex == matchingBoxIndex))
                {
                    // row and box are the same
                    // we have a Column and a BoxRow
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine("Column and BoxRow");
                    }
                    BilocationCell bilocationCell1 = new BilocationCell(
                        matchingColumnIndex,
                        foundCell.Index,
                        BilocationLinkType.Column,
                        foundCell.Value);
                    ret.Add(bilocationCell1); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format(
                            "Add double Column and BowRow {0}", EncodeBilocationCell(bilocationCell1)));         
                    }
                    BilocationCell bilocationCell2 = new BilocationCell(
                        matchingRowIndex,
                        foundCell.Index,
                        BilocationLinkType.BoxRow,
                        foundCell.Value);
                    ret.Add(bilocationCell2); 
                    if (bDoTellMatch)
                    {
                        Debug.WriteLine(string.Format(
                            "Add double Column and BoxRow {0}", EncodeBilocationCell(bilocationCell2)));
                    }
                }
            } 

            // report
            if (bDoTellMatch)
            {
                Debug.WriteLine(string.Format("Found {0} BilocationCells", ret.Count));
                for (int ii = 0; ii < ret.Count; ii++)
                {
                    Debug.WriteLine(string.Format("[{0}] {1}",
                        ii, EncodeBilocationCell(ret[ii])));
                }
            }

            if (bDoTellMatch)
            {
                Debug.WriteLine(string.Format("  END FindBilocationCells found Cell {0} {1} ExcludeBilevel {2}",
                    foundCell.Index, _cells[foundCell.Index].RowAndCol, bExcludeBilevel));
            }

            return ret;
        }
        private List<BilocationCell> EliminateColoredBilocationCells(List<BilocationCell> bilocationCells, List<FoundCell> foundCells)
        {
            // a complication is that a given cell can appear in the found list with multiple value
            // be certain to match bilocatopmCell with foundCell with same value
            List<BilocationCell> uncoloredBilocationCells = new List<BilocationCell>();

            for (int ii = 0; ii < bilocationCells.Count; ii++)
            {
                int indexInBilocationCells = ii;
                int indexInFoundCells = -1;
                bool bFoundInFoundCells = false;
                // is the index cell in the list of found cells
                for (int jj = 0; (jj < foundCells.Count) && (!bFoundInFoundCells); jj++)
                {
                    bFoundInFoundCells =
                        (bilocationCells[ii].Index == foundCells[jj].Index)  &&
                        (bilocationCells[ii].Value == foundCells[jj].Value);
                    indexInFoundCells = jj;
                }
                if (bFoundInFoundCells)
                {
                    // cell already in found list
                    // do not allow second appearance
                    if (bDoTellME)
                    {
                        Debug.WriteLine(string.Format(
                            "Index found in both bilocation Index {0} {1} Value {2} and found {3} {4} Value {5}", 
                            bilocationCells[indexInBilocationCells].Index,
                            _cells[bilocationCells[indexInBilocationCells].Index].RowAndCol,
                            bilocationCells[indexInBilocationCells].Value,
                            foundCells[indexInFoundCells].Index, 
                            _cells[foundCells[indexInFoundCells].Index].RowAndCol,
                            foundCells[indexInFoundCells].Value));
                    }
                }
                else
                {
                    // cell was not found in the found list
                    uncoloredBilocationCells.Add(bilocationCells[ii]);
                }
            }

            if (bDoTellME)
            {
                Debug.WriteLine(string.Format(
                    "{0} bilocationCells survive as uncoloredBilocationCells",
                    uncoloredBilocationCells.Count));
            }
            for (int ii = 0; ii < uncoloredBilocationCells.Count; ii++)
            {
                if (bDoTellME)
                {
                    Debug.WriteLine(string.Format("UncoloredBiLocationCells[{0}] {1}",
                        ii, 
                        EncodeBilocationCell(uncoloredBilocationCells[ii])));
                }
            }
           
            return uncoloredBilocationCells;
        }
        private string EncodeBilocationCell(BilocationCell cell)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("Index {0} {1}", cell.Index, EncodeBilevelCell(_cells[cell.Index])));
            sb.Append(string.Format(" Origin {0} {1}", cell.Origin, EncodeBilevelCell(_cells[cell.Origin])));
            sb.Append(string.Format(" LinkType {0}",
                Enum.GetName(typeof(BilocationLinkType), cell.LinkType)));
            sb.Append(string.Format(" Value {0}", cell.Value));
            return sb.ToString();
        } 
        public class BilocationPair
        {
            private int _start;
            private int _end;
            private int _value;
            public BilocationPair(int start, int end, int value)
            {
                _start = start; 
                _end = end;
                _value = value;
            }
            public int Start { get { return _start; } set { _start = value; } }
            public int End { get { return _end; } set { _end = value; } }
            public int Value { get { return _value; } set { _value = value; } }
        }
        
        List<BilocationPair> bilocationPairs = new List<BilocationPair>();

        private List<BilocationPair> FindStart()
        {
            // Initialize the list of bilocation pairs

            bilocationPairs = new List<BilocationPair>();
            PerformActionUnconditional(HasBilocationPair);
           
            if (bDoTellFindStart)
            {
                Debug.WriteLine(string.Format("{0} bilocationPairs", bilocationPairs.Count));
                for (int ii = 0; ii < bilocationPairs.Count; ii++)
                {
                    Debug.WriteLine(string.Format("BilocationPair[{0}] Start {1} End {2} Value {3}",
                        string.Format("{0}", ii).PadLeft(3),
                        _cells[bilocationPairs[ii].Start].RowAndCol,
                        _cells[bilocationPairs[ii].End].RowAndCol,
                        bilocationPairs[ii].Value));
                }
            }
            return bilocationPairs;
        }
        
        private bool Medusa3DRules()
        {
            List<BilocationPair> possibleStartCells =  FindStart();

            if (bDoTellME)
            {
                Debug.WriteLine(string.Format("{0} possible initial cells", possibleStartCells.Count));
                for (int ii = 0; ii < possibleStartCells.Count; ii++)
                {
                    Debug.WriteLine(string.Format(
                        "PossibleStartCell[{0}] Start {1} Value {2}", 
                        string.Format("{0}", ii).PadLeft(2),
                        _cells[possibleStartCells[ii].Start].RowAndCol,
                        possibleStartCells[ii].Value));
                }
            }

            // iterate through start cells until a Medusa rule is invoked
         
            bool bDone = false;
            for (int ii = 0; (ii < possibleStartCells.Count) && (!bDone); ii++)
            {
                bDone = TryStartCell(possibleStartCells[ii]);
            }

            return bDone;
        }

        private bool TryStartCell(BilocationPair locationPair)
        {

            // reset all backgrounds
            for (int ii = 0; ii < 81; ii++)
            {
                Cell workCell = _cells[ii];
                for (int vv = 0; vv < 9; vv++)
                {
                    workCell.Background[vv] = "White";
                }
            }
            FoundCell startCell = new FoundCell(
                locationPair.Start,
                locationPair.Value,
                FoundCell.LinkTypeEnum.BiLocation,
                color1,
                null,
                true);

            if (bDoTellME)
            {
                Debug.WriteLine(string.Format(">>>>>> TryStartCell Start {0} Value {1} <<<<<<", locationPair.Start, locationPair.Value));
            }

            // if ((locationPair.Start != 10) || (locationPair.Value != 1))
            // {
            //     return false;
            // }

            List<FoundCell> foundCells = new List<FoundCell>();
            List<FoundCell> newFoundCells = new List<FoundCell>();
            newFoundCells.Add(startCell);

            // Attempt to extend each edge cell
            // if the edge cell is Bicolor, then extension is Bilocation
            // if the edge cell is Bilocation, then the extension in Bicolor

            // once a cell is extended, it is no longer an edge cell

            // iterate until no cell can be extended

            bool bDone = false;
            int nIterate = -1;

            while (!bDone)
            {
                
                if (bDoTellME)
                {
                    Debug.WriteLine(string.Format("\nIteration {0}", ++nIterate));
                }

                if (bDoTellFind)
                {
                    Debug.WriteLine(string.Format("{0} FoundCells", foundCells.Count));
                    for (int ii = 0; ii < foundCells.Count; ii++)
                    {
                        Debug.WriteLine(string.Format("foundCells[{0}] {1} {2} Value {3} Previous {4} {5} Color {6} Edge {7}",
                            ii,
                            foundCells[ii].Index,
                            _cells[foundCells[ii].Index].RowAndCol,
                            foundCells[ii].Value,
                            (foundCells[ii].Precursor != null) ? _cells[foundCells[ii].Precursor.Index].RowAndCol : "<null>",
                            Enum.GetName(typeof(FoundCell.LinkTypeEnum), foundCells[ii].LinkType),
                            foundCells[ii].Color,
                            foundCells[ii].Edge));
                    }
                    Debug.WriteLine(string.Format("{0} newFoundCells", newFoundCells.Count));
                    for (int ii = 0; ii < newFoundCells.Count; ii++)
                    {
                        Debug.WriteLine(string.Format("newFoundCells[{0}] {1} {2} Value {3} Previous {4} {5} Color {6} Edge {7}",
                            ii,
                            newFoundCells[ii].Index,
                            _cells[newFoundCells[ii].Index].RowAndCol,
                            newFoundCells[ii].Value,
                            (newFoundCells[ii].Precursor != null) ? _cells[newFoundCells[ii].Precursor.Index].RowAndCol : "<null>",
                            Enum.GetName(typeof(FoundCell.LinkTypeEnum), newFoundCells[ii].LinkType),
                            newFoundCells[ii].Color,
                            newFoundCells[ii].Edge));
                    }
                }

                if (bDoTellCombine)
                {
                    Debug.WriteLine("START Combine foundCells and newFoundCells");
                }

                bVerbose = true;
                // Combine foundCells and newFoundCells Lists
                for (int jj = 0;  jj < newFoundCells.Count; jj++)
                {
                    bool bAdded = AddUniqueFoundCell(newFoundCells[jj], foundCells);
                }
                bVerbose = false;
                if (bDoTellCombine)
                {
                    Debug.WriteLine("  END Combine foundCells and newFoundCells");
                }

                newFoundCells = new List<FoundCell>();

                if (bDoTellCombine)
                {
                    Debug.WriteLine(string.Format("{0} FoundCells", foundCells.Count));
                }

                for (int ii = 0; ii < foundCells.Count; ii++)
                {
                    if (bDoTellCombine)
                    {
                        Debug.WriteLine(string.Format("foundCells[{0}] {1} {2} Value {3} Previous {4} Color {5} Edge {6}",
                            ii,
                            foundCells[ii].Index,
                            _cells[foundCells[ii].Index].RowAndCol,
                                foundCells[ii].Value,
                            (foundCells[ii].Precursor != null) ? _cells[foundCells[ii].Precursor.Index].RowAndCol : "<null>",
                            foundCells[ii].Color,
                            foundCells[ii].Edge));
                    }

                    _cells[foundCells[ii].Index].Background[foundCells[ii].Value] = foundCells[ii].Color;                         

                    if (bDoTellCombine)
                    {
                        Debug.WriteLine(string.Format("Set Cell {0} {1} Value {2} Background to {3}",
                            foundCells[ii].Index, _cells[foundCells[ii].Index].RowAndCol, foundCells[ii].Value, foundCells[ii].Color));
                    }
                }
            
                if (bDoTellME)
                {
                    Debug.WriteLine("START Create NewFoundCells");
                }
              
                bDone = true;       // presume loop exit
                for (int jj = 0; jj < foundCells.Count; jj++)
                {
                    FoundCell testCell = foundCells[jj];
                    bool bAddedBiColor = false;
                    // is there anything to extend
                    if (bDoTellFind)
                    {
                        Debug.WriteLine(string.Format(">*** testCell is foundCells[{0}] {1} Value {2} LinkType {3} Color {4} Edge {5} ***",
                            jj, 
                            EncodeBilevelCell(_cells[testCell.Index]), 
                            testCell.Value,
                            Enum.GetName(typeof(FoundCell.LinkTypeEnum), testCell.LinkType),
                            testCell.Color,
                            testCell.Edge));
                    }

                    // Try a change in strategy when locating bilocation cells
                    // Two cells are bilocation if they are the only cells which contain a given value
                    // AND if the the value is NOT the same color in both cells

                    if (testCell.Edge)
                    {
                        bool bExtendedTest = false;
                        // yes
                        if (testCell.LinkType == FoundCell.LinkTypeEnum.BiLocation)
                        {

//#if TRY_EXTENSION_BY_NON_BILEVEL_CELLS
                            if (bDoTellFind)
                            {
                                Debug.WriteLine(">testCell is Bilocation -> try extension by non bilevel cells");
                            } 

                            //List<BilocationCell> bilocationCellsComplete = FindBilocationCells(testCell, true);
                            List<BilocationCell> bilocationCellsComplete = FindBilocationCells(testCell, false);


                            if (bDoTellFind)
                            {
                                Debug.WriteLine(string.Format("{0} items in biolocationCellsComplete", bilocationCellsComplete.Count));
                            }
                            for (int ii = 0; ii <bilocationCellsComplete.Count; ii++)
                            {
                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(string.Format(
                                        "bilocationCellsComplete[{0}] {1}", ii, EncodeBilocationCell(bilocationCellsComplete[ii]))); 
                                }
                            }

                            List<BilocationCell> bilocationCells = EliminateColoredBilocationCells(bilocationCellsComplete, foundCells);
                            if (bDoTellFind)
                            {
                                Debug.WriteLine(string.Format("{0} items in biolocationCells", bilocationCells.Count));
                            }
                            for (int ii = 0; ii < bilocationCells.Count; ii++)
                            {
                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(string.Format(
                                        "bilocationCells[{0}] {1}", ii, EncodeBilocationCell(bilocationCells[ii])));                 
                                }
                            }


                            for (int ii = 0; ii < bilocationCells.Count; ii++)
                            {
                                FoundCell newFoundCell = new FoundCell(
                                    bilocationCells[ii].Index,
                                    testCell.Value,
                                    FoundCell.LinkTypeEnum.BiLocation,
                                    testCell.Color == color1 ? color2 : color1,
                                    testCell,
                                    true);
                                // remember that we extended the test cell
                                bExtendedTest = true;
                                bool bAdded = AddUniqueFoundCell(newFoundCell, newFoundCells);  
                            }   
//#endif                                          
                            if (bDoTellFind)
                            {
                                Debug.WriteLine(">testCell is Bilocation -> try Bicolor Extend");
                            }

                            // then try to extend with bicolor 
                            // test cell must be bilevel
                            if (_cells[testCell.Index].ValueCount == 2)
                            {
                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(">BilevelCell");
                                }
                                // the bicolor cell is the same cell but with a different
                                // value and color

                    
                                // value of cell is the other value of the
                                // testCell

                                int value1 = -1;
                                int value2 = -1;
                                bool bTwovalues = ObtainBilevelValues(
                                    _cells[testCell.Index], 
                                    ref value1,
                                    ref value2);

                                int otherValue = (testCell.Value == value1) ? value2 : value1;

                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(string.Format("othervalue {0} value1 {1} value2 {2}",
                                        otherValue, value1, value2));
                                }
                                
                                if (otherValue == -1)
                                    {
                                        bool bTwovaluesAgain = ObtainBilevelValues(
                                            _cells[testCell.Index],
                                            ref value1,
                                            ref value2);
                                    }

                                FoundCell newFoundCell = new FoundCell(
                                    testCell.Index,
                                    otherValue,
                                    FoundCell.LinkTypeEnum.Bicolor,
                                    testCell.Color == color1 ? color2 : color1,
                                    testCell,
                                    true);
                                // remember that we extended the test cell
                                bExtendedTest = true;
                                bool bAdded = AddUniqueFoundCell(newFoundCell, newFoundCells);
                                bAddedBiColor = true;
                            }
                        }

                        if (!bAddedBiColor)
                        {
                            // if we did not add a bicolor, then try to add a bilocation
                        
                            if (bDoTellFind)
                            {
                                Debug.WriteLine(">Did not add Bicolor, Try Bilocation Extensions");
                            }

                            List<BilocationCell> bilocationCellsComplete = FindBilocationCells(testCell, false);

                            if (bDoTellFind)
                            {
                                Debug.WriteLine(string.Format("{0} items in biolocationCellsComplete", bilocationCellsComplete.Count));
                            }
                            for (int ii = 0; ii <bilocationCellsComplete.Count; ii++)
                            {
                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(string.Format(
                                        "bilocationCellsComplete[{0}] {1}", ii, EncodeBilocationCell(bilocationCellsComplete[ii]))); 
                                }
                            }

                            List<BilocationCell> bilocationCells = EliminateColoredBilocationCells(bilocationCellsComplete, foundCells);
                            if (bDoTellFind)
                            {
                                Debug.WriteLine(string.Format("{0} items in biolocationCells", bilocationCells.Count));
                            }
                            for (int ii = 0; ii < bilocationCells.Count; ii++)
                            {
                                if (bDoTellFind)
                                {
                                    Debug.WriteLine(string.Format(
                                        "bilocationCells[{0}] {1}", ii, EncodeBilocationCell(bilocationCells[ii])));                 
                                }
                            }


                            for (int ii = 0; ii < bilocationCells.Count; ii++)
                            {
                                FoundCell newFoundCell = new FoundCell(
                                    bilocationCells[ii].Index,
                                    testCell.Value,
                                    FoundCell.LinkTypeEnum.BiLocation,
                                    testCell.Color == color1 ? color2 : color1,
                                    testCell,
                                    true);
                                // remember that we extended the test cell
                                bExtendedTest = true;
                                bool bAdded = AddUniqueFoundCell(newFoundCell, newFoundCells);  
                            }                       
                        }
                    
                        if (bExtendedTest)
                        {
                            testCell.Edge = false;
                            bDone = false;
                        }
                    }
                }
                
                if (bDoTellFind)
                {
                    Debug.WriteLine("  END Create NewFoundCells");
                    Debug.WriteLine("NewFoundCellsAtEndOfIteration");
                    Debug.WriteLine(string.Format("{0} newFoundCells", newFoundCells.Count));
                    for (int ii = 0; ii < newFoundCells.Count; ii++)
                    {
                        Debug.WriteLine(string.Format("newFoundCells[{0}] {1} {2} Value {3} Previous {4} {5} Color {6} Edge {7}",
                            ii,
                            newFoundCells[ii].Index,
                            _cells[newFoundCells[ii].Index].RowAndCol,
                            newFoundCells[ii].Value,
                            (newFoundCells[ii].Precursor != null) ? _cells[newFoundCells[ii].Precursor.Index].RowAndCol : "<null>",
                                Enum.GetName(typeof(FoundCell.LinkTypeEnum), newFoundCells[ii].LinkType),
                            newFoundCells[ii].Color,
                            newFoundCells[ii].Edge));   
                    }
                }
                if (bDoTellME)
                {
                    Debug.WriteLine("EndOfIteration");
                }
                

            }

            return ApplyMedusaRules();
        }


        // Test if any cell contains two values of the same color
        // If so, then all values of that color are not valid for all cells
        private bool MedusaRule1()
        {
            if (bDoTellME)
            {
                Debug.WriteLine("MedusaRule1");
            }
            string duplicateColor = "";
            int cellIdx = 0;
            for (int ii = 0; (ii < 81) && (duplicateColor == ""); ii++)
            {
                cellIdx = ii;
                Cell testCell = _cells[ii];
                HashSet<string> colors  = new HashSet<string>();

                for (int vv = 0; vv < 9; vv++)
                {
                    if (testCell.Background[vv] != "White")
                    {
                        if (colors.Contains(testCell.Background[vv]))
                        {
                            duplicateColor = testCell.Background[vv];
                        }
                        colors.Add(testCell.Background[vv]);
                    }
                }
            }
 
            if (duplicateColor != "")
            {
                int value1 = -1;
                int value2 = -1;
                for (int vv = 0; (vv < 9) && (value2 == -1); vv++)        
                {
                    if (_cells[cellIdx].Background[vv] == duplicateColor)
                    {
                        if (value1 == -1)
                        {
                            value1 = vv;
                        }
                        else
                        {
                            value2 = vv;
                        }
                    }
                }
                Actions.JWriteLine("Medusa rule 1");
                Actions.JWriteLine(string.Format("Cell {0} {1} contains 2 cells {2} {3} with value {4}",
                    cellIdx, _cells[cellIdx].RowAndCol, value1, value2, duplicateColor));

                for (int ii = 0; ii < 81; ii++)
                {
                    Cell workCell = _cells[ii];
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (workCell.Background[vv] == duplicateColor)
                        {
                            workCell.Background[vv] = "White";
                            workCell.Maybe[vv] = false;
                            Debug.WriteLine(string.Format("Cell {0} {1} Value {2}", ii, _cells[ii].RowAndCol, vv));
                        }
                    }
                }
                return true;
            }
            return false;
        }
    
        // Two in a unit
        // if two cells in a unit (row, column, box) have values of the same color than
        // neither can be true
        // If so, then all values of that color are not valid for all cells
        
        private bool TwoInAUnit(int[] cellSet)
        {
            string duplicateColor = "";           
            for (int vv = 0; vv < 9; vv++)
            {
                HashSet<string> colors = new HashSet<string>();

                for (int ii = 0; ii < 9; ii++)
                {
                    int cellIndex = cellSet[ii];
                    string foundColor = _cells[cellIndex].Background[vv];
                    
                    if (foundColor != "White")
                    {
                        if (colors.Contains(foundColor))
                        {
                            duplicateColor = foundColor;
                        }
                        colors.Add(foundColor);
                    }
                }

                // we have two values of the same color in this cellSet

                if (duplicateColor != "")
                {
                    Debug.WriteLine("Medusa Rule 2 - Two in a unit");
                    int index1 = -1;
                    int index2 = -1;
                    for (int ii = 0; (ii < 9) && (index2 == -1); ii++)
                    {
                        string foundColor = _cells[cellSet[ii]].Background[vv];
                        if (foundColor == duplicateColor)
                        {
                            if (index1 == -1)
                            {
                                index1 = cellSet[ii];                            }
                            else
                            {
                                index2 = cellSet[ii];
                            }
                        }
                    }

                    Debug.WriteLine(string.Format("Cell {0} {1} and {2} {3} value {4} color {5}",
                        index1, _cells[index1].RowAndCol,
                        index2, _cells[index2].RowAndCol,
                        vv,
                        duplicateColor));

                    // reset all values of color duplicate color
                    for (int ii = 0; ii < 81; ii++)
                    {
                        Cell workCell = _cells[ii];
                        for (int vv1 = 0; vv1 < 9; vv1++)
                        {
                            if (workCell.Background[vv1] == duplicateColor)
                            {
                                workCell.Maybe[vv1] = false;
                                workCell.Background[vv1] = "White";
                                Debug.WriteLine(string.Format("Cell {0} {1} Value {2}", ii, _cells[ii].RowAndCol, vv1));
                            }
                        }
                    }
                    return true;
                }
            }
            return false;
        }       

        private bool MedusaRule2()
        {
            bool bDone =  PerformActionUnconditional(TwoInAUnit);
            return bDone;
        }

        // Only 2 colors in a cell
        // if a cell contains both found colors, then any value which is not of those colors canbe removed
        private bool MedusaRule3()
        {
            bool ret = false;
            for (int ii = 0; ii < 81; ii++)
            {
                HashSet<string> colors = new HashSet<string>();
                for (int vv = 0; vv < 9; vv++)
                {
                    if (_cells[ii].Maybe[vv])
                    {
                        string color = _cells[ii].Background[vv];
                        if (!colors.Contains(color))
                        {
                            colors.Add(color);
                        }
                    }
                }

                // Does this cell contain more than 2 colors
                if (colors.Count > 2)
                {
                    Debug.WriteLine("Medusa Rule 3 - Only 2 colors");
                   
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if ((_cells[ii].Maybe[vv]) && (_cells[ii].Background[vv] == "White"))
                        {
                            Debug.WriteLine(string.Format("Cell {0} {1} has more than 2 colors remove {2}",
                                ii, _cells[ii].RowAndCol, vv));
                            _cells[ii].Maybe[vv] = false;
                            ret = true;
                        }
                    }
                }
            }
            return ret;
        }

        // Two colors "elsewhere"
        // "We are certain than ALL blues are the solution or ALL greens. 
        // Therefore where there are candidates that can see both colours they can be removed. 
        // By 'see' we mean any candidates that are the same number as members of the blue/green links." 
        private bool MedusaRule4()
        {
            // for each value, make 2 lists
            // cells in which the value is colored color 1
            // cells in which the value is colored color 2
            // look at all pairs of cells with 1 element from list 1 and 1 element from list 2
            // for each pair, look at elements that can be seen by both cells
            // the values is any common cell must be the same color one of the cells in the pair
            bool bEliminated = false;
            for (int vv = 0; vv < 9; vv++)
            {
                List<int> cellsColor1 = new List<int>();
                List<int> cellsColor2 = new List<int>();
                for (int ii = 0; ii < 81; ii++)
                {
                    if (_cells[ii].Maybe[vv])
                    {
                        if (_cells[ii].Background[vv] == color1)
                        {
                            cellsColor1.Add(ii);
                            // Debug.WriteLine(string.Format("Color 1 Cell {0} {1} value {2} color {3}",
                            //     ii, _cells[ii].RowAndCol, vv, _cells[ii].Background[vv]));
                        }
                        if (_cells[ii].Background[vv] == color2)
                        {
                            cellsColor2.Add(ii);
                            // Debug.WriteLine(string.Format("Color 2 Cell {0} {1} value {2} color {3}",
                            //     ii, _cells[ii].RowAndCol, vv, _cells[ii].Background[vv]));
                        }
                    }
                }

                if (bDoTellME)
                {
                    Debug.WriteLine(string.Format("value {0} color1.Count {1} color2.Count {2}",
                        vv, cellsColor1.Count, cellsColor2.Count));
                }

                if ((cellsColor1.Count > 0) && (cellsColor2.Count > 0))
                {
                    for (int c1 = 0; c1 < cellsColor1.Count; c1++)
                    {
                        for (int c2 = 0; c2 < cellsColor2.Count; c2++)
                        {
                            int color1Index = cellsColor1[c1];
                            int color2Index = cellsColor2[c2];

                            // cases
                            // 1) cells are in the same row or column
                            // 2) cells are in the same box row or box column
                            // 3) cells are in different box row and box column
                            //
                            // in case 1), both cells can see all the cells in the
                            //  same row or column
                            // in case 2), for same box row
                            //    a) all the cells in the same box as cell 1 and the same row as cell2
                            //    b) all tje cells in the same box as cell 2 and the same row as cell1
                            //   similat for same box column
                            // in case 3), the cells at the opposite corners of the square which has
                            //   cell1 and cell2 as opposite corners

                            int cell1Row = _cells[color1Index].Row;
                            int cell1Column = _cells[color1Index].Column;
                            int cell1Box = _cells[color1Index].Box;
                            int cell2Row = _cells[color2Index].Row;
                            int cell2Column = _cells[color2Index].Column;
                            int cell2Box = _cells[color2Index].Box;

                            List<int> commonCells = new List<int>();

                            if (cell1Row  == cell2Row)
                            {
                                for (int cc = 0; cc < 9; cc++)
                                {
                                    if ((cc != cell1Column) && (cc != cell2Column))
                                    {
                                        commonCells.Add(9 * cell1Row + cc);
                                    }
                                }
                            }
                            else if (cell1Column == cell2Column)
                            {
                                for (int rr = 0; rr < 9; rr++)
                                {
                                    if ((rr != cell1Row) && (rr != cell2Row))
                                    {
                                        commonCells.Add(9 * rr + cell1Column);
                                    }
                                }

                            }
                            else
                            {
                                int cell1BoxRow = cell1Box / 3;
                                int cell1BoxColumn = cell1Box % 3;
                                int cell2BoxRow = cell2Box / 3;
                                int cell2BoxColumn = cell2Box % 3;
                        

                                if (cell1BoxRow == cell2BoxRow)
                                {
                                    for (int bb = 0; bb < 3; bb++)
                                    {
                                        int col = 3 * cell1BoxColumn + bb;
                                        int row = cell2Row;
                                        commonCells.Add(9 * row + col);
                                    }
                                    for (int bb = 0; bb < 3; bb++)
                                    {
                                        int col = 3 * cell2BoxColumn + bb;
                                        int row = cell1Row;
                                        commonCells.Add(9 * row + col);
                                    }
                                }
                                else if (cell1BoxColumn == cell2BoxColumn)
                                {
                                    for (int bb = 0; bb < 3; bb++)
                                    {
                                        int row = 3 * cell2BoxRow + bb;
                                        int col = cell1Column;
                                        commonCells.Add(9 * row + col);
                                    }
                                    for (int bb = 0; bb < 3; bb++)
                                    {
                                        int row = 3 * cell1BoxRow + bb;
                                        int col = cell1Column;
                                        commonCells.Add(9 * row + col);
                                    }
                                }
                                else
                                {
                                    commonCells.Add(9 * cell1Row + cell2Column);
                                    commonCells.Add(9 * cell2Row + cell1Column);
                                }
                            }

                            if (bDoTellME)
                            {
                                Debug.WriteLine(string.Format("Cell {0} {1} Cell 2 {2} {3} {4} Common Cells",
                                    color1Index, _cells[color1Index].RowAndCol,
                                    color2Index, _cells[color2Index].RowAndCol,
                                    commonCells.Count));
                            }
                            for (int ii = 0; ii < commonCells.Count; ii++)
                            {
                                if (bDoTellME)
                                {
                                    Debug.WriteLine(string.Format("CommonCell[{0}]: {1} {2}",
                                        ii, commonCells[ii], _cells[commonCells[ii]].RowAndCol));
                                }
                                
                                // look in common cells
                                // if any common cells have value and it is not colored, eliminate that value
                                if ((_cells[commonCells[ii]].Maybe[vv]) && 
                                    (_cells[commonCells[ii]].Background[vv] == "White"))
                                {
                                    Debug.WriteLine(string.Format("Cell {0} {1} has uncolored value {2}. Eliminate it",
                                        commonCells[ii], _cells[commonCells[ii]].RowAndCol, vv));
                                    _cells[commonCells[ii]].Maybe[vv] = false;
                                    bEliminated = true;
                                }
                            }

                           
                        }
                    }
                }
            }
            return bEliminated;
        }       

        
        // Two colours Unit + Cell
        // If an uncoloured candidate can see a coloured candidate elsewhere 
        // (it shares a unit) and an opposite coloured candidate in its own cell,
        // it can be removed
        private bool MedusaRule5()
        {
            bool bEliminated = false;
            // find an uncolored candidate
            for (int ii = 0; ii < 81; ii++)
            {
                for (int vv = 0; vv < 9; vv++)
                {
                    if ((_cells[ii].Maybe[vv]) && (_cells[ii].Background[vv] == "White"))
                    {
                        // we have an uncolored candidate
                        // does this candidate see a colored candidate in the same cell
                        bool bSeesColoredCandidate = false;
                        string seesColoredCandidateMessage = "";

                        string colorOfValueInSameCell = "";
                        for (int vv1 = 0; (vv1 < 9) && (!bSeesColoredCandidate); vv1++)
                        {
                            bSeesColoredCandidate = _cells[ii].Maybe[vv1] && (_cells[ii].Background[vv1] != "White");
                            if (bSeesColoredCandidate)
                            {
                                colorOfValueInSameCell = _cells[ii].Background[vv1];
                                seesColoredCandidateMessage = 
                                    string.Format("Cell {0} {1} Color {2} Value {3} sees {4} {5} Color {6} Value {7}", 
                                    ii, 
                                    _cells[ii].RowAndCol, 
                                    _cells[ii].Background[vv], 
                                    vv,
                                    ii, 
                                    _cells[ii].RowAndCol, 
                                    _cells[ii].Background[vv1], 
                                    vv1);                                
                            }
                        }
                        if (bSeesColoredCandidate)
                        {
                           
                            // any cell that is in the same Row, Column or Box is in the same unit
                            int cellRow = _cells[ii].Row;
                            int cellColumn = _cells[ii].Column;
                            int cellBox = _cells[ii].Box;

                            bool bEliminateThisCell = false;

                            // look at cells in same row
                            for (int cc = 0; (cc < 9) && (!bEliminateThisCell); cc++)
                            {
                                if (cc != cellColumn)
                                {
                                    int index = 9 * cellRow + cc;
                                    
                                    // does this cell have a matching colored value
                                    if ((_cells[index].Maybe[vv]) && 
                                        (_cells[index].Background[vv] != "White") &&
                                        (_cells[index].Background[vv] != colorOfValueInSameCell))
                                    {
                                        _cells[ii].Maybe[vv] = false;
                                        bEliminateThisCell = true;
                                        if (!bEliminated)
                                        {
                                            Debug.WriteLine("Medusa Rule 5");
                                        }
                                        bEliminated = true;
                                        Debug.WriteLine(seesColoredCandidateMessage);
                                        Debug.WriteLine(string.Format(
                                            "Cell {0} in same row as {1} Value {2} Maybe {3} Background {4}",
                                            _cells[index].RowAndCol, 
                                            _cells[ii].RowAndCol,
                                            vv,
                                            _cells[index].Maybe[vv],
                                            _cells[index].Background[vv]));
                                        Debug.WriteLine(string.Format("Eliminate {0} {1} Value {2}", ii, _cells[ii].RowAndCol, vv));
                                    }
                                }
                            }

                            // look at cells in the same column
                            for (int rr = 0; (rr < 9) && (!bEliminateThisCell); rr++)
                            {
                                if (rr != cellRow)
                                {
                                    int index = 9 * rr + cellColumn;
                                    
                                    // does this cell have a matching colored value
                                    if ((_cells[index].Maybe[vv]) && 
                                        (_cells[index].Background[vv] != "White") &&
                                        (_cells[index].Background[vv] != colorOfValueInSameCell))
                                    {
                                        _cells[ii].Maybe[vv] = false;
                                        bEliminateThisCell = true;
                                        if (!bEliminated)
                                        {
                                            Debug.WriteLine("Medusa Rule 5");
                                        }
                                        bEliminated = true;
                                        Debug.WriteLine(seesColoredCandidateMessage);
                                        Debug.WriteLine(string.Format(
                                            "Cell {0} in same column as {1} Value {2} Maybe {3} Background {4}",
                                            _cells[index].RowAndCol, 
                                            _cells[ii].RowAndCol,
                                            vv,
                                            _cells[index].Maybe[vv],
                                            _cells[index].Background[vv]));
                                        Debug.WriteLine(string.Format("Eliminate {0} {1} Value {2}", ii, _cells[ii].RowAndCol, vv));
                                    }
                                }
                            }

                            int cellBoxRow = cellBox / 3;
                            int cellBoxColumn = cellBox % 3;
                            for (int rr = 0; (rr < 3) && (!bEliminateThisCell); rr++)
                            {
                                for (int cc = 0; (cc < 3) & (!bEliminateThisCell); cc++)
                                {
                                    int row = 3 * cellBoxRow + rr;
                                    int column = 3 * cellBoxColumn + cc;
                                    if ((row != cellRow) || (column != cellColumn))
                                    {
                                        int index = 9 * row + column;
                        
                                        // does this cell have a matching colored value
                                        if ((_cells[index].Maybe[vv]) && 
                                            (_cells[index].Background[vv] != "White") &&
                                            (_cells[index].Background[vv] != colorOfValueInSameCell))
                                        {
                                            _cells[ii].Maybe[vv] = false;
                                            bEliminateThisCell = true;
                                            if (!bEliminated)
                                            {
                                                Actions.JWriteLine("Medusa Rule 5");
                                            }
                                            bEliminated = true;
                                            Actions.JWriteLine(seesColoredCandidateMessage);
                                            Actions.JWriteLine(string.Format(
                                                "Cell {0} in same box as {1} Value {2} Maybe {3} Background {4}",
                                                _cells[index].RowAndCol, 
                                                _cells[ii].RowAndCol,
                                                vv,
                                                _cells[index].Maybe[vv],
                                                _cells[index].Background[vv]));
                                            Actions.JWriteLine(string.Format("Eliminate {0} {1} Value {2} ", ii, _cells[ii].RowAndCol, vv));
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return bEliminated;
        }
        
        // Cell Emptied by Color
        // Take any cell that doesn't have any colors from the coloring and 
        // see if all the candidates can see the same color. If that color were the solution 
        // (and remember, all of one or all of the other will be) then all the candidates in 
        // that cell would be removed - leaving an empty cell!
        //
        // Hence, that color is not the solution
        
        // generate list of indices of all cells seen by this cell
        private List<int> IndicesOfSeenCells(int cellIndex)
        {
            List<int> ret = new List<int>();
            
            // any cell that is in the same Row, Column or Box is in the same unit
            int cellRow = _cells[cellIndex].Row;
            int cellColumn = _cells[cellIndex].Column;
            int cellBox = _cells[cellIndex].Box;

            // look at cells in same row
            for (int cc = 0; cc < 9; cc++)
            {
                if (cc != cellColumn)
                {
                    int index = 9 * cellRow + cc;
                    ret.Add(index);
                }
            }

            // look at cells in the same column
            for (int rr = 0; rr < 9; rr++)
            {
                if (rr != cellRow)
                {
                    int index = 9 * rr + cellColumn;
                    ret.Add(index);
            
                }
            }

            int cellBoxRow = cellBox / 3;
            int cellBoxColumn = cellBox % 3;
            for (int rr = 0; rr < 3; rr++)
            {
                for (int cc = 0; cc < 3; cc++)
                {
                    int row = 3 * cellBoxRow + rr;
                    int column = 3 * cellBoxColumn + cc;
                    if ((row != cellRow) || (column != cellColumn))
                    {
                        int index = 9 * row + column;
                        ret.Add(index);
                    }
                }
            }
            return ret;
        }

        private bool EliminateAllCellsForColor(string colorToEliminate)
        {
            bool bEliminated = false;
            for (int ii = 0; ii < 81; ii++)
            {
                for (int vv = 0; vv < 9; vv++)
                {
                    if (_cells[ii].Maybe[vv] && (_cells[ii].Background[vv] == colorToEliminate))
                    {
                        if (!bEliminated)
                        {
                            //if (bDoTellME)
                            {
                                Debug.WriteLine("Medusa Rule 6");
                            }
                        }
                        bEliminated = true;
                        _cells[ii].Maybe[vv] = false;
                        _cells[ii].Background[vv] = "White";
                        //if (bDoTellME)
                        {
                            Debug.WriteLine(string.Format("Cell {0} {1} Eliminated Value {2}",
                                ii, _cells[ii].RowAndCol, vv));
                        }
                    }
                }
            }
            return bEliminated;
        }

        private bool MedusaRule6()
        {
            bool bEliminated = false;
            for (int ii = 0; ii < 81; ii++)
            {
                // find a cell with with more than 1 value
                if (_cells[ii].ValueCount != 1)
                {
                    int activeCount = 0;
                    int uncoloredCount = 0;
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (_cells[ii].Maybe[vv])
                        {
                            activeCount++;
                            if (_cells[ii].Background[vv] == "White")
                            {
                                uncoloredCount++;
                            }
                        }
                    }
                    if (activeCount == uncoloredCount)
                    {
                        // no active value is this cell is colored
                        // check to see if the uncolored values in the cell can all see the same
                        // color

                        List<int> seenCellIndices = IndicesOfSeenCells(ii);

                        int color1Count = 0;
                        int color2Count = 0;
                                              
                        for (int vv = 0; vv < 9; vv++)
                        {
                            bool bSeenColor1 = false;
                            bool bSeenColor2 = false;
                            // find an uncolored active value
                            if (_cells[ii].Maybe[vv] && (_cells[ii].Background[vv] == "White"))
                            {  
                                for (int jj = 0; jj < seenCellIndices.Count; jj++)
                                {
                                    int index = seenCellIndices[jj];
                                    if (_cells[index].Maybe[vv] && (_cells[index].Background[vv] != "White"))
                                    {
                                        if ((_cells[index].Background[vv] == color1) && (!bSeenColor1))
                                        {
                                            color1Count++;
                                            bSeenColor1 = true;
                                        }
                                        if ((_cells[index].Background[vv] == color2) && (!bSeenColor2))
                                        {
                                            color2Count++;
                                            bSeenColor2 = true;
                                        }
                                    }
                                }
                            }
                        }

                        if (uncoloredCount != 0)
                        {
                            if ((color1Count == uncoloredCount) && (color2Count == 0))
                            {
                                // all uncolored values see color 1 => impossible
                                bEliminated = EliminateAllCellsForColor(color1);
                            }
                            if ((color2Count == uncoloredCount) && (color1Count == 0))
                            {
                                // all uncolored values see color 2 => impossible
                                bEliminated = EliminateAllCellsForColor(color2);

                            }
                        }
                    }
                }
            }
            return bEliminated;
        }

        private bool ApplyMedusaRules()
        {
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa1");
            }
            if (MedusaRule1())
            {
                return true;
            }
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa2");
            }
            if (MedusaRule2())
            {
                return true;
            }
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa3");
            }
            if (MedusaRule3())
            {
                return true;
            }
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa4");
            }
            if (MedusaRule4())
            {
                return true;
            }
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa5");
            }
            if (MedusaRule5())
            {
                return true;
            }
            if (bDoTellMedusa)
            {
                Debug.WriteLine("Try Medusa6");
            }
            if (MedusaRule6())
            {
                return true;
            }
            return false;
        }
    }
}
