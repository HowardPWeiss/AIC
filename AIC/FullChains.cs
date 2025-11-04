#define LOCAL_TIMER
#define CHAIN_FORWARD

#define USE_DOTELLC
#define USE_DOTELLC1
#define USE_DOTELLD
#define USE_DOTELLY
#define USE_DOTELLI
#define USE_DOTELLQ
#define USE_DOTELLO
#define USE_DOTELLS


using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private static int ChecksForCircularity = 0;        
        private static int CircularChainCount = 0;
        private static int NonCircularChainCount = 0;

        // true to perform TargetCell detection and processing
        private bool bTargetCellsA = true;
        private bool bTargetCellsB = true;
        
#if USE_DOTELLC
        private static bool bDoTellC = false; // true to report circular chains
#endif        
#if USE_DOTELLC1
        private static bool bDoTellC1 = false; // display logic for circular deduction
#endif
#if USE_DOTELLD
        private static bool bDoTellD = false;  // debug dropped links
#endif
#if USE_DOTELLY
        private static bool bDoTellY = false; // general debugging
#endif
#if USE_DOTELLI
        private static bool bDoTellI = false;   // invalid/valid
#endif
#if USE_DOTELLQ
        private static bool bDoTellQ = false;
#endif        
#if USE_DOTELLO
        private static bool bDoTellO = false;
#endif
#if USE_DOTELLS
        private static bool bDoTellS = false;
#endif                

        
        // return the value of the first cell in a link in the chain
        // for the first link,class Cell this is not the value of the link
        // for subsequent links, it is the value of the previous link
        private int ValueOfFirstCellInLink(int index, Chain chain, List<CellLink> bilevelStrongLinks)
        {
            // first link in the chain?
            if (index == 0)
            {
                // yes
                // the cell has two values
                // the value in the chain is the value which is not the value of the link
                int value1 = -1;
                int value2 = -1;
                CellLink link = bilevelStrongLinks[chain.LinkIndices[0]];
                bool bLinkHasTwoValues = ObtainBilevelValues(link.FirstCell, ref value1, ref value2);
                int cellValue = (value1 == link.Value) ? value2 : value1;
                return cellValue;
            }

            CellLink previousLink = bilevelStrongLinks[chain.LinkIndices[index -1]]; 
            return previousLink.Value;
        }

        public static int IsChainCircularInvocations = 0;
        public static double IsChainCircularTotalTime = 0;

        private AddALinkStatus2 IsChainCircular(
            int depth,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks
        )
        {
            string stringDepth = EncodeDepth(depth);

            if (chain.bTestedForCircular)
            {
                AddALinkStatus2 addALinkStatus2Z = new AddALinkStatus2();
                addALinkStatus2Z.bEndOfChain = false;
                addALinkStatus2Z.bCircularChain = chain.bCircular;
                return addALinkStatus2Z;
            }

            Stopwatch timer = new Stopwatch();
            timer.Restart();

            IsChainCircularInvocations++;

            AddALinkStatus2 addALinkStatus2 = new AddALinkStatus2();
            addALinkStatus2.bEndOfChain = false;
            addALinkStatus2.bCircularChain = false;

            CellLink lastLink = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]];
            
            int lastLinkValue = lastLink.Value;

            if (chain.LinkIndices.Count != 1)
            {
                int value1 = -1;
                int value2 = -1;
                bool bLastLinkHasTwoValues = ObtainBilevelValues(lastLink.SecondCell, ref value1, ref value2);
                lastLinkValue = lastLink.Value;
            }
            
            bool bNotLinksBackIntoChain = true;
            
            // Does potential link point back to any link in the chain except the last one
            for (int xx = 0; (xx < chain.LinkIndices.Count) && bNotLinksBackIntoChain; xx++)
            {
                int firstCellValue = ValueOfFirstCellInLink(xx, chain, bilevelStrongLinks);
                Cell cell1A = bilevelStrongLinks[chain.LinkIndices[xx]].FirstCell;
                Cell cell1B = lastLink.SecondCell;
                bool bSameCell = IsSameCellRefLocation(ref cell1A, ref cell1B);
                bool bSameValue = (firstCellValue == lastLinkValue);

#if USE_DOTELLC1
                if (bDoTellC1)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format(
                        "bSameCell {0} = IsSameCellRefLocation(ref bilevelStrongLinks[chain.LinkIndices[{1}]].FirstCell {2}, ref lastLink.SecondCell {3})",
                        bSameCell,
                        xx,
                        bilevelStrongLinks[chain.LinkIndices[xx]].FirstCell.Location,
                        lastLink.SecondCell.Location));
                     
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format(
                        "bSameValue {0} = (firstCellValue {1} = lastLinkValue {2})",
                        bSameValue, firstCellValue, lastLinkValue));
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format(
                        "bNotLinksBackIntoChain {0} = !(bSameCell {1} && bSameValue {2})",
                        bNotLinksBackIntoChain, bSameCell, bSameValue));
                }
