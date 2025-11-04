using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private static int obtainCount = 0;

        private static bool bDoTellXYChain = false;

        // BilevelLinkConnections uses this routine to initialize the
        // BilevelCellFirstValue and BilevelCellSecondValue arrays
        private bool ObtainBilevelValuesOld(Cell cell, ref int value1, ref int value2)
        {
            obtainCount++;
            value1 = -1;
            value2 = -1;
            for (int vv = 0; vv < 9 ; vv++)
            {
                if (cell.Maybe[vv])
                {
                    if (value1 == -1)
                    {
                        value1 = vv;
                    }
                    else
                    { 
                        value2 = vv;
                        return true;
                    }
                }
            }
            return false;
        }

        private bool ObtainBilevelValues(Cell cell, ref int value1, ref int value2)
        {

            // use initialized values
            value1 = blc.BilevelCellFirstValue[cell.Location];
            value2 = blc.BilevelCellSecondValue[cell.Location];
            return (value1 != -1) && (value2 != -1);
        }

        // helper method to display a string append to depth string
        private void DisplayIndentedMessage(string stringDepth, string message)
        {
            if(bDoTellXYChain)
            {
                Debug.WriteLine("{0}{1}", stringDepth, message);
            }
        }
        // helper function to determine if a cell appears in a chain
        // return true if cell appears in chain; false otherwise
        private bool IsCellInChain(int depth, Cell cell, Chain chain, List<CellLink> cellLinks)
        {
            string stringDepth = EncodeDepth(depth);
            bool bInChain = false;
            for (int ii = 0; (ii < chain.LinkIndices.Count) && !bInChain; ii++)
            {
                bInChain = (cell.RowAndCol == cellLinks[chain.LinkIndices[ii]].FirstCell.RowAndCol);
            }
            if (!bInChain)
            {
                bInChain = (cell.RowAndCol == cellLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol);
            }
            return bInChain;
        }
        private string EncodeCellAndValues(Cell cell)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(cell.RowAndCol);
            for (int vv = 0; vv < 9; vv++)
            {
                if (cell.Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            return sb.ToString();
        }

        // given a chain of bilevel links, determine the values for each link
        // starting with each of the possible values of the first cell

        private List<int> CellValues(int firstCellValue, Chain chain, List<CellLink> bilevelStrongLinks)
        {
            List<int> valuesList = new List<int>();
            int currentValue = firstCellValue;
            int assignedValue = -1;
            int nextValue = -1;

            for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
            {
                CellLink currentCellLink = bilevelStrongLinks[chain.LinkIndices[cc]];

                int candidateValue1 = -1;
                int candidateValue2 = -1;

                bool bCurrentTwoValue = ObtainBilevelValues(currentCellLink.FirstCell, ref candidateValue1, ref candidateValue2);

                Cell testCell = (cc !=  chain.LinkIndices.Count -1) ?
                     bilevelStrongLinks[chain.LinkIndices[cc + 1]].FirstCell : 
                     bilevelStrongLinks[chain.LinkIndices[cc]].SecondCell;

                int nextCandidateValue1 = -1;
                int nextCandidateValue2 = -1;
 
                bool bTestTwoValue = ObtainBilevelValues(testCell, ref nextCandidateValue1, ref nextCandidateValue2);

                // the value for the next cell is
                // if the value for this cell is not the link value -> the link value
                // if the value for this cell is the link value, the then value from the
                // next cell which is not the link value
                assignedValue = currentValue;
                nextValue = (assignedValue != currentCellLink.Value) 
                    ? currentCellLink.Value 
                    : ((currentCellLink.Value == nextCandidateValue1) ? nextCandidateValue2 :nextCandidateValue1);

                valuesList.Add(assignedValue);
                currentValue = nextValue;
            }

            // add the value of the last cell to the chain
            valuesList.Add(currentValue);

            return valuesList;
        }

        private static int CalculateCommonEndValueOfChainInvocations = 0;
        private static double CalculateCommonEndValueOfChainTotalTime = 0;

        private int CalculateCommonEndValueOfChain(int depth, Chain chain, List<CellLink> bilevelStrongLinks)
        {
            Stopwatch timerCalculateCommonEndValueOfChain = new Stopwatch();
            timerCalculateCommonEndValueOfChain.Restart();
            CalculateCommonEndValueOfChainInvocations++;

            
            // first and last cell cannot be in the same row or column of the same box
            Cell firstCell = bilevelStrongLinks[chain.LinkIndices[0]].FirstCell;
            Cell lastCell = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count -1]].SecondCell;
            bool bSameBox = firstCell.Box == lastCell.Box;
            bool bSameRow = firstCell.Row == lastCell.Row;
            bool bSameColumn = firstCell.Column == lastCell.Column;
            if (bSameBox && (bSameRow || bSameColumn))
            {
                // DisplayIndentedMessage(
                //     EncodeDepth(depth), 
                //     string.Format("CalculateCommonEndValueOfChain {0} {1} SameRoW {2} SameColumn {3}",
                //         firstCell.RowAndCol, lastCell.RowAndCol, bSameRow, bSameColumn));
                return -1;
            }
            // determine possible values for first cell 
            // determine candidate values for current cell
            int candidateValue1 = -1;
            int candidateValue2 = -1;
            for (int vv = 0; (vv < 9) && ((candidateValue1 == -1) || (candidateValue2 == -1)); vv++)
            {
                if (bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.Maybe[vv])
                {
                    if (candidateValue1 == -1)
                    {
                        candidateValue1 = vv;
                    }
                    else
                    {
                        candidateValue2 = vv;
                    }
                }
            } 
            List<int> candidate1ValueList = CellValues(candidateValue1, chain, bilevelStrongLinks);
            List<int> candidate2ValueList = CellValues(candidateValue2, chain, bilevelStrongLinks);

            // for this to be a Hinge, the same value must appear as the first value of one chain
            // and the last value of the other chain

            bool bIsHinge1 = (candidate1ValueList[0] == candidate2ValueList[candidate1ValueList.Count - 1]); 
            bool bIsHinge2 = (candidate2ValueList[0] == candidate1ValueList[candidate1ValueList.Count - 1]); 

            int ret = -1;
            if (bIsHinge1)
            {
                ret = candidate1ValueList[0];
            }
            if (bIsHinge2)
            {
                ret = candidate2ValueList[0];
            }

#if USE_DOTELLY
            if (bDoTellY)
            {
                if (ret != -1)
                {
                    string stringDepth = EncodeDepth(depth);
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format("CommonEndValue {0} Values", ret));
                    for (int ii = 0; ii < candidate1ValueList.Count; ii++)
                    {
                        sb.Append(string.Format(" {0}", candidate1ValueList[ii]));
                    }
                    sb.Append(" | ");
                    for (int ii = 0; ii < candidate2ValueList.Count; ii++)
                    {
                        sb.Append(string.Format(" {0}", candidate2ValueList[ii]));
                    }

                    DisplayIndentedMessage(stringDepth, sb.ToString());
                }
            }
