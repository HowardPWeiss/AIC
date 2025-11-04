#define MASKINBOX
#define MASKINCONFLICT
#define USEDBOX2
#define USEDCOL
#define BRUTEFORCE
//#define DEBUG_COLORING

//#define DEBUG_MESSAGES

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using System.ComponentModel;
using System.Security.Cryptography;
using System.Runtime.ExceptionServices;
using System.Net.NetworkInformation;
using System.Security.Policy;
//using System.Windows.Forms;

namespace Hello.Presentation
{
    #region CellActionEventArgs
    public class CellActionEventArgs : EventArgs
    {
        private string _Message;
        public CellActionEventArgs(string Message)
        {
            _Message = Message;
        }
        public string Message { get { return _Message; } }
    }
    #endregion

    public partial class Actions
    {
        private Model _theModel;
        private static Cell[] _cells;
        public Actions()
        {
        }

        public Actions(Model theModel)
        {
            _theModel = theModel;
            _cells = theModel.Cells;
        }   

        public delegate void CellActionEventHandler(CellActionEventArgs e);
        public event CellActionEventHandler CellActionEvent;
        public event CellActionEventHandler CellInvalidEvent;
        public event CellActionEventHandler CellValidEvent;

        // hack to return message from invalid
        public static string InvalidMessage;

        delegate bool PerformActionDelegate(int[] cellSet);
        delegate bool PerformActionDelegateWithDictionary(int[] cellSet, Dictionary<ListIdentifier, List<CellsWithSameValue>> sameValueDictionary);
        delegate bool PerformActionDelegateWithList(int[] cellSet, List<CellsWithSameValue> sameValueList, bool allowBox);

        private string ActionWithCellSet(int[] cellSet, string action)
        {

            string tell = action;
            tell += " {" + Cell.CellToRowColumn(cellSet[0]);
            for (int idx = 1; idx < 9; idx++)
                tell += ", " + Cell.CellToRowColumn(cellSet[idx]);
            tell += "}";
            return tell;
        }


        private void displayAction(int[] cellSet, string action)
        {
            string tell = ActionWithCellSet(cellSet, action);

#if DEBUG_MESSAGES
            Debug.WriteLine(tell);
#endif
            if (CellActionEvent != null)
            {
                CellActionEventArgs e = new CellActionEventArgs(tell);
                CellActionEvent(e);
            }
        }

        public void displayMessage(string message)
        {
// #if DEBUG_MESSAGES
//             Debug.WriteLine(message);
// #endif
            if (CellActionEvent != null)
            {
                CellActionEventArgs e = new CellActionEventArgs(message);
                CellActionEvent(e);
            }
        }

        private void displayInvalid(int[] cellSet, string action)
        {
            string tell = ActionWithCellSet(cellSet, action);
#if DEBUG_MESSAGES
            Debug.WriteLine(tell);
#endif
            if (CellInvalidEvent != null)
            {
                CellActionEventArgs e = new CellActionEventArgs(tell);
                CellInvalidEvent(e);
            }
        }

        private void displayValid()
        {
            if (CellInvalidEvent != null)
            {
                CellActionEventArgs e = new CellActionEventArgs("");
                CellValidEvent(e);
            }
        }

        /// <summary>
        /// Perform an action for all rows, columns, boxes
        /// </summary>
        /// <param name="performActionDelegate"></param>
        /// <returns></returns>
        private bool PerformAction(PerformActionDelegate performActionDelegate)
        {
            InvalidMessage = "";
            try
            {
#if DEBUG_MESSAGES
                Debug.WriteLine("PerformAction");
#endif
                bool changed = false;
                int[] cellSet = new int[9];

                // rows
#if DEBUG_MESSAGES
                Debug.WriteLine("Rows:");
#endif

                for (int row = 0; row < 9; row++)
                {
                    for (int idx = 0; idx < 9; idx++)
                        cellSet[idx] = (row * 9) + idx;
                    changed = performActionDelegate(cellSet);
                    if (changed)
                        return changed;
                }

                // cols

#if DEBUG_MESSAGES
                Debug.WriteLine("Columns:");
#endif
                for (int col = 0; col < 9; col++)
                {
                    for (int idx = 0; idx < 9; idx++)
                        cellSet[idx] = col + (9 * idx);
                    changed = performActionDelegate(cellSet);
                    if (changed)
                        return changed;
                }

                // boxes

#if DEBUG_MESSAGES
                Debug.WriteLine("Boxes:");
#endif
                for (int box = 0; box < 9; box++)
                {
                    int row = box / 3;
                    int col = box % 3;
                    int first = row * 27 + col * 3;
                    cellSet[0] = first;
                    cellSet[1] = first + 1;
                    cellSet[2] = first + 2;
                    cellSet[3] = first + 9;
                    cellSet[4] = first + 10;
                    cellSet[5] = first + 11;
                    cellSet[6] = first + 18;
                    cellSet[7] = first + 19;
                    cellSet[8] = first + 20;
                    changed = performActionDelegate(cellSet);
                    if (changed)
                        return changed;
                }
                return changed;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception in Process Action\nException {0}\n{1}", ex.Message, ex.InnerException);
            }
            return false;
        }

        /// <summary>
        /// Perform an action for all rows, columns, boxes
        /// </summary>
        /// <param name="performActionDelegate"></param>
        /// <returns></returns>
        private bool PerformActionRows(PerformActionDelegate performActionDelegate)
        {
            InvalidMessage = "";
            try
            {
#if DEBUG_MESSAGES
                Debug.WriteLine("PerformActionRows");
#endif
                bool changed = false;
                int[] cellSet = new int[9];

                // rows
#if DEBUG_MESSAGES
                Debug.WriteLine("Rows:");
#endif

                for (int row = 0; row < 9; row++)
                {
                    patternRow = row;
#if DEBUG_MESSAGES
                    Debug.WriteLine(String.Format("Row {0}", row));
#endif
                    for (int idx = 0; idx < 9; idx++)
                        cellSet[idx] = (row * 9) + idx;
                    changed = performActionDelegate(cellSet);
                    if (changed)
                        return changed;
                }

                return changed;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception in Process Action\nException {0}\n{1}", ex.Message, ex.InnerException);
            }
            return false;
        }

        /// <summary>
        /// Perform an action for all rows, columns, boxes
        /// </summary>
        /// <param name="performActionDelegate"></param>
        /// <returns></returns>
        private bool PerformActionUnconditional(PerformActionDelegate performActionDelegate)
        {
            bool status = true;
            try
            {
#if DEBUG_MESSAGES
                Debug.WriteLine("PerformActionUnconditional");
#endif

                int[] cellSet = new int[9];

                // row

#if DEBUG_MESSAGES
                Debug.WriteLine("Rows:");
#endif

                for (int row = 0; row < 9; row++)
                {
                    for (int idx = 0; idx < 9; idx++)
                        cellSet[idx] = (row * 9) + idx;
                    status = performActionDelegate(cellSet);
                    if (status)
                    {
                        return status;
                    }
                }

                // cols

#if DEBUG_MESSAGES
                Debug.WriteLine("Columns:");
#endif
                for (int col = 0; col < 9; col++)
                {
                    for (int idx = 0; idx < 9; idx++)
                        cellSet[idx] = col + (9 * idx);
                    status = performActionDelegate(cellSet);
                    if (status)
                    {
                        return status;
                    }
                }

                // boxes

#if DEBUG_MESSAGES
                Debug.WriteLine("Boxes:");
#endif
                for (int box = 0; box < 9; box++)
                {
                    int row = box / 3;
                    int col = box % 3;
                    int first = row * 27 + col * 3;
                    cellSet[0] = first;
                    cellSet[1] = first + 1;
                    cellSet[2] = first + 2;
                    cellSet[3] = first + 9;
                    cellSet[4] = first + 10;
                    cellSet[5] = first + 11;
                    cellSet[6] = first + 18;
                    cellSet[7] = first + 19;
                    cellSet[8] = first + 20;
                    status = performActionDelegate(cellSet);
                    if (status)
                    {
                        return status;
                    }
                }
                return status;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception in Process Action\nException {0}\n{1}", ex.Message, ex.InnerException);
            }
            return false;
        }

        /// <summary>
        /// Perform an action for all rows, columns
        /// Processes all rows and columns before returning
        /// </summary>
        /// <param name="performActionDelegate"></param>
        /// <returns></returns>
        private bool PerformActionAllRowColumnBox(
            PerformActionDelegateWithList performActionDelegate, 
            Dictionary<ListIdentifier, List<CellsWithSameValue>> sameValueDictionary,
            bool doRow, bool doColumn, bool doBox)
        {
            bool status = true;
            try
            {
#if DEBUG_MESSAGES
                Debug.WriteLine("PerformActionAllRowColumnBox");
#endif

                int[] cellSet = new int[9];

                if (doRow)
                {
                    // row

#if DEBUG_MESSAGES
                    Debug.WriteLine("Rows:");
#endif

                    for (int row = 0; row < 9; row++)
                    {
                        for (int idx = 0; idx < 9; idx++)
                            cellSet[idx] = (row * 9) + idx;
                        List<CellsWithSameValue> newList = new List<CellsWithSameValue>();
                        status = performActionDelegate(cellSet, newList, false);
                        sameValueDictionary.Add(new ListIdentifier(ListIdentifier.ListIdentifierType.Row, row), newList);
                    }
                }

                if (doColumn)
                {
                    // cols

#if DEBUG_MESSAGES
                    Debug.WriteLine("Columns:");
#endif
                    for (int col = 0; col < 9; col++)
                    {
                        for (int idx = 0; idx < 9; idx++)
                            cellSet[idx] = col + (9 * idx);
                        List<CellsWithSameValue> newList = new List<CellsWithSameValue>();
                        if (col == 2)
                        {
                        }
                        status = performActionDelegate(cellSet, newList, false);
                        sameValueDictionary.Add(new ListIdentifier(ListIdentifier.ListIdentifierType.Column, col), newList);
                    }
                }

                if (doBox)
                {
                    // boxes

#if DEBUG_MESSAGES
                    Debug.WriteLine("Boxes:");
#endif
                    for (int box = 0; box < 9; box++)
                    {
                        int row = box / 3;
                        int col = box % 3;
                        int first = row * 27 + col * 3;
                        cellSet[0] = first;
                        cellSet[1] = first + 1;
                        cellSet[2] = first + 2;
                        cellSet[3] = first + 9;
                        cellSet[4] = first + 10;
                        cellSet[5] = first + 11;
                        cellSet[6] = first + 18;
                        cellSet[7] = first + 19;
                        cellSet[8] = first + 20;

                        List<CellsWithSameValue> newList = new List<CellsWithSameValue>();
                        status = performActionDelegate(cellSet, newList, doBox);
                        sameValueDictionary.Add(new ListIdentifier(ListIdentifier.ListIdentifierType.Box, box), newList);
                    }
                }

                return status;
            }
            catch (Exception ex)
            {
                Debug.WriteLine("Exception in PerformActionAllRowColumnBox\nException {0}\n{1}", ex.Message, ex.InnerException);
            }
            return false;
        }