#endif                

                bNotLinksBackIntoChain = !(bSameCell && bSameValue);
            }

            addALinkStatus2.bCircularChain = !bNotLinksBackIntoChain;
            
#if USE_DOTELLC1
            if (bDoTellC1)
            {
                if (addALinkStatus2.bCircularChain)
                {
                    DisplayIndentedMessage(stringDepth, 
                        string.Format("addALinkStatus2.bCircularChain {0}", 
                        addALinkStatus2.bCircularChain));
                    DisplayBilevelChain(depth, chain, bilevelStrongLinks);
                }
            }
#endif            

            timer.Stop();
            TimeSpan ts = timer.Elapsed;
            IsChainCircularTotalTime += ts.TotalMicroseconds;

            chain.bTestedForCircular = true;
            chain.bCircular = addALinkStatus2.bCircularChain;
            return addALinkStatus2;
        }
        
        public static int DoesLinkExtendChainInvocations = 0;
        public static double DoesLinkExtendChainTotalTime = 0;
        private AddALinkStatus2 DoesLinkExtendChain(
            int depth,
            int linkIndex,
            Chain chain,
            List<Cell> candidateCells,
            List<CellLink> bilevelStrongLinks
        )
        {
            string stringDepth = EncodeDepth(depth);

            Stopwatch timer = new Stopwatch();
            timer.Restart();
            DoesLinkExtendChainInvocations++;

            AddALinkStatus2 addALinkStatus2 = new AddALinkStatus2();
            addALinkStatus2.bEndOfChain = false;
            addALinkStatus2.bCircularChain = false;
            addALinkStatus2.bExtendsChain = false;
            
            // cannot add a link to a circular chain
            AddALinkStatus2 localAddALinkStatus2 = IsChainCircular(depth, chain, candidateCells, bilevelStrongLinks);
            if (localAddALinkStatus2.bCircularChain)
            {
                addALinkStatus2.bCircularChain = true;
#if USE_DOTELLO                
                if (bDoTellO)
                {
                    Debug.WriteLine(string.Format("{0} DoesLinkExtendChain No CircularChain", stringDepth));
                }
#endif                
                return addALinkStatus2;
            }

            CellLink lastLink = bilevelStrongLinks[chain.LinkIndices[chain.LinkIndices.Count - 1]];

            int lastLinkValue = lastLink.Value;

            // cannot add a link twice so skip this link if it is already in the chain
            for (int yy = 0; yy < chain.LinkIndices.Count; yy++)
            {
                if (linkIndex == chain.LinkIndices[yy])
                {
                    addALinkStatus2.bExtendsChain = false;
#if USE_DOTELLO                    
                    if (bDoTellO)
                    {
                        Debug.WriteLine(string.Format("{0} DoesLinkExtendChain NO AlreadyInChain", stringDepth));
                    }
#endif                    
                    return addALinkStatus2;
                }
            }

            // is this link the complement of the previous link
            int previousIndex = chain.LinkIndices[chain.LinkIndices.Count - 1];
            CellLink previousLink  = bilevelStrongLinks[previousIndex];
            CellLink thisLink =  bilevelStrongLinks[linkIndex];

#if USE_DOTELL
            if (bDoTellY)
            {
                DisplayIndentedMessage(stringDepth,
                    string.Format("PreviousLink {0} ThisLink {1}",
                        EncodeBilevelCellLink(previousLink),
                        EncodeBilevelCellLink(thisLink)));
            }
#endif            

            // complementary links have the first and second cell reversed
            Cell cellB1 = previousLink.FirstCell;
            Cell cellB2 = thisLink.SecondCell;
            Cell cellB3 = previousLink.SecondCell;
            Cell cellB4 = thisLink.FirstCell;
            bool bComplementaryLink = 
                IsSameCellRefLocation(ref cellB1, ref cellB2) &&
                IsSameCellRefLocation(ref cellB3, ref cellB4);
                              
            if (bComplementaryLink)
            {
#if USE_DOTELLY                
                if (bDoTellY)
                {
                    DisplayIndentedMessage(stringDepth,
                        string.Format("Complementary Links previous {0} this {1}",
                            EncodeBilevelCellLink(previousLink), EncodeBilevelCellLink(thisLink)));
                }
#endif
#if USE_DOTELLO
                if (bDoTellO)
                {
                    Debug.WriteLine(string.Format("{0} oesLinkExtendChain NO ComplementaryLink", stringDepth));
                } 
#endif                                                      
                addALinkStatus2.bExtendsChain = false;
                return addALinkStatus2;;
            }
            int candidateValue1 = -1;
            int candidateValue2 = -1;

            bool bCandidateHasTwoValue = ObtainBilevelValues(
                bilevelStrongLinks[linkIndex].FirstCell, ref candidateValue1, ref candidateValue2);
            
#if USE_DOTELLY
            if (bDoTellY)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("Candidate Values {0} {1}", candidateValue1, candidateValue2));
            }
