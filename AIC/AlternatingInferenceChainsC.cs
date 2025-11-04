#define SYNCHRONOUS
//#define ASYNCHRONOUS
//#define IN_MEMORY
using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {

        private static bool bDoTellAICC = false;
        private static bool bDoTellAICC1 = false;
        private static bool bDoTellAICC2 = false;
        private static bool bDoTellAICC3 = false;
        private static bool bDoTellAICC4 = false;
        private static bool bDoTellAICC5 = false;      // Test Equivalence
        private static bool bDoTellAICC6 = false;      // see Duplicate Hash
        private static bool bDoTellAICC7 = false;      // see Duplicate Terminated Hash
        private static bool bDoTellAICC8 = false;      // display lastCellLinkXStrongWeak before CanConcatenate
        private static bool bDoTellAICC9 = false;      // display StartCellLinkXChain for selected Chains if bDoTellAICC13
        private static bool bDoTellAICC10 = false;      // display CandidateList
        private static bool bDoTellAICC11 = false;      // see all cell match state tests

#if FOUND_CHAIN
        private static int foundChainCount = 0;
        private static int foundChainMaxLength = -1;

        private const int maxLengthHistogramSize = 25;

        private static int [] foundChainBySize = new int[maxLengthHistogramSize];

        private static HashSet<string> foundChainHash = new HashSet<string>();

        private static HashSet<string> terminatedChainHash = new HashSet<string>();
        private int totalTerminatedChains = 0;
#endif        

#if STOP_AT_BILVEL        // true to stop chain formation whenever a bilevel cell link is added
        private bool bStopAtBilevel = true;
#endif
        private void PrepChainFinding()
        {
            TrackCall("PrepChainFinding");
#if FOUND_CHAIN            
            terminatedChainHash = new HashSet<string>();
            totalTerminatedChains = 0;
#endif            
            NewBilevelChains();
        }
        
        // do FirstCell, SecondCell, Value1 and Value2 match   
        private bool CellLinkXAlreadyInChain(int depth, int cellLinkXLink, StrongWeakList cellLinkXChain, List<CellLinkX> cellLinkXs)
        {
            TrackCall("CellLinkXAlreadyInChain");
            string stringDepth = EncodeDepth(depth);
            if (cellLinkXChain.Count == 0)
            {
                return false;
            }
            CellLinkX cellLinkX = cellLinkXs[cellLinkXLink];
           
            for (int ii = 0; ii < cellLinkXChain.Count; ii++)
            {
                
                // that is FirstCell, SecondCell, Value1 and Value2 match 
                CellLinkX testCellLinkX = cellLinkXs[cellLinkXChain[ii].Value];
                bool bEquivalent = 
                    (cellLinkX.FirstCell.Location == testCellLinkX.FirstCell.Location) &&
                    (cellLinkX.SecondCell.Location == testCellLinkX.SecondCell.Location) &&
                    (cellLinkX.Value1 == testCellLinkX.Value1) &&
                    (cellLinkX.Value2 == testCellLinkX.Value2);

                if (bDoTellAICC5)
                {
                    JWriteLine(string.Format("{0} Test Equivalence {1} Index {2} {3} Index {4} {5}",
                        stringDepth,
                        bEquivalent ? "Equivalent" : "Different",
                        cellLinkXLink,
                        EncodeCellLinkX(cellLinkX),
                        cellLinkXChain[ii],
                        EncodeCellLinkX(testCellLinkX)));
                }
                
                if (bEquivalent)
                {
                    return true;
                }
            }
            return false;
        }

        private Cell CellFromCellLinkX(CellLinkX cellLinkX)
        {
            TrackCall("CellFromCellLinkX");
            return (cellLinkX.Direction == 0) ? cellLinkX.SecondCell : cellLinkX.FirstCell;
        }

        private Cell FirstCellFromCellLinkX(CellLinkX cellLinkX)
        {
            TrackCall("FirstCellFromCellLinkX");
            return (cellLinkX.Direction == 0) ? cellLinkX.FirstCell : cellLinkX.SecondCell;
        }
        
        
        private int ValueFromCellLinkX(CellLinkX cellLinkX)
        {
            TrackCall("ValueFromCellLinkX");
            if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                (cellLinkX.CellLinkClass == CellLinkClass.Multilevel))
            {
                return  (cellLinkX.Direction == 0) ? cellLinkX.Value2 : cellLinkX.Value1;
            }
            return cellLinkX.Value1;
        }

        private int FirstValueFromCellLinkX(CellLinkX cellLinkX)
        {
            TrackCall("FirstValueFromCellLinkX");
            
            if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                (cellLinkX.CellLinkClass == CellLinkClass.Multilevel))
            {
                return  (cellLinkX.Direction == 0) ? cellLinkX.Value1 : cellLinkX.Value2;
            }
            return cellLinkX.Value1;
        }


        // same cell, different values       
        private bool SameCellDifferentValueInChain(int depth, int cellLinkXLink, StrongWeakList cellLinkXChain, List<CellLinkX> cellLinkXs)
        {
            TrackCall("SameCellDifferentValueInChain");
            string stringDepth = EncodeDepth(depth);
            if (cellLinkXChain.Count == 0)
            {
                return false;
            }
            CellLinkX cellLinkX = cellLinkXs[cellLinkXLink];
            Cell theCell = CellFromCellLinkX(cellLinkX);
            int cellValue = ValueFromCellLinkX(cellLinkX);
           
            for (int ii = 0; ii < cellLinkXChain.Count; ii++)
            {
                // that is FirstCell, SecondCell, Value1 and Value2 match 
                CellLinkX testCellLinkX = cellLinkXs[cellLinkXChain[ii].Value];
                Cell testFirstCell = FirstCellFromCellLinkX(testCellLinkX);
                
                // Does the cell we are adding appear as the first cell in an existing link
                if (testFirstCell.Location == theCell.Location)
                {
                    // yes it does
                    // obtain the value for that cell in the chain
                    int testFirstValue = FirstValueFromCellLinkX(cellLinkX);

                    bool bSameCellDifferentValue = (cellValue != testFirstValue);

                    if (ii == 0)
                    {
                        if (bDoTellAICC2)
                        {
                            JWriteLine(string.Format("{0} Loop", stringDepth));
                        }
                        return false;
                    }
                 
                    if (bSameCellDifferentValue)
                    {
                        if (bDoTellAICC1)
                        {
                            JWriteLine(string.Format("{0}", EncodeCellLinkXChainByLink(depth, cellLinkXChain, cellLinkXs)));
                            JWriteLine(string.Format("{0}{1}", stringDepth, EncodeStrongWeakList(cellLinkXChain, cellLinkXs)));
                            JWriteLine(string.Format("{0} Test Index {1} {2} Index {3} {4}",
                                stringDepth,
                                cellLinkXLink,
                                EncodeCellLinkX(cellLinkX), 
                                cellLinkXChain[ii],
                                EncodeCellLinkX(testCellLinkX)));
                        }
                        if (bDoTellAICC2)
                        {
                            JWriteLine(string.Format("{0} SameCellDifferentValue {1} {2} Value {3} Test {4}",
                                stringDepth, theCell.Location, theCell.RowAndCol, cellValue, testFirstValue));
                        }
                        return true;
                    }
                }
            }
            return false;
        }

        public static string journalFile = "journal.txt";
        public static string journal2File = "journal2.txt";