        /// <summary>
        /// For each cell that has a value, propagate that value to other cells in the set
        /// </summary>
        /// <param name="cellSet"></param>
        /// <returns></returns>
        private bool processSet(int[] cellSet)
        {
            bool changed = false;
            // 

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    for (int jj = 0; (jj < 9) && !changed; jj++)
                    {
                        if (jj != ii)
                        {
                            if (_cells[cellSet[jj]].Maybe[value - 1])
                            {
                                _cells[cellSet[jj]].Maybe[value - 1] = false;
                                string action = "processSet Clear " + value.ToString() + " in " + Cell.CellToRowColumn(cellSet[jj]) + " [Propagate from " + Cell.CellToRowColumn(cellSet[ii]) + "]";
                                displayAction(cellSet, action);
                                changed = true;
                                return changed;
                            }
                        }
                    }
                }
                if (changed)
                    return changed;
            }
            return changed;
        }

        /// <summary>
        /// Determine if a solution is valid for a given cell set
        /// A solution is valid iff all 9 values appear once
        /// </summary>
        /// <param name="cellSet"></param>
        /// <returns>true if invalid</returns>
        private bool isInValid(int[] cellSet)
        {
            bool[] valueSeen = new bool[9];
#if DEBUG_MESSAGES
            StringBuilder sb = new StringBuilder();
            sb.Append("Cells: ");
            for (int ii = 0; ii < 9; ii++)
            {
                sb.Append(String.Format("{0} ", Cell.CellToRowColumn(cellSet[ii])));
            }

            sb.Append(" : ");

            for (int ii = 0; ii < 9;ii++)
            {
                int valueCount = _cells[cellSet[ii]].ValueCount;
                if (valueCount == 0)
                {
                    // we have found a cell with no values
                    string cellhasNoValue = String.Format("isInValid Cell {0} has no value", Cell.CellToRowColumn(cellSet[ii]));
                    displayInvalid(cellSet, cellhasNoValue);
                    return true;
                }
                
                if (valueCount == 1)
                {
                    int value = _cells[cellSet[ii]].Value;
                    sb.Append(String.Format("{0} ", value));
                }
                else
                {
                    sb.Append(". ");
                }
            }
            
    
            

            for (int ii = 0; ii < 9; ii++)
                valueSeen[ii] = false;

            // valuesSeen is used only for debugging
            // validity does not depend upon valuesSeen
            // display cell contents and number of values seen

            int valuesSeen = 0;

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    if (!valueSeen[value - 1])
                    {
                        valuesSeen++;
                    }
                    valueSeen[value - 1] = true;
                }
            }

            sb.Append(String.Format("Seen {0}", valuesSeen));

            string tell = sb.ToString();
            Debug.WriteLine(tell);
#endif
            for (int ii = 0; ii < 9; ii++)
                valueSeen[ii] = false;

            // for each cell that has a value, check if that value has already been seen
            // if it was already seen, then two cells have the same value and the
            // cellset is invalid

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    if (valueSeen[value - 1])
                    {
                        StringBuilder sb2 = new StringBuilder("isInValid Cells");

                        for (int jj = 0; jj < 9; jj++)
                        {
                            if (_cells[cellSet[jj]].hasValue)
                            {
                                int test = _cells[cellSet[jj]].Value;
                                if (test == value)
                                {
                                    sb2.Append(String.Format(" {0}", Cell.CellToRowColumn(cellSet[jj])));
                                }
                            }
                        }
                        sb2.Append(String.Format(" have value {0}", value));
                        displayInvalid(cellSet, sb2.ToString());


                        return true;
                    }
                    valueSeen[value - 1] = true;
                }
            }

            // every cell has a value or a potential value
            // and no two cells have the same value
            // therfore, the cell set is valid 
            // since we are testing for invalid, we return false
            displayValid();
            return false;
        }

        private bool isInValidQuiet(int[] cellSet)
        {
            bool[] valueSeen = new bool[9];
            for (int ii = 0; ii < 9; ii++)
                valueSeen[ii] = false;

            // for each cell that has a value, check if that value has already been seen
            // if it was already seen, then two cells have the same value and the
            // cellset is invalid

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    if (valueSeen[value - 1])
                    {
                        return true;
                    }
                    valueSeen[value - 1] = true;
                }
            }

            // every cell has a value or a potential value
            // and no two cells have the same value
            // therfore, the cell set is valid 
            // since we are testing for invalid, we return false
            //displayValid();
            return false;
        }
     

        public bool ProcessInvalidBackground()
        {
            bool changed = PerformActionUnconditional(isInValid);
            return changed;
        }

        /// <summary>
        /// Determine if two cells in a cell set have the same value
        /// </summary>
        /// <param name="cellSet"></param>
        /// <returns>true if invalid</returns>
        private bool isDouble(int[] cellSet)
        {
#if DEBUG_MESSAGES
            StringBuilder sb = new StringBuilder();
            sb.Append("Cells: ");
            for (int ii = 0; ii < 9; ii++)
            {
                sb.Append(String.Format("{0,2} ", Cell.CellToRowColumn(cellSet[ii])));
            }

            sb.Append(" : ");

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    sb.Append(String.Format("{0} ", value));
                }
                else
                {
                    sb.Append(". ");
                }
            }
#endif

            int[] valueCount = new int[9];

            for (int ii = 0; ii < 9; ii++)
                valueCount[ii] = 0;

            // for each cell that has a value, mark that value has seen
            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    valueCount[value - 1]++;
                }
            }

            bool bIsDouble = false;
            for (int ii = 0; ii < 9; ii++)
            {
                if (valueCount[ii] > 1)
                {
#if DEBUG_MESSAGES
                    if (!bIsDouble)
                    {
                        sb.Append("Double");
                    }
                    sb.Append(String.Format(" {0}", ii + 1));
#endif
                    bIsDouble = true;
                }
            }

#if DEBUG_MESSAGES
            string tell = sb.ToString();
            Debug.WriteLine(tell);