#endif            

            timerCalculateCommonEndValueOfChain.Stop();
            TimeSpan tsCalculateCommonEndValueOfChain = timerCalculateCommonEndValueOfChain.Elapsed;
            CalculateCommonEndValueOfChainTotalTime += tsCalculateCommonEndValueOfChain.TotalMicroseconds;
            return ret;
        }
        
        // XYChain consists of string linked bi level cells
        // first find bi level cells and then find strong links between them
        private void DisplayChain(int depth, Chain chain, List<Cell> candidateCells, List<CellLink> cellLinks)
        {
            if(bDoTellXYChain)
            {
                string stringDepth = EncodeDepth(depth);
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("Chain has {0} links value {1}", 
                    chain.LinkIndices.Count, cellLinks[chain.LinkIndices[0]].Value));
                for (int cli = 0; cli < chain.LinkIndices.Count; cli++)
                {
                    Debug.Write(stringDepth);
                    Debug.Write(string.Format(" Link [{0}] Index {1} Value {2} firstCell {3} secondCell {4} type {5} common",
                        cli,
                        chain.LinkIndices[cli],
                        cellLinks[chain.LinkIndices[cli]].Value,
                        cellLinks[chain.LinkIndices[cli]].FirstCell.RowAndCol,
                        cellLinks[chain.LinkIndices[cli]].SecondCell.RowAndCol,
                        Enum.GetName(typeof(CellLinkType),cellLinks[chain.LinkIndices[cli]].CellLinkType)));
                    for (int  ii = 0; ii < 9; ii++)
                    {
                        if ((cellLinks[chain.LinkIndices[cli]].FirstCell.Maybe[ii]) &&
                            (cellLinks[chain.LinkIndices[cli]].SecondCell.Maybe[ii]))
                        {
                            Debug.Write(string.Format(" {0}",ii));
                        }
                }
                Debug.WriteLine("");
                }
            }
        }

        
        // Bilevel cells have 2 possible values
        private List<Cell> FindBilevelCells()
        {
            List<Cell> ret = new List<Cell>();
            for (int ii = 0; ii < 81; ii++)
            {
                if (_cells[ii].ValueCount == 2)
                {
                    ret.Add(_cells[ii]);
                }
            }
            return ret;
        }

        // Bilevel cells have 2 possible values
        private List<Cell> FindMultilevelCells()
        {
            List<Cell> ret = new List<Cell>();
            for (int ii = 0; ii < 81; ii++)
            {
                if (_cells[ii].ValueCount > 2)
                {
                    ret.Add(_cells[ii]);
                }
            }
            return ret;
        }

        // List bi level cells and their values
        private void DisplayBilevelCells(List<Cell> bilevelCells)
        {
            if(bDoTellXYChain)
            {
                Debug.WriteLine(string.Format("There are {0} bilevel cells", bilevelCells.Count));
                int cc = 0;
                foreach (Cell cell in bilevelCells)
                {
                    Debug.Write(string.Format("Candidate [{0}] {1}", cc++, cell.RowAndCol));
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (cell.Maybe[vv])
                        {
                            Debug.Write(string.Format(" {0}", vv));
                        }
                    }
                    Debug.WriteLine("");  
                }
            }
        }

        // List bi level cells and their values
        private void DisplayBilevelCells(int depth, List<Cell> bilevelCells)
        {
            if(bDoTellXYChain)
            {
                string stringDepth = EncodeDepth(depth);
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("There are {0} bilevel cells", bilevelCells.Count));
                int cc = 0;
                foreach (Cell cell in bilevelCells)
                {
                    Debug.Write(stringDepth);
                    Debug.Write(string.Format("Candidate [{0}] {1}", cc++, cell.RowAndCol));
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (cell.Maybe[vv])
                        {
                            Debug.Write(string.Format(" {0}", vv));
                        }
                    }
                    Debug.WriteLine("");    
                }
            }
        }

        private string EncodeBilevelCell(Cell cell)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(cell.RowAndCol);
            for (int vv = 0; vv < 9; vv++)
            {
                if (cell.Maybe[vv])
                {
                    sb.Append(string.Format(" {0}", vv));
                }
            }
            return string.Format("{0}", sb.ToString());
        }

        private bool IsStrongLinkType(CellLinkType linkType)
        {
            bool ret = 
                (linkType == CellLinkType.InBox) ||
                (linkType == CellLinkType.Row) ||
                (linkType == CellLinkType.Column);
            return ret;
        }
#if CHECK_STRONG_LINK_BETWEEN_BILEVEL_CELLS
        private CellLinkType SetLinkTypeBilevel(Cell firstCell, Cell secondCell, int value)
        {
            CellLinkType ret = CellLinkType.None;
            // are cells in same row, column,box
            // row column takes precedence over box
            
            if (firstCell.Row == secondCell.Row)
            {
                // rows match
                // these must be only two cells in the row with that value
                bool foundAnother = false;
                for (int cc = 0; (cc < 9) & !foundAnother; cc++)
                {
                    Cell testCell = _cells[9 * firstCell.Row + cc];
                    foundAnother =
                        (firstCell.Location != testCell.Location) &&
                        (secondCell.Location != testCell.Location) &&
                        testCell.Maybe[value] &&
                        (testCell.ValueCount == 2);
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.Row;
                }
                else
                {
                    ret = CellLinkType.None;
                }
            }
            else if (firstCell.Column == secondCell.Column)
            {
                // cols match
                // these must be only two cells in the col with that value
                bool foundAnother = false;
                for (int rr = 0; (rr < 9) & !foundAnother; rr ++)
                {
                    Cell testCell = _cells[firstCell.Column + 9 * rr];
                    foundAnother =
                        (firstCell.Location != testCell.Location) &&
                        (secondCell.Location != testCell.Location) &&
                        testCell.Maybe[value] &&
                        (testCell.ValueCount == 2);
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.Column;
                }
                else
                {
                    ret = CellLinkType.None;
                }
            }
            else if (firstCell.Box == secondCell.Box)
            {
                // yes
                int boxrow = firstCell.Box / 3;
                int boxcol = firstCell.Box % 3;
                // then only these two cells in this box can have this value
                bool foundAnother = false;
                for (int rr = 0; (rr < 3) && !foundAnother; rr++)
                {
                    int cellRowOffset = 9 * (3 * boxrow + rr);
                    for (int cc = 0; (cc < 3) && !foundAnother; cc++)
                    {
                        int cellColOffset = 3 * boxcol + cc;
                        Cell testCell = _cells[cellRowOffset + cellColOffset];
                        foundAnother =
                            (firstCell.Location != testCell.Location) &&
                            (secondCell.Location != testCell.Location) &&
                            testCell.Maybe[value] &&
                            (testCell.ValueCount == 2);
                    }
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.InBox;
                }
                else
                {
                    ret = CellLinkType.None;
                }
            }
                     
            return ret;
        }
