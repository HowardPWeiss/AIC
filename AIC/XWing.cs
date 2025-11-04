//#define DEBUG_XWING

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        // an XWing occurs when 
        // 1) there are only 2 possible cells for a value in each of two rows and these candidates lie also in the same column OR
        // 2) there are only 2 possible cells for a value in each of two columns and these candidates lie also in the same row

        public bool findXWings(List<KeyValuePair<ListIdentifier, CellsWithSameValue>> uniqueCellsList)
        {
             // 1) there are only 2 possible cells for a value in each of two rows and these candidates lie also in the same column OR
            // 2) there are only 2 possible cells for a value in each of two columns and these candidates lie also in the same row

#if DEBUG_XWING
#endif

            bool [] processed = new bool[uniqueCellsList.Count];
            for (int ii = 0; ii < uniqueCellsList.Count; ii++)
            {
                processed[ii] = false;
            }

            for (int firstCells = 0; firstCells <  uniqueCellsList.Count - 1; firstCells++)
            {
                if (!processed[firstCells])
                {
                    CellsWithSameValue firstCellPair = uniqueCellsList[firstCells].Value;
                    ListIdentifier firstId = uniqueCellsList[firstCells].Key;
                    processed[firstCells] = true;

                    for (int secondCells = 0; secondCells <  uniqueCellsList.Count - 1; secondCells++)
                    {
                        if (!processed[secondCells])
                        {
                            CellsWithSameValue secondCellPair = uniqueCellsList[secondCells].Value;
                            ListIdentifier secondId = uniqueCellsList[secondCells].Key;

                            // we have a pair of cells in a row/colmn with a value
                            
                            // first we want to ask if the both pair of cells are row or column unique

                            bool firstIsRow = firstId.IsRow;
                            bool secondIsRow = secondId.IsRow;
                             
                            if (firstIsRow == secondIsRow)
                            {
                                // they are -> compare values

                                int firstValue = firstCellPair.Value;
                                int secondValue = secondCellPair.Value;

                                if (firstValue == secondValue)
                                {
                                    // same value
                                    // so, do column for first and second cell pairs match
                                
                                    int firstPairFirstColumnRow = (firstIsRow) ? firstCellPair.FirstCell.Column : firstCellPair.FirstCell.Row;
                                    int firstPairSecondColumnRow = (firstIsRow) ? firstCellPair.SecondCell.Column : firstCellPair.SecondCell.Row;
                                    int secondPairFirstColumnRow = (secondIsRow) ? secondCellPair.FirstCell.Column : secondCellPair.FirstCell.Row;
                                    int secondPairSecondColumnRow = (secondIsRow) ? secondCellPair.SecondCell.Column : secondCellPair.SecondCell.Row;

                                    // is corresponding column/row the same for row/column pair with the same value

                                    bool isXWing = ((firstPairFirstColumnRow == secondPairFirstColumnRow) && (firstPairSecondColumnRow == secondPairSecondColumnRow));

#if DEBUG_MESSAGES_SWING
                                    string tell = String.Format(
                                        "{0} ROW/COL {1} first row first cell {2} {3} second cell {4} {5} second row first cell {6} {7} second cell {8} {9}",
                                        isXWing ? "    XWING" : "NOT XWING",
                                        firstIsRow,
                                        firstCellPair.FirstCell.RowAndCol, firstCellPair.Value + 1,
                                        firstCellPair.SecondCell.RowAndCol, firstCellPair.Value + 1,
                                        secondCellPair.FirstCell.RowAndCol, secondCellPair.Value + 1,
                                        secondCellPair.SecondCell.RowAndCol, secondCellPair.Value + 1);
                                    Debug.WriteLine(tell);
                                    displayMessage(tell);
#endif
                                    
                                    if (isXWing)
                                    {
                                        processed[secondCells] = true;
       
                                        // left/right could be top/bottom
                                        int firstRow = firstCellPair.FirstCell.Row;
                                        int secondRow = firstCellPair.SecondCell.Row;
                                        int leftColumn = firstCellPair.FirstCell.Column;
                                        int rightColumn = firstCellPair.SecondCell.Column;
                                        int rowIncrement = -1;
                                        int columnIncrement = -1;
                                        int firstCellRow = -1;
                                        int secondCellRow = -1;
                                        int firstCellColumn = -1;
                                        int secondCellColumn = -1;
                                                                     
                                        if (firstIsRow)
                                        {
                                            // start with first cell in column and increment along column
                                            firstCellRow = 0;
                                            secondCellRow = 0;
                                            firstCellColumn = leftColumn;
                                            secondCellColumn = rightColumn;
                                            rowIncrement = 1;
                                            columnIncrement = 0;
                                        }
                                        else
                                        {
                                            // start with first cell in row and increment along row
                                            firstCellRow = firstRow;
                                            secondCellRow = secondRow;
                                            firstCellColumn = 0;
                                            secondCellColumn = 0; 
                                            rowIncrement = 0;
                                            columnIncrement = 1;
                                        }

       
                       
                                        for (int row = 0; row < 2; row++)
                                        {
                                            int cellRow = -1;
                                            int cellColumn = -1;
                                            if (row == 0)
                                            {
                                                cellRow = firstCellRow;
                                                cellColumn = firstCellColumn;
                                            }
                                            else
                                            {
                                                cellRow = secondCellRow;
                                                cellColumn = secondCellColumn;
                                            }
      
                                            for (int idx = 0; idx < 9; idx++)
                                            {


                                                int cellLocation = 9 * cellRow + cellColumn;
                                                bool isCandidate = _cells[cellLocation].Maybe[firstCellPair.Value];
#if DEBUG_XWING
                                                StringBuilder sb = new StringBuilder();   
                                                sb.Append(String.Format("    - Testing Value {0} Cell {1} {2}",
                                                    firstCellPair.Value,
                                                    _cells[cellLocation].RowAndCol,
                                                    isCandidate));
#endif
                                                if (isCandidate)
                                                {
                                                    if (
                                                        (cellLocation != firstCellPair.FirstCell.Location) &&
                                                        (cellLocation != firstCellPair.SecondCell.Location) &&
                                                        (cellLocation != secondCellPair.FirstCell.Location) &&
                                                        (cellLocation != secondCellPair.SecondCell.Location) 
                                                        )
                                                    {
                                                        _cells[cellLocation].Maybe[firstCellPair.Value] = false;
                                                        string tell1 = String.Format("XWING Value {0} Cell {1} {2} CLEARED",
                                                            firstCellPair.Value + 1,
                                                            _cells[cellLocation].RowAndCol,
                                                            isCandidate);
                                                        displayMessage(tell1);
#if DEBUG_XWING
                                                        sb.Append(" CLEARED");
                                                   }
                                                    else
                                                    {
                                                        sb.Append(" PRESERVED");
#endif
                                                    }

                                                }
#if DEBUG_XWING
                                                Debug.WriteLine(sb.ToString());
                                                displayMessage(sb.ToString());
#endif
                                                cellRow += rowIncrement;
                                                cellColumn += columnIncrement;
                                            }
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }
    }
}