#endif
            if ((candidateValue1 == -1) || (candidateValue2 == -1))
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("BAD {0} not 2 candidate values", EncodeBilevelCellLink(bilevelStrongLinks[linkIndex])));
            }

#if USE_DOTELLY
            if (bDoTellY)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("Candidate Link {0} {1} - {2} Value {3} First Cell has values {4} {5}",
                    linkIndex, 
                    bilevelStrongLinks[linkIndex].FirstCell.RowAndCol, 
                    bilevelStrongLinks[linkIndex].SecondCell.RowAndCol, 
                    bilevelStrongLinks[linkIndex].Value,
                    candidateValue1,
                    candidateValue2));
            }
#endif
            int unusedValueInFirstCell = (candidateValue1 == lastLinkValue) ? candidateValue2 : candidateValue1;
#if USE_DOTELLY           
            if (bDoTellY)
            {
                Debug.Write(stringDepth);
                Debug.WriteLine(string.Format("Unused value in first cell {0} of test link", unusedValueInFirstCell));
            }
#endif            

            // for the link to work
            // 1) the lastCell in the chain must match the firstCell in the  candidate link
            // 2) the unused value test link must match the value of the link
          
            bool bUnusedValueMatchesLink = (unusedValueInFirstCell == bilevelStrongLinks[linkIndex].Value);
#if USE_DOTELLO
            if (bDoTellO)
            {
                if (!bUnusedValueMatchesLink)
                {
                    Debug.WriteLine(string.Format(
                        "{0} DoesLinkExtendChain NO not bUnusedValueMatchesLink", stringDepth));
                }
            }
#endif            

            //if (IsSameCellRefLocation(ref bilevelStrongLinks[linkIndex].FirstCell, ref lastLink.SecondCell) &&

            Cell cellA = bilevelStrongLinks[linkIndex].FirstCell;
            Cell cellB = lastLink.SecondCell;

#if USE_DOTELLO
            if (bDoTellO)
            {
                if (!IsSameCellRefLocation(ref cellA, ref cellB))
                {
                    Debug.WriteLine(string.Format(
                        "{0} DoesLinkExtendChain NO not IsSameCellRefLocation", stringDepth));
                }
            }
