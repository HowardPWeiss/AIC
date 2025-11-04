using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public static bool bDoTellBLC = false;
  
  	    private class BilevelLinkConnections
	    {
            // _nextLinks, _bilevelCellFirstValue, _bilevelCellSecondValue are 
            //  indexed by cell location  (0 <= cell location <= 80)
            private List<int> [] _nextLinks;
            //
            private int [] _bilevelCellFirstValue;
            private int [] _bilevelCellSecondValue;

            public BilevelLinkConnections()
            {
            }

            public List<int> [] NextLinks
            {
                get
                {
                    return _nextLinks;
                }
                set
                {
                    _nextLinks = value;
                }
            }

            public int [] BilevelCellFirstValue
            {
                get
                {
                    return _bilevelCellFirstValue;
                }
                set
                {
                    _bilevelCellFirstValue = value;
                }
            }

            public int [] BilevelCellSecondValue
            {
                get
                {
                    return _bilevelCellSecondValue;
                }
                set
                {
                    _bilevelCellSecondValue = value;
                }
            }
        }

        private static BilevelLinkConnections blc;

        private void InitializeBilevelLinkConnections()
        {
            List<Cell> bilevelCells = FindBilevelCells();
            List<CellLink> bilevelStrongLinks = FindStrongBilevelLinks(bilevelCells);
            InitializeBilevelLinkConnections(
                    bilevelCells,
                    bilevelStrongLinks);
        }

        // return true if eliminated bilevelCell
        private void InitializeBilevelLinkConnections(
            List<Cell> bilevelCells,
            List<CellLink> bilevelStrongLinks)
        {
            bool ret = false;
            if (bDoTellBLC)
            {
                Debug.WriteLine(string.Format("{0} bilevelStrongLinks", bilevelStrongLinks.Count));
            }
            blc = new BilevelLinkConnections();

            blc.NextLinks = new List<int>[bilevelStrongLinks.Count];
            for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
            {
                blc.NextLinks[ii] = new List<int>();
            }

            blc.BilevelCellFirstValue = new int[81];
            blc.BilevelCellSecondValue = new int[81];
            
            for (int ii = 0; ii < 81; ii++)
            {
                blc.BilevelCellFirstValue[ii] = -1;
                blc.BilevelCellSecondValue[ii] = -1;
            }

            for (int ii = 0; ii < bilevelCells.Count; ii++)
            {
                int value1 = -1;
                int value2 = -1;
                Cell cell = bilevelCells[ii];
                bool bHasTwoValuesFirstCell = ObtainBilevelValuesOld(cell, ref value1, ref value2);
                blc.BilevelCellFirstValue[cell.Location] = value1;
                blc.BilevelCellSecondValue[cell.Location] = value2;
            }

            if (bDoTellBLC)
            {
                for (int ii = 0; ii < 81; ii++)
                {
                    if (blc.BilevelCellFirstValue[ii] != -1)
                    {
                        Debug.WriteLine(string.Format("BilevelCell[{0}] FirstCell {1} FirstValue {2} SecondValue2 {3}",
                            string.Format("{0}", ii).PadLeft(2),
                            _cells[ii].RowAndCol,
                            blc.BilevelCellFirstValue[ii],
                            blc.BilevelCellSecondValue[ii]
                            ));
                    }
                }
            }

            if (bDoTellBLC)
            {
                for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
                {
                    Debug.WriteLine(string.Format("bilevelStrongLinks[{0}] {1}",
                        string.Format("{0}",ii).PadLeft(2), 
                        EncodeBilevelCellLink(bilevelStrongLinks[ii])));
                }
            }
            

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Restart();

            for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
            {
                Cell firstCellFirstLink = bilevelStrongLinks[ii].FirstCell;
                Cell secondCellFirstLink = bilevelStrongLinks[ii].SecondCell;

                for (int jj = 0; jj < bilevelStrongLinks.Count; jj++)
                {
                    // a link cannot see itself
                    if (ii != jj)
                    {
                        // is this link the reverse of a link already in the list

                        Cell cellToCheck = bilevelStrongLinks[jj].FirstCell;

                        if (cellToCheck.Location == secondCellFirstLink.Location)
                        {
                            // is this link the complement of the first link

                            CellLink linkToCheck = bilevelStrongLinks[jj];
                            bool bComplement = (linkToCheck.FirstCell.Location == secondCellFirstLink.Location) &&
                                            (linkToCheck.SecondCell.Location == firstCellFirstLink.Location);

                            List<int> listToCheck = blc.NextLinks[ii];
                            for (int kk = 0; (kk < listToCheck.Count) && !bComplement; kk++)
                            {
                                linkToCheck = bilevelStrongLinks[listToCheck[kk]];
                                bComplement = (linkToCheck.FirstCell.Location == secondCellFirstLink.Location) &&
                                            (linkToCheck.SecondCell.Location == firstCellFirstLink.Location);
                            }

                            if (!bComplement)
                            {
                                listToCheck.Add(jj);
                            }
                        }
                    }
                }
            }

            stopWatch.Stop();
            TimeSpan ts = stopWatch.Elapsed;
            
            if (bDoTellBLC)
            {
                Debug.WriteLine("Populate FirstValueLinks and SecondValueLinks " + ts.Ticks + " (us) " + ts.TotalMicroseconds);
            }
         

            if (bDoTellBLC)
            {
                for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
                {
                    StringBuilder sb = new StringBuilder();
                    sb.Append(string.Format("NextLinks[{0}]:", string.Format("{0}",ii).PadLeft(2)));
                    List<int> listToDisplay = blc.NextLinks[ii];
                    for (int jj = 0; jj < listToDisplay.Count; jj++)
                    {
                        sb.Append(string.Format(" {0}", listToDisplay[jj]).PadLeft(2));
                    }
                    Debug.WriteLine(sb.ToString());
                }

                for (int ii = 0; ii < bilevelStrongLinks.Count; ii++)
                {
                    Debug.WriteLine(string.Format("NextLink[{0}]: {1}",
                        string.Format("{0}", ii).PadLeft(2),
                        EncodeBilevelCellLink(bilevelStrongLinks[ii])));
                    for (int jj = 0; jj < blc.NextLinks[ii].Count; jj++)
                    {
                        Debug.WriteLine(string.Format(" NextLink[{0}]: [{1}] {2}",
                            string.Format("{0}", jj).PadLeft(2),
                            string.Format("{0}", blc.NextLinks[ii][jj]).PadLeft(2),
                            EncodeBilevelCellLink(bilevelStrongLinks[blc.NextLinks[ii][jj]])));
                    }
                }
            }     
        }
    }
}    
