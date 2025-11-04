#define CHAIN_BACKWARDS
//#define CHAIN_BACKWARDS_PROCESS
//#define SINGLE_LINK_CHAINS

using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

//  tbd - need to propagate when chaining backwards

namespace Hello.Presentation
{
    public partial class Actions
    {
        // entries in this dictionary
        // key is the EndPair representing the first and last cell in a chain
        // value is the list of target cells which have this this EndPairn
       
        public class TargetCell
        {
            private int _cell1Index;
            private int _cell2Index;
            private int _commonIndex;
            private int _commonValue;
            private bool _valid;
            private int _targetCellsIndex;
            
            public TargetCell()
            {
                _cell1Index = -1;
                _cell2Index = -1;
                _commonIndex = -1;
                _commonValue = -1;
                _valid = false;
                _targetCellsIndex = -1;
            }
            
            public TargetCell(int cell1Index, int cell2Index, int commonIndex, int commonValue)
            {
                _cell1Index = cell1Index;
                _cell2Index = cell2Index;
                _commonIndex = commonIndex;
                _commonValue = commonValue;
                 _valid = false;
                _targetCellsIndex = -1;
            }

            public bool Valid
            {
                get
                {
                    return  _valid;
                }
                set
                {
                    _valid = value;
                }
            }

            public int TargetCellsIndex
            {
                get
                {
                    return  _targetCellsIndex;
                }
                set
                {
                    _targetCellsIndex = value;
                }
            }

            public int Cell1Index
            {
                get
                {
                    return  _cell1Index;
                }
                set
                {
                    _cell1Index = value;
                }
            }

            public int Cell2Index
            {
                get
                {
                    return  _cell2Index;
                }
                set
                {
                    _cell2Index = value;
                }
            }
            public int CommonIndex
            {
                get
                {
                    return  _commonIndex;
                }
                set
                {
                    _commonIndex = value;
                }
            }
            public int CommonValue
            {
                get
                {
                    return  _commonValue;
                }
                set
                {
                    _commonValue = value;
                }
            }
        }
        public static bool bDoTellTC = false;
        private int xychainCount;