#endif            
            
            if (IsSameCellRefLocation(ref cellA, ref cellB) && bUnusedValueMatchesLink)
            {
#if USE_DOTELLY                
                if (bDoTellY)
                {
                    Debug.Write(stringDepth);
                    Debug.WriteLine(string.Format("Add CellLink {0} {1} - {2} Unused Values in First Cell {3} to Link Value {4}",
                        linkIndex,
                        bilevelStrongLinks[linkIndex].FirstCell.RowAndCol,
                        bilevelStrongLinks[linkIndex].SecondCell.RowAndCol,
                        unusedValueInFirstCell, 
                        bilevelStrongLinks[linkIndex].Value));
                }
#endif                
                addALinkStatus2.bExtendsChain = true;
#if USE_DOTELLO               
                if (bDoTellO)
                {
                    Debug.WriteLine(string.Format("{0} DoesLinkExtendChain YES", stringDepth));
                }
#endif                
            }
            else
            {
                addALinkStatus2.bExtendsChain = false;
            }

            timer.Stop();
            TimeSpan ts = timer.Elapsed;
            DoesLinkExtendChainTotalTime += ts.TotalMicroseconds;

            return addALinkStatus2;
        }

        public static int EliminateValueInCellInvocations = 0;
        public static double EliminateValueInCellTotalTime = 0;
        private AddALinkStatus2 EliminateValueInCell(
            int depth, 
            Chain chain, 
            List<Cell> candidateCells, 
            List<CellLink> bilevelStrongLinks,
            List<DroppedCell> droppedCells)
        {
            string stringDepth = EncodeDepth(depth);

            Stopwatch timer = new Stopwatch();
            timer.Restart();
            EliminateValueInCellInvocations++;
 
            AddALinkStatus2 addALinkStatus2 = new AddALinkStatus2();
            addALinkStatus2.bEndOfChain = false;
            addALinkStatus2.bCircularChain = false;
            addALinkStatus2.bExtendsChain = false;

            int CommonEndValue = -1;
            if (chain.LinkIndices.Count > 1)
            {
                CommonEndValue = CalculateCommonEndValueOfChain(depth, chain, bilevelStrongLinks);
            }

            if (CommonEndValue != -1)
            {
#if USE_DOTELLY                
                if (bDoTellY)
                {
                    string message = string.Format("Found Common End Value {0}", CommonEndValue);
                    DisplayIndentedMessage(stringDepth, message);
                    DisplayBilevelChain(depth, chain, candidateCells, bilevelStrongLinks);
                }
#endif                

                int valuesChanged = 0;
                bool bEliminatedCellChangedBilevelStatus = EndChainIfSharedValue(
                    depth,
                    chain,
                    candidateCells,
                    bilevelStrongLinks,
                    droppedCells,
                    ref valuesChanged);

                addALinkStatus2.ValuesChanged += valuesChanged;

                if (bEliminatedCellChangedBilevelStatus)
                {
                    // did we change the bilevel status of any cell at this level?
                    // pass that information up the chain
                     addALinkStatus2.bEliminatedCellChangedBilevelStatus = bEliminatedCellChangedBilevelStatus;
                }
            }

            timer.Stop();
            TimeSpan ts = timer.Elapsed;
            EliminateValueInCellTotalTime += ts.TotalMicroseconds;
          
            return addALinkStatus2;
        }

        public static int numberOfTimersToDisplay = 300;

        public static void DisplayAddALink3Info()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(string.Format("timerAnyLinkValid Invocations {0} microseconds {1} average {2}",
                timerAnyLinkValidInvocations, timerAnyLinkValidTotalTime, timerAnyLinkValidTotalTime/ (double) timerAnyLinkValidInvocations));

            if (timerPropagateCellValueDroppedInvocations != 0)
            {
                sb.AppendLine(string.Format("PropagateCellValueDropped Invocations {0} microseconds {1} average {2}",
                    timerPropagateCellValueDroppedInvocations,
                    timerPropagateCellValueDroppedTotalTime,
                    timerPropagateCellValueDroppedTotalTime/ (double) timerPropagateCellValueDroppedInvocations));
            }

         
            if (timerPropagateCellValueDroppedInnerInvocations != 0)
            {
                sb.AppendLine(string.Format("PropagateCellValueDroppedInner Invocations {0} microseconds {1} average {2}",
                    timerPropagateCellValueDroppedInnerInvocations,
                    timerPropagateCellValueDroppedInnerTotalTime,
                    timerPropagateCellValueDroppedInnerTotalTime/ (double) timerPropagateCellValueDroppedInnerInvocations));
            }

            if (timerPropagateCellValueDroppedOuterInvocations != 0)
            {
                sb.AppendLine(string.Format("PropagateCellValueDroppedOuter Invocations {0} microseconds {1} average {2}",
                    timerPropagateCellValueDroppedOuterInvocations,
                    timerPropagateCellValueDroppedOuterTotalTime,
                    timerPropagateCellValueDroppedOuterTotalTime/ (double) timerPropagateCellValueDroppedOuterInvocations));
            }

            if (timerPropagateChainToCellsInvocations != 0)
            {
                sb.AppendLine(string.Format("PropagateChainToCells Invocations {0} microseconds {1} average {2}",
                    timerPropagateChainToCellsInvocations,
                    timerPropagateChainToCellsTotalTime,
                    timerPropagateChainToCellsTotalTime/ (double) timerPropagateChainToCellsInvocations));
            }
           
#if USE_LOCAL_TIMER
            sb.AppendLine(string.Format("{0} LocalTimerInstances", localTimers.Count));

            double totalTime = 0;
            for (int ii =0; ii < localTimers.Count; ii++)
            {
                totalTime += localTimers[ii].Elapsed;
            }  

            sb.AppendLine(string.Format("TotalTime {0}", totalTime));

            int timersToDisplay = localTimers.Count;
            if (timersToDisplay > numberOfTimersToDisplay)
            {
                timersToDisplay = numberOfTimersToDisplay;
            }  

#if SHOW_TIMERS
            for (int ii = 0; ii < timersToDisplay; ii++)
            {
                sb.AppendLine(string.Format("Timer[{0}] Elapsed {1} Depth {2} Start {3} End {4}",
                    string.Format("{0}", ii).PadLeft(6),
                    string.Format("{0:00}", localTimers[ii].Elapsed).PadLeft(6),
                    string.Format("{0}", localTimers[ii].Depth).PadLeft(3),
                    localTimers[ii].StartReason.PadRight(25),
                    localTimers[ii].EndReason.PadRight(25)));
            } 
#endif                   
#endif
            Debug.Write(sb.ToString());
        }
#if USE_LOCAL_TIMER
        private static List<LocalTimer> localTimers = new List<LocalTimer>();  