#if SYNCHRONOUS

        public static void NewJournal()
        {
            TrackCall("NewJournal");
            File.Delete(journalFile);
            File.Delete(journal2File);
        }

        public static void JWrite(string message)
        {
            TrackCall("JWrite");

            //Debug.Write(message);
            File.AppendAllText(journalFile, message);
        }

        public static void JWriteLine(string message)
        {
            TrackCall("JWriteLine");
            //Debug.WriteLine(message);
            File.AppendAllText(journalFile, message + "\n");
        }

        public static void JWriteLineJournalOnly(string message)
        {
            TrackCall("JWriteLineJournalOnly");
            File.AppendAllText(journalFile, message + "\n");
        }

        public static void J2Write(string message)
        {
            TrackCall("J2Write");

            //Debug.Write(message);
            File.AppendAllText(journal2File, message);
        }

        public static void J2WriteLine(string message)
        {
            TrackCall("J2WriteLine");
            //Debug.WriteLine(message);
            File.AppendAllText(journal2File, message + "\n");
        }

        public static void J2WriteLineJournalOnly(string message)
        {
            TrackCall("J2WriteLineJournalOnly");
            File.AppendAllText(journal2File, message + "\n");
        }
    public static void FlushJournal(){}
    public static void FlushJournal2(){}

