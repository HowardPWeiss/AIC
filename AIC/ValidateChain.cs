using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private bool ValidateChain(
            Chain chain, 
            List<CellLink> bilevelStrongLinks, 
            List<int> candidate1ValueList,
            List<int> candidate2ValueList,
            ref string why)
        {
            bool bSameValue = SameRowColumnBoxValue(
                chain,
                bilevelStrongLinks, 
                candidate1ValueList,
                candidate2ValueList,
                ref why);
            if (bSameValue)
            {
                return false;
            }

            bool bValidLink = true;

            for (int vl = 0; vl < 2; vl++)
            {
                List<int> valueList = candidate1ValueList;
                if (vl == 1)
                {
                    valueList = candidate2ValueList;
                }
                
                Cell [] currentCells = new Cell [81];
                for (int ii = 0; ii < 81; ii++)
                {
                    currentCells[ii] = new Cell(_cells[ii]);
                }

                for (int index = 0; index < valueList.Count; index++)
                {
                    int targetValueOfCell = valueList[index];
                    
                    // we are propagating the first cell
                    // for the first link
                    // - the first cell has two values
                    // - the value of te first cell is the value which is not the value of the link
                    // for subsequent links
                    // - the value of the cell is the value of the previus link
                    // for final index, use second cell in last link

                    CellLink currentLink = bilevelStrongLinks[chain.LinkIndices[0]];
                    Cell testCell = currentLink.FirstCell;
                    if ((index > 0) && (index < chain.LinkIndices.Count))
                    {
                        currentLink = bilevelStrongLinks[chain.LinkIndices[index]];
                        testCell = currentLink.FirstCell;
                    }
                    else if (index != 0)
                    {
                        currentLink = bilevelStrongLinks[chain.LinkIndices[index - 1]];
                        testCell = currentLink.SecondCell;
                    }
                    
                    Cell currentCell = currentCells[testCell.Location];
                    int value1 = -1;
                    int value2 = -1;
                    bool bHasTwoValues = ObtainBilevelValues(currentCell, ref value1, ref value2);
                    
                    bool bHasValue = (value1 == targetValueOfCell) || (value2 == targetValueOfCell);

                    if (!bHasValue)
                    {
                        why = string.Format("Cell {0} does not have value {1}", 
                            currentCell.RowAndCol, targetValueOfCell);
                        return false;                            
                    }

                    // propagate the value of that cell across the current values

                    if (index < chain.LinkIndices.Count)
                    {
                        for (int ii = 0; ii < 81; ii++)
                        {
                            Cell workCell = currentCells[ii];
                            if ((workCell.ValueCount > 1) && (testCell.Location != workCell.Location))
                            {
                                if ((testCell.Row == workCell.Row) ||
                                    (testCell.Column == workCell.Column) ||
                                    (testCell.Box == workCell.Box))
                                {
                                    workCell.Maybe[targetValueOfCell] = false;
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        private bool SameRowColumnBoxValue(
            Chain chain, 
            List<CellLink> bilevelStrongLinks, 
            ref string why)
        {
            int value1 = -1;
            int value2 = -1;
            bool bFirstLinkHasTwoValues = ObtainBilevelValues(
                bilevelStrongLinks[chain.LinkIndices[0]].FirstCell,
                ref value1, ref value2);
            List<int> candidate1ValueList = CellValues(value1, chain, bilevelStrongLinks);
            List<int> candidate2ValueList = CellValues(value2, chain, bilevelStrongLinks);
            return SameRowColumnBoxValue(chain, bilevelStrongLinks, candidate1ValueList, candidate2ValueList, ref why);
        }

        // return true if two cells in the same box, column or row have the same value
        private bool SameRowColumnBoxValue(
            Chain chain, 
            List<CellLink> bilevelStrongLinks, 
            List<int> candidate1ValueList,
            List<int> candidate2ValueList,
            ref string why)
        {
            List<Cell> cellsInChain = chain.CellList(bilevelStrongLinks);
            
            for (int ii = 0; ii < cellsInChain.Count - 1; ii++)
            {
                for (int jj = ii + 1; jj < cellsInChain.Count; jj++)
                {
                    // do cells have the same value
                    if ((candidate1ValueList[ii] == candidate1ValueList[jj]) ||
                        (candidate2ValueList[ii] == candidate2ValueList[jj]))
                    {
                        // yes
                        // are the cells in the same Row, Box or Column
                        bool bSameCellSet =
                            (cellsInChain[ii].Row == cellsInChain[jj].Row) ||
                            (cellsInChain[ii].Column == cellsInChain[jj].Column) ||
                            (cellsInChain[ii].Box == cellsInChain[jj].Box);
                        if (bSameCellSet)
                        {   
                            why = string.Format("Cells {0} {1} {2} same value {3} {4}",
                                cellsInChain[ii].RowAndCol,
                                cellsInChain[jj].RowAndCol,
                                (cellsInChain[ii].Row == cellsInChain[jj].Row) ? "Row" :
                                    ((cellsInChain[ii].Column == cellsInChain[jj].Column) ? "Column" : "Box"),
                                (candidate1ValueList[ii] == candidate1ValueList[jj]) ?
                                    candidate1ValueList[ii] : candidate2ValueList[ii],
                                (candidate1ValueList[ii] == candidate1ValueList[jj]) ?
                                    "Forward" : "Backward");
                            return true;   
                        }   
                    }
                }
                  
            }
            return false;
        }
    }
}
