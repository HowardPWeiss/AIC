using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;


namespace Hello.Presentation
{
    // Concept
    //
    // -------------------
    // |  |  |  |  |  |  |
    // -------------------
    // |  |WX|Z |XZ|YZ|  |
    // |  |YZ|  |  |  |  |
    // -------------------
    // |WZ|  |  |  |  |  |
    // -------------------
    //
    // WXYZ-Wings can be considered as a group of 4 ints and 4 digits, 
    // that has exactly one non-restricted common digit. We use that digit 
    // (Z) to eliminate since at least one of Z will be the solution.
    //
    //
    //
    // Restrcited Digit
    //
    // -------------------
    // |  |  |  |  |  |  |
    // -------------------
    // |  |WX|Z |XZ|YZ|  |
    // |  |YZ|  |  |  |  |
    // -------------------
    // |WZ|  |  |  |  |  |
    // -------------------
    //
    // A restricted digit is one where all the instances of the digit
    // N in the pattern can see each other
    //
    // in the above, both W v can see each other (same box)
    //             , all X and Y can see each other since they share the same row
    //             , Z is non-restricted because the ZX in C1 cannot see the Z in B4 and B5
    //               (different row in different box)
    //
    //
    // -------------------------
    // |   |12 |12 |   |   | 2 |
    // |   | 56| 5 | 5 |   | 5 |
    // |   |  9|  9|  9|   |  9|
    // -------------------------
    // |   |   |   |   |   |   |
    // -------------------------
    // |1  |   |   |   |   |   |
    // |   |   |   |   |   |   |
    // |  9|   |   |   |   |   |
    // -------------------------
    //
    // 1, 2 5 are restricted
    // 9 is not restricted
    // 9 in int 2 in row 1 can see all other 9 (hence is restricted) => Eliminate that 9
    //
    // Find the restricted digit
    // Eliminate all instances of the restricted digit which can see all the cells in
    // WXYZwing
    //
    // in this case, 9 is unrestricted
    // the 9 in cell not in the WXYZ wing and can see all the 9 in the WXYZ wing
    public partial class Actions
    { 
        public static bool bDoTellWXYZWing = false;


        // Concept
        //
        // -------------------
        // |  |  |  |  |  |  |
        // -------------------
        // |  |WX|Z |XZ|YZ|  |
        // |  |YZ|  |  |  |  |
        // -------------------
        // |WZ|  |  |  |  |  |
        // -------------------
        //
        // WXYZ-Wings can be considered as a group of 4 ints and 4 digits, 
        // that has exactly one non-restricted common digit. We use that digit 
        // (Z) to eliminate since at least one of Z will be the solution.
        //
        //
        //
        // Restrcited Digit
        //
        // -------------------
        // |  |  |  |  |  |  |
        // -------------------
        // |  |WX|Z |XZ|YZ|  |
        // |  |YZ|  |  |  |  |
        // -------------------
        // |WZ|  |  |  |  |  |
        // -------------------
        //
        // A restricted digit is one where all the instances of the digit
        // N in the pattern can see each other
        //
        // in the above, both W v can see each other (same box)
        //             , all X and Y can see each other since they share the same row
        //             , Z is non-restricted because the ZX in C1 cannot see the Z in B4 and B5
        //               (different row in different box)
        //
        //
        // -------------------------
        // |   |12 |12 |   |   | 2 |
        // |   | 56| 5 | 5 |   | 5 |
        // |   |  9|  9|  9|   |  9|
        // -------------------------
        // |   |   |   |   |   |   |
        // -------------------------
        // |1  |   |   |   |   |   |
        // |   |   |   |   |   |   |
        // |  9|   |   |   |   |   |
        // -------------------------
        //
        // 1, 2 5 are restricted
        // 9 is not restricted
        // 9 in int 2 in row 1 can see all other 9 (hence is restricted) => Eliminate that 9
        //
    
        // 2 cells can see each other if there in the same row, column or box