#endif
#if !CHECK_STRONG_LINK_BETWEEN_BILEVEL_CELLS
        private CellLinkType SetLinkTypeBilevel(Cell firstCell, Cell secondCell, int value)
        {
            CellLinkType ret = CellLinkType.None;
            // are cells in same row, column,box
            // row column takes precedence over box
            
            if (firstCell.Row == secondCell.Row)
            {
                ret = CellLinkType.Row;
            
            }
            else if (firstCell.Column == secondCell.Column)
            {
                ret = CellLinkType.Column;
            }
            else if (firstCell.Box == secondCell.Box)
            {
                ret = CellLinkType.InBox;
            }
                     
            return ret;
        }
#endif


        // find strong links between bilevel cells
        // separate links for each direction e.g. A1->A2 and A2->A1
        private List<CellLink> FindStrongBilevelLinks(List<Cell> bilevelCells)
        {
            List<CellLink> cellLinks = new List<CellLink>();

            if (bDoTellXYChain)
            {
                Debug.WriteLine(string.Format("FindStrongBilevelLinks {0} bilevelCells", bilevelCells.Count));
            }

            if (bilevelCells.Count == 0)
            {
                return cellLinks;
            }

            // For each  pair of bilevel cells and for each value in the first cell,
            // classify links

            int qq = 0;
            for (int ff = 0; ff < bilevelCells.Count -1 ; ff++)
            {
                Cell firstCell =  bilevelCells[ff];
                for (int ss = ff + 1; ss < bilevelCells.Count; ss++)
                {
                    Cell secondCell = bilevelCells[ss];
                    for (int ii = 0; ii < 9; ii++)
                    {
                        if ((firstCell.RowAndCol == "[B5]") && (secondCell.RowAndCol == "[C5]"))
                        {

                        }
                        if (firstCell.Maybe[ii] && secondCell.Maybe[ii])
                        {
                            //NB: no longer to pass ii and test link type with
                            // fixed SetLinkTypeBilevel
                            CellLinkType linkType = SetLinkTypeBilevel(firstCell, secondCell, ii);
                            if (IsStrongLinkType(linkType))
                            {
                                cellLinks.Add(new CellLink(firstCell, secondCell, ii, linkType));
                                cellLinks.Add(new CellLink(secondCell, firstCell, ii, linkType));
                            }
                        }
                    }
                }
            }
            return cellLinks;
        }

        private void DisplayBilevelCellLink(CellLink cellLink)
        {
            Debug.WriteLine(string.Format("{0}", EncodeBilevelCellLink(cellLink)));
        }


        private string EncodeBilevelCellLink(CellLink cellLink)
        {
            string firstCellLinkValues = "";
            for (int vv = 0; vv < 9; vv++)
            {
                if (cellLink.FirstCell.Maybe[vv])
                {
                    firstCellLinkValues += String.Format(" {0}", vv);
                }
            }

            string secondCellLinkValues = "";
            for (int vv = 0; vv < 9; vv++)
            {
                if (cellLink.SecondCell.Maybe[vv])
                {
                    secondCellLinkValues += String.Format(" {0}", vv);
                }
                
            }

            string ret = String.Format(
                "CellLink first {0} {1} second {2} {3} value {4} type {5}",
                cellLink.FirstCell.RowAndCol, 
                firstCellLinkValues,
                cellLink.SecondCell.RowAndCol, 
                secondCellLinkValues,
                cellLink.Value,
                Enum.GetName(typeof(CellLinkType), cellLink.CellLinkType));
            return ret;
        }

       
        private void DisplayBilevelChain(int depth, Chain chain, List<Cell> candidateCells, List<CellLink> bilevelCellLinks)
        {
            DisplayBilevelChain(depth, chain, bilevelCellLinks);
        }

        private void DisplayBilevelChain(int depth, Chain chain, List<CellLink> bilevelCellLinks)
        {
            string depthString = EncodeDepth(depth);
            for (int ii =0; ii < chain.LinkIndices.Count; ii++)
            {
                Debug.Write(depthString);
                Debug.WriteLine(string.Format("[{0}] Index [{1}] Link {2} Value {3}", 
                    string.Format("{0}",ii).PadLeft(2), 
                    string.Format("{0}",chain.LinkIndices[ii]).PadLeft(3),
                    EncodeBilevelCellLink(bilevelCellLinks[chain.LinkIndices[ii]]),
                    bilevelCellLinks[chain.LinkIndices[ii]].Value
                ));
            }
        }

        private void DisplayStrongBilevelLinks(List<CellLink> biLevelCellLinks)
        {
            if(bDoTellXYChain)
            {
                if (biLevelCellLinks.Count == 0)
                {
                    if(bDoTellXYChain)
                    {
                        Debug.WriteLine("No bilevel strong links");
                    }
                    return;
                }
                int qq = 0;
                foreach (CellLink bilevelCellLink in biLevelCellLinks)
                {
                    Debug.Write(string.Format("[{0}] ", qq++));
                    DisplayBilevelCellLink(bilevelCellLink);
                }
            }
        }

        private void DisplayStrongBilevelLinks(int depth, List<CellLink> biLevelCellLinks)
        {
            if(bDoTellXYChain)
            {
                string stringDepth = EncodeDepth(depth);

                if (biLevelCellLinks.Count == 0)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine("No bilevel strong links");
                    return;
                }
                int qq = 0;
                foreach (CellLink bilevelCellLink in biLevelCellLinks)
                {
                    Debug.Write(stringDepth);
                    Debug.Write(string.Format("[{0}] ", qq++));
                    DisplayBilevelCellLink(bilevelCellLink);
                }
            }
        }

        private static string EncodeDepth(int depth)
        {
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < depth; ii++)
            {
                sb.Append(".");
            }
            return sb.ToString();
        }
        // test if a value found in the cell is valid given the links in a specific chain

        // e.g. supposing the following
        //
        //      2     ... 7      8       9
        // G              4-8   2-4-5   2-5
        // H    3-9       7-9   1-5     1-5-9
        // I              6     3       8-9
        //
        // if the first link in the chain is H7-I9, then we have for cell values either
        // H7 == 7 and I9 == or H7 == 9 and I9 == 8
        // 
        // lets say that first link in the chain is H7-I9 and the last link is H2 which has the values 3 and 9
        //
        // by tracing values, we know that if the I7 value is 7, the H2 value must be 9
        // and that if I7 is 9 then H2 must be 3
        // 
        // it seems that the 9 in H9 could see either the 9 in H2 or the 9 in H7 and could be eliminated
        //
        // however, if H7 is 9 then H9 cannot be 9, and if H7 is 7, then I9 is 9 and H9 cannot be 9
        // 
        // Hence, since H9 can never be 9, we do not have a common end value
        //
        // the operation criterion is that either H7 or I9 must be 9, which means that 
        
        private bool IsFoundValueValid(int depth, int foundValue, Cell testCell, Chain chain, List<CellLink> biLevelStrongLinks)
        {
            // walk the chain looking for a link which does not contain the testCell and
            // is in the same box as the testCell and has the same value as the shared value
            // if this link exists, then the shared value found in the cell is not valid
            for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
            {
                CellLink testLink = biLevelStrongLinks[chain.LinkIndices[cc]];
                // does the link have the same value as the foundValue
                if (testLink.Value == foundValue)
                {
                    // yes
                    Cell firstCell = testLink.FirstCell;
                    Cell secondCell = testLink.SecondCell;
                    // check that neither the first or second cell are identical to cell
                    if ((firstCell.RowAndCol != testCell.RowAndCol) && (secondCell.RowAndCol != testCell.RowAndCol))
                    {
                        // neither the first nor second cell in the link are the testCell
                        // is the link in the same box as the testCell
                        if ((firstCell.Box == testCell.Box) && (secondCell.Box == testCell.Box))
                        {
                            // yes
                            // the cell cannot have the shared value
                            // DisplayIndentedMessage(
                            //     EncodeDepth(depth),
                            //     string.Format("Cell {0} value {1} is not valid due to {2} Box", 
                            //         testCell.RowAndCol, 
                            //         foundValue,
                            //         EncodeBilevelCellLink(testLink)));
                            return false;
                        }
                        if ((firstCell.Row == testCell.Row) && (secondCell.Row == testCell.Row))
                        {
                            // yes
                            // the cell cannot have the shared value
                            // DisplayIndentedMessage(
                            //     EncodeDepth(depth),
                            //     string.Format("Cell {0} value {1} is not valid due to {2} Row", 
                            //         testCell.RowAndCol, 
                            //         foundValue,
                            //         EncodeBilevelCellLink(testLink)));
                            return false;
                        }
                        if ((firstCell.Column == testCell.Column) && (secondCell.Column == testCell.Column))
                        {
                            // yes
                            // the cell cannot have the shared value
                            // DisplayIndentedMessage(
                            //     EncodeDepth(depth),
                            //     string.Format("Cell {0} value {1} is not valid due to {2} Column", 
                            //         testCell.RowAndCol, 
                            //         foundValue,
                            //         EncodeBilevelCellLink(testLink)));
                            return false;
                        }
                        
                    }
                }
            }  
            return true;
        }

        private void DisplayCellsAsText(int depth, Cell [] cells, int width)
        {
            if(bDoTellXYChain)
            {
                string encodedCells = EncodeCellsAsText(depth, cells, width);
                Debug.Write(encodedCells);                
            }
        }
        // determine width of cell display from max value in any cell
        private string EncodeCellsAsText(int depth, Cell [] cells)
        {
            TrackCall("EncodeCellsAsText");
            int maxValuesInACell = -1;
            for (int ii = 0; ii < 81; ii++)
            {
                if (maxValuesInACell < _cells[ii].ValueCount)
                {
                    maxValuesInACell = _cells[ii].ValueCount;
                }
            }
            return EncodeCellsAsText(depth, cells, maxValuesInACell);
        }

        private string EncodeCellsAsText(int depth, Cell [] cells, int width)
        {
            TrackCall("EncodeCellsAsText(width)");

            string stringDepth = EncodeDepth(depth);
            StringBuilder sb = new StringBuilder();
            
            for (int row = 0; row < 9; row++)
            {
                sb.Append(stringDepth);
                for (int col = 0; col < 9; col++)
                {
                    int cellIdx = 9*row + col;
                    Cell currentCell = cells[cellIdx];

                    StringBuilder sb1 = new StringBuilder();
                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (currentCell.Maybe[vv])
                        {
                            sb1.Append(string.Format("{0}", vv));
                        }
                    }
                    sb.Append(sb1.ToString().PadLeft(width, ' '));
                    if (col != 8)
                    {
                        sb.Append(" ");
                    }
                }
                sb.AppendLine("");
            }
            sb.AppendLine(stringDepth);
            return sb.ToString();
        }
        
        private string EncodeCellValuesAsText(int depth, Cell[] cells)
        {
            TrackCall("EncodeCellValuesAsText(width)");

            string stringDepth = EncodeDepth(depth);
            StringBuilder sb = new StringBuilder();

            for (int row = 0; row < 9; row++)
            {
                sb.Append(stringDepth);
                for (int col = 0; col < 9; col++)
                {
                    int cellIdx = 9 * row + col;
                    Cell currentCell = cells[cellIdx];

                    for (int vv = 0; vv < 9; vv++)
                    {
                        if (currentCell.Maybe[vv])
                        {
                            sb.Append(string.Format("{0}", vv + 1));
                        }
                    }
                    if (col != 8)
                    {
                        sb.Append(" ");
                    }
                }
                sb.AppendLine("");
            }
            sb.AppendLine(stringDepth);
            return sb.ToString();
        }


        // return true if a cell was changed from bilevel to not bilevel or vice versa
        private bool EndChainIfSharedValue(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks,
            ref int valuesChanged)
        {
            return EndChainIfSharedValue(depth, chain, candidateCells, bilevelStrongLinks, null, ref valuesChanged);
        }

        // each value can only appear once in any row, column, or box

        private static int ACVInvocations = 0;
        private static double ACVTotalTime = 0;

        public static void DisplayACVInfo()
        {
            if (ACVInvocations != 0)
            {
                if(bDoTellXYChain)
                {
                    Debug.WriteLine(string.Format("ACV Invocations {0} TotalTime {1} Average {2}",
                        ACVInvocations, ACVTotalTime, ACVTotalTime/(double) ACVInvocations));
                }
            }
        }

        private bool AreCellsValid(Cell [] cellsToCheck)
        {
            ACVInvocations++;
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            bool ret = AreCellsValidWork(cellsToCheck);
            timer.Stop();
            TimeSpan timeTaken = timer.Elapsed;
            ACVTotalTime += timeTaken.TotalMicroseconds;
            return ret;
        }

        private int ObtainValueOfCell(Cell cell)
        {
            for (int vv = 0; vv < 9; vv++)
            {
                if (cell.Maybe[vv])
                {
                    return vv;
                }
            }
            return -1;
        }

        private bool AreCellsValidWork(Cell [] cellsToCheck)
        {
            // check rows
            for (int rr = 0; rr < 9; rr++)
            {
                int [] valCount = new int[9];
                for (int ii = 0; ii < 9; ii++)
                {
                    valCount[ii] = 0;
                }
                for (int cc = 0; cc < 9; cc++)
                {
                    int idx = 9 * rr + cc;
                    int value = ObtainValueOfCell(cellsToCheck[idx]);
                    //if ((value == -1) || (valCount[value] != 0))
                    if (valCount[value] != 0)
                    {
                        return false;
                    }
                    valCount[value]++;
                    
                }
            }

            // check columns
            for (int cc = 0; cc < 9; cc++)
            {
                int [] valCount = new int[9];
                for (int ii = 0; ii < 9; ii++)
                {
                    valCount[ii] = 0;
                }
                for (int rr = 0; rr < 9; rr++)
                {
                    int idx = 9 * rr + cc;
                    int value = ObtainValueOfCell(cellsToCheck[idx]);
                    //if ((value == -1) || (valCount[value] != 0))
                    if (valCount[value] != 0)
                    {
                        return false;
                    }
                    valCount[value]++;
                }
            }

            // check boxes
            for (int box = 0; box < 9; box++)
            {
                int boxRow = box / 3;
                int boxCol = box % 3;
                int [] valCount = new int[9];
                for (int ii = 0; ii < 9; ii++)
                {
                    valCount[ii] = 0;
                }
                for (int idx = 0; idx < 9; idx++)
                {
                    int rowInBox = idx / 3;
                    int colInBox = idx % 3;
                    int rrr = 3 * boxRow + rowInBox;
                    int ccc = 3 * boxCol + colInBox;
                    int jdx = 9 * rrr + ccc;
                    int value = ObtainValueOfCell(cellsToCheck[jdx]);
                    if (valCount[value] != 0)
                    {
                        return false;
                    }
                    valCount[value]++;
                }
            }
          return true;
        }

        private static int OuterInvocations = 0;
        private static double OuterTotalTime = 0;

        public static void DisplayOuterInfo()
        {
            if (OuterInvocations != 0)
            {
                if(bDoTellXYChain)
                {
                    Debug.WriteLine(string.Format("Outer Invocations {0} TotalTime {1} Average {2}",
                        OuterInvocations, OuterTotalTime, OuterTotalTime/(double) OuterInvocations));
                }
            }
        }

        private static int InnerInvocations = 0;
        private static double InnerTotalTime = 0;

        public static void DisplayInnerInfo()
        {
            if (InnerInvocations != 0)
            {
                if(bDoTellXYChain)
                {
                    Debug.WriteLine(string.Format("Inner Invocations {0} TotalTime {1} Average {2}",
                        InnerInvocations, InnerTotalTime, InnerTotalTime/(double) InnerInvocations));
                }
            }
        }

        private static int EndChainInvocations = 0;
        private static double EndChainTotalTime = 0;

        private bool EndChainIfSharedValue(
            int depth,
            Chain chain,
            List<Cell> originalCandidateCells,
            List<CellLink> bilevelStrongLinks,
            List<DroppedCell>? droppedCells,
            ref int valuesChanged)
        {

            string stringDepth = EncodeDepth(depth);

            EndChainInvocations++;
            var timerEndChain = new System.Diagnostics.Stopwatch();
            timerEndChain.Start();
            valuesChanged = 0;
            
            bool bEliminatedCellChangedBilevelStatus = false;
            // Cells are bilevel - they have 2 possible values
            //
            // internally cell values are 0 - 8 (externally they are  1 - 9)

            // when do the first and last cells in a chain share a value
            // link pattern is all On or All Off
            //
            //  Link [0] Index 5 Value 5 firstCell [C2] secondCell [A1] type InBox common 5
            //  Link [1] Index 0 Value 1 firstCell [A1] secondCell [A5] type Row common 1
            //  Link [2] Index 8 Value 8 firstCell [A5] secondCell [A7] type Row common 8
            // where C2 has values 4 and 5
            //       A1 has values 1 and 5
            //       A5 uas values 1 and 8
            //       A7 has values 4 and 8
            //EndChainIfSharedValue
            // we either All On or All Off
            //
            // the link between A1 and A5 is 1 -> A1 On is 1, A1 Off is 5
            // the link between A5 and A7 is 8 -> A5 On is 8, A5 Off is 1
            // the link between A5 and A7 is 8 -> A7 On is 4, A7 off is 8   
 
            // 
            // so  On  On  On  On  -> 5 1 8 4
            //    Off Off Off Off  -> 4 5 1DisplayBilevelChain(depth, chain, candidateCells, bilevelStrongLinks); 8
            //
            // However, if the chain waas           }
            //  Link [0] Index 5 Value 5 firstCell [C2] secondCell [A1] type InBox common 5
            //  Link [1] Index 0 Value 1 firstCell [A1] secondCell [A5] type Row common 1
            //  Link [2] Index 8 Value 8 firstCell [A5] secondCell [A7] type Row common 8
            //  Link [3] Index 8 Value 6 firstCell [A7] secondCell [A9] type Row common 6
            // where C2 has values 4 and 5
            //       A1 has values 1 and 5
            //       A5 uas values 6 and 8
            //       A7 has values 4 and 6int previousNumberOfValuesInCell = candidateCells[tt].ValueCount;
            //
            // we either All On or All Off
            //
            // the link between C2 and A1 is 5 -> C2 On is 5, C2 Off is 4
            // the link between A1 and A5 is 1 -> A1 On is 1, A1 Off is 5
            // the link between A5 and A7 is 8 -> A5 On is 8, A5 Off is 1
            // the link between A7 and A9 is 6 -> A7 On is 6, A7 off is 8
            // the link between A7 and A9 is 6 -> A9 On is 4, A7 off is 6
            // 
            // so  On  On  On  On  On  On   -> 5 1 8 6 4 
            //    Off Off Off Off Off Off   -> 4 5 1 8 6 
            //
            
            bool bShareValue = false;
            int sharedValue = -1;
            CellLink lastLink = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]];
            if (chain.LinkIndices.Count > 1)
            {
#if OLD_SHARED_VALUE_TEST  
                Cell firstCell = bilevelStrongLinks[chain.LinkIndices[0]].FirstCell;
                Cell lastCell = lastLink.SecondCell;

                // do first and last cell share a value
                for (int vv = 0; (vv < 9) && !bShareValue; vv++)
                {
                    bShareValue =  firstCell.Maybe[vv] && lastCell.Maybe[vv];
                    if (bShareValue)candidateCells[tt].Maybe[sharedValue]
                    {
                        sharedValue = vv;
                    }
                }
#endif
#if !OLD_SHARED_VALUE_TEST                

                sharedValue = CalculateCommonEndValueOfChain(depth, chain, bilevelStrongLinks);
                bShareValue = (sharedValue != -1);
                //X Debug.Write(stringDepth);
                //X Debug.WriteLine(string.Format("bShareValue {0} sharedValue {1}", bShareValue, sharedValue));
#endif                
            }
            
            if (bShareValue)
            {
                // shared value, look for cells which see both first and last cell

                List<Cell> candidateCells = originalCandidateCells;

                

                if (droppedCells != null)
                {
                    OuterInvocations++;
                    var timer1 = new System.Diagnostics.Stopwatch();
                    timer1.Start();
                    
#if USE_DOTELLQ
                    if (bDoTellQ)
                    {
                        Debug.WriteLine(string.Format("{0}Original cells", stringDepth));
                            DisplayCellsAsText(depth, _cells, 3);
                    }
#endif                    

                    // initialize tempCells with current contents of cells
                    Cell [] tempCells = new Cell[81];
                    for (int cc = 0; cc < 81; cc++)
                    {
                        tempCells[cc] = new Cell(_cells[cc]);
                    } 

                    List<DroppedCell> useDroppedCells = droppedCells;
             
                    bool [] bDroppedCell = new bool[81];
                    int [] droppedCellValue = new int [81];
                    while (useDroppedCells.Count > 0)
                    {
                        InnerInvocations++;
                        var timer = new System.Diagnostics.Stopwatch();
                        timer.Start();
#if USE_DOTELLQ                        
                        if (bDoTellQ)
                        {
                            Debug.WriteLine(string.Format("{0}useDroppedCells.Count {1}", stringDepth, useDroppedCells.Count));
                        }
#endif                        
                        List<DroppedCell> newDroppedCells = new List<DroppedCell>();

                        
                        for (int cc = 0; cc < 81; cc++)
                        {
                            bDroppedCell[cc] = false;
                        }

                        
                        for (int cc = 0; cc < 81; cc++)
                        {
                            droppedCellValue[cc] = -1;
                        }

                        for (int dd = 0; dd < useDroppedCells.Count; dd++)
                        {
                            bDroppedCell[useDroppedCells[dd].Cell.Location] = true;
                            droppedCellValue[useDroppedCells[dd].Cell.Location] = useDroppedCells[dd].ValueRetained;
                        }

#if USE_DOTELLQ
                        if (bDoTellQ)
                        {
                            Debug.WriteLine(string.Format("{0}droppedCells", stringDepth));
                            for (int dd = 0; dd < droppedCells.Count; dd++)
                            {
                                Debug.WriteLine(string.Format("{0}droppedCells[{1}] {2} ValueRetained {3}",
                                    stringDepth, dd, EncodeBilevelCell(droppedCells[dd].Cell), droppedCells[dd].ValueRetained));
                            }
                            Debug.WriteLine(string.Format("{0}bDroppedCell", stringDepth));
                            for (int rr = 0; rr < 9; rr++)
                            {
                                StringBuilder sb = new StringBuilder();
                                sb.Append(stringDepth);
                                for (int cc = 0; cc < 9; cc++)
                                {
                                    int index = 9 * rr + cc;
                                    sb.Append(string.Format("{0} ", bDroppedCell[index] ? "1" : "0"));
                                }
                                Debug.WriteLine(sb.ToString());
                            }
                            Debug.WriteLine(string.Format("{0}droppedCellValue", stringDepth));
                            for (int rr = 0; rr < 9; rr++)
                            {
                                StringBuilder sb = new StringBuilder();
                                sb.Append(stringDepth);
                                for (int cc = 0; cc < 9; cc++)
                                {
                                    int index = 9 * rr + cc;
                                    sb.Append(string.Format("{0} ", 
                                        (droppedCellValue[index] == -1)? "-" : string.Format("{0}", droppedCellValue[index])));
                                }
                                Debug.WriteLine(sb.ToString());
                            }
                        }
#endif                        
                        
                        // create an updated candidateCells 
                        // copy _cells to temp
                        // for each non single level cell in temp, propagate single valued cells
                        //  in the same row, column, box
                        // generate updated candidateCells from non single level cells in temp

                        // covert dropped cell list to arrays for fast access

                        
#if USE_DOTELLQ
                        if (bDoTellQ)
                        {
                            Debug.WriteLine(string.Format("{0}tempCells", stringDepth));
                            DisplayCellsAsText(depth, tempCells, 3);
                        }
#endif                        

                        // force tempCells to have the value of the dropped cells
                        for (int cc = 0; cc < useDroppedCells.Count; cc++)
                        {
                            for (int vv = 0; vv < 9; vv++)
                            {
                                tempCells[useDroppedCells[cc].Cell.Location].Maybe[vv] = 
                                    (vv == useDroppedCells[cc].ValueRetained);
                            }
                        }

#if USE_DOTELLQ
                        if (bDoTellQ)
                        {
                            Debug.WriteLine(string.Format("{0}After force of droppedCells", stringDepth));
                            DisplayCellsAsText(depth, tempCells, 3);
                        }
#endif                        

                        for (int cc = 0; cc < 81; cc++)
                        {
                            if (tempCells[cc].ValueCount != 1) 
                            {
                                for (int column = 0; column < 9; column++)
                                {
                                    if (column != tempCells[cc].Column)
                                    {
                                        int index = 9*tempCells[cc].Row + column;
                                        // check if this is the index of a dropped cell
                                        if (bDroppedCell[index])
                                        {
                                            int value = droppedCellValue[index];
                                            
#if USE_DOTELLQ
                                            if (bDoTellQ)
                                            {
                                                if(tempCells[cc].Maybe[value])
                                                {
                                                    Debug.WriteLine(string.Format(
                                                        "{0}cc {1} Column {2} row {3} column {4} index {5} clear {6}",
                                                        stringDepth, cc, column,
                                                        tempCells[cc].Row, tempCells[cc].Column,
                                                        index, value));
                                                }
                                            }
#endif                                            

                                            int wasValueCount = tempCells[cc].ValueCount;
                                            tempCells[cc].Maybe[value] = false;
                                            int isValueCount = tempCells[cc].ValueCount;

                                            // did we created a new dropped cell?
                                            if ((wasValueCount > 1) && (isValueCount == 1))
                                            { 
                                                //yes
                                                DroppedCell newDroppedCell = new DroppedCell(tempCells[cc], 0,ObtainValueOfCell(tempCells[cc]));
                                                newDroppedCells.Add(newDroppedCell);

                                            }
                                        }
                                    }
                                }
                            }


                            if (tempCells[cc].ValueCount != 1) 
                            {
                                for (int row = 0; row < 9; row++)
                                {
                                    if (row != tempCells[cc].Row)
                                    {
                                        int index = 9*row + tempCells[cc].Column;
                                        if (bDroppedCell[index])
                                        {
                                            int value = droppedCellValue[index];

#if USE_DOTELLQ
                                            if (bDoTellQ)
                                            {
                                                if (tempCells[cc].Maybe[value])
                                                {
                                                    Debug.WriteLine(string.Format(
                                                    "{0}cc {1} Row {2} row {3} column {4} index {5} clear {6}",
                                                    stringDepth, row, tempCells[cc].Column,
                                                    tempCells[cc].Row, tempCells[cc].Column,
                                                    index, value));
                                                }
                                            }
#endif                                            

                                            int wasValueCount = tempCells[cc].ValueCount;
                                            tempCells[cc].Maybe[value] = false;
                                            int isValueCount = tempCells[cc].ValueCount;

                                            // did we created a new dropped cell?
                                            if ((wasValueCount > 1) && (isValueCount == 1))
                                            {
                                                //yes
                                                DroppedCell newDroppedCell = new DroppedCell(tempCells[cc], 0,ObtainValueOfCell(tempCells[cc]));
                                                newDroppedCells.Add(newDroppedCell);

                                            }
                                        }
                                    }
                                }
                            }

                            if (tempCells[cc].ValueCount != 1) 
                            {
                                int box = tempCells[cc].Box;
                                int boxRow = box / 3;
                                int boxCol = box % 3;
                                for (int idx = 0; idx < 9; idx++)
                                {
                                    int rowInBox = idx / 3;
                                    int colInBox = idx % 3;
                                    if ((boxRow != rowInBox) || (boxCol != colInBox))
                                    {
                                        int row = (3 * boxRow) + rowInBox;
                                        int col = (3 * boxCol) + colInBox;
                                        int index = 9*row + col;
                                        if (bDroppedCell[index])
                                        {
                                            int value = droppedCellValue[index];
                                        
#if USE_DOTELLQ
                                            if (bDoTellQ)
                                            {
                                                if (tempCells[cc].Maybe[value])
                                                {
                                                    Debug.WriteLine(string.Format(
                                                        "{0}cc {1} Box {2} idx {3} boxRow {4} boxCol {5} rowInBox {6} colInBox {7} row {8} column {9} index {10} clear {11}",
                                                        stringDepth, 
                                                        cc, box, idx, boxRow, boxCol, rowInBox, colInBox,
                                                        row, col,
                                                        index, value));
                                                }
                                            }
#endif                                            

                                            int wasValueCount = tempCells[cc].ValueCount;
                                            tempCells[cc].Maybe[value] = false;
                                            int isValueCount = tempCells[cc].ValueCount;

                                            // did we created a new dropped cell?
                                            if ((wasValueCount > 1) && (isValueCount == 1))
                                            {
                                                //yes
                                                DroppedCell newDroppedCell = new DroppedCell(tempCells[cc], 0,ObtainValueOfCell(tempCells[cc]));
                                                newDroppedCells.Add(newDroppedCell);

                                            }
                                        }
                                    }
                                }
                            }
                        }

                        List<Cell> useCandidateCells = new List<Cell>();
                        for (int cc = 0; cc < 81; cc++)
                        {
                            if (tempCells[cc].ValueCount > 1)
                            {
                                useCandidateCells.Add(new Cell(tempCells[cc]));
                            }
                        }

                        
#if USE_DOTELLQ                       
                        if (bDoTellQ)
                        {
                            Debug.WriteLine(string.Format("{0}Propagated cells", stringDepth));
                            DisplayCellsAsText(depth, tempCells, 3);
                            Debug.WriteLine(string.Format("{0}candidateCells", stringDepth));
                            for (int cc = 0; cc < candidateCells.Count; cc++)
                            {
                                Debug.WriteLine(string.Format("{0}candidateCells[{1}] {2}",Debug
                                    stringDepth, cc, EncodeBilevelCell(candidateCells[cc])));
                            }
                            Debug.WriteLine(string.Format("{0}useCandidateCells", stringDepth));
                            for (int cc = 0; cc < useCandidateCells.Count; cc++)
                            {
                                Debug.WriteLine(string.Format("{0}useCandidateCells[{1}] {2}",
                                    stringDepth, cc, EncodeBilevelCell(useCandidateCells[cc])));
                            }
                            candidateCells = useCandidateCells;
                            Debug.WriteLine(string.Format("{0}newDroppedCells", stringDepth));
                            for (int cc = 0; cc < newDroppedCells.Count; cc++)
                            {
                                Debug.WriteLine(string.Format("{0}newDroppedCells[{1}] {2} {3}",
                                    stringDepth, cc, EncodeBilevelCell(newDroppedCells[cc].Cell), newDroppedCells[cc].ValueRetained));
                            }
                        }
#endif                        
                        useDroppedCells = newDroppedCells;
                        timer.Stop();
                        TimeSpan timeTaken = timer.Elapsed;
                        InnerTotalTime += timeTaken.TotalMicroseconds;
                    
                    }

                    bool bValidCells = AreCellsValid(tempCells);
#if USE_DOTELLQ                    
                    if (bDoTellQ)
                    {
                        Debug.WriteLine(string.Format("{0}Cells are{1} valid", stringDepth, bValidCells ? "" : " NOT"));
                    }
#endif                    
                    if (!bValidCells)
                    {
                        return false;
                    }
                    timer1.Stop();
                    TimeSpan timeTaken1 = timer1.Elapsed;
                    OuterTotalTime += timeTaken1.TotalMicroseconds;
                }

 
                // find shared value in any of the candidate cells 
                for (int tt = 0; tt < candidateCells.Count; tt++)
                {
                    if (candidateCells[tt].Maybe[sharedValue])
                    {
                        if (IsFoundValueValid(depth, sharedValue, candidateCells[tt], chain, bilevelStrongLinks))
                        {
                            bool bAlreadyInChain = false;
                            for (int cc = 0; (cc < chain.LinkIndices.Count) && !bAlreadyInChain; cc++)
                            {
                                bAlreadyInChain = 
                                    candidateCells[tt].RowAndCol == bilevelStrongLinks[chain.LinkIndices[cc]].FirstCell.RowAndCol;
#if USE_DOTELLY
                                if (bDoTellY)
                                {
                                    DisplayIndentedMessage(stringDepth,
                                        string.Format("candidateCells[{0}].RowAndCol {1} == bilevelStrongLinks[chain.LinkIndices[{2}].FirstCell.RowAndCol {3} {4}",
                                            tt, candidateCells[tt].RowAndCol, cc, bilevelStrongLinks[chain.LinkIndices[cc]].FirstCell.RowAndCol, bAlreadyInChain));
                                }                                    
#endif
                            }
                            if (bAlreadyInChain)
                            {
                                continue;
                            }

#if USE_DOTELLY
                            if (bDoTellY)
                            {
                                DisplayIndentedMessage(stringDepth,
                                    string.Format("candidateCells[{0}].RowAndCol {1} == bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1] {2} ].SecondCell.RowAndCol) {3} {4}",
                                       tt,
                                       candidateCells[tt].RowAndCol,
                                       chain.LinkIndices[chain.LinkIndices.Count - 1],
                                       bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol,
                                       candidateCells[tt].RowAndCol == bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol));
                            }
#endif                            
                            if (candidateCells[tt].RowAndCol ==
                                bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol)
                            {
                                continue;
                            } 

                            bool bSameRowAsFirst  = (candidateCells[tt].Row == bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.Row);
                            bool bSameColumnAsFirst = (candidateCells[tt].Column == bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.Column);
                            bool bSameBoxAsFirst = (candidateCells[tt].Box == bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.Box);
                            bool bSameRowAsLast  = (candidateCells[tt].Row == bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.Row);
                            bool bSameColumnAsLast = (candidateCells[tt].Column == bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.Column);
                            bool bSameBoxAsLast = (candidateCells[tt].Box == bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.Box);
                            
#if USE_DOTELLY
                            if (bDoTellY)
                            {
                                DisplayIndentedMessage(stringDepth,
                                    string.Format("(bSameRowAsFirst {0} && bSameColumnAsLast {1}) {2}",
                                    bSameRowAsFirst,
                                    bSameColumnAsLast,
                                    (bSameRowAsFirst && bSameColumnAsLast)));
                                DisplayIndentedMessage(stringDepth,
                                    string.Format("(bSameColumnFirst {0} && bSameRowAsLast {1}) {2}",
                                    bSameColumnAsFirst,
                                    bSameRowAsLast,
                                    (bSameColumnAsFirst && bSameRowAsLast)));
                                DisplayIndentedMessage(stringDepth,
                                    string.Format("(bSameRowAsFirst {0} || bSameColumnAsFirst {1}) {2} && bSameBoxAsLast {3}) {4}",
                                    bSameRowAsFirst, 
                                    bSameColumnAsFirst,
                                    (bSameRowAsFirst || bSameColumnAsFirst),
                                    bSameBoxAsLast,
                                    (bSameRowAsFirst || bSameColumnAsFirst) && bSameBoxAsLast));

                                DisplayIndentedMessage(stringDepth,
                                    string.Format("(bSameRowAsLast {0} || bSameColumnAsLast {1}) {2} && bSameBoxAsFirst {3}) {4}",
                                    bSameRowAsLast, 
                                    bSameColumnAsLast,
                                    (bSameRowAsLast || bSameColumnAsLast),
                                    bSameBoxAsFirst,
                                    (bSameRowAsLast || bSameColumnAsLast) && bSameBoxAsFirst));
                                     
                                DisplayIndentedMessage(stringDepth, "((bSameRowAsFirst && bSameColumnAsLast) ||");
                                DisplayIndentedMessage(stringDepth, " (bSameColumnAsFirst && bSameRowAsLast) ||");
                                DisplayIndentedMessage(stringDepth, " ((bSameRowAsFirst || bSameColumnAsFirst) && bSameBoxAsLast) ||");
                                DisplayIndentedMessage(stringDepth,
                                    string.Format("((bSameRowAsLast || bSameColumnAsLast) && bSameBoxAsFirst) {0}",
                                        ((bSameRowAsFirst && bSameColumnAsLast) ||
                                         (bSameColumnAsFirst && bSameRowAsLast) ||
                                         ((bSameRowAsFirst || bSameColumnAsFirst) && bSameBoxAsLast) || 
                                         (bSameRowAsLast || bSameColumnAsLast) && bSameBoxAsFirst)));
                            }
#endif                             
 
                            if ((bSameRowAsFirst && bSameColumnAsLast) ||
                                (bSameColumnAsFirst && bSameRowAsLast) ||
                                ((bSameRowAsFirst || bSameColumnAsFirst) && bSameBoxAsLast) ||
                                ((bSameRowAsLast || bSameColumnAsLast) && bSameBoxAsFirst) 
                            )
                            {
                                // ascertain that end cells are different cells
                                if (bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.RowAndCol !=
                                    bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol)
                                {
                                    // eliminate common value from this cell

                                    Cell lastCellinChain = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell;
                                    Cell cellAdded = candidateCells[tt];

                                    //if (bDoTellY)
                                    {
                                        Debug.Write(stringDepth);
                                        Debug.WriteLine(string.Format(
                                            "*** XYChain eliminate shared value {0} from cell {1} which can see first cell {2} and last cell {3} ***",
                                            sharedValue,
                                            candidateCells[tt].RowAndCol,
                                            bilevelStrongLinks[chain.LinkIndices[0]].FirstCell.RowAndCol,
                                            bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]].SecondCell.RowAndCol));
                                    }


                                    //if (bDoTellY)
                                    {
                                        Debug.WriteLine(string.Format("{0}Chain is{1} terminal",
                                            stringDepth, chain.Terminal ? "" : " NOT"));
                                        Debug.WriteLine(string.Format("{0}{1}", stringDepth, EncodeChainAndValues(chain, bilevelStrongLinks)));
                                        string why = "";
                                        bool bSameValue = SameRowColumnBoxValue(chain, bilevelStrongLinks, ref why);
                                        if (bSameValue)
                                        {
                                            Debug.WriteLine(string.Format("{0}{1}", stringDepth, why));
                                        }
                                        DisplayBilevelChain(depth, chain, candidateCells, bilevelStrongLinks);
                                    }
                                    int previousNumberOfValuesInCell = candidateCells[tt].ValueCount;
                                    candidateCells[tt].Maybe[sharedValue] = false;
                                    int currentNumberOfValuesInCell = candidateCells[tt].ValueCount;

                                    
                                    bool bEliminatedCellChangedBilevelStatusLocal =
                                        ((previousNumberOfValuesInCell != 2) && (currentNumberOfValuesInCell ==2)) ||
                                        ((previousNumberOfValuesInCell == 2) && (currentNumberOfValuesInCell !=2));

#if USE_DOTELLY
                                    if (bDoTellY)
                                    {
                                        Debug.Write(stringDepth);
                                        Debug.WriteLine(string.Format("Cell {0} previousValueCount {1} currentValueCount {2} bEliminatedCellChangedBilevelStatusLocal {3}",
                                            EncodeBilevelCell(candidateCells[tt]), previousNumberOfValuesInCell, currentNumberOfValuesInCell,
                                            bEliminatedCellChangedBilevelStatusLocal));
                                    }
#endif                                    
                                    bEliminatedCellChangedBilevelStatus =
                                        (bEliminatedCellChangedBilevelStatus || bEliminatedCellChangedBilevelStatusLocal);
                                }
                            }
                        }
                    }
                }
            }

            timerEndChain.Stop();
            TimeSpan timeTakenEndChain = timerEndChain.Elapsed;
            EndChainTotalTime += timeTakenEndChain.TotalMicroseconds;
            return bEliminatedCellChangedBilevelStatus;
        }
        public void XYChain()
    	{
            Actions.JWriteLine("Actions.XYChain");
            // process full chains
            var timer = new System.Diagnostics.Stopwatch();
            timer.Start();
            bool bFindFullChains = FindFullChains();
            timer.Stop();
            TimeSpan timeTaken = timer.Elapsed;
            Actions.JWriteLine(string.Format("total time {0}", timeTaken.TotalMicroseconds));
            Actions.DisplayACVInfo();
            Actions.DisplayInnerInfo();
            Actions.DisplayOuterInfo();
            Actions.DisplayIterationInfo();
            Actions.DisplaySolveInfo();
            return;
        }
    }
}