#endif
#if USE_LOCAL_TIMER         
        public class LocalTimer
        {
            private System.Diagnostics.Stopwatch _timer;
            private string _startReason;
            private string _endReason;
            private int _depth;
            private TimeSpan _elapsed;

            public LocalTimer(int depth)
            {
#if LOCAL_TIMER                
                _depth = depth;
                _timer = new System.Diagnostics.Stopwatch();
                Reset();
#endif 
#if !LOCAL_TIMER
                _depth = 0;
                Reset();
#endif
            }

            public LocalTimer(int depth, string startReason, string endReason, TimeSpan elapsed)
            {
#if LOCAL_TIMER                
                _depth = depth;
                _startReason = string.Copy(startReason);
                _endReason = string.Copy(endReason);
                _elapsed = elapsed;
#endif 
#if !LOCAL_TIMER
                _depth = 0;
#endif                
            }


            public void Reset()
            {
                _startReason = "";
                _endReason = "";
            }

            public void Start(string StartReason)
            {
#if LOCAL_TIMER
                _timer.Restart();
                _startReason = string.Copy(StartReason);
#endif                
            }

            public void Finish(string endReason)
            {
#if LOCAL_TIMER                
                _timer.Stop();
                _elapsed = _timer.Elapsed;
                _endReason = string.Copy(endReason);

                // clone this

                LocalTimer clone = new LocalTimer(_depth, _startReason, _endReason, _elapsed);

                localTimers.Add(clone);

                // if ((localTimers.Count % 10) == 0)
                // {
                //     DisplayAddALink3Info();

                // }
#endif                
            }

            public int Depth
            {
                get
                {
                    return _depth;
                }
            }

            public string StartReason
            {
                get
                {
                    return _startReason;
                }
            }

            public string EndReason
            {
                get
                {
                    return _endReason;
                }
            }

            public double Elapsed
            {
                get
                {
#if LOCAL_TIMER                    
                    return _elapsed.TotalMicroseconds;
#endif
#if !LOCAL_TIMER
                    return 0.0;
#endif                                        
                }
            }
        }