        private List<TargetCell>IdentifyTargetCells(
            int depth, 
            List<CellLink> bilevelStrongLinks,
            ref bool bModifiedBilevelCells)
        {
            string stringDepth = EncodeDepth(depth);

            List<TargetCell> targetCells = new List<TargetCell>();

            // find bilevel cells

            List<int> bilevelCellsIndices = new List<int>();
            for (int ii = 0; ii < 81; ii++)
            {
                if (_cells[ii].ValueCount == 2)
                {
                    bilevelCellsIndices.Add(_cells[ii].Location);
                }
            }

            // for each pair of bilevel cells, determine whether they can be seen by a common
            // cell which is not single level

            
            // note: both cells could have the same values
            int commonValue1 = -1;
            int commonValue2 = -1;

            for (int ii = 0; ii < bilevelCellsIndices.Count - 1; ii++)
            {
                for (int jj = ii + 1; jj < bilevelCellsIndices.Count; jj++)
                {
                    // do bilevel cells have a value in common
                    int cell1value1 = -1;
                    int cell1value2 = -1;
                    int cell2value1 = -1;
                    int cell2value2 = -1;

                    bool bCell1HasTwoValues = ObtainBilevelValues(
                        _cells[bilevelCellsIndices[ii]], ref cell1value1, ref cell1value2);
                    bool bCell2HasTwoValues = ObtainBilevelValues(
                        _cells[bilevelCellsIndices[jj]], ref cell2value1, ref cell2value2);

                    
                    // test if cells have the first value in comm
                    commonValue1 = ((cell1value1 == cell2value1) || (cell1value1 == cell2value2)) ? 
                            cell1value1 : -1;
                    if (commonValue1 != -1)
                    {
                        // they do - do they also have the second value in common
                        commonValue2 = ((cell1value2 == cell2value1) || (cell1value2 == cell2value2)) ?
                            cell1value2 : -1;
                    }
                    else
                    {
                        // they do not - do they have the second value in common
                        commonValue1 = ((cell1value2 == cell2value1) || (cell1value2 == cell2value2)) ?
                            cell1value2 : -1;
                    }

                    // do the cells have 1 or 2 values in common?
                    if ((commonValue1 != -1) || (commonValue2 != -1))
                    {
                        // yes they do

                        for (int kk = 0; kk < 2; kk++)
                        {
                            int commonValueToTest = (kk ==0) ? commonValue1 : commonValue2;
                            if (commonValueToTest != -1)
                            {
                                // if cell1 is ax and cell2 is by where a,b is A-I, xy is 1 - 9
                                // then do cells ay or bx multilevel and share a common value

                                int cell1Row = _cells[bilevelCellsIndices[ii]].Row;
                                int cell1Column = _cells[bilevelCellsIndices[ii]].Column;
                                int cell2Row = _cells[bilevelCellsIndices[jj]].Row;
                                int cell2Column = _cells[bilevelCellsIndices[jj]].Column;

                                if (cell1Row == cell2Row)
                                {

                                    // row are the same
                                    // all cells which see both candidate are in the same row
                                    for (int col = 0; col < 9; col++)
                                    {
                                        // exclude cell1 and cell2
                                        if ((col != cell1Column) && (col != cell2Column))
                                        {
                                            int index = 9 * cell1Row + col;
                                            // is this a multilevel cell
                                            if (_cells[index].ValueCount > 1)
                                            {
                                                // yes
                                                // does it see the common value
                                                if (_cells[index].Maybe[commonValueToTest])
                                                {
                                                    // yes
                                                    TargetCell targetCell = new TargetCell(
                                                        bilevelCellsIndices[ii],
                                                        bilevelCellsIndices[jj],
                                                        index,
                                                        commonValueToTest
                                                        );
                                                    targetCells.Add(targetCell);
                                                    targetCell.TargetCellsIndex = targetCells.Count - 1;
                                                }
                                            }
                                        }
                                    }
                                }
                                else if (cell1Column == cell2Column)
                                {
                                    // columns} are the same
                                    // all cells which see both candidate are in the same column

                                    for (int row = 0; row < 9; row++)
                                    {
                                        // exclude cell1 and cell2
                                        if ((row != cell1Row) && (row != cell2Row))
                                        {
                                            int index = 9 * row + cell1Column;
                                            // is this a multilevel cell
                                            if (_cells[index].ValueCount > 1)
                                            {
                                                // yes
                                                // does it see the common value
                                                if (_cells[index].Maybe[commonValueToTest])
                                                {                                   
                                                    // yes
                                                    TargetCell targetCell = new TargetCell(
                                                        bilevelCellsIndices[ii],
                                                        bilevelCellsIndices[jj],
                                                        index,
                                                        commonValueToTest
                                                        );
                                                    targetCells.Add(targetCell);
                                                    targetCell.TargetCellsIndex = targetCells.Count - 1;
                                                }
                                            }
                                        }
                                    }
                                }
                                else
                                {
                                    // row and column are different
                            
                                    int possibleCell1Index = 9 * cell1Row + cell2Column;

                                    if ((possibleCell1Index != bilevelCellsIndices[ii]) && (possibleCell1Index != bilevelCellsIndices[jj]))
                                    {
                                        // is possible Cell multilevel
                                        if (_cells[possibleCell1Index].ValueCount > 1)
                                        {
                                            for (int vv= 0; vv < 9; vv++)
                                            {
                                                if (_cells[possibleCell1Index].Maybe[vv])
                                                {   
                                                    if (vv == commonValueToTest)
                                                    {
                                                        TargetCell targetCell = new TargetCell(
                                                            bilevelCellsIndices[ii],
                                                            bilevelCellsIndices[jj],
                                                            possibleCell1Index,
                                                            commonValueToTest
                                                            );
                                                        targetCells.Add(targetCell);
                                                        targetCell.TargetCellsIndex = targetCells.Count - 1;
                                                    }
                                                }
                                            }
                                        }
                                    }

                                    int possibleCell2Index = 9 * cell2Row + cell1Column;

                                    if ((possibleCell2Index != bilevelCellsIndices[ii]) && (possibleCell2Index != bilevelCellsIndices[jj]))
                                    {
                                        // is possibleCell1 multilevel
                                        if (_cells[possibleCell2Index].ValueCount > 1)
                                        {
                                            for (int vv= 0; vv < 9; vv++)
                                            {
                                                if (_cells[possibleCell2Index].Maybe[vv])
                                                {   
                                                    if (vv == commonValueToTest)
                                                    {
                                                        TargetCell targetCell = new TargetCell(
                                                            bilevelCellsIndices[ii],
                                                            bilevelCellsIndices[jj],
                                                            possibleCell2Index,
                                                            commonValueToTest
                                                            );
                                                        targetCells.Add(targetCell);
                                                        targetCell.TargetCellsIndex = targetCells.Count - 1;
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
            
            xychainCount = 0;
            int previousxyChainCount = 0;

            Dictionary<int, Chain> reverseChains = new Dictionary<int, Chain>();


            string why = "";
            Actions.JWriteLine(string.Format("{0}{1} TargetCells", stringDepth, targetCells.Count));
            List<TargetCell> sortedList = targetCells.OrderBy(o => o.Cell1Index).ToList();

            if (bDoTellTC)
            {
                List<TargetCell> sortedListCommon = targetCells.OrderBy(o => o.CommonIndex).ToList();

                for (int ii = 0; ii < sortedListCommon.Count; ii++)
                {
                    Actions.JWriteLine(string.Format("{0}sortedListCommon[{1}] {2}", 
                        stringDepth, 
                        string.Format("{0}", ii).PadLeft(2),
                        EncodeTargetCell(0, ii, sortedListCommon)));
                }
            }
        

            for (int ii = 0; (ii < sortedList.Count) && (!bModifiedBilevelCells); ii++)
            {
#if !CHAIN_BACKWARDS
                Debug.WriteLine(string.Format("{0}>>>> {1}",
                    stringDepth, EncodeTargetCell(0, ii, sortedList)));
#endif                    
#if CHAIN_BACKWARDS
                int reverseChainIndex = EncodeReverseChainIndex(sortedList[ii]);

                bool bReverseChainIndexFound = reverseChains.ContainsKey(reverseChainIndex);

                if (reverseChains.ContainsKey(reverseChainIndex))
                {
                    if (bDoTellTC)
                    {
                        Debug.WriteLine(string.Format("{0}sortedList[{1}] Single <unknown> Cached {2} {3} {4}", 
                            stringDepth, 
                            string.Format("{0}", ii).PadLeft(2),
                            string.Format("{0}", bReverseChainIndexFound).PadLeft(5),
                            string.Format("{0}", reverseChainIndex).PadLeft(10),
                            EncodeTargetCell(0, ii, sortedList)));
                    }
                    continue;
                }

#if SINGLE_LINK_CHAINS
                bool bSingleLinkChain = SingleLinkChain(sortedList[ii]);

                if (bDoTellTC)
                {
                    Debug.WriteLine(string.Format("{0}sortedList[{1}] Single {2} Cached {3} {4} {5}", 
                        stringDepth, 
                        string.Format("{0}", ii).PadLeft(2),
                        string.Format("{0}", bSingleLinkChain).PadLeft(9),
                        string.Format("{0}", bReverseChainIndexFound).PadLeft(5),
                        string.Format("{0}", reverseChainIndex).PadLeft(10),
                        EncodeTargetCell(0, ii, sortedList)));
                }
                
                if (bSingleLinkChain)
                {
                    sortedList[ii].Valid = true;
                    // we want to find the link with the common value

                    if (bDoTellTC)
                    {
                        Debug.WriteLine(string.Format("{0}Search for FirstCell {1} SecondCell {2} Value {3}",
                            stringDepth,
                            _cells[sortedList[ii].Cell1Index].RowAndCol,
                            _cells[sortedList[ii].Cell2Index].RowAndCol,
                            sortedList[ii].CommonValue));
                    }

                    bool bFoundLink = false;
                    int singleChainLinkIndex = -1;
                    for (int mm = 0; (mm < bilevelStrongLinks.Count) && (!bFoundLink); mm++)
                    {
                        
                        bFoundLink =
                            (bilevelStrongLinks[mm].FirstCell.Location == sortedList[ii].Cell1Index) &&
                            (bilevelStrongLinks[mm].SecondCell.Location == sortedList[ii].Cell2Index) &&
                            (bilevelStrongLinks[mm].Value == sortedList[ii].CommonValue);
                        if (bFoundLink)
                        {
                            Chain tempChain = new Chain(sortedList[ii].CommonValue);
                            tempChain.LinkIndices.Add(mm);
                            reverseChains.Add(reverseChainIndex, tempChain);
                            string hashKey = tempChain.CreateHashKey(bilevelStrongLinks);
                            if (bDoTellTC)
                            {
                                Debug.WriteLine(string.Format("{0}A Add reverseChains {1} LinkIndices {2} {3}",
                                    stringDepth, reverseChainIndex, tempChain.LinkIndices.Count, hashKey));
                            }
                            singleChainLinkIndex = mm;
                        }
                    }

                    if (!bFoundLink)
                    {
                        if (bDoTellTC)
                        {  
                            for (int mm = 0; mm < bilevelStrongLinks.Count; mm++)
                            {
                                Debug.WriteLine(string.Format("{0}bilevelStrongLink[{1}] {2}",
                                    stringDepth,
                                    string.Format("{0}", mm).PadLeft(2),
                                    EncodeBilevelCellLink(bilevelStrongLinks[mm])));
                            }
                        }
                    }

                    // does the single link chain modify the list of bilevel cells
                    // look at the common index for the target

#if CHAIN_BACKWARDS_PROCESS
                    Cell commonCell = _cells[sortedList[ii].CommonIndex];
                    int initialValueCount = commonCell.ValueCount;
                    commonCell.Maybe[sortedList[ii].CommonValue] = false;
                    int currentValueCount = commonCell.ValueCount;

                    bModifiedBilevelCells = 
                        ((initialValueCount  != 2) &&(currentValueCount == 2)) ||
                        ((initialValueCount  == 2) && (currentValueCount != 2));

                    if (bModifiedBilevelCells)
                    {
                        Debug.WriteLine(string.Format("{0}Single Link Modified {1} Values from {2} to {3} {4}",
                            stringDepth,
                            EncodeBilevelCell(commonCell),
                            initialValueCount,
                            currentValueCount,
                            EncodeBilevelCellLink(bilevelStrongLinks[singleChainLinkIndex])));
                    }
#endif                        

                    continue;
                }
#endif                    

                    
                List<int> previousLinks =  FindPreviousLinks(1,
                    sortedList[ii].Cell2Index,
                    sortedList[ii].CommonValue,
                    bilevelStrongLinks); 

#if USE_DOTELLCB
                if (bDoTellCB)
                {
                    for (int pv = 0; pv < previousLinks.Count; pv++)
                    {
                        Debug.WriteLine(string.Format(
                            "{0}PreviousLink[{1}] {2} {3}",
                            stringDepth,
                            string.Format("{0}", pv).PadLeft(2),
                            previousLinks[pv],
                            EncodeBilevelCellLink(bilevelStrongLinks[previousLinks[pv]])));  
                    }
                }
#endif
                int cell2Value1 = -1;
                int cell2Value2 = -1;
                bool bCell2HasTwoValues = ObtainBilevelValues(
                    _cells[sortedList[ii].Cell2Index],
                    ref cell2Value1,
                    ref cell2Value2);

                int otherValue = (sortedList[ii].CommonValue == cell2Value2) ? cell2Value1 : cell2Value2;

                if (otherValue != -1)
                {
                    List<int> previousLinks2 =  FindPreviousLinks(1,
                        sortedList[ii].Cell2Index,
                        otherValue,
                        bilevelStrongLinks); 

#if USE_DOTELLCB
                    if (bDoTellCB)
                    {
                        for (int pv2 = 0; pv2 < previousLinks2.Count; pv2++)
                        {
                            Debug.WriteLine(string.Format(
                                "{0}PreviousLink2[{1}] {2} {3}",
                                stringDepth,
                                string.Format("{0}", pv2).PadLeft(2),
                                previousLinks2[pv2],
                                EncodeBilevelCellLink(bilevelStrongLinks[previousLinks2[pv2]])));
                        }
                    }
#endif
                    for (int pv3 = 0; pv3 < previousLinks2.Count; pv3++)
                    {
                        previousLinks.Add(previousLinks2[pv3]);
                    } 

#if USE_DOTELLCB
                    if (bDoTellCB)
                    {
                        for (int pv = 0; pv < previousLinks.Count; pv++)
                        {
                            Debug.WriteLine(string.Format(
                                "{0}PreviousLink[{1}] {2} {3}",
                                stringDepth,
                                string.Format("{0}", pv).PadLeft(2),
                                previousLinks[pv],
                                EncodeBilevelCellLink(bilevelStrongLinks[previousLinks[pv]])));  
                        }
                    }
#endif
                }

                
                bool bXYChainSeen = false;
                for (int jj = 0; (jj < previousLinks.Count) && (!bXYChainSeen); jj++)
                {
                    Chain testChain = new Chain(sortedList[ii].CommonValue); 
                    testChain.LinkIndices.Add(previousLinks[jj]);
                    int targetCellIndex = sortedList[ii].Cell1Index;
                    Cell targetCell = _cells[targetCellIndex];

                    
                    int value1 = -1;
                    int value2 = -1;
                    bool bFirstHasTwoValues = ObtainBilevelValues(targetCell, ref value1, ref value2);
                    int targetCellValue = (sortedList[ii].CommonValue == value1) ? value2 : value1;

                    Chain reverseChain = new Chain(sortedList[ii].CommonValue);

    
                    string chainDescription = "";
                    bXYChainSeen = ChainBackwards(
                        depth + 1, 
                        testChain, 
                        bilevelStrongLinks,
                        sortedList[ii].Cell1Index, 
                        targetCellValue, 
                        sortedList,
                        sortedList[ii].TargetCellsIndex,
                        ref chainDescription,
                        ref reverseChain);

                    if (bXYChainSeen)
                    {
                        if (reverseChain.LinkIndices.Count != 0)
                        {
                            reverseChains.Add(reverseChainIndex, reverseChain);
                            if (bDoTellTC)
                            {
                                string hashKey = reverseChain.CreateHashKey(bilevelStrongLinks);
                                Debug.WriteLine(string.Format("{0}B Add reverseChains {1} LinkIndices {2} {3}",
                                    stringDepth, reverseChainIndex, reverseChain.LinkIndices.Count, hashKey));
                            }
                        }

                        // does the test chain modified the list of bilevel cells
                        // look at the common index for the target

#if CHAIN_BACKWARDS_PROCESS
                        Cell commonCell = _cells[sortedList[ii].CommonIndex];
                        int initialValueCount = commonCell.ValueCount;
                        commonCell.Maybe[sortedList[ii].CommonValue] = false;
                        int currentValueCount = commonCell.ValueCount;

                        if (bDoTellTC)
                        {
                            Debug.WriteLine(string.Format("{0}Cell {1} eliminated {2}",
                                stringDepth, 
                                EncodeBilevelCell(commonCell),
                                sortedList[ii].CommonValue));
                        }

                        bModifiedBilevelCells = 
                            ((initialValueCount  != 2) &&(currentValueCount == 2)) ||
                            ((initialValueCount  == 2) && (currentValueCount != 2));

                        if (bModifiedBilevelCells)
                        {
                            Debug.WriteLine(string.Format("{0}Chain Modified {1} Values from {2} to {3}",
                                stringDepth,
                                EncodeBilevelCell(commonCell),
                                initialValueCount,
                                currentValueCount));
                            DisplayBilevelChain(depth, reverseChain, bilevelStrongLinks);
                            
                        }
#endif                            
                    }
                }

                if (previousxyChainCount != xychainCount)
                {
                    int deltaCount = xychainCount - previousxyChainCount;
                    previousxyChainCount = xychainCount;
#if USE_DOTELLCB                    
                    if (bDoTellCB)
                    {
                        Debug.WriteLine(string.Format("{0}xychainCount {1} {2}",
                            EncodeTargetCell(depth, ii, sortedList),
                            string.Format("{0}", deltaCount).PadLeft(5),
                            string.Format("{0}", xychainCount).PadLeft(5)));
                    }
#endif                    
                }
#endif                        
            }


#if USE_DOTELLTC
            if (bDoTellTC)
            {
                Debug.WriteLine(string.Format("{0}{1} ReverseChains", stringDepth, reverseChains.Count));
                int rp = 0;
                foreach (int rck in reverseChains.Keys)
                {
                    TargetCell data = DecodeReverseChainIndex(rck);
                    string hashKey = reverseChains[rck].CreateHashKey(bilevelStrongLinks);
                    Debug.WriteLine(string.Format("{0}reverseChain[{1}] Cell1Index {2} {3} Cell2Index {4} {5} CommonIndex {6} {7} CommonValue {8} {9}",
                        stringDepth,
                        string.Format("{0}", rp++).PadLeft(2),
                        data.Cell1Index,
                        _cells[data.Cell1Index].RowAndCol,
                        data.Cell2Index,
                        _cells[data.Cell2Index].RowAndCol,
                        data.CommonIndex,
                        _cells[data.CommonIndex].RowAndCol,
                        data.CommonValue,
                        hashKey));
                }
            }
#endif            

            return targetCells;
        }

        private int EncodeReverseChainIndex(TargetCell targetCell)
        {
            int ret =
                10 * (256 * 256 * targetCell.CommonIndex + 256 * targetCell.Cell1Index + targetCell.Cell2Index) + targetCell.CommonValue;
            return ret;
        }

        private TargetCell DecodeReverseChainIndex(int reverseChainIndex)
        {
            int commonValue = reverseChainIndex % 10;
            int indices = reverseChainIndex / 10;
            int cell2Index = indices % 256;
            indices /= 256;
            int cell1Index = indices % 256;
            int commonIndex = indices / 256;
            TargetCell ret = new TargetCell(cell1Index, cell2Index, commonIndex, commonValue);

            int test =
                10 * (256 * 256 * commonIndex + 256 * cell1Index + cell2Index) + commonValue;

            if (test != reverseChainIndex)
            {
            }
       
            return ret;
        } 
        public bool IsSameTargetCell(TargetCell cell1, TargetCell cell2)
        {
            bool ret =
                (cell1.Cell1Index == cell2.Cell1Index) &&
                (cell1.Cell2Index == cell2.Cell2Index) &&
                (cell1.CommonIndex == cell2.CommonIndex) &&
                (cell1.CommonValue == cell2.CommonValue);
            return ret;
        }
 
        private void DisplayTargetCell(int depth, int ii, List<TargetCell> targetCells)
        {
            Debug.WriteLine(EncodeTargetCell(depth, ii, targetCells));
        }

        private string EncodeTargetCell(int depth, int ii, List<TargetCell> targetCells) 
        {         
            string stringDepth = EncodeDepth(depth);
            string ret =  string.Format("{0}TargetCells[{1}] Cell {2} Value {3} sees {4} {5} index {6} Valid {7}",
                stringDepth,
                string.Format("{0}", targetCells[ii].TargetCellsIndex).PadLeft(2),
                string.Format("{0}", EncodeBilevelCell(_cells[targetCells[ii].CommonIndex]).PadRight(12)),
                targetCells[ii].CommonValue,
                string.Format("{0}", EncodeBilevelCell(_cells[targetCells[ii].Cell1Index]).PadRight(12)),
                string.Format("{0}", EncodeBilevelCell(_cells[targetCells[ii].Cell2Index]).PadRight(12)),
                targetCells[ii].TargetCellsIndex,
                targetCells[ii].Valid);
            return ret;                
        }

        // special case
        // all 3 cells are in the same row or column or box
        // all 3 cells have a common value
        private bool SingleLinkChain(TargetCell targetCell)
        {
            
            Cell cell1 = _cells[targetCell.Cell1Index];
            Cell cell2 = _cells[targetCell.Cell2Index];

            Cell commonCell = _cells[targetCell.CommonIndex];
            bool bHaveCommonValue =
                cell1.Maybe[targetCell.CommonValue] && 
                cell2.Maybe[targetCell.CommonValue] &&
                commonCell.Maybe[targetCell.CommonValue];
            if (bHaveCommonValue)
            {
                bool bSameRowColumnBox = (cell1.Row == cell2.Row) && (cell1.Row == commonCell.Row);
                if (bSameRowColumnBox)
                {
                    return true;
                }
                bSameRowColumnBox = (cell1.Column == cell2.Column) && (cell1.Column == commonCell.Column);
                
                if (bSameRowColumnBox)
                {
                    return true;
                }
                return (cell1.Box == cell2.Box) && (cell1.Box == commonCell.Box);
            }
            return false;
        }
    }
}
 