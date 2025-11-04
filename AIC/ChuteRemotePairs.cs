//#define DEBUG_CRP
#define TRACK_CALL
//using System;
//using System.Collections.Generic;
using System.Text;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private int[][] cellSets;

        private int[][] chutes;

        public bool ProcessChuteRemotePairs()
        {
#if TRACK_CALL
            TrackCall("ProcessChuteRemotePairs");
#endif

            InitializeBilevelLinkConnections();
            
            // A chute is is a horizontal or vertical set of the three boxes. 
            // There are 6 chutes in a 9x9 Sudoku

            InitializeCellSets();
            //DisplayCellSets();
            InitializeChutes();

            bool bDone = false;
            for (int ii = 0; ii < 6; ii++)
            {
                bDone |= ProcessChute(ii);
            }
            return bDone;
        }

        private void InitializeCellSets()
        {
#if TRACK_CALL
            TrackCall("InitializeCellSets");
#endif
            cellSets = new int[27][];

            int cellSetIndex = 0;

            // rows
            for (int row = 0; row < 9; row++)
            {
                cellSets[cellSetIndex] = new int[9];
                for (int idx = 0; idx < 9; idx++)
                {
                    cellSets[cellSetIndex][idx] = (row * 9) + idx;
                }
                cellSetIndex++;
            }


            // columns
            for (int column = 0; column < 9; column++)
            {
                cellSets[cellSetIndex] = new int[9];
                for (int idx = 0; idx < 9; idx++)
                    cellSets[cellSetIndex][idx] = column + (9 * idx);
                cellSetIndex++;
            }

            // boxes

            for (int box = 0; box < 9; box++)
            {
                cellSets[cellSetIndex] = new int[9];
                int row = box / 3;
                int col = box % 3;
                int first = row * 27 + col * 3;
                cellSets[cellSetIndex][0] = first;
                cellSets[cellSetIndex][1] = first + 1;
                cellSets[cellSetIndex][2] = first + 2;
                cellSets[cellSetIndex][3] = first + 9;
                cellSets[cellSetIndex][4] = first + 10;
                cellSets[cellSetIndex][5] = first + 11;
                cellSets[cellSetIndex][6] = first + 18;
                cellSets[cellSetIndex][7] = first + 19;
                cellSets[cellSetIndex][8] = first + 20;
                cellSetIndex++;
            }
        }

        private void DisplayCellSets()
        {
#if TRACK_CALL
            TrackCall("DisplayCellSets");
#endif            
            StringBuilder sb = new StringBuilder();
            for (int cellSetIndex = 0; cellSetIndex < 27; cellSetIndex++)
            {
                sb.Append(string.Format("CellSet[{0}]", string.Format("{0}", cellSetIndex).PadLeft(2)));
                for (int idx = 0; idx < 9; idx++)
                {
                    sb.Append(string.Format(" {0}", string.Format("{0}", cellSets[cellSetIndex][idx])).PadLeft(2));
                }
                sb.AppendLine("");
            }
            JWrite(sb.ToString());
        }

        // six chutes each of which contains the cellSetIndices of three consecutive rows or columns
        private void InitializeChutes()
        {
#if TRACK_CALL
            TrackCall("InitializeChutes");
#endif            
            chutes = new int[6][];
            for (int ii = 0; ii < 6; ii++)
            {
                chutes[ii] = new int[3];
                chutes[ii][0] = ii * 3;
                chutes[ii][1] = ii * 3 + 1;
                chutes[ii][2] = ii * 3 + 2;
            }
        }

        private void DisplayChutes()
        {
#if TRACK_CALL
            TrackCall("DisplayChutes");
#endif           
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < 6; ii++)
            {
                sb.Append(string.Format("Chute[{0}]", string.Format("{0}", ii).PadLeft(2)));
                for (int idx = 0; idx < 3; idx++)
                {
                    sb.Append(string.Format(" {0}", string.Format("{0}", chutes[ii][idx])).PadLeft(2));
                }
                sb.AppendLine("");
            }
            JWrite(sb.ToString());
        }

        private bool ProcessChute(int chuteIndex)
        {
#if TRACK_CALL
            TrackCall("ProcessChute");
#endif

            // we process the Chute 3 times - once with each row/col as the candidate row/column
            int[][] permuted = new int[3][];
            permuted[0] = new int[3];
            permuted[1] = new int[3];
            permuted[2] = new int[3];

            permuted[0][0] = chutes[chuteIndex][0];
            permuted[0][1] = chutes[chuteIndex][1];
            permuted[0][2] = chutes[chuteIndex][2];
            permuted[1][0] = chutes[chuteIndex][1];
            permuted[1][1] = chutes[chuteIndex][0];
            permuted[1][2] = chutes[chuteIndex][2];
            permuted[2][0] = chutes[chuteIndex][2];
            permuted[2][1] = chutes[chuteIndex][0];
            permuted[2][2] = chutes[chuteIndex][1];

            bool bDone = false;
            for (int ii = 0; ii < 3; ii++)
            {
                bDone |= ProcessPermutation(permuted[ii]);

            }
            return bDone;
        }

        // process 3 cellSets
        // candidate hand is indices[0], target hands are indices[1] and indices [2]
        private bool ProcessPermutation(int[] indices)
        {

            if ((indices[0] == 4) && (indices[1] == 3) && (indices[2] == 5))
            {
            }
#if TRACK_CALL
            TrackCall("ProcessPermutation");
#endif                        
            bool bDone = false;
            StringBuilder sbx = new StringBuilder();
#if DEBUG_CRP
            StringBuilder sb1 = new StringBuilder();
            sb1.AppendLine(string.Format("\nProcessing cellSets {0} {1} {2}", indices[0], indices[1], indices[2]));
            for (int ii = 0; ii < 3; ii++)
            {
                sb1.Append(string.Format("CellSet[{0}]", string.Format("{0}", indices[ii]).PadLeft(2)));
                for (int jj = 0; jj < 9; jj++)
                {
                    sb1.Append(string.Format(" {0}", _cells[cellSets[indices[ii]][jj]].RowAndCol));
                }
                sb1.AppendLine();
            }
            ShowDebugNoNewLine(sbx, sb1.ToString());
#endif

            // look for two bi-value cells with the same candidates in the 1th row
            for (int ii = 0; ii < 9; ii++)
            {
                // look for bi-value cell in the first row
                bool bUniqueBilevelCell = false;
                int value1 = -1;
                int value2 = -1;
#if DEBUG_CRP
                ShowDebug(sbx, string.Format("Cell {0} has {1} values",
                    _cells[cellSets[indices[1]][ii]].RowAndCol,
                    _cells[cellSets[indices[1]][ii]].ValueCount));
#endif
                if (_cells[cellSets[indices[1]][ii]].ValueCount == 2)
                {
                    // are there are other bilevel cells with the same values in the first row
                    // obtain values for bi-level cells

                    Cell bilevelCell = _cells[cellSets[indices[1]][ii]];
                    bool bHasTwo = ObtainBilevelValues(bilevelCell, ref value1, ref value2);
#if DEBUG_CRP                    
                    ShowDebug(sbx, string.Format("Values in bilevel cell {0} are {1} {2}",
                        bilevelCell.RowAndCol, value1, value2));
#endif

                    bUniqueBilevelCell = true;
                    for (int jj = 0 + 1; (jj < 9) && bUniqueBilevelCell; jj++)
                    {
                        if (jj != ii)
                        {
                            // is this another bilevel cell
                            if (_cells[cellSets[indices[1]][jj]].ValueCount == 2)
                            {
                                // yes
                                // does the values match
                                int value1x = -1;
                                int value2x = -1;
                                Cell bilevelCellx = _cells[cellSets[indices[1]][jj]];
                                bool bHasTwox = ObtainBilevelValues(bilevelCellx, ref value1x, ref value2x);
#if DEBUG_CRP
                                ShowDebug(sbx, string.Format("Values in bilevel cell {0} are {1} {2}",
                                    bilevelCellx.RowAndCol, value1x, value2x));
                         
#endif
                                bUniqueBilevelCell = (value1 != value1x) || (value2 != value2x);
#if DEBUG_CRP                                
                                if (!bUniqueBilevelCell)
                                {
                                    ShowDebug(sbx, string.Format("bilevel Cells {0} {1} have same values {2} {3}",
                                       _cells[cellSets[indices[1]][ii]].RowAndCol, _cells[cellSets[indices[1]][jj]].RowAndCol,
                                       value1, value2));
                                }
#endif                                
                            }
                        }
                    }
                }

                // Is bilevel cell unique in 1th row?              
                if (bUniqueBilevelCell)
                {
                    // yes
#if DEBUG_CRP
                    ShowDebug(sbx, string.Format("Only bilevel Cell {0} has values {1} {2} in the 1th row",
                        _cells[cellSets[indices[1]][ii]].RowAndCol, value1, value2));
#endif

                    // look for unique bilevel cell with the same values in the 2th row
                    int matchingCellIndex = -1;
                    int matchingCellCount = 0;
                    for (int jj = 0; (jj < 9) && (matchingCellCount < 2); jj++)
                    {
                        if (_cells[cellSets[indices[2]][jj]].ValueCount == 2)
                        {
#if DEBUG_CRP
                            ShowDebug(sbx, string.Format("Cell {0} ValueCount {1}",
                                _cells[cellSets[indices[2]][jj]].RowAndCol,
                                _cells[cellSets[indices[2]][jj]].ValueCount));
#endif
                            bUniqueBilevelCell = true;
                            int value1y = -1;
                            int value2y = -1;
                            // we have a bilevel cell in the 2th row
                            Cell bilevelCelly = _cells[cellSets[indices[2]][jj]];
                            bool bHasTwoy = ObtainBilevelValues(bilevelCelly, ref value1y, ref value2y);
#if DEBUG_CRP
                            ShowDebug(sbx, string.Format("Values in bilevel cell {0} are {1} {2}",
                                bilevelCelly.RowAndCol, value1y, value2y));
#endif

                            // do the values in this cell match the values in unique bilevel cell in the 1th row

                            bool bFoundMatchingCellIn2thRow = (value1 == value1y) && (value2 == value2y);
                            if (bFoundMatchingCellIn2thRow)
                            {
                                matchingCellIndex = jj;
                                matchingCellCount++;
                            }
                        }
                    }

                    // did we find only 1 bilevel cell in the 2th row with matching values
                    if (matchingCellCount == 1)
                    {
#if DEBUG_CRP
                        ShowDebug(sbx, string.Format("cells {0} and {1} both contain {2} {3}",
                            _cells[cellSets[indices[1]][ii]].RowAndCol,
                            _cells[cellSets[indices[2]][matchingCellIndex]].RowAndCol,
                            value1,
                            value2));
#endif

                        bool bCanSeeEachOther = CanSeeEachOther(
                            cellSets[indices[1]][ii],
                            cellSets[indices[2]][matchingCellIndex]);
#if DEBUG_CRP
                        ShowDebug(sbx, string.Format("Cells {0} {1} are{2} a remote pair",
                            _cells[cellSets[indices[1]][ii]].RowAndCol,
                            _cells[cellSets[indices[2]][matchingCellIndex]].RowAndCol,
                            bCanSeeEachOther ? " not" : ""));
#endif

                        if (!bCanSeeEachOther)
                        {
                            // the cells are a remote pair
                            // since they are remote, they are in different box
                            // look in 0th row (the target row) at the 3 cells in the box
                            // which in neither of the bilevel values were detected 
                            // (they are remote pair and by definition are in different boxes)
                            // there will be 3 cells in that box in that row
                            //
                            // to paraphrase, if the the cells in that box have only
                            // of the values in bi-level cells, that value can be eliminated by
                            // all cells seens by both bilevel cells (note the rule is not explicit as 
                            // to have many cells in the third box must contain the value)
                            //
                            // also, if the cells in that box have neither value, then both values can
                            // be removed from any cell which both bilevel cells can see. However,                       //
                            // in the double elimination case, "bonus" eliminations are possibel. If bilevel values are 
                            // a and b and neither a nor b appear in the box in the third row, then both 
                            // a and b can be eliminated from cells in the row where the bilevel cells 
                            // appear in the two box where the cells appear
                            //
                            //
                            // example
                            // 6789 69   1   5   3 268     4 2679 79
                            //    3  4   5 679 279 268 26789 2679  1
                            // 6789  2 679   1  79   4  6789    5  3
                            //
                            // 7,9 appear in row 1, cell 9 and row 3. cell 5
                            // neither 7 nor 9 appear in row 2, cells 1, 2 and 3
                            // this is a double elimination
                            //
                            // normally, we would only remove 7 and 9 from row 3, cell 7
                            // since that is the cell seen by both row 1, cell 9 and row 3, cell 5
                            // but the double elimination allows us to remove 7 and 9 from 
                            // row 1, cell 8 in addition to row 3, cell 

                            // check if the two values in the bilevel cells and be seen in the cells
                            // in the box not occupied by the bilevel cells in the target row
                            //
                            int cellIndex1 = cellSets[indices[1]][ii];
                            int cellIndex2 = cellSets[indices[2]][matchingCellIndex];


                            // we are only processing row and column cell sets
                            // box is cellset relative, each set of 3 cells are in a different box
                            int box1 = ii / 3;
                            int box2 = matchingCellIndex / 3;

                            bool[] usedBox = new bool[3];
                            usedBox[0] = false;
                            usedBox[1] = false;
                            usedBox[2] = false;

                            usedBox[box1] = true;
                            usedBox[box2] = true;

                            int unusedBox =
                                (usedBox[1] && usedBox[2]) ? 0 :
                                ((usedBox[0] && usedBox[1]) ? 2 : 1);

#if DEBUG_CRP
                            ShowDebug(sbx, string.Format("cell {0} is in box {1}, cell {2} is in box {3} => box {4} in unused",
                                _cells[cellIndex1].RowAndCol, box1,
                                _cells[cellIndex2].RowAndCol, box2,
                                unusedBox));
#endif

                            int indexOfFirstCellToCheck = 3 * unusedBox;

#if DEBUG_CRP
                            StringBuilder sb2 = new StringBuilder();
                            for (int kk = 0; kk < 3; kk++)
                            {
                                int indexOfCellToCheck = cellSets[indices[0]][indexOfFirstCellToCheck + kk];
                                sb2.Append(string.Format("Check cell {0} has values",
                                    _cells[indexOfCellToCheck].RowAndCol));
                                for (int vv = 0; vv < 9; vv++)
                                {
                                    if (_cells[indexOfCellToCheck].Maybe[vv])
                                    {
                                        sb2.Append(string.Format(" {0}", vv));
                                    }
                                }
                                sb2.AppendLine("");
                            }
                            ShowDebugNoNewLine(sbx, sb2.ToString());
             
#endif


                            bool bFoundFirstValue = false;
                            bool bFoundSecondValue = false;

                            for (int kk = 0; kk < 3; kk++)
                            {
                                int indexOfCellToCheck = cellSets[indices[0]][indexOfFirstCellToCheck + kk];

                                if (_cells[indexOfCellToCheck].Maybe[value1])
                                {
                                    bFoundFirstValue |= true;
#if DEBUG_CRP
                                    ShowDebug(sbx, string.Format("Found First Value {0} in cell {1}",
                                        value1, _cells[indexOfCellToCheck].RowAndCol));
#endif
                                }
                                if (_cells[indexOfCellToCheck].Maybe[value2])
                                {
                                    bFoundSecondValue |= true;
#if DEBUG_CRP
                                    ShowDebug(sbx, string.Format("Found Second Value {0} in cell {1}",
                                        value2, _cells[indexOfCellToCheck].RowAndCol));
#endif
                                }
                            }

                            if (!bFoundFirstValue && !bFoundSecondValue)
                            {
#if DEBUG_CRP
                                ShowDebug(sbx, string.Format("Double/Bonus Elimination of values {0} and {1}", value1, value2));

#endif
                                // bonus elimination - remove bilevel values from all
                                // cells in the boxes occupied by the bilevel cells except 
                                // for the bilevel cells

                                // bilevel cells are in rows indices[1] and indices [2]
                                for (int index = 1; index < 3; index++)
                                {
                                    for (int kk = 0; kk < 9; kk++)
                                    {
                                        // check cells in boxes which contain the bilevel cell
                                        // in the rows occupied by the bilevel cells
                                        if ((kk / 3) != unusedBox)
                                        {
                                            int cellIndexToTest = cellSets[indices[index]][kk];
                                            // exclude bilevel cells
                                            if (cellIndexToTest != cellSets[indices[index]][(index == 1) ? ii : matchingCellIndex])
                                            {
#if DEBUG_CRP
                                                StringBuilder sb3 = new StringBuilder();
                                                sb3.Append(string.Format("Testing Cell {0} Values", _cells[cellIndexToTest].RowAndCol));
                                                for (int vv = 0; vv < 9; vv++)
                                                {
                                                    if (_cells[cellIndexToTest].Maybe[vv])
                                                    {
                                                        sb3.Append(string.Format(" {0}", vv));
                                                    }
                                                }
                                                sb3.AppendLine("");
                                                ShowDebugNoNewLine(sbx, sb3.ToString());
#endif

                                                for (int vv = 0; vv < 9; vv++)
                                                {
                                                    if (((vv == value1) || (vv == value2)) && (_cells[cellIndexToTest].Maybe[vv]))
                                                    {
                                                        _cells[cellIndexToTest].Maybe[vv] = false;
                                                        ShowDebug(sbx, string.Format(">Eliminate Bonus value {0} from {1}", vv, _cells[cellIndexToTest].RowAndCol));
                                                        // cells have changed, reinitialize bilevel values info
                                                        InitializeBilevelLinkConnections();
                                                        bDone = true;
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                            else if (bFoundFirstValue ^ bFoundSecondValue)  // ^ is xor operator, true if the values are different
                            {
                                int valueToEliminate = (bFoundFirstValue) ? value1 : value2;
#if DEBUG_CRP
                                ShowDebug(sbx, string.Format("Single Elimination of value {0}",
                                    valueToEliminate));
#endif
                                // eliminate value from cells in 1th and 2th rows containing the value
                                for (int index = 1; index < 3; index++)
                                {
                                    for (int kk = 0; kk < 9; kk++)
                                    {
                                        // check cells in boxes which contain the bilevel cell
                                        // in the rows occupied by the bilevel cells
                                        if ((kk / 3) != unusedBox)
                                        {
                                            int cellIndexToTest = cellSets[indices[index]][kk];

                                            // exclude bilevel cells
                                            if (cellIndexToTest != cellSets[indices[index]][(index == 1) ? ii : matchingCellIndex])
                                            {
#if DEBUG_CRP
                                                StringBuilder sb3 = new StringBuilder();
                                                sb3.Append(string.Format("Testing Cell {0} Values", _cells[cellIndexToTest].RowAndCol));
                                                for (int vv = 0; vv < 9; vv++)
                                                {
                                                    if (_cells[cellIndexToTest].Maybe[vv])
                                                    {
                                                        sb3.Append(string.Format(" {0}", vv));
                                                    }
                                                }
                                                sb3.AppendLine("");
                                                ShowDebug(sbx, sb3.ToString());
#endif

                                                bool bCanSeeBilevel1 = CanSeeEachOther(cellIndexToTest, cellSets[indices[1]][ii]);
                                                bool bCanSeeBilevel2 = CanSeeEachOther(cellIndexToTest, cellSets[indices[2]][matchingCellIndex]);

#if DEBUG_CRP
                                                ShowDebug(sbx, string.Format("cell {0} can{1} see cell {2}",
                                                    _cells[cellIndexToTest].RowAndCol,
                                                    bCanSeeBilevel1 ? "" : "not",
                                                    _cells[cellSets[indices[1]][ii]].RowAndCol));
#endif
#if DEBUG_CRP
                                                ShowDebug(sbx, string.Format("cell {0} can{1} see cell {2}",
                                                    _cells[cellIndexToTest].RowAndCol,
                                                    bCanSeeBilevel2 ? "" : "not",
                                                    _cells[cellSets[indices[2]][matchingCellIndex]].RowAndCol));
#endif


                                                if (bCanSeeBilevel1 && bCanSeeBilevel2)
                                                {
                                                    for (int vv = 0; vv < 9; vv++)
                                                    {
#if DEBUG_CRP
                                                        if (vv == valueToEliminate)
                                                        {
                                                            ShowDebug(sbx, string.Format("vv {0} == valueToEliminate {1}",
                                                                vv, valueToEliminate));
                                                        }

#endif

                                                        if (vv == valueToEliminate)
                                                        {
                                                            if (_cells[cellIndexToTest].Maybe[vv])
                                                            {
                                                                _cells[cellIndexToTest].Maybe[vv] = false;
                                                                ShowDebug(sbx, string.Format(">Eliminate Single value {0} from {1}", vv, _cells[cellIndexToTest].RowAndCol));
                                                                // cells have changed, reinitialize bilevel values info
                                                                InitializeBilevelLinkConnections();
                                                                bDone = true;
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
#if DEBUG_CRP            
            if (bDone)
            {
                JWrite(sbx.ToString());
            }
#endif            
            return bDone;
        }

        private void ShowDebug(StringBuilder sbx, string message)
        {
            sbx.AppendLine(message);
            //JWriteLine(message);
        }
        private void ShowDebugNoNewLine(StringBuilder sbx, string message)
        {
            sbx.Append(message);
            //JWrite(message);
        }
    }
}