#endif
#if ASYNCHRONOUS

        private static StreamWriter JournalFileStream;
        private static StreamWriter Journal2FileStream;        
   

        public static void NewJournal()
        {
            // Create new file
            JournalFileStream = new StreamWriter(journalFile, false); 
            Journal2FileStream = new StreamWriter(journalFile, false);             
        }

        public static void JWrite(string message)
        {
            TrackCall("JWrite");

            //Debug.Write(message);
            JournalFileStream.WriteAsync(message);
        }

        public static void JWriteLine(string message)
        {
            TrackCall("JWrite");

            //Debug.Write(message);
            JournalFileStream.WriteAsync(message +'\n');
        }

        public static void JWriteLineJournalOnly(string message)
        {
            TrackCall("JWriteLineJournalOnly");
            JournalFileStream.WriteAsync(message + '\n');
        }

        public static void J2Write(string message)
        {
            TrackCall("J2Write");

            //Debug.Write(message);
            Journal2FileStream.WriteAsync(message);
        }

        public static void J2WriteLine(string message)
        {
            TrackCall("J2Write");

            //Debug.Write(message);
            Journal2FileStream.WriteAsync(message +'\n');
        }

        public static void J2WriteLineJournalOnly(string message)
        {
            TrackCall("J2WriteLineJournalOnly");
            Journal2FileStream.WriteAsync(message + '\n');
        }
        
        public static void FlushJournal(){}
        public static void FlushJournal2(){}

#endif
#if IN_MEMORY
        private static List<string> journalStrings;
        private static List<string> journal2Strings;


        public static void NewJournal()
        {
            journalStrings = new List<string>(10000);
            journal2Strings = new List<string>(10000);
            File.Delete(journalFile);
            File.Delete(journal2File);
        }
        
        public static void JWrite(string message)
        {
            TrackCall("JWrite");

            //Debug.Write(message);
            journalStrings.Add(message);;
        }

        public static void JWriteLine(string message)
        {
            TrackCall("JWrite");

            //Debug.Write(message);
            //JournalFileStream.WriteAsync(message +'\n');
            journalStrings.Add(message);
            journalStrings.Add("\n");
        }

        public static void JWriteLineJournalOnly(string message)
        {
            TrackCall("JWriteLineJournalOnly");
            //JournalFileStream.WriteAsync(message + '\n');
            journalStrings.Add(message);
            journalStrings.Add("\n");
        }

        public static void FlushJournal()
        {
            TrackCall("FlushJournal");
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int ii = 0; ii < journalStrings.Count; ii++)
            {
                File.AppendAllText(journalFile, journalStrings[ii]);
            }

            stopWatch.Stop();
            // Get the elapsed time as a TimeSpan value.
            TimeSpan ts = stopWatch.Elapsed;
            File.AppendAllText(journalFile, string.Format("WriteJournal {0} microseconds", ts.TotalMicroseconds.ToString()));
        }


        public static void J2Write(string message)
        {
            TrackCall("J2Write");

            //Debug.Write(message);
            journal2Strings.Add(message);;
        }

        public static void J2WriteLine(string message)
        {
            TrackCall("J2WriteLine");

            //Debug.Write(message);
            //JournalFileStream.WriteAsync(message +'\n');
            journal2Strings.Add(message);
            journal2Strings.Add("\n");
        }

        public static void J2WriteLineJournalOnly(string message)
        {
            TrackCall("J2WriteLineJournalOnly");
            //JournalFileStream.WriteAsync(message + '\n');
            journal2Strings.Add(message);
            journal2Strings.Add("\n");
        }

        public static void FlushJournal2()
        {
            TrackCall("FlushJournal2");
            Stopwatch stopWatch = new Stopwatch();
            stopWatch.Start();

            for (int ii = 0; ii < journal2Strings.Count; ii++)
            {
                File.AppendAllText(journal2File, journal2Strings[ii]);
            }

            stopWatch.Stop();
            // Get the elapsed time as a TimeSpan value.
            TimeSpan ts = stopWatch.Elapsed;
            File.AppendAllText(journalFile, string.Format("WriteJournal2 {0} microseconds", ts.TotalMicroseconds.ToString()));
        }