#endif        

        public static int AddALink3Invocations = 0;
        public static double AddALink3TotalTime = 0;
   
        
        static List<double> IterationTimes = new List<double>();
        public static void DisplayIterationInfo()
        {
            for (int ii = 0; ii < IterationTimes.Count; ii++)
            {
                Debug.WriteLine(string.Format("Iteration[{0}] Elapsed {1}", ii, IterationTimes[ii]));
            }
        }

        private static int timerAnyLinkValidInvocations = 0;
        private static double timerAnyLinkValidTotalTime = 0;

        private static int timerPropagateCellValueDroppedInvocations = 0;
        private static double timerPropagateCellValueDroppedTotalTime = 0;

        private static int timerPropagateCellValueDroppedInnerInvocations = 0;
        private static double timerPropagateCellValueDroppedInnerTotalTime = 0;

        private static int timerPropagateCellValueDroppedOuterInvocations = 0;
        private static double timerPropagateCellValueDroppedOuterTotalTime = 0;

        private static int timerPropagateChainToCellsInvocations = 0;
        private static double timerPropagateChainToCellsTotalTime = 0;

        static List<double> SolveTimes = new List<double>();
        public static void DisplaySolveInfo()
        {
            for (int ii = 0; ii < SolveTimes.Count; ii++)
            {
                Debug.WriteLine(string.Format("Solve[{0}] Elapsed {1}", ii, SolveTimes[ii]));
            }
        }

        private static int opCount = 0;   

        public static int nIterate = -1;   

        private bool IsSameCellRefLocation(ref Cell cell1, ref Cell cell2)
        {
            opCount++;
            return (cell1.Location == cell2.Location);
        }

        public bool bQuickXYChain = false;

        

        private bool FindFullChains()
        {

#if OBTAIN_BILEVEL_VALUES_REF_TEST
            ObtainBilevelValuesRefTest();
#endif        
#if OBTAIN_BILEVEL_VALUES_TEST
            PerformObtainValuesTest();
#endif 
#if FILL_TEST      
            FillTest();
#endif 
#if REF_TEST 
            for (int ii = 0; ii < 10; ii++)
            {
                Debug.WriteLine(string.Format("\nPass {0}", ii));  
                RefTest(); 
            }
#endif

            HashChains hashChains = new HashChains();

#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
            PropagateCellValueDroppedDepth = new int[100];
            for (int ii = 0; ii < 100; ii++)
            {
                PropagateCellValueDroppedDepth[ii] = 0;
            }
#endif            
      
            var timerFindFullChains = new System.Diagnostics.Stopwatch();
            timerFindFullChains.Start();
#if USE_DOTELLD            
            if (bDoTellD)
            {
                Debug.WriteLine("\nFind Full Chains");
            }
#endif            

            AddALinkStatus2 addALinkStatus2 = new AddALinkStatus2();
            addALinkStatus2.bEliminatedCellChangedBilevelStatus = false;
            bool done = false;
            nIterate = 0;
            while (!done)
            {
                var timer = new System.Diagnostics.Stopwatch();
                timer.Start();
#if USE_DOTELLD                     
                if (bDoTellD)
                {
                    Debug.WriteLine("\nnIterate_{0}", nIterate);
                }
#endif
              
                List<Cell> candidateCells = FindCandidateCells();
                
                List<Cell> bilevelCells = FindBilevelCells();
                //DisplayBilevelCells(bilevelCells);
                List<CellLink> bilevelStrongLinks = FindStrongBilevelLinks(bilevelCells);

#if USE_DOTELLTC
                if (bDoTellTC)
                {
                    int multilevelCount = 0;
                    for (int cc = 0; cc < 81; cc++)
                    {
                        if (_cells[cc].ValueCount > 2)
                        {
                            Debug.WriteLine(string.Format("MultilevlelCell[{0}] Location {1} {2}",
                                string.Format("{0}", multilevelCount++).PadLeft(2),
                                string.Format("{0}", cc).PadLeft(2),
                                EncodeBilevelCell(_cells[cc])));
                        }
                    }
                }
#endif                

                InitializeBilevelLinkConnections(
                    bilevelCells,
                    bilevelStrongLinks);

#if USE_DOTELLD
                if (bDoTellD)
                {
                    Debug.WriteLine("nIterate {0} {1} biLevelCells {2} bilevelStrongLinks", 
                        nIterate,
                        bilevelCells.Count,
                        bilevelStrongLinks.Count);
 
                    for (int ii = 0; ii < bilevelCells.Count; ii++)
                    {
                        Debug.WriteLine(string.Format("bilevelCells[{0}] {1}", 
                            string.Format("{0}", ii).PadLeft(2),
                            EncodeBilevelCell(bilevelCells[ii])));
                    }
                    for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
                    {
                        Debug.WriteLine(string.Format(
                            "bilevelStrongLInks[{0}] {1}", 
                            string.Format("{0}", ii).PadLeft(2),
                            EncodeBilevelCellLink(bilevelStrongLinks[ii])));
                    }
                }
#endif                


                nIterate++;

                bool bModifiedBilevelCells = false;

                List<TargetCell> targetCells = new List<TargetCell>();
                if (bTargetCellsA)
                {
                     
                    Stopwatch timerTargetCells = new Stopwatch();
                    timerTargetCells.Restart();

                    targetCells = IdentifyTargetCells(0, bilevelStrongLinks, ref bModifiedBilevelCells);
                    done = !bModifiedBilevelCells;
#if USE_DOTELLD                    
                    if (bDoTellD)
                    {
                        int vCount = 0;
                        for (int ii = 0; ii < targetCells.Count; ii++)
                        {
                            if (targetCells[ii].Valid)
                            {
                                Actions.JWriteLine(string.Format("{0} targetCells[{1}] {2}",
                                    string.Format("{0}",vCount++).PadLeft(2),
                                    string.Format("{0}", ii).PadLeft(2),
                                    EncodeTargetCell(0, ii, targetCells)));
                            }
                        }
                    }
#endif                  

                    timerTargetCells.Stop();
                    TimeSpan tsTargetCells = timerTargetCells.Elapsed;
#if USE_DOTELLD                    
                    if (bDoTellD)
                    {
                        Debug.WriteLine(string.Format("Target Cells Elapsed {0}", tsTargetCells.TotalMicroseconds));
                    }
#endif                    
                }

#if CHAIN_FORWARD                
                StringBuilder sbTimers = new StringBuilder();

#if USE_DOTELLD
                if (bDoTellD)
                {
                    Debug.WriteLine(string.Format("{0} bilevelStrongLinks", bilevelStrongLinks.Count));
                }
#endif                
                Actions.AddLink3CleanMaxDepth = -1;

                int StartIterations = Actions.AddALink3Invocations;

                Stopwatch timerLoop = new Stopwatch();
                timerLoop.Restart();
                double totalTimeForLinks = 0;

                for (int ff = 0; ff < bilevelStrongLinks.Count - 1; ff++)
                {
                    // test whether a cell could be eliminated in a chain starting
                    // with this first bilevelStrongLink

                    if (bTargetCellsB)
                    {
                        if (targetCells.Count != 0)
                        {
                            bool bTargetFirstCell = false;
                            int firstCellIndex = bilevelStrongLinks[ff].FirstCell.Location;

                            int targetCellIndex = -1;
                            for (int ii = 0; (ii < targetCells.Count) && (!bTargetFirstCell); ii++)
                            {
                                if (targetCells[ii].Valid)
                                {
                                    bTargetFirstCell = (firstCellIndex == targetCells[ii].Cell1Index);
                                    if (bTargetFirstCell)
                                    {
                                        targetCellIndex = ii;
                                    }
                                }
                            }

#if USE_DOTELLTC
                            if (bDoTellTC)
                            {
                                if (targetCellIndex != -1)
                                {
                                    Debug.WriteLine(string.Format("Link {0}\n {1}\n bTargetFirstCell {2}",
                                        EncodeBilevelCellLink(bilevelStrongLinks[ff]), 
                                        EncodeTargetCell(0, targetCellIndex, targetCells),
                                        bTargetFirstCell));
                                }
                            }
#endif                            

                            if (!bTargetFirstCell)
                            {
                                continue;
                            }
                        }
                    }

                    int StartIterationsLocal = Actions.AddALink3Invocations;
                    Stopwatch timerLink = new Stopwatch();
                    timerLink.Restart();

#if USE_DOTELLC || USE_DOTELLY || USE_DOTELLD || USE_DOTELLS
                    if (bDoTellC || bDoTellY || bDoTellD || bDoTellS)
                    {
                        Debug.WriteLine(string.Format("@@@@@\n@@@@ [{0}] start with {1}\n@@@@@", ff, EncodeBilevelCellLink(bilevelStrongLinks[ff])));
                    }
#endif                    

                    CellLink thisLink = bilevelStrongLinks[ff];

                    // create a chain
                    Chain chain = new Chain(bilevelStrongLinks[ff].Value);

                    // add the index of the first element to the chain
                    chain.LinkIndices.Add(ff);

                    // Add a link to the chain
                    
                    // if we changed the bilevel status of a cell
                    // we have to recalculate the lists of bilevel cells and bilevelcelllinks
                    // iterate - return done is false

                    List<DroppedCell> droppedCells = new List<DroppedCell>();
                    AddALinkStatus2 localAddALinkStatus2 = AddALink3Clean(
                        0, 
                        chain, 
                        candidateCells, 
                        bilevelStrongLinks,
                        droppedCells);

                    timerLink.Stop();
                    TimeSpan tsLink = timerLink.Elapsed;

                    sbTimers.Append(string.Format("Link {0} elapsed {1} Max {2} AddLinkCalls {3} {4}\n",
                        string.Format("{0}",ff).PadLeft(3), 
                        string.Format("{0}",tsLink.TotalMicroseconds).PadLeft(10), 
                        string.Format("{0}",Actions.AddLink3CleanMaxDepth).PadLeft(2),
                        string.Format("{0}",Actions.AddALink3Invocations - StartIterationsLocal).PadLeft(6),
                        EncodeBilevelCellLink(bilevelStrongLinks[ff])));

                    totalTimeForLinks += tsLink.TotalMicroseconds;
            

                    if (localAddALinkStatus2.bEliminatedCellChangedBilevelStatus)
                    {
#if USE_DOTELLD                        
                        if (bDoTellD)
                        {
                            Debug.WriteLine("bEliminatedCellChangedBilevelStatus true force iteration");
                        }
#endif                        
                        addALinkStatus2.bEliminatedCellChangedBilevelStatus = true;
                        break;
                    }
                }

                timerLoop.Stop();
                TimeSpan tsLoop = timerLoop.Elapsed;


#if USE_DOTELLTC
                if (bDoTellTC)
                {
                    Debug.Write(sbTimers.ToString());
                }
#endif                
                Actions.JWriteLine(string.Format("Loop Time {0} totalTimeForLinks {1} Link Call {2}",
                    tsLoop.TotalMicroseconds, totalTimeForLinks,
                    string.Format("{0}",Actions.AddALink3Invocations - StartIterations).PadLeft(6)));
               
                done = !addALinkStatus2.bEliminatedCellChangedBilevelStatus;
#endif                
#if USED_DOTELLD
                if (bDoTellD)
                {
                    Debug.WriteLine(string.Format("done {0}", done));
                }
#endif  

                if (bQuickXYChain)
                {
                    return true;
                }

                if (!done)
                {
                    var timerSolve = new System.Diagnostics.Stopwatch();
                    timerSolve.Start();
                    MainViewModel mvm = MainViewModel.MainViewModelInstance;

                    // turn of bRepressDebug 
                    bool bSaveRepressDebug = mvm.bRepressDebug;
                    mvm.bRepressDebug = true;
                    mvm.SolveClick();
                    // restore previous state of bRepressDebug  
                    mvm.bRepressDebug = bSaveRepressDebug;
                    timerSolve.Stop();
                    TimeSpan timeTakenSolve = timerSolve.Elapsed;
                    SolveTimes.Add(timeTakenSolve.TotalMicroseconds);         
                }

                timer.Stop();
                TimeSpan timeTaken = timer.Elapsed;
                IterationTimes.Add(timeTaken.TotalMicroseconds);

                // are there any unsolved cells
                int totalSolved = 0;
                for (int ii = 0; ii < 81; ii++)
                {
                    if (_cells[ii].ValueCount == 1)
                    {
                        totalSolved++;
                   }
                }

#if CHAIN_FORWARD 
#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH               
                int maxDepth = -1;
                int totalCalls = 0;
                for (int ii = 0; ii < 100; ii++)
                {
                    totalCalls += PropagateCellValueDroppedDepth[ii] ;
                    if (PropagateCellValueDroppedDepth[ii] != 0)
                    {
                        if (ii > maxDepth)
                        {
                            maxDepth = ii;
                        }
                    }
                }
#endif                
#endif
                SummarizeCaches();

#if CHAIN_FORWARD
#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
                Debug.WriteLine(string.Format("MaxDepth {0} TotalCalls {1}", maxDepth, totalCalls));
#endif                
                DisplayAddALink3Info();
                DisplayPropagateTimers(0);

#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
                DisplayPropagateCellValueDroppedDepth();
#endif                
#endif                
          

                if (totalSolved == 81)
                {
                    break;
                }
                

                if (nIterate == 10)
                {
                    break;
                }
            }

            timerFindFullChains.Stop();
            TimeSpan timeTakenFindFullChains = timerFindFullChains.Elapsed;
            Debug.WriteLine(string.Format("FindFullChains {0}", timeTakenFindFullChains.TotalMicroseconds));

            if (opCount != 0)
            {
                Debug.WriteLine(string.Format("opCount {0}", opCount));
            }
            if (obtainCount != 0)
            {
                Debug.WriteLine(string.Format("obtainCount {0}", obtainCount));
            }
            HashChains.ReportHashResults();

            Debug.WriteLine(string.Format("ChecksForCircularity {0} CircularChainCount {1} NonCircularChainCount {2} SumOfCounts {3}",
                ChecksForCircularity, CircularChainCount, NonCircularChainCount, CircularChainCount + NonCircularChainCount));
      
            return true;
        }

