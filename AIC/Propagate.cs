using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
        public static int [] PropagateCellValueDroppedDepth;
#endif        

#if USE_DOTELLP
		private static bool bDoTellP = false;
#endif
#if USE_DOTELLS
        private static bool bDoTellS = false;
#endif        
       
        public class DroppedCell 
        {
            private Cell _cell;
            private int _valueDropped;
            private int _valueRetained;
            public DroppedCell(Cell cell, int valueDropped, int  valueRetained)
            {
                _cell = cell;
                _valueDropped = valueDropped;
                _valueRetained = valueRetained;
            }
            public Cell Cell
            {
                get
                { 
                    return _cell;
                }
            }
            public int ValueRetained
            {
                get
                {
                    return _valueRetained;
                }
            }

            public int ValueDropped
            {
                get
                {
                    return _valueDropped;
                }
            }
        }

        List<DroppedCell> AddDroppedCellsToList(
            int depth, List<DroppedCell> droppedCells, List<DroppedCell> additionalDroppedCells)
        {
            string stringDepth = EncodeDepth(depth);

#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write("\n");
                Debug.Write(stringDepth);
                Debug.WriteLine("AddDroppedCellsToList Start");

                for (int ii = 0; ii < droppedCells.Count; ii++)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("droppedCells[{0}] {1}", ii, EncodeBilevelCell(droppedCells[ii].Cell)));
                }

                for (int ii = 0; ii < additionalDroppedCells.Count; ii++)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("additionalDroppedCells[{0}] {1}", ii, EncodeBilevelCell(additionalDroppedCells[ii].Cell)));
                }
            }
#endif            

            List<DroppedCell> updatedList = new List<DroppedCell>();
            for (int ii = 0; ii < droppedCells.Count; ii++)
            {
                updatedList.Add(droppedCells[ii]);
            }

            for (int dd = 0; dd < additionalDroppedCells.Count; dd++)
            {
                // check if the cell is already dropped
                bool bAlreadyDropped = false;
                for (int ee = 0; (ee < updatedList.Count) && !bAlreadyDropped; ee++)
                {
                    Cell cellH1 = additionalDroppedCells[dd].Cell;
                    Cell cellH2 = updatedList[ee].Cell;
                    bAlreadyDropped = IsSameCellRefLocation(ref cellH1, ref cellH2);
                    if (bAlreadyDropped)
                    {
#if USE_DOTELLP                        
                        if (bDoTellP)
                        {
                            Debug.Write(stringDepth);
                            Debug.WriteLine(string.Format(
                                "Already Dropped: AdditionalDroppedCell [{0}] {1} dropped {2} retained {3} updatedList [{4}] {5} dropped {6} retained {7}",
                                    dd,
                                    additionalDroppedCells[dd].Cell.RowAndCol, 
                                    additionalDroppedCells[dd].ValueDropped, 
                                    additionalDroppedCells[dd].ValueRetained,
                                    ee,
                                    updatedList[ee].Cell.RowAndCol, 
                                    updatedList[ee].ValueDropped, 
                                    updatedList[ee].ValueRetained));
                       }
#endif                       
                    }
                }

                if (!bAlreadyDropped)
                {   
                    updatedList.Add(additionalDroppedCells[dd]);
#if USE_DOTELLP                    
                    if (bDoTellP)
                    {
                        Debug.Write(stringDepth);
                        Debug.WriteLine(string.Format("Added additionalDroppedCell[{0}] {1} dropped {2} retained {3}",
                            dd,
                            additionalDroppedCells[dd].Cell.RowAndCol, 
                            additionalDroppedCells[dd].ValueDropped, 
                            additionalDroppedCells[dd].ValueRetained));
                    }
#endif                    
                }
            }

#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine("UpdatedList");
                for (int ii = 0; ii < updatedList.Count; ii++)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("updatedList[{0}] {1}", ii, updatedList[ii].Cell.RowAndCol));
                }
                Debug.Write(stringDepth);
                Debug.WriteLine("AddDroppedCellsToList End\n");
            }
#endif            
           
            return updatedList;
        }

        private List<DroppedCell> PropagateCellValueDropped(
            int depth, 
            DroppedCell cellDropped,
            List<Cell> bivalueCells)
        {
            string stringDepth = EncodeDepth(depth);

#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
            PropagateCellValueDroppedDepth[depth]++;
#endif            
 
#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}PropagateCellValueDropped", stringDepth));
                Debug.WriteLine(string.Format("{0}cellDropped {1}", stringDepth, cellDropped.Cell.RowAndCol));
            }
