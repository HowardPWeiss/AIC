using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {



#if OBTAIN_BILEVEL_VALUES_REF_TEST
        private bool ObtainBilevelValuesRef(ref Cell cell, ref int value1, ref int value2)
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

        public void ObtainBilevelValuesRefTest()
        {
            Cell cell = new Cell(0);
            for (int vv = 0; vv < 9; vv++)
            {
                cell.Maybe[vv] = false;
            }
            cell.Maybe[8] = true;
            cell.Maybe[0] = true;
            int iterations = 20000;

            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Restart();
            
            for (int ii = 0; ii < 20000; ii++)
            {
                int value1 = -1;
                int value2 = -1;
                bool bHasTwoValues = ObtainBilevelValues(cell, ref value1, ref value2);
            }

            stopWatch.Stop();
            // Get the elapsed time as a TimeSpan value.
            TimeSpan ts = stopWatch.Elapsed;
            Trace.WriteLine("ObtainBilevelValues ticks) " + ts.Ticks + " (ms) " + ts.TotalMicroseconds);

            Stopwatch stopWatch1 = new Stopwatch();
            stopWatch1.Restart();
            
            for (int ii = 0; ii < 20000; ii++)
            {
                int value1 = -1;
                int value2 = -1;
                bool bHasTwoValues = ObtainBilevelValuesRef(ref cell, ref value1, ref value2);
            }

            stopWatch1.Stop();
            // Get the elapsed time as a TimeSpan value.
            TimeSpan ts1 = stopWatch1.Elapsed;
            Trace.WriteLine("ObtainBilevelValuesRef ticks) " + ts1.Ticks + " (ms) " + ts1.TotalMicroseconds);
        }
#endif
#if OBTAIN_BILEVEL_VALUES_TEST
        private int ConvertMaybeToBitMask(bool [] Maybe)
        {
            int ret = 0;
            int bitmask = 1;
            for (int vv = 0; vv < 9; vv++)
            {
                if (Maybe[vv])
                {
                    ret |= bitmask;
                }
                bitmask <<= 1;
            }
            return ret;
        }

        private int ConvertMaybeToBitMaskFast(bool [] Maybe)
        {
            int result = 0;
            int run = 0;
            for(int id=0;id<=8;id++)
            {
                result |= Maybe[id] ? (1 << id) : 0;
            }

#if CHECK
            
            int ret = 0;
            bool b0 = Maybe[0];
            bool b1 = Maybe[1];
            bool b2 = Maybe[2];
            bool b3 = Maybe[3];
            bool b4 = Maybe[4];
            bool b5 = Maybe[5];
            bool b6 = Maybe[6];
            bool b7 = Maybe[7]; 
            bool b8 = Maybe[8];
                       

            if (b0)
                ret |= 1;
            if (b1)  private bool ObtainBilevelValuesFast3(Cell cell, ref int value1, ref int value2)
        {
            value1 = -1;
            value2 = -1;
                ret |= 2;
            if (b2)
                ret |= 4;
            if (b3)
                ret |= 8;
            if (b4)
                ret |= 16;
            if (b5)
                ret |= 32;
            if (b6)
                ret |= 64;
            if (b7)
                ret |= 128;
            if (b8)
                ret |= 256;                
            if (result != ret)
            {
            }
#endif            
            return result;
        }

        private bool ObtainBilevelValuesFast(Cell cell, ref int value1, ref int value2)
        {
            value1 = -1;
            value2 = -1;
            bool [] maybe = cell.Maybe;
            for (int vv = 0; vv < 9; vv++)
            {
                if (maybe[vv])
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

        private bool ObtainBilevelValuesFast7(Cell cell, ref int value1, ref int value2)
        {
            value1 = -1;
            value2 = -1;
            bool [] maybe = cell.Maybe;
            int vv = 0;
            for (vv = 0; vv < 9; vv++)
            {
                if (maybe[vv])
                {
                    value1 = vv;
                    break;
                }
            }

            for (; vv < 9; vv++ )                                    
            {
                if (maybe[vv])
                {
                    value2 = vv;
                    return true;
                }
            }
            return false;
        }


        private bool ObtainBilevelValuesFast2(int mask, ref int value1, ref int value2)
        {
            value1 = -1;
            value2 = -1;
            int bitmask = 1;
            for (int vv = 0; vv < 9; vv++)
            {
                if ((bitmask & mask) != 0)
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
                bitmask <<= 1;
            }
            return false;
        }

        private bool ObtainBilevelValuesFast3(Cell cell, ref int value1, ref int value2)
        {
            value1 = -1;
            value2 = -1;
            
            if (cell.Maybe[0])
            {
                if (value1 == -1)
                {
                    value1 = 0;
                }
                else
                { 
                    value2 = 0;
                    return true;
                }
            }
            
            if (cell.Maybe[1])
            {
                if (value1 == -1)
                {
                    value1 = 1;
                }
                else
                { 
                    value2 = 1;
                    return true;
                }
            }
            
            if (cell.Maybe[2])
            {
                if (value1 == -1)
                {
                    value1 = 2;
                }
                else
                { 
                    value2 = 2;
                    return true;
                }
            }
            

            if (cell.Maybe[3])
            {
                if (value1 == -1)
                {
                    value1 = 3;
                }
                else
                {
                    value2 = 3;
                    return true;
                }
            }
            
            if (cell.Maybe[4])
            {
                if (value1 == -1)
                {
                    value1 = 4;
                }
                else
                {
                    value2 = 4;
                    return true;
                }
            }
            

            if (cell.Maybe[5])
            {
                if (value1 == -1)
                {
                    value1 = 5;
                }
                else
                {
                    value2 = 5;
                    return true;
                }
            }
                        
            if (cell.Maybe[6])
            {
                if (value1 == -1)
                {
                    value1 = 6;
                }
                else
                {
                    value2 = 6;
                    return true;
                }
            }
            

            if (cell.Maybe[7])
            {
                if (value1 == -1)
                {
                    value1 = 7;
                }
                else
                { 
                    value2 = 7;
                    return true;
                }
            }
            

            if (cell.Maybe[8])
            {
                if (value1 == -1)
                {
                    value1 = 8;
                }
                else
                { 
                    value2 = 8;
                    return true;
                }
            }
            
            return false;

        }

        public struct v1v2 
        {
            public int v1;
            public int v2;
            public bool bHasTwoValues;
        }

        public static v1v2 [] v1v2512 = new v1v2[512];

        private void setup_v1v2512()
        {
            for (int ii = 0; ii < 512; ii++)
            {

                int value1 = -1;
                int value2 = -1;
                bool bHasTwoValues = ObtainBilevelValuesFast2(ii, ref value1, ref value2);

                v1v2 v1v2instance = new v1v2();
                v1v2instance.v1 = value1;
                v1v2instance.v2 = value2;
                v1v2instance.bHasTwoValues = bHasTwoValues;
                v1v2512[ii] = v1v2instance;
               
            }

            // for (int ii = 0; ii < 512; ii++)
            // {
            //     Debug.WriteLine(string.Format("v1v2[{0}] v1 {2} v2 {2} valid {3}",
            //         string.Format("{0}", ii).PadLeft(3),
            //         string.Format("{0}", (v1v2512[ii].v1 == -1) ? "-" : string.Format("0",v1v2512[ii].v1)),
            //         string.Format("{0}", (v1v2512[ii].v2 == -1) ? "-" : string.Format("0",v1v2512[ii].v2)),
            //         string.Format("{0}", (v1v2512[ii].bHasTwoValues) ? "T" : "F")));
            // }
        } 

        private bool ObtainBilevelValuesFast4(int mask, ref int value1, ref int value2)
        {
            value1 = v1v2512[mask].v1;
            value2 = v1v2512[mask].v2;
            return v1v2512[mask].bHasTwoValues;
        }

        private bool ObtainBilevelValuesFast5(Cell cell, ref int value1, ref int value2)
        {
            int mask = ConvertMaybeToBitMask(cell.Maybe);
            value1 = v1v2512[mask].v1;
            value2 = v1v2512[mask].v2;
            return v1v2512[mask].bHasTwoValues;
        }

        private bool ObtainBilevelValuesFast6(Cell cell, ref int value1, ref int value2)
        {
            int mask = ConvertMaybeToBitMaskFast(cell.Maybe);
            value1 = v1v2512[mask].v1;
            value2 = v1v2512[mask].v2;
            return v1v2512[mask].bHasTwoValues;
        }
#endif
#if FILL_TEST
        private void FillTest()
        {
            int [] cellArray = new int[81];
            var timerObtain = new System.Diagnostics.Stopwatch();
            int iterations = 25000;

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    cellArray[jj] = -1;
                }
            }
            timerObtain.Stop();
            TimeSpan timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("loop {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                var span = new Span<int>(cellArray);
                span.Fill(-1);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("span {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            var span2 = new Span<int>(cellArray);
            for (int ii = 0; ii < iterations; ii++)
            {
                span2.Fill(-1);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("span 2 {0}", timeTakenObtain.TotalMicroseconds));
        }
#endif 
#if REF_TEST
        private bool IsSameCell(Cell cell1, Cell cell2)
        {
            return (cell1.RowAndCol == cell2.RowAndCol);
        }

        private bool IsSameCellLocation(Cell cell1, Cell cell2)
        {
            return (cell1.Location == cell2.Location);
        }

        private bool IsSameCellRef(ref Cell cell1, ref Cell cell2)
        {
            return (cell1.RowAndCol == cell2.RowAndCol);
        }

        private void RefTest()
        {
            Cell [] cellArray = new Cell[81];
            for (int ii = 0; ii <81; ii++)
            {
                cellArray[ii] = new Cell(ii);
            }

            Cell cellA1 = cellArray[0];
            Cell cellA2 = cellArray[1];
            cellA1.Maybe[0] = false;
            cellA2.Maybe[0] = false;


            var timerObtain = new System.Diagnostics.Stopwatch();
            int iterations = 10;


            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = true;
                    }
                }
            }
            timerObtain.Stop();
            TimeSpan timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("loop overhead {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = IsSameCell(cellArray[ii], cellArray[jj]);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("IsSameCell {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = IsSameCellLocation(cellArray[ii], cellArray[jj]);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("IsSameCellLocation {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = IsSameCellRef(ref cellArray[ii], ref cellArray[jj]);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("IsSameCellRef {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = IsSameCellRefLocation(ref cellArray[ii], ref cellArray[jj]);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("IsSameCellRefLocation {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        Cell cellA = cellArray[jj];
                        Cell cellB = cellArray[kk];
                        bool b = IsSameCellRefLocation(ref cellA, ref cellB);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("IsSameCellRefLocation Intermediate Cells {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                for (int jj = 0; jj < 81; jj++)
                {
                    for (int kk = 0; kk < 81; kk++)
                    {
                        bool b = (cellArray[ii].RowAndCol == cellArray[jj].RowAndCol);
                    }
                }
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("Direct {0}", timeTakenObtain.TotalMicroseconds));
        }
#endif
#if OBTAIN_BILEVEL_VALUES_TEST
        private void PerformObtainValuesTest()
        { 
            int value1 = -1;
            int value2 = -1;
            Cell cell = _cells[0];

            var timerObtain = new System.Diagnostics.Stopwatch();
            int iterations = 25000;

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValues(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            TimeSpan timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtain {0}", timeTakenObtain.TotalMicroseconds));

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast {0}", timeTakenObtain.TotalMicroseconds));
            
            int maybeMask = ConvertMaybeToBitMask(cell.Maybe);
            
            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast2(maybeMask, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast2 {0}", timeTakenObtain.TotalMicroseconds));
            
            
            
            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast3(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast3 {0}", timeTakenObtain.TotalMicroseconds));
            
            setup_v1v2512();
              
            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast4(maybeMask, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast4 {0}", timeTakenObtain.TotalMicroseconds));
            
            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast5(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast5 {0}", timeTakenObtain.TotalMicroseconds));
            
            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast6(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast6 {0}", timeTakenObtain.TotalMicroseconds));
            

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                bool bHasTwoValues = ObtainBilevelValuesFast7(cell, ref value1, ref value2);
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("timerObtainFast7 {0}", timeTakenObtain.TotalMicroseconds));
            

            timerObtain.Restart();
            for (int ii = 0; ii < iterations; ii++)
            {
                int value1X = v1v2512[maybeMask].v1;
                int value2X = v1v2512[maybeMask].v2;
                bool bHasTwoValuesX = v1v2512[maybeMask].bHasTwoValues;
            }
            timerObtain.Stop();
            timeTakenObtain = timerObtain.Elapsed;
            Debug.WriteLine(string.Format("v1v2512 {0}", timeTakenObtain.TotalMicroseconds)); 
        }
#endif         
    }
}

