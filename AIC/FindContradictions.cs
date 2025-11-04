using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
    
        private class Contradiction
        {
            private int _cellIndex;
            private int _value;
            private bool _bIsContradiction;
            public Contradiction()
            {
                _bIsContradiction = false;
            }
            public Contradiction(int cellIndex, int value)
            {
                _cellIndex = cellIndex;
                _value = value;
                _bIsContradiction = true;
            }
            public int CellIndex { get { return _cellIndex; } }
            public int Value { get { return _value;} }
            public bool bIsContradiction { get { return _bIsContradiction;}  set {_bIsContradiction = value;} }
            public override bool Equals(object obj)
            {
                bool ret = Equals(obj as Contradiction);
                return ret;
            }

            public bool Equals(Contradiction obj)
            {
                bool ret = obj != null;
                ret &= obj.CellIndex == this.CellIndex;
                ret &= obj.Value == this.Value;
                ret &= obj.bIsContradiction == this.bIsContradiction;
               
                return ret;
            }

            public static bool operator ==(Contradiction item1, Contradiction item2)
            {
                if (object.ReferenceEquals(item1, item2))
                {
                     return true;
                }
                if ((object)item1 == null || (object)item2 == null) 
                {
                     return false;
                }
                return item1.Equals(item2);
            }

            public static bool operator !=(Contradiction item1, Contradiction item2)
            {
               return !(item1 == item2);
            }

            public override int GetHashCode()
            {
                int hashCode = 81 * Value + CellIndex;
               return hashCode;
            }
        }
        

        private List<Contradiction> FindContradictions(
            List<List<int>> chainOfBilevelChains, 
            List<StrongWeakList> bilevelChains,
            List<CellLinkX> cellLinkXs)
        {
            JWriteLine("\n****** FindContradictions ******\n");
            List<Contradiction> ret = new List<Contradiction>();

            Dictionary<int, List<int>> routes = new Dictionary<int, List<int>>();
             
            for (int ii = 0; ii < chainOfBilevelChains.Count; ii++)
            {
                // find first cell in first bilevelchain
                StrongWeakList bilevelChain = new StrongWeakList(chainOfBilevelChains[ii]);
                int firstChainIndex = bilevelChain[0].Value;
                StrongWeakList firstBilevelChain = bilevelChains[firstChainIndex]; 
                int firstChainFirstCellLinkXIndex = firstBilevelChain[0].Value;
                int firstCellIndex = FirstCellFromCellLinkX(cellLinkXs[firstChainFirstCellLinkXIndex]).Location;
                int lastChainIndex = bilevelChain[bilevelChain.Count - 1].Value;
                StrongWeakList lastBilevelChain = bilevelChains[lastChainIndex]; 
                int lastChainLastCellLinkXIndex = lastBilevelChain[lastBilevelChain.Count - 1].Value;
                int lastCellIndex = CellFromCellLinkX(cellLinkXs[lastChainLastCellLinkXIndex]).Location;
                int endpairKey = 81 * firstCellIndex + lastCellIndex;

                if (!routes.ContainsKey(endpairKey))
                {
                    routes[endpairKey] = new List<int>();
                }
                routes[endpairKey].Add(ii);
            } 

            foreach (KeyValuePair<int, List<int>> entry in routes)
            {
                int firstCell = entry.Key/ 81;
                int lastCell = entry.Key % 81;
                if (entry.Value.Count > 1)
                {
                    JWriteLine(string.Format("{0} routes from  {1} {2} to {3} {4}",
                        entry.Value.Count, firstCell, _cells[firstCell].RowAndCol, lastCell, _cells[lastCell].RowAndCol));
               
                    for (int ii = 0; ii < entry.Value.Count; ii++)
                    {
                        List<int> chainOfChains = chainOfBilevelChains[entry.Value[ii]];
                        StringBuilder sb1 = new StringBuilder();
                        for (int jj = 0; jj < chainOfChains.Count; jj++)
                        {
                            if (jj != 0)
                            {
                                sb1.Append(" ");
                            }
                            int indexOfBilevelChain = chainOfChains[jj];
                            string encode = EncodeStrongWeakList(bilevelChains[indexOfBilevelChain], cellLinkXs);
                            sb1.Append(encode);
                        }
                        JWriteLine(string.Format("- [{0}] {1} {2}", ii , entry.Value[ii], sb1.ToString()));
                    }

                    // Look for contradictions
                    List<Contradiction> contradictions = FindContradiction(
                            chainOfBilevelChains,
                            entry.Value,
                            bilevelChains, 
                            cellLinkXs);
                    // Append contradictions to list of contradictions
                    // NB: if no contradictions, FindContradiction returns an ampty list
                    for (int jj = 0; jj < contradictions.Count; jj++)
                    {
                        ret.Add(contradictions[jj]);
                    }
                }
            }    
            return ret;
        }

        // observation/question
        // we have two bilevel chains
        // each starts at a cell c1 and ends at cell c2
        // consider the two chains which start with bilevel links in cell c1
        // call the two values for c1 v1 and v2
        // one of the chains which starts with a bilevel CellLinkX at cell c1 from v1 to v2
        // the other chains which starts with a bilevel CellLinkX at cell c1 from v2 to v1
        //
        // two examples
        //
        // 2 routes from  3 [A4] to 24 [C7]
        // - [0] 3-[A4]-6-[A7]-6-[C7]-6
        // - [1] 6-[A4]-3-[C4]-3-[C7]-3
        //
        // 2 routes from  30 [D4] to 78 [I7]
        // - [0] 5-[D4]-7-[I4]-7-[I7]-7
        // - [1] 7-[D4]-5-[H4]-5-[H7]-5-[H7]-5-[I7]-7
        //
        // in example 1, A4 is bilevel.  One bilevel chain starts with 3-[A4]-6
        //                             Other bilevel chain starts with 6-[A4]-3
        // both chains end at C7 but at C7 with different values
        //
        //
        // in example 2, D4 is bilevel.  One bilevel chain starts with 5-[D4]-7
        //                             Other bilevel chain starts with 7-[A4]-3
        // both chains end at I7 but at I7 BUT AT THE SAME VALUE
        // 
        // so, in example 2, regardless of which value we choose for D4, the
        // only possible value for I7 is 7
        //
        // Hence, we can infer that I7 cannot be other than 7
        //
        // I7 is bilevel with values 4 and 7
        // Hence, I7 cannot be 4
        //

        private class EndPoint
        {
            private int _chainIndex;
            private int _firstCell;
            private int _firstValue;
            private int _lastCell;
            private int _lastValue;

            public EndPoint(int chainIndex, int firstCell, int firstValue, int lastCell, int lastValue)
            {
                _chainIndex = chainIndex;
                _firstCell = firstCell;
                _lastCell = lastCell;
                _firstValue = firstValue;
                _lastValue = lastValue;
            }
            
            public int ChainIndex {  get { return _chainIndex;} }
            public int FirstCell {  get { return _firstCell;} }
            public int FirstValue {  get { return _firstValue;} }
            public int LastCell {  get { return _lastCell;} }
            public int LastValue {  get { return _lastValue;} }
            public int Hash
            {
                get
                {
                    int hash = (((((_chainIndex * 81) + _firstCell) * 10) + _firstValue) * 81 + _lastCell) * 10 + _lastValue;
                    return hash;
                }
            }
        }
        private List<Contradiction> FindContradiction(
            List<List<int>> chainOfBilevelChains,
            List<int> bilevelChainIndices, 
            List<StrongWeakList> bilevelChains,
            List<CellLinkX> cellLinkXs)
        {
            List<Contradiction> ret = new List<Contradiction>();
            JWriteLine(string.Format("  FindContradiction there are {0} chains in the chain set", bilevelChainIndices.Count));
            HashSet<int> endPoints = new HashSet<int>();


            // create a hashset of endpoints
            //
            // verify that each hashed chain starts with a bilevel cell
            // each element in the hash set is hash calculated from 
            // - first cell index
            // - first cell value
            // - last cell index
            // - last cell value
            //
            // cell indices 0-80
            // values 0-8
            //
            // function as follows ((((chain index * 81) + first cell) * 10 + first value) * 81 + second cell) * 10 + second value
            //  = chain index * 81  * 10 * 81 * 10 +  first cell * 10 * 81 * 10 +  first value + 81 * 10 + second cell * 10  + second value 


            int firstCellIndex = -1;
            int firstCellValue = -1;
            int lastCellIndex = -1;
            int lastCellValue = -1;

            int hashChainIndex = 0;

            for (int chainIndex = 0; chainIndex < bilevelChainIndices.Count; chainIndex++)
            {
                int chainOfChainsIndex = bilevelChainIndices[chainIndex];
                List<int> chainsToProcess = chainOfBilevelChains[chainOfChainsIndex];
                int firstBilevelChainIndex = chainsToProcess[0];
                int lastBilevelChainIndex = chainsToProcess[chainsToProcess.Count - 1];
                StrongWeakList firstBilevelChain = bilevelChains[firstBilevelChainIndex];
                StrongWeakList lastBilevelChain = bilevelChains[lastBilevelChainIndex];
            
                int firstChainFirstCellLinkXIndex = firstBilevelChain[0].Value;
                CellLinkX firstCellLinkX = cellLinkXs[firstChainFirstCellLinkXIndex];
                int lastChainLastCellLinkXIndex = lastBilevelChain[lastBilevelChain.Count - 1].Value;
                CellLinkX lastCellLinkX = cellLinkXs[lastChainLastCellLinkXIndex];


                if (firstCellLinkX.CellLinkClass == CellLinkClass.Bilevel)
                {   
                    firstCellIndex = FirstCellFromCellLinkX(firstCellLinkX).Location;
                    firstCellValue = FirstValueFromCellLinkX(firstCellLinkX);
                    lastCellIndex = CellFromCellLinkX(lastCellLinkX).Location;
                    lastCellValue = ValueFromCellLinkX(lastCellLinkX);

                    EndPoint endPoint = new EndPoint(hashChainIndex, firstCellIndex, firstCellValue, lastCellIndex, lastCellValue);

                    JWriteLine(string.Format("Chains[{0}] Hash {1} first cell {2} {3} Value {4} second cell {5} {6} Value {7}",
                        endPoint.ChainIndex,
                        endPoint.Hash,
                        endPoint.FirstCell, _cells[endPoint.FirstCell].RowAndCol, endPoint.FirstCell,
                        endPoint.LastCell, _cells[endPoint.LastCell].RowAndCol, endPoint.LastCell));
                    
                    if (!endPoints.Contains(endPoint.Hash))
                    {
                        endPoints.Add(endPoint.Hash);
                    }
                }
            }

            foreach (int pointHash in endPoints)
            {
                int value = pointHash;
                int vLastValue = value % 10; 
                value /= 10;
                int vLastCell = value % 81;
                value /= 81;
                int vFirstValue = value % 10;
                value /= 10;
                int vFirstCell = value % 81;
                int vChainIndex = value / 81;   

                JWriteLine(string.Format("EndPoint Index {0} {1} from {2} {3} {4} to {5} {6} {7}",
                    vChainIndex, pointHash,
                    vFirstCell, _cells[vFirstCell].RowAndCol, vFirstValue, 
                    vLastCell, _cells[vLastCell].RowAndCol, vLastValue));
            }

            // do all routes start and end with the same cell/value

            if (endPoints.Count == 1)
            {
                // yes - no contradictiion
                return ret;
            }

            // we now have a hash which has a unique entry for each combination of start point, start value, last point, last value
            // all endpoints have the same start point and end point, only values are different
            // 
            // a contradiction exists if we two entries for with same first point and different first values
            // which have the same last point with the same value
           
            int firstValue1 = -1;
            int firstValue2 = -1;
            bool bHasTwo1 = ObtainBilevelValues(_cells[firstCellIndex], ref firstValue1, ref firstValue2);

            int lastValue1 = -1;
            int lastValue2 = -1;
            bool bHasTwo2 = ObtainBilevelValues(_cells[lastCellIndex], ref lastValue1, ref lastValue2);

            // There are 4 possible entries in endPoints
            // first value 1 last value 1
            // first value 1 last value 2
            // first value 2 last value 1
            // first value 2 last value 2
            
            EndPoint first1last1 = new EndPoint(hashChainIndex, firstCellIndex, firstValue1, lastCellIndex, lastValue1);
            EndPoint first1last2 = new EndPoint(hashChainIndex, firstCellIndex, firstValue1, lastCellIndex, lastValue2);
            EndPoint first2last1 = new EndPoint(hashChainIndex, firstCellIndex, firstValue2, lastCellIndex, lastValue1);
            EndPoint first2last2 = new EndPoint(hashChainIndex, firstCellIndex, firstValue2, lastCellIndex, lastValue2);

            JWriteLine(string.Format("first1last1 {0} first1last2 {1} first2lLast1 {2} first2last2 {3}",
                first1last1.Hash, first1last2.Hash, first2last1.Hash, first2last2.Hash));

            bool bContradiction1 = endPoints.Contains(first1last1.Hash) && endPoints.Contains(first2last1.Hash);
            bool bContradiction2 = endPoints.Contains(first1last2.Hash) && endPoints.Contains(first2last2.Hash);
                        
            if (bContradiction1)
            {  
                JWriteLine(">>> CONTRADICTION 1 <<<");
                // value of last cell is lastValue1 regardless of value of start cell
                // last cell cannot have lastValue2     
                ret.Add(new Contradiction(lastCellIndex, lastValue2));
            }

            if (bContradiction2)
            { 
                JWriteLine(">>> CONTRADICTION 2 <<<");
                // value of last cell is lastValue2 regardless of value of start cell
                // last cell cannot have lastValue1       
                ret.Add(new Contradiction(lastCellIndex, lastValue1));
            }

            return ret;
        }
    }
}