#endif            

            
            System.Diagnostics.Stopwatch timerPropagateCellValueDroppedOuter = new System.Diagnostics.Stopwatch();
            timerPropagateCellValueDroppedOuter.Restart();
           
#if USE_DOTELLP
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format(
                    "Start PropagateCellValueDropped cellDropped {0} Dropped {1} Retained {2}",
                    EncodeBilevelCell(cellDropped.Cell), cellDropped.ValueDropped, cellDropped.ValueRetained));
            }
#endif            

            List<DroppedCell> droppedCells = new List<DroppedCell>();
            
            double totalMicrosecondPropagateCellValueDroppedInner = 0;

#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}{1} bivalueCells", stringDepth, bivalueCells.Count));
                for (int ii = 0; ii < bivalueCells.Count; ii++)
                {
                    Debug.WriteLine(string.Format("{0}bivalueCells[{1}] {2}",
                        stringDepth, ii, bivalueCells[ii].RowAndCol));
                }
            }
#endif            
            
            for (int cc = 0; cc < bivalueCells.Count; cc++)
            {
                // has this cell been dropped?
                Cell cellA1 = bivalueCells[cc];
                Cell cellA2 = cellDropped.Cell;
                bool bDroppedCell = IsSameCellRefLocation(ref cellA1, ref cellA2);
  
                for (int dd = 0; (dd < droppedCells.Count) && (!bDroppedCell); dd++)
                {
                    Cell cellB1 = bivalueCells[cc];
                    Cell cellB2 = droppedCells[dd].Cell;

                    bDroppedCell = IsSameCellRefLocation(ref cellB1, ref cellB2);
                }

                // if bDroppedCell then cell was dropped ignore it
                if (bDroppedCell)
                {
                    continue;
                }

                // does this cell see the cell that was dropped?
                if ((bivalueCells[cc].Row == cellDropped.Cell.Row) ||
                    (bivalueCells[cc].Column == cellDropped.Cell.Column) ||
                    (bivalueCells[cc].Box == cellDropped.Cell.Box))
                {
                    // yes
                    int value1 = -1;
                    int value2 = -1;
                    bool bHasTwoValue = ObtainBilevelValues(bivalueCells[cc], ref value1, ref value2);
                    // Are either of the values match the retained value of the dropped cell
                    // if so, drop that value from this cell
                    if ((value1 == cellDropped.ValueRetained) || (value2 == cellDropped.ValueRetained))
                    {
                        // yes
                        // drop this cell

                        // drop cellDropped.ValueRetained
                        // retain other value

                        int valueDropped = (value1 == cellDropped.ValueRetained) ? value1 : value2;
                        int valueRetained = (valueDropped == value1) ? value2 : value1;

                        DroppedCell cellToDrop = new DroppedCell(bivalueCells[cc], valueDropped,  valueRetained);

#if USE_DOTELLP
                        if (bDoTellP)
                        {
                            Debug.Write(stringDepth);
                            Debug.WriteLine(string.Format("drop {0} dropped {1} retained {2}",
                                cellToDrop.Cell.RowAndCol, cellToDrop.ValueDropped, cellToDrop.ValueRetained));
                        }
#endif
#if USE_DOTELLS
                        if (bDoTellS)
                        {
                            Debug.WriteLine(string.Format("{0}PropagateCellValueDropped Drop Cell {1}", 
                                stringDepth,
                                cellToDrop.Cell.RowAndCol));
                        }  
#endif                                                                   
                        droppedCells.Add(cellToDrop);     
                        // create a new list of bivalue cells without dropped cells
                        List<Cell> newBivalueCells = new List<Cell>();

                        for (int ii = 0; ii < bivalueCells.Count; ii++)
                        {                         
                            bool bDropThisCell = false;
                            for (int dd = 0; (dd < droppedCells.Count) && (!bDropThisCell); dd++)
                            {
                                Cell cellC1 = bivalueCells[ii];
                                Cell cellC2 = droppedCells[dd].Cell;
                                bDropThisCell = IsSameCellRefLocation(ref cellC1, ref cellC2);                                                         
                            }
                            if (!bDropThisCell) 
                            newBivalueCells.Add(bivalueCells[ii]);
                        }

                        System.Diagnostics.Stopwatch timerPropagateCellValueDroppedInner = new System.Diagnostics.Stopwatch();
                        timerPropagateCellValueDroppedInner.Restart();

#if USE_DOTELLS
                        if (bDoTellS)
                        {
                            Debug.WriteLine("Recurse ropagateCellValueDropped");
                        }
#endif
                        List<DroppedCell> additionalDroppedCells = PropagateCellValueDropped (
                            depth  + 1,
                            cellToDrop,
                            newBivalueCells);
                        
                        timerPropagateCellValueDroppedInner.Stop();
                        TimeSpan elapsedPropagateCellValueDroppedInner = timerPropagateCellValueDroppedInner.Elapsed;
                        double microsecondPropagateCellValueDroppedInner = elapsedPropagateCellValueDroppedInner.TotalMicroseconds;
                    
                        timerPropagateCellValueDroppedInnerInvocations++;
                        timerPropagateCellValueDroppedInnerTotalTime += microsecondPropagateCellValueDroppedInner;

                        totalMicrosecondPropagateCellValueDroppedInner += microsecondPropagateCellValueDroppedInner;
 
                        droppedCells = AddDroppedCellsToList(depth, droppedCells, additionalDroppedCells);
                    }                    
                }
            }