#if USE_PROPAGATE_CELL_VALUE_DROPPED_DEPTH
        private void DisplayPropagateCellValueDroppedDepth()
        {
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < 100; ii++)
            {
                if (PropagateCellValueDroppedDepth[ii] != 0)
                {
                    sb.AppendLine(string.Format("PropagateCellValueDroppedDepth[{0}] = {1}",
                        string.Format("{0}", ii).PadLeft(3),
                        PropagateCellValueDroppedDepth[ii]));
                }
            }
            Debug.Write(sb.ToString())
        }
#endif
        public void DisplayPropagateTimers(int depth)
        {
            string stringDepth = EncodeDepth(depth);
            StringBuilder sb = new StringBuilder();

            if (IsChainCircularInvocations != 0)
            {
                sb.AppendLine(string.Format(
                    "{0}IsChainCircularInvocations {1} IsChainCircularTotalTime {2} Average {3}",
                    stringDepth, IsChainCircularInvocations, IsChainCircularTotalTime,
                    IsChainCircularTotalTime / (double) IsChainCircularInvocations));
            }

            if (DoesLinkExtendChainInvocations != 0)
            {
                sb.AppendLine(string.Format(
                    "{0}DoesLinkExtendChainInvocations {1} DoesLinkExtendChainTotalTime {2} Average {3}",
                        stringDepth, DoesLinkExtendChainInvocations, DoesLinkExtendChainTotalTime,
                        DoesLinkExtendChainTotalTime / (double) DoesLinkExtendChainInvocations));
            }

            if (EndChainInvocations != 0)
            {
                sb.AppendLine(string.Format("{0}EndChain Invocations {1} TotalTime {2} Average {3}",
                    stringDepth, EndChainInvocations, EndChainTotalTime, 
                    EndChainTotalTime/(double) EndChainInvocations));
            }
            
            if (CalculateCommonEndValueOfChainInvocations != 0)
            {
                sb.AppendLine(string.Format(
                    "{0}CalculateCommonEndValueOfChainInvocations {1} CalculateCommonEndValueOfChainTotalTime {2} Average {3}",
                        stringDepth, CalculateCommonEndValueOfChainInvocations, CalculateCommonEndValueOfChainTotalTime,
                        CalculateCommonEndValueOfChainTotalTime / (double) CalculateCommonEndValueOfChainInvocations));
            }
    
            if (EliminateValueInCellInvocations != 0)
            {
                sb.AppendLine(string.Format(
                    "{0}EliminateValueInCellInvocations {1} EliminateValueInCellTotalTime {2} Average {3}",
                        stringDepth, EliminateValueInCellInvocations, EliminateValueInCellTotalTime,
                        EliminateValueInCellTotalTime / (double) EliminateValueInCellInvocations));
            }

            if (AddALink3Invocations != 0)
            {
                sb.AppendLine(string.Format(
                    "{0}AddALink3Invocations {1} AddALink3TotalTime {2} Average {3}",
                        stringDepth, AddALink3Invocations, AddALink3TotalTime,
                        AddALink3TotalTime / (double) AddALink3Invocations));    
            }
            Debug.Write(sb.ToString());                
        }       
    }
}