        private bool CanSeeEachOther(int index1, int index2)
        {
            TrackCall("CanSeeEachOther");
            return
                (_cells[index1].Row == _cells[index2].Row) ||
                (_cells[index1].Column == _cells[index2].Column) ||
                (_cells[index1].Box == _cells[index2].Box);
        }
    
                
        public bool ProcessWXYZWing()
        {
            displayMessage(String.Format("ProcessWXYZWing invoked on {0} {1}", Thread.CurrentThread.ManagedThreadId, Thread.CurrentThread.Name));
       
            // Eliminate all ints with either 1 value or more than 4 values
            
            List<int> has = new List<int>();
            for (int ii = 0; ii < 81 - 3; ii++)
            {
                int vc = _cells[ii].ValueCount;
                if ((vc > 1) && (vc <= 4))
                {
                    has.Add(ii);
                }
            }

            // we want 4 ints with 4 values
            if (has.Count < 4)
            {
                return false;
            } 
              
           
            for (int ii = 0; (ii < has.Count - 3); ii++)
            {
                for (int jj = ii + 1; (jj < has.Count - 2); jj++)
                {
                    for (int kk = jj + 1; (kk < has.Count - 1); kk++)
                    {
                        for (int ll = kk + 1; (ll < has.Count); ll++)
                        {
                            int valueCount = 0;
                            int value1 = -1;
                            int value2 = -1;
                            int value3 = -1;
                            int value4 = -1; ;
                            // how many values do the 4 cells contain
                            // stop counting if cells contain more than 4 values
                            for (int vv = 0; (vv < 9) && (valueCount < 5); vv++)
                            {
                                if (_cells[has[ii]].Maybe[vv])
                                {
                                    valueCount++;
                                    if (value1 == -1)
                                    {
                                        value1 = vv;
                                    }
                                    else if (value2 == -1)
                                    {
                                        value2 = vv;
                                    }
                                    else if (value3 == -1)
                                    {
                                        value3 = vv;
                                    }
                                    else if (value4 == -1)
                                    {
                                        value4= vv;
                                    }
                                }
                                else
                                {
                                    if (_cells[has[jj]].Maybe[vv])
                                    {
                                        valueCount++;
                                        if (value1 == -1)
                                        {
                                            value1 = vv;
                                        }
                                        else if (value2 == -1)
                                        {
                                            value2 = vv;
                                        }
                                        else if (value3 == -1)
                                        {
                                            value3 = vv;
                                        }
                                        else if (value4 == -1)
                                        {
                                            value4= vv;
                                        }
                                    }
                                    else
                                    {
                                        if (_cells[has[kk]].Maybe[vv])
                                        {
                                            valueCount++;
                                            if (value1 == -1)
                                            {
                                                value1 = vv;
                                            }
                                            else if (value2 == -1)
                                            {
                                                value2 = vv;
                                            }
                                            else if (value3 == -1)
                                            {
                                                value3 = vv;
                                            }
                                            else if (value4 == -1)
                                            {
                                                value4= vv;
                                            }
                                        }
                                        else
                                        {
                                            if (_cells[has[ll]].Maybe[vv])
                                            {
                                                valueCount++;
                                                if (value1 == -1)
                                                {
                                                    value1 = vv;
                                                }
                                                else if (value2 == -1)
                                                {
                                                    value2 = vv;
                                                }
                                                else if (value3 == -1)
                                                {
                                                    value3 = vv;
                                                }
                                                else if (value4 == -1)
                                                {
                                                    value4= vv;
                                                }
                                            }
                                        }
                                    }
                                }
                            }

                            if (valueCount == 4)
                            {    
                                bDoTellWXYZWing = false;
                                if (bDoTellWXYZWing)
                                {
                                    // (_cells[has[ii]].RowAndCol == "[D3]") &&
                                    // (_cells[has[jj]].RowAndCol == "[D4]") &&
                                    // (_cells[has[kk]].RowAndCol == "[D6]") &&
                                    // (_cells[has[ll]].RowAndCol == "[F1]");
                                     
                                    Debug.WriteLine(string.Format(
                                        "WXYZWing candidate Count {12} {0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11}",
                                        has[ii], _cells[has[ii]].RowAndCol,
                                        has[jj], _cells[has[jj]].RowAndCol,
                                        has[kk], _cells[has[kk]].RowAndCol,
                                        has[ll], _cells[has[ll]].RowAndCol,
                                        value1,
                                        value2,
                                        value3,
                                        value4,
                                        valueCount));
                                }

                                bool bEliminated = false;
                                EliminateUnrestictedCell(
                                    has[ii], has[jj], has[kk], has[ll], value1, value2, value3, value4);
                                if (bEliminated)
                                {
                                    return true;
                                }  
                            }
                        }
                    }
                }
            }
            return false;
        }


        private bool EliminateUnrestictedCell(
            int index1,
            int index2,
            int index3,
            int index4,
            int value1,
            int value2,
            int value3,
            int value4
        )
        {

            if (bDoTellWXYZWing)
            {
                Debug.WriteLine(string.Format(
                    "EliminateUnrestictedCell {0} {1} {2} {3} {4} {5} {6} {7} {8} {9} {10} {11}",
                    index1, _cells[index1].RowAndCol,
                    index2, _cells[index2].RowAndCol,
                    index3, _cells[index3].RowAndCol,
                    index4, _cells[index4].RowAndCol,
                    value1,
                    value2,
                    value3,
                    value4));
            }

            int restrictedValueCount = 0;
            bool bValue1Restricted = false;
            if (IsValueRestricted(value1, index1, index2, index3, index4))
            {
                restrictedValueCount++;
                bValue1Restricted = true;
            }
            bool bValue2Restricted = false;
            if (IsValueRestricted(value2, index1, index2, index3, index4))
            {
                restrictedValueCount++;
                bValue2Restricted = true;
            }
            bool bValue3Restricted = false;
            if (IsValueRestricted(value3, index1, index2, index3, index4))
            {
                restrictedValueCount++;
                bValue3Restricted = true;
            }
            bool bValue4Restricted = false;
            if (IsValueRestricted(value4, index1, index2, index3, index4))
            {
                restrictedValueCount++;
                bValue4Restricted = true;
            }

            if (restrictedValueCount != 3)
            {
                return false;
            }

            int valueToEliminate = -1;
            if (!bValue1Restricted)
            {
                valueToEliminate = value1;
            }
            if (!bValue2Restricted)
            {
                valueToEliminate = value2;
            }
            if (!bValue3Restricted)
            {
                valueToEliminate = value3;
            }
            if (!bValue4Restricted)
            {
                valueToEliminate = value4;
            }

            bool bEliminate = EliminateUnrestrictedValue(valueToEliminate, index1, index2, index3, index4);
            return bEliminate;
        }