#endif

#if NOT_PRE_ENCODE
        private string EncodeStrongWeakList(StrongWeakList strongWeakList, List<CellLinkX> cellLinkXs)
        {
#endif
#if !NOT_PRE_ENCODE
        private string EncodeStrongWeakListOld(StrongWeakList strongWeakList, List<CellLinkX> cellLinkXs)
        {
#endif
            TrackCall("EncodeStrongWeakListOld");

            StringBuilder sb = new StringBuilder();
            sb.Append(EncodeStrongWeakType(strongWeakList.StrongWeak));
            for (int ii = 0; ii < strongWeakList.Count; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[strongWeakList[ii].Value];
                Cell firstCell = FirstCellFromCellLinkX(cellLinkX);
                Cell secondCell = CellFromCellLinkX(cellLinkX);
                int initialValue = FirstValueFromCellLinkX(cellLinkX);
                int finalValue = ValueFromCellLinkX(cellLinkX);
                StrongWeakType strongWeakType = StrongWeakTypeFromStrongWeakList(strongWeakList, ii);

                // we encode the first link differently
                if (ii == 0)
                {
                    if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                        (cellLinkX.CellLinkClass == CellLinkClass.Multilevel) ||
                        (cellLinkX.CellLinkClass == CellLinkClass.Strong)
                        )
                    {
                        string appendString = string.Format("{0}-[{1}-{1}]-{2}",
                            (strongWeakType == StrongWeakType.Strong) ?
                                string.Format("not{0}", finalValue) : initialValue,
                            firstCell.RowAndCol.Substring(1, 2),
                            (strongWeakType == StrongWeakType.Weak) ?
                                string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                        sb.Append(appendString);
                    }
                    else if ((cellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                             (cellLinkX.CellLinkClass == CellLinkClass.Weak))
                    {
                        string appendString = string.Format("{0}-[{1}-{2}]-{3}",
                            (strongWeakType == StrongWeakType.Strong) ?
                                string.Format("not{0}", finalValue) : initialValue,
                            firstCell.RowAndCol.Substring(1, 2),
                            secondCell.RowAndCol.Substring(1, 2),
                            (strongWeakType == StrongWeakType.Weak) ?
                                string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                        sb.Append(appendString);
                    }
                }
                else
                {
                    if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                        (cellLinkX.CellLinkClass == CellLinkClass.Multilevel) ||
                        (cellLinkX.CellLinkClass == CellLinkClass.Strong))
                    {
                        string appendString = string.Format("-[{0}-{0}]-{1}",
                            secondCell.RowAndCol.Substring(1, 2),
                            (strongWeakType == StrongWeakType.Weak) ?
                                string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                        sb.Append(appendString);
                    }
                    else if ((cellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                             (cellLinkX.CellLinkClass == CellLinkClass.Weak))
                    {
                        string appendString = string.Format("-[{0}-{1}]-{2}",
                            firstCell.RowAndCol.Substring(1, 2),
                            secondCell.RowAndCol.Substring(1, 2),
                            (strongWeakType == StrongWeakType.Weak) ?
                                string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                        sb.Append(appendString);
                    }
                }
            }

            string encoded = sb.ToString();
            return encoded;
        }

#if !NOT_PRE_ENCODE

       private string EncodeStrongWeakList(StrongWeakList strongWeakList, List<CellLinkX> cellLinkXs)
        {
            TrackCall("EncodeStrongWeakList");

            StringBuilder sb = new StringBuilder();
            sb.Append(EncodeStrongWeakType(strongWeakList.StrongWeak));
            for (int ii = 0; ii < strongWeakList.Count; ii++)
            {
                CellLinkX cellLinkX = cellLinkXs[strongWeakList[ii].Value];
                Cell firstCell = FirstCellFromCellLinkX(cellLinkX);
                Cell secondCell = CellFromCellLinkX(cellLinkX);
                int initialValue = FirstValueFromCellLinkX(cellLinkX);
                int finalValue = ValueFromCellLinkX(cellLinkX);
                StrongWeakType strongWeakType = StrongWeakTypeFromStrongWeakList(strongWeakList, ii);
                string appendString = "";

                // // we encode the first link differently
                // if (ii == 0)
                // {
                //     appendString =
                //         (strongWeakType == strongWeakType.Strong) ?
                //             cellLinkX.DescriptionStrongFirstCell :
                //             cellLinkX.DescriptionWeakFirstCel;
                // }
                // else
                // {
                //     appendString =
                //         (strongWeakType == strongWeakType.Strong) ?
                //             cellLinkX.DescriptionStrong :
                //             cellLinkX.DescriptionWeak;
                // }
                // sb.Append(appendString);

                sb.Append(
                    (ii == 0)
                        ? ((strongWeakType == StrongWeakType.Strong)
                           ? cellLinkX.DescriptionStrongFirstCell
                           : cellLinkX.DescriptionWeakFirstCell)
                        : ((strongWeakType == StrongWeakType.Strong)
                           ? cellLinkX.DescriptionStrong
                           : cellLinkX.DescriptionWeak)); 
            }

            string encoded = sb.ToString();
            // string old = EncodeStrongWeakListOld(strongWeakList, cellLinkXs);
            // if (encoded != old)
            // { 
            // }
            return encoded;
        }

        private void EncodeCellLinkXDescriptions(CellLinkX cellLinkX)
        {
            TrackCall("EncodeCellLinkXDescriptions");
            Cell firstCell = FirstCellFromCellLinkX(cellLinkX);
            Cell secondCell = CellFromCellLinkX(cellLinkX);
            int initialValue = FirstValueFromCellLinkX(cellLinkX);
            int finalValue = ValueFromCellLinkX(cellLinkX);

            for (int sw = 0; sw < 2; sw++)
            {
                StrongWeakType strongWeakType = (sw == 0) ? StrongWeakType.Strong : StrongWeakType.Weak;
                string encodedFirst = "";
                string encoded = "";

                // generate first cell strings
                if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                    (cellLinkX.CellLinkClass == CellLinkClass.Multilevel) ||
                    (cellLinkX.CellLinkClass == CellLinkClass.Strong)
                    )
                {
                    encodedFirst = string.Format("{0}-[{1}-{1}]-{2}",
                        (strongWeakType == StrongWeakType.Strong) ?
                            string.Format("not{0}", finalValue) : initialValue,
                        firstCell.RowAndCol.Substring(1, 2),
                        (strongWeakType == StrongWeakType.Weak) ?
                            string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                }
                else if ((cellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                            (cellLinkX.CellLinkClass == CellLinkClass.Weak))
                {
                    encodedFirst = string.Format("{0}-[{1}-{2}]-{3}",
                        (strongWeakType == StrongWeakType.Strong) ?
                            string.Format("not{0}", finalValue) : initialValue,
                        firstCell.RowAndCol.Substring(1, 2),
                        secondCell.RowAndCol.Substring(1, 2),
                        (strongWeakType == StrongWeakType.Weak) ?
                            string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);

                }

                // not first cell strings
                if ((cellLinkX.CellLinkClass == CellLinkClass.Bilevel) ||
                    (cellLinkX.CellLinkClass == CellLinkClass.Multilevel) ||
                    (cellLinkX.CellLinkClass == CellLinkClass.Strong))
                {
                    encoded = string.Format("-[{0}-{0}]-{1}",
                        secondCell.RowAndCol.Substring(1, 2),
                        (strongWeakType == StrongWeakType.Weak) ?
                            string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                }
                else if ((cellLinkX.CellLinkClass == CellLinkClass.Bilocation) ||
                            (cellLinkX.CellLinkClass == CellLinkClass.Weak))
                {
                    encoded = string.Format("-[{0}-{1}]-{2}",
                        firstCell.RowAndCol.Substring(1, 2),
                        secondCell.RowAndCol.Substring(1, 2),
                        (strongWeakType == StrongWeakType.Weak) ?
                            string.Format("not{0}", /*initialValue*/ finalValue) : finalValue);
                }
                if (sw == 0)
                {
                    cellLinkX.DescriptionStrongFirstCell = encodedFirst;
                    cellLinkX.DescriptionStrong = encoded;
                }
                else
                {
                    cellLinkX.DescriptionWeakFirstCell = encodedFirst;
                    cellLinkX.DescriptionWeak = encoded;
                }
            }
        }
       

        private void DisplayCellLinkXDescriptions(CellLinkX cellLinkX)
        {
            JWriteLine(string.Format(" DescriptionStrongFirstCell {0}", cellLinkX.DescriptionStrongFirstCell));
            JWriteLine(string.Format("   DescriptionWeakFirstCell {0}", cellLinkX.DescriptionWeakFirstCell));
            JWriteLine(string.Format("          DescriptionStrong {0}", cellLinkX.DescriptionStrong));
            JWriteLine(string.Format("            DescriptionWeak {0}", cellLinkX.DescriptionWeak));
        }
#endif

        private static string EncodeListOfInt(List<int> listOfInt)
        {
            TrackCall("EncodeListOfInt");
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < listOfInt.Count; ii++)
            {
                sb.Append(string.Format(" {0}", string.Format("{0}", listOfInt[ii]).PadLeft(3)));
            }

            string encoded = sb.ToString();
            return encoded;
        }


        private string EncodeListOfStrongWeakElements(List<StrongWeakElement> listOfStrongWeakElements)
        {
            TrackCall("EncodeListOfStrongWeakElements");
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < listOfStrongWeakElements.Count; ii++)
            {
                sb.Append(string.Format(" {0}", string.Format("{0}",listOfStrongWeakElements[ii].Value).PadLeft(3)));
            }

            string encoded = sb.ToString();
            return encoded;
        }

        private string EncodeCellLinkXChainByLink(int depth, StrongWeakList cellLinkXChain, List <CellLinkX> cellLinkXs)
        {
            TrackCall("EncodeCellLinkXChainByLink");
            string stringDepth = EncodeDepth(depth);
            StringBuilder sb = new StringBuilder();
            for (int ii = 0; ii < cellLinkXChain.Count; ii++)
            {
                sb.AppendLine(string.Format("{0}Link[{1}] Index {2} {3}", 
                    stringDepth,
                    ii,
                    cellLinkXChain[ii],
                    EncodeCellLinkX(cellLinkXs[cellLinkXChain[ii].Value])));
            }
            return sb.ToString();
        }
        private StrongWeakType StrongWeakTypeFromStrongWeakList(StrongWeakList strongWeakList, int index)
        {
            TrackCall("StrongWeakTypeFromStrongWeakList");
            return strongWeakList.StrongWeakTypeFromIndex(index);
        } 

        private string EncodeStrongWeakType(StrongWeakType strongWeakType)
        {
            TrackCall("EncodeStrongWeakType");
            string encodedStrongWeakType = (strongWeakType == StrongWeakType.Strong) ? " S " : " W ";
            return encodedStrongWeakType;
        }
    }
}