#if USE_DOTELLP            
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine("End PropagateCellValueDropped");
            }
#endif            

            timerPropagateCellValueDroppedOuter.Stop();
            TimeSpan elapsedPropagateCellValueDroppedOuter = timerPropagateCellValueDroppedOuter.Elapsed;
            double microsecondPropagateCellValueDroppedOuter = elapsedPropagateCellValueDroppedOuter.TotalMicroseconds;
                    
            timerPropagateCellValueDroppedOuterInvocations++;
            timerPropagateCellValueDroppedOuterTotalTime += 
                microsecondPropagateCellValueDroppedOuter - totalMicrosecondPropagateCellValueDroppedInner;
            return droppedCells;
        }

        private List<Cell> PropagateChainToCells(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks,
            ref List<DroppedCell> droppedCells)
        {
            return PropagateChainToCellsUseFirst(
                depth, 
                chain, 
                candidateCells, 
                bilevelStrongLinks, 
                ref droppedCells, 
                true
                );
        } 
        
        private List<Cell> PropagateChainToCellsUseFirst(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks,
            ref List<DroppedCell> droppedCells,
            bool bUseFirst)
        {
            string stringDepth = EncodeDepth(depth);

#if USE_DOTELLS
            if (bDoTellS)
            {
                Debug.WriteLine(string.Format("{0}Start PropagateChainToCellsUseFirst", stringDepth));
                string hashKey = chain.CreateHashKey(bilevelStrongLinks);
                Debug.WriteLine(string.Format("{0}{1}", stringDepth, hashKey));
            }
#endif            
            
            System.Diagnostics.Stopwatch timerPropagateChainToCells = new System.Diagnostics.Stopwatch();
            timerPropagateChainToCells.Restart();
           

            // find bilevel cells
            List<Cell> bilevelCells = new List<Cell>();
            for (int cc = 0; cc < candidateCells.Count; cc++)
            {
                if (candidateCells[cc].ValueCount == 2)
                {
                    bilevelCells.Add(new Cell(candidateCells[cc]));
                }
            }

#if USE_DOTELLP
            if (bDoTellP)
            {
                DisplayIndentedMessage(stringDepth, string.Format("There are {0} bilevel cells", bilevelCells.Count));
            }
#endif            

            double totalMicrosecondPropagateCellValueDropped = 0;

            for (int cc = 0; cc < chain.LinkIndices.Count; cc++)
            {
                CellLink cellLink = bilevelStrongLinks[chain.LinkIndices[cc]];
#if USE_DOTELLP                
                if (bDoTellP)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("Processing chainIndex {0} {1} {2}",
                        cc, chain.LinkIndices[cc], EncodeBilevelCellLink(cellLink)));
                }