#endif

            bool changed = !bIsDouble;

            return changed;
        }

        public bool ProcessDoubleCheckBackground()
        {
            bool changed = PerformActionUnconditional(isDouble);
            return changed;
        }

        public bool ProcessStepBackground()
        {
            bool changed = PerformActionUnconditional(processSet);
            return changed;
        }

        public static List<List<int>> patterns;
        public static List<List<List<int>>> rowPatterns;
        public static int patternRow;
        public static List<int> solution;
        public static List<List<int>> solutionPatterns;
        public static bool bSolved;
        public static List<RowAndItems> rowAndItems = null;

        public static int count = -1;

        private bool FindSolution()
        {
            bool bConflict = false;
            bSolved = false;

            // initialize structure used for box constraints
            int[] rowIndex = new int[9];
            int[][] boxUsed = new int[9][];

            for (int ii = 0; ii < 9; ii++)
            {
                rowIndex[ii] = rowAndItems[ii].Row;
                boxUsed[ii] = new int[9];
            }
            count = 0;

            int[] candidates = new int[9];

            int solutionCount = 0;

            for (int i0 = 0; i0 < rowPatterns[rowAndItems[0].Row].Count; i0++)
            {
                candidates[0] = i0;

                for (int i1 = 0; i1 < rowPatterns[rowAndItems[1].Row].Count; i1++)
                {
                    candidates[1] = i1;


                    // check that we have not violated the box constraint
                    // divide each row into sets of 3 values
                    // the values in each set of 3 must be distinct from the values in the corresponding set of 3 in the
                    // row above

                    if (IsConflict(2, candidates) || !IsBoxConstraint(2, rowIndex, boxUsed, candidates))
                    {
                        continue;
                    }
                    for (int i2 = 0; i2 < rowPatterns[rowAndItems[2].Row].Count; i2++)
                    {
                        candidates[2] = i2;
                        
                        if (IsConflict(3, candidates) || !IsBoxConstraint(3, rowIndex, boxUsed, candidates))
                        {
                            continue;
                        }
                        for (int i3 = 0; i3 < rowPatterns[rowAndItems[3].Row].Count; i3++)
                        {
                            candidates[3] = i3;
                            
                            if (IsConflict(4, candidates)  || !IsBoxConstraint(4, rowIndex, boxUsed, candidates))
                            {
                                continue;
                            }
                            for (int i4 = 0; i4 < rowPatterns[rowAndItems[4].Row].Count; i4++)
                            {
                                candidates[4] = i4;

                                if (IsConflict(5, candidates) || !IsBoxConstraint(5, rowIndex, boxUsed, candidates))
                                {
                                    continue;
                                }
                                for (int i5 = 0; i5 < rowPatterns[rowAndItems[5].Row].Count; i5++)
                                {
                                    candidates[5] = i5;
                                    if (IsConflict(6, candidates) || !IsBoxConstraint(6, rowIndex, boxUsed, candidates))
                                    {
                                        continue;
                                    }
                                    for (int i6 = 0; i6 < rowPatterns[rowAndItems[6].Row].Count; i6++)
                                    {
                                        candidates[6] = i6;
                                        
                                        if (IsConflict(7, candidates) || !IsBoxConstraint(7, rowIndex, boxUsed, candidates))
                                        {
                                            continue;
                                        }
                                        for (int i7 = 0; i7 < rowPatterns[rowAndItems[7].Row].Count; i7++)
                                        {
                                            candidates[7] = i7;
                                            
                                            if (IsConflict(8, candidates) || !IsBoxConstraint(8, rowIndex, boxUsed, candidates))
                                            {
                                                continue;
                                            }
                                            for (int i8 = 0; i8 < rowPatterns[rowAndItems[8].Row].Count; i8++)
                                            {
                                                candidates[8] = i8;
                                                
                                                bConflict = IsConflict(9, candidates) || !IsBoxConstraint(9, rowIndex, boxUsed, candidates);

                                                if (!bConflict)
                                                {
                                                    bConflict = IsConflict(9, candidates);
                                                    solutionPatterns = new List<List<int>>();

                                                    for (int target = 0; target < 9; target++)
                                                    {
                                                        for (int idx = 0; idx < 9; idx++)
                                                        {
                                                            if (rowAndItems[idx].Row == target)
                                                            {
#if NOT_USE_CANDIDATES
                                                                int which = -1;
                                                                switch (idx)
                                                                {
                                                                    case 0:
                                                                        which = i0;
                                                                        break;
                                                                    case 1:
                                                                        which = i1;
                                                                        break;
                                                                    case 2:
                                                                        which = i2;
                                                                        break;
                                                                    case 3:
                                                                        which = i3;
                                                                        break;
                                                                    case 4:
                                                                        which = i4;
                                                                        break;
                                                                    case 5:
                                                                        which = i5;
                                                                        break;
                                                                    case 6:
                                                                        which = i6;
                                                                        break;
                                                                    case 7:
                                                                        which = i7;
                                                                        break;
                                                                    case 8:
                                                                        which = i8;
                                                                        break;
                                                                };

                                                                solutionPatterns.Add(rowPatterns[rowAndItems[idx].Row][which]);
#endif
                                                                solutionPatterns.Add(rowPatterns[rowAndItems[idx].Row][candidates[idx]]);

                                                            }
                                                        }
                                                    }

                                                    // copy solutiomPattern to cells

                                                    solutionCount++;


                                                    for (int pat = 0; pat < 9; pat++)
                                                    {
                                                        for (int idx = 0; idx < 9; idx++)
                                                        {
                                                            _cells[pat * 9 + idx].Value = solutionPatterns[pat][idx] + 1;
                                                        }
                                                    }

                                                    // test if solution is valid

                                                    bool bInValid = PerformActionUnconditional(isInValidQuiet);

                                                    if (bInValid)
                                                    {
                                                        if ((solutionCount % 100) == 1)
                                                        {
                                                            Debug.WriteLine(String.Format("Solution Count {0}", solutionCount));
                                                        }
                                                    }
                                                    else
                                                    {
                                                        displayMessage(String.Format("Evaluated {0} patterns", count));

                                                        displayMessage("Solution:");
                                                        for (int pat = 0; pat < 9; pat++)
                                                        {
                                                            StringBuilder sbs = new StringBuilder();
                                                            for (int idx = 0; idx < 9; idx++)
                                                            {
                                                                if (idx != 0)
                                                                {
                                                                    sbs.Append(" ");
                                                                }
                                                                sbs.Append(String.Format("{0}", solutionPatterns[pat][idx] + 1));

                                                                _cells[pat * 9 + idx].Value = solutionPatterns[pat][idx] + 1;
                                                            }
                                                            displayMessage(sbs.ToString());
                                                        }

                                                        bSolved = true;
                                                        return true;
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

            return false;
        }

        private bool IsBoxConstraint(int rows, int[] rowIndex, int[][] boxUsed, int[] candidates) 
        {
            if (rows == 1)
                return true;

            // check through rows array to determine many times each box row is being used
            int[,] rowInBoxRow = new int[3, 3];
            int[] boxRowCount = new int[3];
            for (int ii = 0; ii < 3; ii++)
            {
                boxRowCount[ii] = 0;
                for (int jj = 0; jj < 3; jj++)
                {
                    rowInBoxRow[ii, jj] = -1;
                }
            }

            // Since we run Box Constraint each time we add a row
            // we only need to run the BoxConstaint and the box containing the newest row

            int boxRowToProcess = rowIndex[rows - 1] / 3;


            for (int ii = 0; ii < rows; ii++)
            {
                int boxRow = rowIndex[ii] / 3;
                // we want the index of the row in the rowIndex array
                rowInBoxRow[boxRow, boxRowCount[boxRow]] = ii; // rowIndex[ii];
                boxRowCount[boxRow]++;
            }

            for (int ii=0; ii < 9; ii++)
            {
                for (int jj = 0; jj < 9; jj++)
                {
                    boxUsed[ii][jj] = 0;
                }
            }

#if MASKINBOX
            int usedMask0 = 0;
            int usedMask1 = 0;
            int usedMask2 = 0;
#elif USEDBOX2
            int[] usedBoxCountCol = new int[9];
#endif            

            for (int ii = boxRowToProcess; ii < boxRowToProcess + 1; ii++)
            {
                if (boxRowCount[ii] > 1)
                {
                    for (int jj = 0; jj < boxRowCount[ii]; jj++)
                    {
                        int theRowIndex = rowInBoxRow[ii, jj]; 
                        int boxRow = rowIndex[theRowIndex] / 3;
                        int candidate = candidates[theRowIndex];
                        int actualRow = rowIndex[theRowIndex];
                        List<int> values = rowPatterns[actualRow][candidate];
#if MASKINBOX
                        for (int kk = 0; kk < 9; kk++)
                        {
                            int boxCol = kk / 3;
                            int value = values[kk];
                            if (boxCol == 0)
                            {
                                if ((usedMask0 & (2 << value)) != 0)
                                {
                                    return false;
                                }
                                usedMask0 |= (2 << value);
                            }
                            else if (boxCol == 1)
                            {
                                if ((usedMask1 & (2 << value)) != 0)
                                {
                                    return false;
                                }
                                usedMask1 |= (2 << value);
                            }
                            else if (boxCol == 2)
                            {
                                if ((usedMask2 & (2 << value)) != 0)
                                {
                                    return false;
                                }
                                usedMask2 |= (2 << value);
                            }
                        }
#else
#if USEDBOX2
                        for (int kk = 0; kk < 9; kk++)
                        {
                            int boxCol = kk / 3;
                            int boxIndex = 3 * boxRow + boxCol;
                            if ((kk % 3) == 0)
                            {
                                usedBoxCountCol = boxUsed[boxIndex];
                            }
                            int value = values[kk];
                            int usedCount = ++usedBoxCountCol[value];
 
#else
                        for (int kk = 0; kk < 9; kk++)
                        {
                            int boxCol = kk / 3;
                            int boxIndex = 3 * boxRow + boxCol;
                            int value = values[kk];
                            int usedCount = ++boxUsed[boxIndex][value];
#endif
                            if (usedCount > 1)
                            {
                                return false;
                            }
                        }
#endif
                    }
                }
            }

            return true;
        }

        
        private bool IsConflict(int rows, int[] candidates)
        {
#if MASKINCONFLICT
            int usedMask = 0;
#else
#if USEDCOL
            bool [] usedCol = new bool[9];
#else
            bool[,] used = new bool[9, 9];
            // Process selected patterns
            for (int row = 0; row < 9; row++)
            {
                for (int col = 0; col < 9; col++)
                {
                    used[row, col] = false;
                }
            }
#endif
#endif
            for (int col = 0; col < 9; col++)
            {
#if MASKINCONFLICT
                usedMask = 0;
#else
#if USEDCOL
                for (int ii = 0; ii < 9;  ii++)
                {
                    usedCol[ii] = false;
                }
#endif
#endif


                int i0 = candidates[0];
                int value = rowPatterns[rowAndItems[0].Row][i0][col];
                if (rows == 1)
                {
                    count++;
                }
#if MASKINCONFLICT
                if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                if (usedCol[value])
#else
                if (used[col, value])
#endif
#endif
                {
                    return true;
                }
                if (rows > 1)
                {
#if MASKINCONFLICT
                    usedMask |= (2 << value);
#else
#if USEDCOL
                    usedCol[value] = true;
#else
                    used[col, value] = true;
#endif
#endif
                    int i1 = candidates[1];
                    value = rowPatterns[rowAndItems[1].Row][i1][col];
                    if (rows == 2)
                    {
                        count++;
                    }
#if MASKINCONFLICT
                    if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                    if (usedCol[value])
#else
                    if (used[col, value])
#endif
#endif
                    {
                        return true;
                    }
                    if (rows > 2)
                    {

#if MASKINCONFLICT
                        usedMask |= (2 << value);
#else
#if USEDCOL
                        usedCol[value] = true;
#else
                        used[col, value] = true;
#endif
#endif
                        int i2 = candidates[2];
                        value = rowPatterns[rowAndItems[2].Row][i2][col];
                        if (rows == 3)
                        {
                            count++;
                        }
#if MASKINCONFLICT
                        if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                        if (usedCol[value])
#else
                        if (used[col, value])
#endif
#endif
                        {
                            return true;
                        }
                        if (rows > 3)
                        {
#if MASKINCONFLICT
                            usedMask |= (2 << value);
#else
#if USEDCOL
                            usedCol[value] = true;
#else
                            used[col, value] = true;
#endif
#endif
                            int i3 = candidates[3];
                            value = rowPatterns[rowAndItems[3].Row][i3][col];
                            if (rows == 4)
                            {
                                count++;
                            }
#if MASKINCONFLICT
                            if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                            if (usedCol[value])
#else
                            if (used[col, value])
#endif
#endif
                            {
                                return true;
                            }
                            if (rows > 4)
                            {
#if MASKINCONFLICT
                                usedMask |= (2 << value);
#else
#if USEDCOL
                                usedCol[value] = true;
#else
                                used[col, value] = true;
#endif
#endif
                                int i4 = candidates[4];
                                value = rowPatterns[rowAndItems[4].Row][i4][col];
                                if (rows == 5)
                                {
                                    count++;
                                }
#if MASKINCONFLICT
                                if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                                if (usedCol[value])
#else
                                if (used[col, value])
#endif
#endif
                                {
                                    return true;
                                }
                                if (rows > 5)
                                {
#if MASKINCONFLICT
                                    usedMask |= (2 << value);
#else
#if USEDCOL
                                    usedCol[value] = true;
#else
                                    used[col, value] = true;
#endif
#endif
                                    int i5 = candidates[5];
                                    value = rowPatterns[rowAndItems[5].Row][i5][col];
                                    if (rows == 6)
                                    {
                                        count++;
                                    }
#if MASKINCONFLICT
                                    if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                                    f (usedCol[value])
#else
                                    if (used[col, value])
#endif
#endif
                                    {
                                        return true;
                                    }
                                    if (rows > 6)
                                    {
#if MASKINCONFLICT
                                        usedMask |= (2 << value);
#else
#if USEDCOL
                                        usedCol[value] = true;
#else
                                        used[col, value] = true;
#endif
#endif
                                        int i6 = candidates[6];
                                        value = rowPatterns[rowAndItems[6].Row][i6][col];
                                        if (rows == 7)
                                        {
                                            count++;
                                        }
#if MASKINCONFLICT
                                        if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                                        if (usedCol[value])
#else
                                        if (used[col, value])
#endif
#endif
                                        {
                                            return true;
                                        }
                                        if (rows > 7)
                                        {
#if MASKINCONFLICT
                                            usedMask |= (2 << value);
#else
#if USEDCOL
                                            usedCol[value] = true;
#else
                                            used[col, value] = true;
#endif
#endif

                                            int i7 = candidates[7];
                                            value = rowPatterns[rowAndItems[7].Row][i7][col];
                                            if (rows == 8)
                                            {
                                                count++;
                                            }
#if MASKINCONFLICT
                                            if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                                            if (usedCol[value])
#else
                                            if (used[col, value])
#endif
#endif
                                            {
                                                return true;
                                            }
                                            if (rows > 8)
                                            {
#if MASKINCONFLICT
                                                usedMask |= (2 << value);
#else
#if USEDCOL
                                                usedCol[value] = true;
#else
                                                used[col, value] = true;
#endif
#endif
                                                int i8 = candidates[8];
                                                value = rowPatterns[rowAndItems[8].Row][i8][col];
                                                if (rows == 9)
                                                {
                                                    count++;
                                                }
#if MASKINCONFLICT
                                                if ((usedMask & (2 << value)) != 0)
#else
#if USEDCOL
                                                if (usedCol[value])
#else
                                                if (used[col, value])
#endif
#endif
                                                {
                                                    return true;
                                                }
#if MASKINCONFLICT
                                                usedMask |= (2 << value);
#else
#if USEDCOL
                                                usedCol[value] = true;
#else
                                                used[col, value] = true;
#endif
#endif
                                                if (col == 8)
                                                {
                                                    return false;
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
            return false;
        }

        public class RowAndItems : IComparable
        {
            private int _row;
            private int _items;
            public RowAndItems(int row, int items)
            {
                _row = row;
                _items = items;
            }

            public int Row
            {
                get
                {
                    return _row;
                }
            }

            public int Items
            {
                get
                {
                    return _items;
                }
            }


            public int CompareTo(object obj)
            {
                RowAndItems p = obj as RowAndItems;
                if (this.Items == p.Items)
                    return 0;
                else if (this.Items < p.Items)
                    return -1;
                else
                    return 1; // this.Items > p.Items
            }
        }

        public bool ProcessEnumerateBackground()
        {
            patterns = new List<List<int>>();

            rowPatterns = new List<List<List<int>>>();
            for (int row = 0; row < 9; row++)
            {
                rowPatterns.Add(new List<List<int>>());

            }

            bool changed = PerformActionRows(EnumerateSet);

            rowAndItems = new List<RowAndItems>();
            for (int pat = 0; pat < 9; pat++)
            {
                rowAndItems.Add(new RowAndItems(pat, rowPatterns[pat].Count));
            }

            rowAndItems.Sort();

            
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            bool result = FindSolution();

            stopWatch.Stop();
            // Get the elapsed time as a TimeSpan value.
            TimeSpan ts = stopWatch.Elapsed;
            Trace.WriteLine("Find Solution (ticks) " + ts.Ticks + " (ms) " + ts.TotalMilliseconds);
            stopWatch.Start();

#if OLD
            if (result)
            {
                Debug.WriteLine("Solution:");
                for (int row = 0; row < 9; row++)
                {
                    StringBuilder sbY = new StringBuilder();
                    sbY.Append(String.Format("Row {0}:", row));
                    for (int jj = 0; jj < 9; jj++)
                    {
                        sbY.Append(String.Format(" {0}", solutionPatterns[row][jj] + 1));
                    }
                    Debug.WriteLine(sbY.ToString());
                }
            }
#endif
            return changed;
        }

        private bool EnumerateSet(int[] cellSet)
        {
#if DEBUG_MESSAGES
            int ii = 0;
#endif
            foreach (int[] pattern in EnumerateCellSet(cellSet))
            {
#if DEBUG_MESSAGES
                StringBuilder sb = new StringBuilder();
                sb.Append(String.Format("{0}:", ii++));
                foreach (int value in pattern)
                {
                    sb.Append(String.Format(" {0}", value));
                }
                Debug.WriteLine(sb.ToString());
#endif

                List<int> rowAndPattern = new List<int>();
                rowAndPattern.Add(patternRow);
                foreach (int value in pattern)
                {
                    rowAndPattern.Add(value);
                }
                patterns.Add(rowAndPattern);

                rowPatterns[patternRow].Add(new List<int>(pattern));
            }

            // return true stops the enumeration process
            return false;
        }


#if BRUTEFORCE
        public System.Collections.IEnumerable EnumerateCellSet(int[] cellSet)
        {
            int[] cellSize = new int[9];
            int[,] cellValues = new int[9, 9];

            for (int ii = 0; ii < 9; ii++)
            {
                Cell theCell = _cells[cellSet[ii]];
                // count the number of possible values for that cell
                cellSize[ii] = 0;
                for (int jj = 0; jj < 9; jj++)
                {
                    if (theCell.Maybe[jj])
                    {
                        cellValues[ii, cellSize[ii]] = jj;
                        cellSize[ii]++;
                    }
                }
            }

            bool[] used = new bool[9];


            for (int i0 = 0; i0 < cellSize[0]; i0++)
            {
                for (int ii = 0; ii < 9; ii++)
                {
                    used[ii] = false;
                }
                int t0 = cellValues[0, i0];
                used[cellValues[0, i0]] = true;

                for (int i1 = 0; i1 < cellSize[1]; i1++)
                {
                    int t1 = cellValues[1, i1];
                    if (!used[cellValues[1, i1]])
                    {
                        used[cellValues[1, i1]] = true;
                        for (int i2 = 0; i2 < cellSize[2]; i2++)
                        {
                            int t2 = cellValues[2, i2];
                            if (!used[cellValues[2, i2]])
                            {
                                used[cellValues[2, i2]] = true;
                                for (int i3 = 0; i3 < cellSize[3]; i3++)
                                {
                                    int t3 = cellValues[3, i3];
                                    if (!used[cellValues[3, i3]])
                                    {
                                        used[cellValues[3, i3]] = true;
                                        for (int i4 = 0; i4 < cellSize[4]; i4++)
                                        {
                                            int t4 = cellValues[4, i4];
                                            if (!used[cellValues[4, i4]])
                                            {
                                                used[cellValues[4, i4]] = true;
                                                for (int i5 = 0; i5 < cellSize[5]; i5++)
                                                {
                                                    int t5 = cellValues[5, i5];
                                                    if (!used[cellValues[5, i5]])
                                                    {
                                                        used[cellValues[5, i5]] = true;
                                                        for (int i6 = 0; i6 < cellSize[6]; i6++)
                                                        {
                                                            int t6 = cellValues[6, i6];
                                                            if (!used[cellValues[6, i6]])
                                                            {
                                                                used[cellValues[6, i6]] = true;
                                                                for (int i7 = 0; i7 < cellSize[7]; i7++)
                                                                {
                                                                    int t7 = cellValues[7, i7];
                                                                    if (!used[cellValues[7, i7]])
                                                                    {
                                                                        used[cellValues[7, i7]] = true;
                                                                        for (int i8 = 0; i8 < cellSize[8]; i8++)
                                                                        {
                                                                            int t8 = cellValues[8, i8];
                                                                            if (!used[cellValues[8, i8]])
                                                                            {
                                                                                int[] pattern = new int[9];
                                                                                pattern[0] = cellValues[0, i0];
                                                                                pattern[1] = cellValues[1, i1];
                                                                                pattern[2] = cellValues[2, i2];
                                                                                pattern[3] = cellValues[3, i3];
                                                                                pattern[4] = cellValues[4, i4];
                                                                                pattern[5] = cellValues[5, i5];
                                                                                pattern[6] = cellValues[6, i6];
                                                                                pattern[7] = cellValues[7, i7];
                                                                                pattern[8] = cellValues[8, i8];
                                                                                yield return pattern;
                                                                            } // if (!used
                                                                        } // for (int i8
                                                                        used[cellValues[7, i7]] = false;
                                                                    } // if (!used
                                                                } // for (int i7
                                                                used[cellValues[6, i6]] = false;
                                                            } // if (!used
                                                        } // for (int i6
                                                        used[cellValues[5, i5]] = false;
                                                    } // if (!used
                                                } // for (int i5
                                                used[cellValues[4, i4]] = false;
                                            } // if (!used
                                        } // for (int i4
                                        used[cellValues[3, i3]] = false;
                                    } // i (!used
                                } // for (int i3
                                used[cellValues[2, i2]] = false;
                            } // if (!used
                        } // for (int i2
                        used[cellValues[1, i1]] = false;
                    } // if (!used
                } // for (int i1
            } // for (int i0
        }
#endif

        public bool ProcessFindLockedPairs(bool doRow, bool doColumn, bool doBox)
        {

            Dictionary<ListIdentifier, List<CellsWithSameValue>> sameValueDictionary = new Dictionary<ListIdentifier, List<CellsWithSameValue>>();
            bool changed = ProcessFindCellsWithSameValues(sameValueDictionary, doRow, doColumn, doBox);

#if DEBUG_COLORING
            foreach (KeyValuePair<ListIdentifier, List<CellsWithSameValue>> pair in sameValueDictionary)
            {
                Debug.WriteLine(string.Format("type {0} index {1} Count {2}",
                    (pair.Key.IsRow) ? "   Row" : ((pair.Key.IsColumn) ? "Column" : "   Box"),
                    pair.Key.Index, 
                    pair.Value.Count));

                foreach (CellsWithSameValue cells in pair.Value)
                {
                    Debug.WriteLine(String.Format(" - {0}-{1} first cell value {2} second cell value {3} value {4}",
                        cells.FirstCell.RowAndCol, cells.SecondCell.RowAndCol, cells.FirstCell.Value, cells.SecondCell.Value, cells.Value));
                }
            }
#endif
            List<KeyValuePair<ListIdentifier, CellsWithSameValue>> uniqueCellsList = new List<KeyValuePair<ListIdentifier, CellsWithSameValue>>();

            bool success = FindUniqueLockedPairs(sameValueDictionary, uniqueCellsList);

            if (!doBox)
            {
                bool success1 = findXWings(uniqueCellsList);
            }
            else
            {
                SimpleColoring(uniqueCellsList);
            }

            return changed;
        }

        // find unique pairs in dictionary (e.g. a value appears once in a given row, column, box)
        public bool FindUniqueLockedPairs(
            Dictionary<ListIdentifier, List<CellsWithSameValue>> sameValueDictionary,
            List<KeyValuePair<ListIdentifier, CellsWithSameValue>> uniqueCellsList)
        {
            // create uniqueValueDictionary from sameValueDictionary
            foreach (KeyValuePair<ListIdentifier, List<CellsWithSameValue>> pair in sameValueDictionary)
            {
#if DEBUG_COLORING
                string encodeType = pair.Key.IsRow ? "ROW" : (pair.Key.IsColumn ? "COL" : "BOX");
                Debug.WriteLine(String.Format("entry {0} {1} {2}", encodeType, pair.Key.Index, pair.Value.Count));
#endif
              
                List<CellsWithSameValue> cellsWithSameValue = pair.Value;
                List<CellsWithSameValue> cellsWithUniqueValue = new List<CellsWithSameValue>();

                // pick a pair of cells with the same value in this row/column


                bool[] matched = new bool[cellsWithSameValue.Count];
                for (int idx = 0; idx < cellsWithSameValue.Count; idx++)
                {
                    matched[idx] = false;
                }

 
#if UNIQUENESS_JUNK
                for (int firstPair = 0; firstPair < cellsWithSameValue.Count; firstPair++)
                {
                    if (!matched[firstPair])
                    {
                        bool firstPairIsUnique = true;

                        bool pairAdded = false;

                        // is there a second pair of cells with the same value in this row/column
                        for (int secondPair = firstPair + 1; (secondPair < cellsWithSameValue.Count) && !pairAdded; secondPair++)
                        {
                            if (!matched[secondPair])
                            {
                                bool doesMatch = cellsWithSameValue[firstPair].Value == cellsWithSameValue[secondPair].Value;
                                
                                // pairs have the same value
                                // test for matched cells
                                if (doesMatch)
                                {
                                    
                                    
                                    Debug.WriteLine(String.Format("Value {4} FirstPair {0}-{1} secondPair {2}-{3}",
                                        cellsWithSameValue[firstPair].FirstCell.RowAndCol,
                                        cellsWithSameValue[firstPair].SecondCell.RowAndCol,
                                        cellsWithSameValue[secondPair].FirstCell.RowAndCol,
                                        cellsWithSameValue[secondPair].SecondCell.RowAndCol,
                                        cellsWithSameValue[firstPair].Value));

                                    if ((cellsWithSameValue[firstPair].Value == 3) &&
                                        (((cellsWithSameValue[firstPair].FirstCell.Location == 7) && (cellsWithSameValue[firstPair].SecondCell.Location == 70)) ||
                                        ((cellsWithSameValue[firstPair].FirstCell.Location == 70) && (cellsWithSameValue[firstPair].SecondCell.Location == 7)) ||
                                        ((cellsWithSameValue[secondPair].FirstCell.Location == 7) && (cellsWithSameValue[secondPair].SecondCell.Location == 70)) ||
                                        ((cellsWithSameValue[secondPair].FirstCell.Location == 70) && (cellsWithSameValue[secondPair].SecondCell.Location == 7))))
                                    {
                                    }
                                    // we have two cells which have the same value
                                    // Identify which cells in each pair are the same cell
                                    Cell firstShared = null;
                                    Cell secondShared = null;
                                    Cell firstNotShared = null;
                                    Cell secondNotShared = null;
                                    bool foundShared = false;

                                    if (cellsWithSameValue[firstPair].FirstCell.Location == cellsWithSameValue[secondPair].FirstCell.Location)
                                    {
                                        firstShared = cellsWithSameValue[firstPair].FirstCell;
                                        secondShared = cellsWithSameValue[secondPair].FirstCell;
                                        firstNotShared = cellsWithSameValue[firstPair].SecondCell;
                                        secondNotShared = cellsWithSameValue[secondPair].SecondCell;
                                        foundShared = true;
                                    }
                                    else if (cellsWithSameValue[firstPair].FirstCell.Location == cellsWithSameValue[secondPair].SecondCell.Location)
                                    {
                                        firstShared = cellsWithSameValue[firstPair].FirstCell;
                                        secondShared = cellsWithSameValue[secondPair].SecondCell;
                                        firstNotShared = cellsWithSameValue[firstPair].SecondCell;
                                        secondNotShared = cellsWithSameValue[secondPair].FirstCell;
                                        foundShared = true;
                                    }
                                    else if (cellsWithSameValue[firstPair].SecondCell.Location == cellsWithSameValue[secondPair].FirstCell.Location)
                                    {
                                        firstShared = cellsWithSameValue[firstPair].SecondCell;
                                        secondShared = cellsWithSameValue[secondPair].FirstCell;
                                        firstNotShared = cellsWithSameValue[firstPair].FirstCell;
                                        secondNotShared = cellsWithSameValue[secondPair].SecondCell;
                                        foundShared = true;
                                    }
                                    else if (cellsWithSameValue[firstPair].SecondCell.Location == cellsWithSameValue[secondPair].SecondCell.Location)
                                    {
                                        firstShared = cellsWithSameValue[firstPair].SecondCell;
                                        secondShared = cellsWithSameValue[secondPair].SecondCell;
                                        firstNotShared = cellsWithSameValue[firstPair].FirstCell;
                                        secondNotShared = cellsWithSameValue[secondPair].FirstCell;
                                        foundShared = true;
                                    }

                                    int firstPairFirstCellValueCount = cellsWithSameValue[firstPair].FirstCell.ValueCount;
                                    int firstPairSecondCellValueCount = cellsWithSameValue[firstPair].SecondCell.ValueCount;
                                    int secondPairFirstCellValueCount = cellsWithSameValue[secondPair].FirstCell.ValueCount;
                                    int secondPairSecondCellValueCount = cellsWithSameValue[secondPair].SecondCell.ValueCount;


                                    if (foundShared)
                                    {
                                        int firstSharedValueCount = firstShared.ValueCount;
                                        int secondSharedValueCount = secondShared.ValueCount;
                                        int firstNotSharedValueCount = firstNotShared.ValueCount;
                                        int secondNotSharedValueCount = secondNotShared.ValueCount;

                                        if (firstShared.Location != secondShared.Location)
                                        {
                                            if ((firstSharedValueCount == 2) && (secondSharedValueCount == 2))
                                            {
                                                // shared cells have only 2 values, 1 of which is the value in question
                                                // in this case, they are uniquely locked since only one of the two cells can have the value in question
                                                pairAdded = true;
                                                matched[firstPair] = true;      // unnecessary but logical
                                                matched[secondPair] = true;
                                            }
                                        }
                                    }
                                    else
                                    {

                                        // firstPair and secondPair match -> eliminate second pair from further consideration
                                        // (NB: secondPair will not be considered as a candidate for first pair above
                                        firstPairIsUnique = false;
                                        matched[firstPair] = true;      // unnecessary but logical
                                        matched[secondPair] = true;
                                    }
                                }
                            }
                        }

                        if ((firstPairIsUnique) || (pairAdded))
                        {
                            uniqueCellsList.Add(new KeyValuePair<ListIdentifier, CellsWithSameValue>(pair.Key, cellsWithSameValue[firstPair]));
                        }
                    }
                }
#endif
                //#if REVERT
                for (int firstPair = 0; firstPair < cellsWithSameValue.Count; firstPair++)
                {
                    if (!matched[firstPair])
                    {
                        bool firstPairIsUnique = true;

                        // is there a second pair of cells with the same value in this row/column
                        for (int secondPair = firstPair + 1; secondPair < cellsWithSameValue.Count; secondPair++)
                        {
                            if (!matched[secondPair])
                            {
                                bool doesMatch = cellsWithSameValue[firstPair].Value == cellsWithSameValue[secondPair].Value;
                                if (doesMatch)
                                {
#if DEBUG_COLORIONG
                                    Debug.WriteLine(String.Format("Value {4} FirstPair {0}-{1} secondPair {2}-{3}",
                                     cellsWithSameValue[firstPair].FirstCell.RowAndCol,
                                     cellsWithSameValue[firstPair].SecondCell.RowAndCol,
                                     cellsWithSameValue[secondPair].FirstCell.RowAndCol,
                                     cellsWithSameValue[secondPair].SecondCell.RowAndCol,
                                     cellsWithSameValue[firstPair].Value));

                                    //if ((cellsWithSameValue[firstPair].Value == 3) &&
                                    //    (((cellsWithSameValue[firstPair].FirstCell.Location == 7) && (cellsWithSameValue[firstPair].SecondCell.Location == 70)) ||
                                    //    ((cellsWithSameValue[firstPair].FirstCell.Location == 70) && (cellsWithSameValue[firstPair].SecondCell.Location == 7)) ||
                                    //    ((cellsWithSameValue[secondPair].FirstCell.Location == 7) && (cellsWithSameValue[secondPair].SecondCell.Location == 70)) ||
                                    //    ((cellsWithSameValue[secondPair].FirstCell.Location == 70) && (cellsWithSameValue[secondPair].SecondCell.Location == 7))))
                                    //{
                                    //}
#endif
                                
                                    // firstPair and secondPair match -? eliminate second pair from further consideration
                                    // (NB: secondPair will not be considered as a candidate for first pair above
                                    firstPairIsUnique = false;
                                    matched[firstPair] = true;      // unnecessary but logical
                                    matched[secondPair] = true;
                                }
                            }
                        }

   
                        if (firstPairIsUnique)
                        {
#if DEBUG_COLORING
                            Debug.WriteLine(String.Format("AddUnique {2} FirstPair {0}-{1}",
                                     cellsWithSameValue[firstPair].FirstCell.RowAndCol,
                                     cellsWithSameValue[firstPair].SecondCell.RowAndCol,
                                     cellsWithSameValue[firstPair].Value));
#endif
                            uniqueCellsList.Add(new KeyValuePair<ListIdentifier, CellsWithSameValue>(pair.Key, cellsWithSameValue[firstPair]));
                        }
                    }
                }
            }
//#endif

#if DEBUG_COLORING
            Debug.WriteLine("Unique Locked Pairs");
            //displayMessage("Unique Locked Pairs");
            foreach (KeyValuePair<ListIdentifier, CellsWithSameValue> pair in uniqueCellsList)
            {
                string tell = String.Format(" {0} {1} value {2} in {3} and {4}",
                pair.Key.IsRow ? "ROW" : (pair.Key.IsColumn ? "COL" : "BOX"),
                pair.Key.Index,
                pair.Value.Value + 1,
                pair.Value.FirstCell.RowAndCol,
                pair.Value.SecondCell.RowAndCol);
                Debug.WriteLine(tell);
               // displayMessage(tell);
            }
#endif

            return true;
        }

        private bool CellAreInSameUnit(Cell firstCell, Cell secondCell)
        {
            bool sameRow = firstCell.Row == secondCell.Row;
            bool sameColumn = firstCell.Column == secondCell.Column;
            bool sameBox = firstCell.Box == secondCell.Box;
            return sameRow || sameColumn || sameBox;
        }
 

        private enum CellState
        {
            Unknown,
            On,
            Off,
            Ambiguous
        }
        
        // a cell can be elimninated if it sees both ends of a chain
        // a chain is created by linking unique pairs where the start point or end point of one pair matches the start or end point of the other pair for a given value
        public bool SimpleColoring(List<KeyValuePair<ListIdentifier, CellsWithSameValue>> uniqueCellsList)
        {

            // Keep track of which cells have been attached to a chainn
            bool[] inAChain = new bool[uniqueCellsList.Count];
            for (int ii = 0; ii < uniqueCellsList.Count; ii++)
            {
                inAChain[ii] = false;
            }

            CellState[] cellState = new CellState[81];
 
            for (int value = 0; value < 9; value++)
            //int value = 4;
            {
#if DEBUG_COLORING
                Debug.WriteLine("*****************************************");                     
                Debug.WriteLine(String.Format("*** Coloring for value {0} ***", value));
                Debug.WriteLine("*****************************************");            
#endif

#if DEBUG_COLORING
                Debug.WriteLine("ProcessingPairs:");
                int index = 0;
                for (int pair = 0; pair < uniqueCellsList.Count; pair++)
                {
                    if (uniqueCellsList[pair].Value.Value == value)
                    {

                        Debug.WriteLine(String.Format("{0} pair {1} value {2} {3}",
                            index,
                            pair,
                            value,
                            EncodePair(uniqueCellsList[pair], cellState, inAChain[pair])));
                        index++;
                    }
                }
#endif

                // starting point is a pair from the list of unique Cell pairs which was not previously found in a chain
                for (int pair = 0; pair < uniqueCellsList.Count; pair++)
                {
                    int startingPairIndex = -1;
                    if ((uniqueCellsList[pair].Value.Value == value) && !inAChain[pair])
                    {
                        // clear the cellStates for this pair
                        for (int ii = 0; ii < 81; ii++)
                        {
                            cellState[ii] = CellState.Unknown;
                        } 
                        
                        startingPairIndex = pair;

                        // mark this pair as connected to a chain
                        inAChain[startingPairIndex] = true;

#if DEBUG_COLORING
                        Debug.WriteLine(String.Format("value {0} - startingPair index {1} {2}",
                            value,
                            startingPairIndex,
                            EncodePair(uniqueCellsList[startingPairIndex], cellState, inAChain[startingPairIndex])));

                        // deduce which cells are in chains from uniqueCeelsList
                        bool[] chainStatus = new bool[81];
                        for (int ii = 0; ii < 81; ii++)
                        {
                            chainStatus[ii] = false;
                        }

                        for (int ii = 0; ii < uniqueCellsList.Count; ii++)
                        {
                            if (inAChain[ii])
                            {
                                chainStatus[uniqueCellsList[ii].Value.FirstCell.Location] = true;
                                chainStatus[uniqueCellsList[ii].Value.SecondCell.Location] = true;
                            }
                        }


                        Debug.WriteLine("");
                        Debug.WriteLine("Chain for cells before processing this pair");

                        for (int row = 0; row < 9; row++)
                        {
                            StringBuilder sb = new StringBuilder();
                            for (int col = 0; col < 9; col++)
                            {
                                if (chainStatus[9 * row + col])
                                    sb.Append(" ---");
                                else
                                    sb.Append(" Yes");
                            }

                            Debug.WriteLine(sb.ToString());
                        }
                        Debug.WriteLine("");
#endif


                        // "Color" the ends of the starting pair
                        SetCellState(uniqueCellsList[startingPairIndex].Value.FirstCell.Location, CellState.On, cellState, inAChain[startingPairIndex], uniqueCellsList[startingPairIndex]);
                        SetCellState(uniqueCellsList[startingPairIndex].Value.SecondCell.Location, CellState.Off, cellState, inAChain[startingPairIndex], uniqueCellsList[startingPairIndex]); 

  
#if DEBUG_COLORING
                        Debug.WriteLine(String.Format(" - Color value {0} - startingPair index {1} {2}",
                                value,
                                startingPairIndex,
                                EncodePair(uniqueCellsList[startingPairIndex], cellState, inAChain[startingPairIndex])));
#endif


                        bool didExtend = ExtendColoring(startingPairIndex, uniqueCellsList, cellState, inAChain, 0);

#if DEBUG_COLORING
                        Debug.WriteLine(String.Format("Starting Pair {0} {1}-{2}", startingPairIndex, uniqueCellsList[startingPairIndex].Value.FirstCell.RowAndCol, uniqueCellsList[startingPairIndex].Value.SecondCell.RowAndCol));

                        Debug.WriteLine("");
                        Debug.WriteLine("State for cells for this pair");
                        for (int row = 0; row < 9; row++)
                        {
                            StringBuilder sb = new StringBuilder();
                            for (int col = 0; col < 9; col++)
                            {
                                CellState testState = cellState[9 * row + col];
                                switch (testState)
                                {
                                    case CellState.Unknown:
                                        sb.Append(" ---");
                                        break;
                                    case CellState.Off:
                                        sb.Append(" Off");
                                        break;
                                    case CellState.On:
                                        sb.Append("  On");
                                        break;
                                    case CellState.Ambiguous:
                                        sb.Append(" ???");
                                        break;
                                };
                            }
                            Debug.WriteLine(sb.ToString());
                        }
                        Debug.WriteLine("");

                        Debug.WriteLine("AfterProcessingPairs:");
                        int index1 = 0;
                        for (int pair1 = 0; pair1 < uniqueCellsList.Count; pair1++)
                        {
                            if (uniqueCellsList[pair1].Value.Value == value)
                            {

                                Debug.WriteLine(String.Format("{0} pair {1} value {2} {3}",
                                    index1,
                                    pair1,
                                    value,
                                    EncodePair(uniqueCellsList[pair1], cellState, inAChain[pair1])));
                                index++;
                            }
                        }
#endif

                        //  SimpleColoring Rule 4 Two colours elsewhere

                        // for this chain, look at each value which is off the chain and ask
                        // can this value see two values in the chain which are of different colors

//#if RULE_4
#region SimpleColoring Rule 4 Two colours elsewhere
                        for (int row = 0; row < 9; row++)
                        {
                            for (int col = 0; col < 9; col++)
                            {
                                int location = 9 * row + col;
                                if (_cells[location].Maybe[value])
                                {
                                    // this is a cell for which value is a possible value
                                    if (cellState[location] == CellState.Unknown)
                                    {
#if DEBUG_COLORING
                                        Debug.WriteLine(String.Format("Cell {0} is off chain", _cells[location].RowAndCol));
#endif

                                        // this cell is not in the current chain
                                        int boxRow = row / 3;
                                        int boxCol = col / 3;
                
                                        bool seenOn = false;
                                        bool seenOff = false;

                                        int seenOnLocation = -1;
                                        int seenOffLocation = -1;

                                        // is there a cell in the chain in this row
                                        for (int col1 = 0; (col1 < 9) && (!(seenOn && seenOff)) ; col1++)
                                        {
                                            int location1 = 9 * row + col1;
                                            // find a cell in the current chain
                                            if ((cellState[location1] == CellState.On) || (cellState[location1] == CellState.Off))
                                            {
#if DEBUG_COLORING
                                                if (cellState[location1] == CellState.On)
                                                {
                                                    Debug.WriteLine(String.Format("Cell {0} is ON", _cells[location1].RowAndCol));
                                                }

                                                if (cellState[location1] == CellState.Off)
                                                {
                                                    Debug.WriteLine(String.Format("Cell {0} is OFF", _cells[location1].RowAndCol));
                                                }
#endif
                                          
                                                if (!seenOn && (cellState[location1] == CellState.On))
                                                {
                                                    seenOnLocation = location1;

                                                }
                                                if (!seenOff && (cellState[location1] == CellState.Off))
                                                {
                                                    seenOffLocation = location1;
                                                }

                                                seenOn = seenOn || (cellState[location1] == CellState.On);
                                                seenOff = seenOff || (cellState[location1] == CellState.Off); 

#if DEBUG_COLORING
                                                if (seenOn && seenOff)
                                                {
                                                    Debug.WriteLine(String.Format("ROW Cell {0} sees both ON {1} and OFF {2}-> clear value in cell",
                                                        _cells[location].RowAndCol, _cells[seenOnLocation].RowAndCol, _cells[seenOffLocation].RowAndCol));
                                                }
#endif
                                            }
                                        }

                                        if (!(seenOn && seenOff))
                                        {
                                            // is there a cell in the chain in this column
                                            for (int row1 = 0; (row1 < 9) && (!(seenOn && seenOff)); row1++)
                                            {
                                                int location1 = 9 * row1 + col;
                                                // find a cell in the current chain
                                                if ((cellState[location1] == CellState.On) || (cellState[location1] == CellState.Off))
                                                {
#if DEBUG_COLORING
                                                    if (cellState[location1] == CellState.On)
                                                    {
                                                        Debug.WriteLine(String.Format("Cell {0} is ON", _cells[location1].RowAndCol));
                                                    }

                                                    if (cellState[location1] == CellState.Off)
                                                    {
                                                        Debug.WriteLine(String.Format("Cell {0} is OFF", _cells[location1].RowAndCol));
                                                    }
#endif
                                                    if (!seenOn && (cellState[location1] == CellState.On))
                                                    {
                                                        seenOnLocation = location1;

                                                    }
                                                    if (!seenOff && (cellState[location1] == CellState.Off))
                                                    {
                                                        seenOffLocation = location1;
                                                    }

                                                    seenOn = seenOn || (cellState[location1] == CellState.On);
                                                    seenOff = seenOff || (cellState[location1] == CellState.Off);

#if DEBUG_COLORING
                                                    if (seenOn && seenOff)
                                                    {
                                                        Debug.WriteLine(String.Format("COL Cell {0} sees both ON {1} and OFF {2}-> clear value in cell",
                                                            _cells[location].RowAndCol, _cells[seenOnLocation].RowAndCol, _cells[seenOffLocation].RowAndCol));
                                                    }
#endif

                                                }
                                            }
                                        }

                                        if (!(seenOn && seenOff))
                                        {
                                            // is there a cell in the chain in this box
                                            for (int row1 = 0; (row1 < 3) && (!(seenOn && seenOff)); row1++)
                                            {
                                                for (int col1 = 0; (col1 < 3) && (!(seenOn && seenOff)); col1++)
                                                {
                                                    int theRow = 3 * (boxRow) + row1;
                                                    int theCol = 3 * (boxCol) + col1;
                                                    int location1 = 9 * theRow + theCol;
                                                    // find a cell in the current chain
                                                    if ((cellState[location1] == CellState.On) || (cellState[location1] == CellState.Off))
                                                    {
#if DEBUG_COLORING
                                                        if (cellState[location1] == CellState.On)
                                                        {
                                                            Debug.WriteLine(String.Format("Cell {0} is ON", _cells[location1].RowAndCol));
                                                        }

                                                        if (cellState[location1] == CellState.Off)
                                                        {
                                                            Debug.WriteLine(String.Format("Cell {0} is OFF", _cells[location1].RowAndCol));
                                                        }
#endif
                                                        if (!seenOn && (cellState[location1] == CellState.On))
                                                        {
                                                            seenOnLocation = location1;

                                                        }
                                                        if (!seenOff && (cellState[location1] == CellState.Off))
                                                        {
                                                            seenOffLocation = location1;
                                                        }

                                                        seenOn = seenOn || (cellState[location1] == CellState.On);
                                                        seenOff = seenOff || (cellState[location1] == CellState.Off);

#if DEBUG_COLORING
                                                        if (seenOn && seenOff)
                                                        {
                                                            Debug.WriteLine(String.Format("BOX Cell {0} sees both ON {1} and OFF {2}-> clear value in cell",
                                                                _cells[location].RowAndCol, _cells[seenOnLocation].RowAndCol, _cells[seenOffLocation].RowAndCol));
                                                        }
#endif
                                                    }
                                                }
                                            }
                                        }


                                        
                                        if (seenOn && seenOff)
                                        {
                                            string tell = String.Format("Cell {0} sees both ON {1} and OFF {2}  -> clear value {3} in cell",
                                                _cells[location].RowAndCol,
                                                _cells[seenOnLocation].RowAndCol, 
                                                _cells[seenOffLocation].RowAndCol,
                                                value + 1);

                                            Debug.WriteLine(tell);
                                            displayMessage(tell);
                                            _cells[location].Maybe[value] = false;
                                        }
                                    }
                                }
                            }
                        }
#endregion
//#endif


                        //  SimpleColoring Rule 2 Twice in a Unit

//#if RULE_2
#region  Rule 2 Twice in a Unit

                        List<int> cellsToClear = new List<int>();

                        for (int row1 = 0; row1 < 9; row1++)
                        {
                            for (int col1 = 0; col1 < 9; col1++)
                            {
                                int location1 = 9 * row1 + col1;

                                // find a cell with matching value
                                if (_cells[location1].Maybe[value])
                                {
                                    // find a cell which is on chain
                                    if ((cellState[location1] == CellState.On) || (cellState[location1] == CellState.Off))
                                    {
                                            
                                        // look in the same row
                                        for (int col2 = 0; col2 < 9; col2++)
                                        {
                                            int testLocation = 9 * row1 + col2;
                                            if (testLocation != location1)
                                            {
                                                if ((cellState[testLocation] == CellState.On) || (cellState[testLocation] == CellState.Off))
                                                {
                                                    // this cell is also in the map
                                                    // do we have two cells in the same unit in the same state
                                                    if (cellState[location1] == cellState[testLocation])
                                                    {
                                                        // yes - mark both cells to be removed
                                                        cellsToClear.Add(location1);
                                                        cellsToClear.Add(testLocation);
                                                    }
                                                }
                                            }
                                        }

                                        // look in the same column
                                        for (int row2 = 0; row2 < 9; row2++)
                                        {
                                            int testLocation = 9 * row2 + col1;
                                            if (testLocation != location1)
                                            {
                                                if ((cellState[testLocation] == CellState.On) || (cellState[testLocation] == CellState.Off))
                                                {
                                                    // this cell is also in the map
                                                    // do we have two cells in the same unit in the same state
                                                    if (cellState[location1] == cellState[testLocation])
                                                    {
                                                        // yes - mark both cells to be removed
                                                        cellsToClear.Add(location1);
                                                        cellsToClear.Add(testLocation);
                                                    }
                                                }
                                            }
                                        }

                                        // look in the same box
                                        int boxRow2 = row1 / 3;
                                        int boxCol2 = col1 / 3;
                                        for (int row2 = 0; row2 < 3; row2++)
                                        {
                                            for (int col2 = 0; col2 < 3; col2++)
                                            {
                                                int theRow = 3 * boxRow2 + row2;
                                                int theCol = 3 * boxCol2 + col2;
                                                int testLocation = 9 * theRow + theCol;
                                                if (testLocation != location1)
                                                {
                                                    if ((cellState[testLocation] == CellState.On) || (cellState[testLocation] == CellState.Off))
                                                    {
                                                        // do we have two cells in the same unit in the same state
                                                        if (cellState[location1] == cellState[testLocation])
                                                        {
                                                            // yes - mark both cells to be removed
                                                            cellsToClear.Add(location1);
                                                            cellsToClear.Add(testLocation);
                                                        }
                                                    }
                                                }
                                            }
                                        }
                                    }
                                }
                            }
                        }

#if DEBUG_COLORING
                        Debug.WriteLine(String.Format("{0} cells to clear ", cellsToClear.Count));
#endif
                        for (int idx = 0; idx < cellsToClear.Count; idx++)
                        {
                            Debug.WriteLine(String.Format(" = clear cell {0} {1}", cellsToClear[idx], _cells[cellsToClear[idx]].RowAndCol));
                        }

                        for (int idx = 0; idx < cellsToClear.Count; idx++)
                        {
                            if (_cells[cellsToClear[idx]].Maybe[value])
                            {
                                _cells[cellsToClear[idx]].Maybe[value] = false;
                                string tell = String.Format("Clear {0} in cell {1} {2}", value + 1, cellsToClear[idx], _cells[cellsToClear[idx]].RowAndCol);
                                Actions.JWriteLine(tell);
                                displayMessage(tell);
                            }
                        }
#endregion
//#endif
                    }
                }
            }

            return true;
        }

        private bool ExtendColoring(int pair, List<KeyValuePair<ListIdentifier, CellsWithSameValue>> uniqueCellsList, CellState[] cellState, bool []  inAChain, int level)
        {
            StringBuilder sbIndent = new StringBuilder();
            for (int ii = 0; ii < level; ii++)
            {
                sbIndent.Append("  ");
            }
            string indent = sbIndent.ToString();
            
#if DEBUG_COLORING
            Debug.WriteLine(string.Format("{0}ExtendColoring pair {1} {2}", indent, pair, EncodePair(uniqueCellsList[pair], cellState, inAChain[pair]))); 
#endif
                
            // color pairs connected to the current pair  
         
            // find a pair connected to the current pair
            // a pair is connected is the first or last cell in a second pair matches either first or last cell in the starting pair
            // color pairs connected to the current pair

            bool didExtend = false;
            for (int test = 0; test < uniqueCellsList.Count; test++)
            {
                if (uniqueCellsList[test].Value.Value == uniqueCellsList[pair].Value.Value)
                {
#if DEBUG_COLORING
                    Debug.WriteLine(String.Format("{0}{1} Values Match {2} {3} pair {4} test {5}",
                        indent,
                        test,
                        uniqueCellsList[pair].Value.Value,
                        uniqueCellsList[test].Value.Value,
                        EncodePair(uniqueCellsList[pair], cellState, inAChain[pair]),
                        EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif



                    if (inAChain[test])
                    {
#if DEBUG_COLORING
                        Debug.WriteLine(String.Format("{0}pair {1} already in a chain -> skip", indent, test));
#endif
                    }
                    else
                    {
                        // this cell is not colored at both ends
                        if (cellState[uniqueCellsList[test].Value.FirstCell.Location] != CellState.Unknown)

#if DEBUG_COLORING
                            Debug.WriteLine(String.Format("{0}pair {1} not in a chain", indent,
                            EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif
    
                        {
                            // FirstCell is colored in the test pair
                            // does first cell match the first Cell in the initial pair
                            if (uniqueCellsList[test].Value.FirstCell.Location == uniqueCellsList[pair].Value.FirstCell.Location)
                            {
                                inAChain[test] = true;

                                CellState cellStatePairFirstCell = cellState[uniqueCellsList[pair].Value.FirstCell.Location];
                                CellState cellStateTestFirstCell = cellState[uniqueCellsList[test].Value.FirstCell.Location];

                                // has the firstCell in the test pair been colored
                                bool contradiction1 = false;
                                if (cellStateTestFirstCell != CellState.Unknown)
                                {
                                    // cell is colored
                                    // does the color of the test pair first cell match the color of the first cell of the pair we are attaching to
                                    contradiction1 = (cellStatePairFirstCell != cellStateTestFirstCell);
                                }
                                //else
                                {
                                    // color the test cell
                                    CellState otherEnd = (cellState[uniqueCellsList[pair].Value.FirstCell.Location] == CellState.On) ? CellState.Off : CellState.On;
#if DEBUG_COLORING
                                    Debug.Write(indent);
#endif
                                    SetCellState(uniqueCellsList[test].Value.SecondCell.Location, otherEnd, cellState, inAChain[test], uniqueCellsList[test]);
#if DEBUG_COLORING
                                    Debug.WriteLine(String.Format("{0}Set second color in test {1}", indent, EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif
                                }

                                if (contradiction1)
                                {
                                    Debug.WriteLine("contradiction1");
                                }

                                didExtend = ExtendColoring(test, uniqueCellsList, cellState, inAChain, level+1);
                            }
                            else if (uniqueCellsList[test].Value.FirstCell.Location == uniqueCellsList[pair].Value.SecondCell.Location)
                            {
                                inAChain[test] = true;

                                CellState cellStatePairSecondCell = cellState[uniqueCellsList[pair].Value.SecondCell.Location];
                                CellState cellStateTestFirstCell = cellState[uniqueCellsList[test].Value.FirstCell.Location];

                                // has the firstCell in the test pair been colored
                                bool contradiction2 = false;
                                if (cellStateTestFirstCell != CellState.Unknown)
                                {
                                    // cell is colored
                                    // does the color of the test pair first cell match the color of the first cell of the pair we are attaching to
                                    contradiction2 = (cellStatePairSecondCell != cellStateTestFirstCell);
                                }
                                //else
                                {
                                    // test cell is uncolored 
                                    // color the test cell
                                    CellState otherEnd = (cellState[uniqueCellsList[pair].Value.SecondCell.Location] == CellState.On) ? CellState.Off : CellState.On;
#if DEBUG_COLORING
                                    Debug.Write(indent); 
#endif
                                    SetCellState(uniqueCellsList[test].Value.SecondCell.Location, otherEnd, cellState, inAChain[test], uniqueCellsList[test]);
#if DEBUG_COLORING
                                    Debug.WriteLine(String.Format("{0}Set second color in test {1}", indent, EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif
                                }

                                if (contradiction2)
                                {
                                    Debug.WriteLine("contradiction2");
                                }
                                 
                                didExtend = ExtendColoring(test, uniqueCellsList, cellState, inAChain, level + 1);
                            }
                        }

                        if (!didExtend)
                        {
                            //if (cellState[uniqueCellsList[test].Value.SecondCell.Location] != CellState.Unknown)
                            {
                                // second cell is colored in the test pair
                                if (uniqueCellsList[test].Value.SecondCell.Location == uniqueCellsList[pair].Value.FirstCell.Location)
                                {
                                    // color the cell and mark it in a chain                                   
                                    inAChain[test] = true;

                                    CellState cellStatePairFirstCell = cellState[uniqueCellsList[pair].Value.FirstCell.Location];
                                    CellState cellStateTestSecondCell = cellState[uniqueCellsList[test].Value.SecondCell.Location]; 

                                    bool contradiction3 = false;
                                    if (cellStateTestSecondCell != CellState.Unknown)
                                    {
                                        // cell is colored
                                        // does the color of the test pair first cell match the color of the first cell of the pair we are attaching to
                                        contradiction3 = (cellStatePairFirstCell != cellStateTestSecondCell);
                                    }
                                    //else
                                    {
                                        CellState otherEnd = (cellState[uniqueCellsList[pair].Value.FirstCell.Location] == CellState.On) ? CellState.Off : CellState.On;
#if DEBUG_COLORING
                                        Debug.Write(indent); 
#endif
                                        SetCellState(uniqueCellsList[test].Value.FirstCell.Location, otherEnd, cellState, inAChain[test], uniqueCellsList[test]);
#if DEBUG_COLORING
                                        Debug.WriteLine(String.Format("{0}Set first color in test {1}", indent, EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif
                                    }

                                    if (contradiction3)
                                    {
                                        Debug.WriteLine("contradiction3");
                                    }

                                    didExtend = ExtendColoring(test, uniqueCellsList, cellState, inAChain, level + 1);
                                }
                                else if (uniqueCellsList[test].Value.SecondCell.Location == uniqueCellsList[pair].Value.SecondCell.Location)
                                {
                                    inAChain[test] = true;

                                    CellState cellStatePairSecondCell = cellState[uniqueCellsList[pair].Value.SecondCell.Location];
                                    CellState cellStateTestSecondCell = cellState[uniqueCellsList[test].Value.SecondCell.Location];   
                                    

                                    bool contradiction4 = false;
                                    if (cellStateTestSecondCell != CellState.Unknown)
                                    {
                                        // cell is colored
                                        // does the color of the test pair first cell match the color of the first cell of the pair we are attaching to
                                        contradiction4 = (cellStatePairSecondCell != cellStateTestSecondCell);
                                    }
                                    //else
                                    {
                                        CellState otherEnd = (cellState[uniqueCellsList[pair].Value.SecondCell.Location] == CellState.On) ? CellState.Off : CellState.On;
#if DEBUG_COLORING
                                        Debug.Write(indent); 
#endif
                                        SetCellState(uniqueCellsList[test].Value.FirstCell.Location, otherEnd, cellState, inAChain[test], uniqueCellsList[test]);

#if DEBUG_COLORING
                                        Debug.WriteLine(String.Format("{0}Set first color in test {1}", indent, EncodePair(uniqueCellsList[test], cellState, inAChain[test])));
#endif
                                    }

                                    if (contradiction4)
                                    {
                                        Debug.WriteLine("contradiction4");
                                    }


                                    didExtend = ExtendColoring(test, uniqueCellsList, cellState, inAChain, level + 1);
                                }
                            }
                        }
                    }
                }
            }

            return didExtend;
        }

        private bool SetCellState(int index, CellState newState, CellState [] cellState, bool inAChain, KeyValuePair<ListIdentifier, CellsWithSameValue> thePair)
        {
#if DEBUG_COLORING
            StringBuilder sb = new StringBuilder();
            sb.Append(string.Format("Set Cell State index {0} to", index));

            switch (newState)
            {
                case CellState.Unknown:
                    sb.Append(" ---");
                    break;
                case CellState.Off:
                    sb.Append(" Off");
                    break;
                case CellState.On:
                    sb.Append("  On");
                    break;
                case CellState.Ambiguous:
                    sb.Append(" ???");
                    break;
            };

            sb.Append(" ");
            sb.Append(EncodePair(thePair, cellState, inAChain));

            Debug.WriteLine(sb.ToString());
#endif
            cellState[index] = newState;
            return true;

        }

        private string EncodePair(KeyValuePair<ListIdentifier, CellsWithSameValue> pair, CellState [] cellState, bool inAChain)
        {
            return string.Format("{0} - {1} type {2} {3} {4} Chained {5}",
                pair.Value.FirstCell.RowAndCol,
                pair.Value.SecondCell.RowAndCol,
                pair.Key.IsRow ? "ROW" : (pair.Key.IsColumn ?  "COLUMN"  : "BOX"),
                Enum.GetName(typeof(CellState), cellState[pair.Value.FirstCell.Location]),
                Enum.GetName(typeof(CellState), cellState[pair.Value.SecondCell.Location]),
                inAChain
                );
        }

        // Have we colored each end of this paiur
        private bool IsColored(CellsWithSameValue pair, CellState [] cellState, string indent)
        {
            // is FirstCell Colored
            //Debug.WriteLine(String.Format("{0}IsColored pair {1}-{2} first location {3} state {4} second location {5} state {6} {7}",
            //    indent,
            //    pair.FirstCell.RowAndCol,
            //    pair.SecondCell.RowAndCol,
            //    pair.FirstCell.Location,
            //    Enum.GetName(typeof(CellState), cellState[pair.FirstCell.Location]),
            //    pair.SecondCell.Location,
            //    Enum.GetName(typeof(CellState), cellState[pair.SecondCell.Location]),
            //    (cellState[pair.FirstCell.Location] != CellState.Unknown) && (cellState[pair.SecondCell.Location] != CellState.Unknown)));

            return ((cellState[pair.FirstCell.Location] != CellState.Unknown) && (cellState[pair.SecondCell.Location] != CellState.Unknown));
        }

        public bool ProcessFindCellsWithSameValues(
            Dictionary<ListIdentifier,
            List<CellsWithSameValue>> sameValueDictionary,
            bool doRow, bool doColumn, bool doBox)
        {
            // test ListIdentifier

#if TEST_LIST_IDENTIFIER_HASHCODE
            for (int jj = 0; jj < 2; jj++)
            {
                bool isRow = (jj != 0);
                for (int ii = 0; ii < 9; ii++)
                {
                    ListIdentifier test = new ListIdentifier(isRow, ii);
                    int hashcode = test.GetHashCode();

                    string passFail = "FAIL";
                    if ((ii == test.Index) || (isRow == test.IsRow))
                    {
                        passFail = "PASS";
                    }
                    string tell = string.Format("{0} ii {1} isRow {2} test index {3} isRow {4} hash {5}",
                        passFail, ii, isRow, test.IsRow, test.Index, test.GetHashCode());
                    Debug.WriteLine(tell);
                    displayMessage(tell);
                }
            }
#endif
            
            bool changed = PerformActionAllRowColumnBox(isCellsWithSameValue, sameValueDictionary, doRow, doColumn, doBox);
            return changed;
        }

        public class CellsWithSameValueInCellset
        {
            private bool _isRow;
            private int _value;
            List<CellsWithSameValue> _cellsWithSameValue;
            private bool _isValid;
            
            public CellsWithSameValueInCellset()
            {
                Clear();
            }

            private void Clear()
            {
                _isRow = false;
                _value = -1;
                _cellsWithSameValue = null;
                _isValid = false;
            }

            public CellsWithSameValueInCellset(bool isRow, int value, List<CellsWithSameValue> cellsWithSameValue)
            {
                Set(isRow, value, cellsWithSameValue);
            }

            private void Set(bool isRow, int value, List<CellsWithSameValue> cellsWithSameValue)
            {
                _isRow = isRow;
                _value = value;
                _cellsWithSameValue = cellsWithSameValue;
                _isValid = true;
            }

            public bool IsRow
            {
                get
                {
                    return _isRow;
                }
            }

            public int Value
            {
                get
                {
                    return _value;
                }
            }

            public bool IsValid
            {
                get
                {
                    return _isValid;
                }
            }

            public List<CellsWithSameValue> CellsWithSameValue
            {
                get
                {
                    return _cellsWithSameValue;
                }
            }

        };

        public class CellsWithSameValue
        {
            private Cell _firstCell;
            private Cell _secondCell;
            private int _value;
            private bool _isValid;
            private bool [] _lockedOn = new bool[9];     // list of shared values between two cells
  


            public CellsWithSameValue()
            {
                Clear();
            }

            private void Clear()
            {
                _firstCell = null;
                _secondCell = null;
                _value = -1;
                _isValid = false;
                for (int ii = 0; ii < 9; ii++)
                {
                    _lockedOn[ii] = false;
                }
            }

            public CellsWithSameValue(Cell firstCell, Cell secondCell, int value)
            {
                Set(firstCell, secondCell, value);
            }

            private void Set(Cell firstCell, Cell secondCell, int value)
            {
                _firstCell = firstCell;
                _secondCell = secondCell;
                _value = value;
                _isValid = true;

                for (int ii = 0; ii < 9; ii++)
                {
                    _lockedOn[ii] = false;
                    for (int jj = ii + 1; jj < 9; jj++)
                    {
                        // is value ii shared between the two cells
                        // true if Maybe[ii] and Maybe[jj] are both true;
                        if (firstCell.Maybe[ii] && secondCell.Maybe[jj])
                        {
                            _lockedOn[ii] = true;
                        }
                    }
                }

            }

            public Cell FirstCell
            {
                get
                {
                    return _firstCell;
                }
            }

            public Cell SecondCell
            {
                get
                {
                    return _secondCell;
                }
            }

            public int Value
            {
                get
                {
                    return _value;
                }
            }

            public bool IsValid
            {
                get
                {
                    return _isValid;
                }
            }
        };
       
        // idenify row/col flag, index of row/col for Dictionary
        public class ListIdentifier
        {
            public enum ListIdentifierType
            {
                Unknown,
                Row,
                Column,
                Box
            };

            private ListIdentifierType _type;
            private int _index;

            public ListIdentifier()
            {
                clear();
            }

            private void clear()
            {
                _type = ListIdentifierType.Unknown;
                _index = -1;
            }

            public ListIdentifier(ListIdentifierType type, int index)
            {
                set(type, index);
            }

            private void set(ListIdentifierType type, int index)
            {
                _type = type;
                _index = index;
            }

            public override int GetHashCode()
            {
                int offset = -1;
                switch (_type)
                {
                    case ListIdentifierType.Row:
                        offset = 0;
                        break;
                    case ListIdentifierType.Column:
                        offset = 9;
                        break;
                    case ListIdentifierType.Box:
                        offset = 18;
                        break;
                    case ListIdentifierType.Unknown:
                        break;
                };

                if (offset != -1)
                {
                    return offset + _index;
                }

                return offset;

            }

            public bool IsRow
            {
                get
                {
                    return (_type == ListIdentifierType.Row);
                }
            }

            public bool IsColumn
            {
                get
                {
                    return (_type == ListIdentifierType.Column);
                }
            }

            public bool IsBox
            {
                get
                {
                    return (_type == ListIdentifierType.Box);
                }
            }

            public int Index
            {
                get
                {
                    return _index;
                }
            }
        };

        /// <summary>
        /// Determine if two cells in a cell set have the same value
        /// </summary>
        /// <param name="cellSet"></param>
        /// <returns>true if invalid</returns>
        private bool isCellsWithSameValue(int[] cellSet, List<CellsWithSameValue> sameValueList, bool allowBox)
        {
             
#if DEBUG_MESSAGES
            StringBuilder sb = new StringBuilder();
            sb.Append("Cells: ");
            for (int ii = 0; ii < 9; ii++)
            {
                sb.Append(String.Format("{0,2} ", Cell.CellToRowColumn(cellSet[ii])));
            }

            sb.Append(" : ");

            for (int ii = 0; ii < 9; ii++)
            {
                if (_cells[cellSet[ii]].hasValue)
                {
                    int value = _cells[cellSet[ii]].Value;
                    sb.Append(String.Format("{0} ", value));
                }
                else
                {
                    sb.Append(". ");
                }
            }
            string tell = sb.ToString();
            Debug.WriteLine(tell);
#endif
            bool success = findCellsWithSameValueCellset(cellSet,  sameValueList, allowBox);
#if DEBUG_XWING
            foreach (CellsWithSameValue pairWithSameValue in sameValueList)
            {
                string tell1 = string.Format(" {0},{1} have same value {2}",
                    pairWithSameValue.FirstCell.RowAndCol, pairWithSameValue.SecondCell.RowAndCol, pairWithSameValue.Value + 1);
                Debug.WriteLine(tell1);
                displayMessage(tell1);
            }
#endif
               
            return success;
        }

        public bool findCellsWithSameValueCellset(int[] cellset, List<CellsWithSameValue> sameValueList, bool allowBox)
        {
            
            // Is there a pair of cells not in the same box which contain the a pair of values
            // in this cellset

            for (int idx = 0; idx < 9; idx++)
            {
                Cell firstCell = _cells[cellset[idx]];
                // find a pair of values in the current cell of interest
                int valuesInFirstCell = firstCell.ValueCount;

                // is there more than 1 value in this cell
                if (valuesInFirstCell != 1)
                {
                    // yes
                    // find the first value in the cell
                    for (int value = 0; value < 9; value++)
                    {
                        if (firstCell.Maybe[value])
                        {
                            Cell secondCell = new Cell(-1);

                            // now look for that same value in the cells in this set
                            // not in the same box

                            for (int jdx = idx + 1; jdx < 9; jdx++)
                            {
                                secondCell = _cells[cellset[jdx]];

                                // are they in the same box
                                if ((firstCell.Box != secondCell.Box) || (allowBox))
                                {
                                    // different boxes
                                    if (secondCell.Maybe[value])
                                    {
                                        // a cell not in the same box which has the same value
                                        sameValueList.Add(
                                            new CellsWithSameValue(
                                                firstCell,
                                                secondCell,
                                                value));
                                    }
                                }
                            }
                        }
                    }
                }
            }
            return true;
        }

        // can two cells see each other
        //public bool canSee(int index0, int index1)
        //{
        //    int row0 = index0 / 9;
        //    int col0 = index0 % 9;
        //    int box0 = ((int)(row0 / 3)) * 3 + ((int)col0 / 3);
        //    int row1 = index1 / 9;
        //    int col1 = index1 % 9;
        //    int box1 = ((int)(row1 / 3)) * 3 + ((int)col1 / 3);
        //    return (row0 == row1) || (col0 == col1) || (box0 == box1); 
        //}

        public bool ProcessSwordfish()
        {
            displayMessage(String.Format("ProcessSwordfish invoked on {0} {1}", Thread.CurrentThread.ManagedThreadId, Thread.CurrentThread.Name));
            return true;
        }

    }
}