        private bool IsValueRestricted(int value, int index1, int index2, int index3, int index4)
        {
            if (bDoTellWXYZWing)
            {
                Debug.WriteLine(string.Format("IsValueRestricted {0} {1} {2} {3} {4} {5} {6} {7} {8}",
                    value,
                    index1, _cells[index1].RowAndCol,
                    index2, _cells[index2].RowAndCol,
                    index3, _cells[index3].RowAndCol,
                    index4, _cells[index4].RowAndCol));
            }

            List<int> cellContainsValue = new List<int>();
            if (_cells[index1].Maybe[value])                    
            {
                cellContainsValue.Add(index1);
            };
            if (_cells[index2].Maybe[value])
            {
                cellContainsValue.Add(index2);
            };
            if (_cells[index3].Maybe[value])
            {
                cellContainsValue.Add(index3);
            };
            if (_cells[index4].Maybe[value])
            {
                cellContainsValue.Add(index4);
            };

            if (bDoTellWXYZWing)
            {
                Debug.Write(string.Format("{0} cells contain value {1}", cellContainsValue.Count,  value));
                for (int ii = 0 ; ii < cellContainsValue.Count; ii++)
                {
                    Debug.Write(String.Format(" {0} {1} ", cellContainsValue[ii], _cells[cellContainsValue[ii]].RowAndCol));
                }
                Debug.WriteLine("");
            }
            
            for (int ii = 0; ii < cellContainsValue.Count -1; ii++)
            {
                for (int jj = ii + 1; jj < cellContainsValue.Count; jj++)
                {
                    bool bRestricted = CanSeeEachOther(cellContainsValue[ii], cellContainsValue[jj]);
                    if (bDoTellWXYZWing)
                    {
                        Debug.WriteLine(string.Format("Can{0} see each other {1} {2} {3} {4}",
                            bRestricted ? "" : "not", 
                            cellContainsValue[ii], _cells[cellContainsValue[ii]].RowAndCol,
                            cellContainsValue[jj], _cells[cellContainsValue[jj]].RowAndCol));
                    }
                    if (!bRestricted)
                    {
                        if (bDoTellWXYZWing)
                        {
                            Debug.WriteLine("return false");
                        }
                        return false;
                    }
                }

            }
            if (bDoTellWXYZWing)
            {
                Debug.WriteLine("return true");
            }
            return true;
        }

        private bool EliminateUnrestrictedValue(
            int value, 
            int index1,
            int index2,
            int index3,
            int index4
        )
        {
            if (bDoTellWXYZWing)
            {
                Debug.WriteLine(string.Format("EliminateUnrestrictedValue {0} {1} {2} {3} {4} {5} {6} {7} {8}",
                    value, 
                    index1, _cells[index1].RowAndCol,
                    index2, _cells[index2].RowAndCol,
                    index3, _cells[index3].RowAndCol,
                    index4, _cells[index4].RowAndCol));
            }
                
            bool bEliminated = false;
            for (int ii = 0; ii < 81; ii++)
            { 
                // look for a cell not in the WXYZWing which contains the value
                if (_cells[ii].Maybe[value])
                {
                    if ((ii != index1) && (ii != index2) && (ii != index3) && (ii != index4))
                    {
                        // Does this cell see all the cells in the WXYZWing
                        if (CanSeeEachOther(ii, index1) &&
                            CanSeeEachOther(ii, index2) &&
                            CanSeeEachOther(ii, index3) &&
                            CanSeeEachOther(ii, index4)
                        )
                        {
                            // Yes - eliminate this value in this cell
                            Actions.JWriteLine(string.Format("WXYZWing - Eliminate {0} index1 {1} {2}",
                                value, ii, _cells[ii].RowAndCol));
                            _cells[ii].Maybe[value] = false;
                            bEliminated = true;    
                        }
                    }
                }
            }
            return bEliminated;
        }
    }
}