#endif                
                
                Cell firstCell = cellLink.FirstCell;
                // Test if this cell was already added to the dropped cell list
                // when we iterated on a previous link

                bool bAlreadyInDroppedList = false;
                for (int ii = 0; (ii < droppedCells.Count) && !bAlreadyInDroppedList; ii++)
                {
                    Cell cellA = droppedCells[ii].Cell;
                    bAlreadyInDroppedList = IsSameCellRefLocation(ref firstCell, ref cellA);                  
                }

                if (bAlreadyInDroppedList)
                {
                    continue;
                }

                int value1 = -1;
                int value2 = -1;
                bool bHasTwoValues = ObtainBilevelValues(firstCell, ref value1, ref value2);
                
                // drop the value of the link
                int valueDropped = cellLink.Value;
                int valueRetained = (value1 == cellLink.Value) ? value2 : value1;

                if (!bUseFirst)
                {
                    // swap dropped and retained values
                    int temp = valueRetained;
                    valueRetained = valueDropped;
                    valueDropped = temp;
                }
                DroppedCell cellToDrop = new DroppedCell(firstCell, valueDropped, valueRetained);
                droppedCells.Add(cellToDrop);
 
#if USE_DOTELLS
                if (bDoTellS)
                {
                    Debug.WriteLine(string.Format("{0}PropagateChainToCellsUseFirst Drop Cell {1}", stringDepth, firstCell.RowAndCol));
                }
#endif
#if USE_DOTELLP                
                if (bDoTellP)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("Dropped {0} Dropped {1} Retained {2}",
                        EncodeBilevelCell(cellToDrop.Cell), cellToDrop.ValueDropped, cellToDrop.ValueRetained));
                }
#endif                

                // create a new list of bivalue cells without the dropped cell
                List<Cell> newBilevelCells = new List<Cell>();
                for (int ii = 0; ii < bilevelCells.Count; ii++)
                {
                    Cell cellA1 = bilevelCells[ii];
                    Cell cellA2 = cellToDrop.Cell;
                    if (IsSameCellRefLocation(ref cellA1, ref cellA2))                   
                    {
                        newBilevelCells.Add(bilevelCells[ii]);
                    }
                }

                System.Diagnostics.Stopwatch timerPropagateCellValueDropped = new System.Diagnostics.Stopwatch();
                timerPropagateCellValueDropped.Restart();
                

                List<DroppedCell> additionalDroppedCells = PropagateCellValueDropped(
                    depth + 1,
                    cellToDrop,
                    newBilevelCells);

                timerPropagateCellValueDropped.Stop();
                TimeSpan elapsedPropagateCellValueDropped = timerPropagateCellValueDropped.Elapsed;
                double microsecondPropagateCellValueDropped = elapsedPropagateCellValueDropped.TotalMicroseconds;
                    
                timerPropagateCellValueDroppedInvocations++;
                timerPropagateCellValueDroppedTotalTime += microsecondPropagateCellValueDropped;

                totalMicrosecondPropagateCellValueDropped += microsecondPropagateCellValueDropped;
                
                droppedCells = AddDroppedCellsToList(depth, droppedCells, additionalDroppedCells);

                // eliminate all dropped cells from the list of bilevel cells
                
                List<Cell> oldBilevelCells = new List<Cell>();
                for (int ii = 0; ii < bilevelCells.Count; ii++)
                {
                    oldBilevelCells.Add(bilevelCells[ii]);
                }

                bilevelCells = new List<Cell>();

                
                for (int ii = 0; ii < oldBilevelCells.Count; ii++)
                {
                    bool bFoundInDropped = false;
                    for (int jj = 0; (jj < droppedCells.Count) && (!bFoundInDropped); jj++)
                    {
                        Cell cellB1 = oldBilevelCells[ii];
                        Cell cellB2 = droppedCells[jj].Cell;
                        bFoundInDropped = IsSameCellRefLocation(ref cellB1, ref cellB2);                      
                    }
                    if (!bFoundInDropped)    
                    {
                        bilevelCells.Add(oldBilevelCells[ii]);
                    }
                }
            }
#if USE_DOTELLP 
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("dropped {0} cells", droppedCells.Count));
            }
#endif
#if USE_DOTELLP            
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("there are {0} bilevel Cells", bilevelCells.Count));
            }
#endif
#if USE_DOTELLP            
            if (bDoTellP)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine("End PropagateChainToCells");
            }
#endif
            timerPropagateChainToCells.Stop();
            TimeSpan elapsedPropagateChainToCells = timerPropagateChainToCells.Elapsed;
            double microsecondPropagateChainToCells = elapsedPropagateChainToCells.TotalMicroseconds;
                    
            timerPropagateChainToCellsInvocations++;
            timerPropagateChainToCellsTotalTime += 
                microsecondPropagateChainToCells - totalMicrosecondPropagateCellValueDropped;

            return bilevelCells;
        }
	}
}
