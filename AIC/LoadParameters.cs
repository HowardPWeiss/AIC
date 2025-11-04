using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;
using System.IO;


namespace Hello.Presentation
{
    public partial class Actions
    {
        private static string _fileName;

        private static bool bDebugLoadParameters = false;

        public static int [] desiredLinks = new int [0];

        private static void ReportBool(string name, bool value, bool wasValue)
        {
            if (bDebugLoadParameters)
            {
                JWriteLine(string.Format("{0} now {1} was {2}", name, value, wasValue));
            }
        }

        private static void ReportString(string name, string value, string wasValue)
        {
            if (bDebugLoadParameters)
            {
                JWriteLine(string.Format("{0} now {1} was {2}", name, value, wasValue));
            }
        }


        public static void LoadParameters()
        {
            _fileName = "";
            var lines = File.ReadLines("parameters.txt");
            foreach (string line in lines)
            {
                //Debug.WriteLine(line);
                if (line.StartsWith("//"))
                {
                List<int> indices = new List<int>();    continue;
                }
                if (line == "")
                {
                    continue;
                }
                string[] subs = line.Split(',');

                switch (subs[0])
                {
                    case "filename":
                    case "fileName":
                        string[] elements = subs[1].Split('"');
                        string wasFileName = _fileName;
                        _fileName = elements[1];
                        ReportString(subs[0], _fileName, wasFileName);
                        break;
                    case "bDoTellAIC5":
                        bool wasbDoTellAIC5 = bDoTellAIC5;
                        bDoTellAIC5 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellAIC5, wasbDoTellAIC5);
                        break;
                    case "bAddBilevelCellsToCellLinkXs":
                        bool wasbAddBilevelCellsToCellLinkXs = bAddBilevelCellsToCellLinkXs;
                        bAddBilevelCellsToCellLinkXs = (subs[1] == " true");
                        ReportBool(subs[0], bAddBilevelCellsToCellLinkXs, wasbAddBilevelCellsToCellLinkXs);
                        break;
                    case "bDoTellAIC6":
                        bool wasbDoTellAIC6 = bDoTellAIC6;
                        bDoTellAIC6 = (subs[1] == " true"); ;
                        ReportBool(subs[0], bDoTellAIC6, wasbDoTellAIC6);
                        break;
                    case "bAddMultilevelCellsToCellLinkXs":
                        bool wasbAddMultilevelCellsToCellLinkXs = bAddMultilevelCellsToCellLinkXs;
                        bAddMultilevelCellsToCellLinkXs = (subs[1] == " true");
                        ReportBool(subs[0], bAddMultilevelCellsToCellLinkXs, wasbAddMultilevelCellsToCellLinkXs);
                        break;
                    case "bDoTellAICC8":
                        // bDoTellAICC8 - display lastCellLinkXStrongWeak before CanConcatenate
                        bool wasbDoTellAICC8 = bDoTellAICC8;
                        bDoTellAICC8 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellAICC8, wasbDoTellAICC8);
                        break;
                    case "bDoTellAICC10":
                        // bDoTellAICC10 - display candidate list
                        bool wasbDoTellAICC10 = bDoTellAICC10;
                        bDoTellAICC10 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellAICC10, wasbDoTellAICC10);
                        break;
                    case "bDebugLoadParameters":
                        bool wasbDebugLoadParameters = bDebugLoadParameters;
                        bDebugLoadParameters = (subs[1] == " true");
                        ReportBool(subs[0], bDebugLoadParameters, wasbDebugLoadParameters);
                        break;
                    case "bDoTellAICA":
                        // bDoTellAICA - display CellLinkXsorted in journal
                        bool wasbDoTellAICA = bDoTellAICA;
                        bDoTellAICA = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellAICA, wasbDoTellAICA);
                        break;
                    case "bDoTellAICC11":
                        // bDoTellAICC11 - report same cell different  value
                        bool wasbDoTellAICC11 = bDoTellAICC11;
                        bDoTellAICC11 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellAICC11, wasbDoTellAICC11);
                        break;
                    case "bDoTellEBC3":
                        // bDoTellEBC3 - display bilevel chains
                        bool wasbDoTellEBC3 = bDoTellEBC3;
                        bDoTellEBC3 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellEBC3, wasbDoTellEBC3);
                        break;
                    case "bDisplayListsPerIteration":
                        // bDisplayLIstsPerIteration - display StrongWeakLists each iteration
                        bool wasbDisplayListsPerIteration = bDisplayListsPerIteration;
                        bDisplayListsPerIteration = (subs[1] == " true");
                        ReportBool(subs[0], bDisplayListsPerIteration, wasbDisplayListsPerIteration);
                        break;
                    case "bCheckSameCellDifferentValueInChain":
                        // bCheckSameCellDifferentValueInChain - look for conflicts/contradiction
                        bool wasbCheckSameCellDifferentValueInChain = bCheckSameCellDifferentValueInChain;
                        bCheckSameCellDifferentValueInChain = (subs[1] == " true");
                        ReportBool(subs[0],
                            bCheckSameCellDifferentValueInChain,
                            wasbCheckSameCellDifferentValueInChain);
                        break;
                    case "bCreateBilevelStartOnly":
                        // bCreateBilevelStartOnly - only create chains that start with a bilevel cell
                        bool wasbCreateBilevelStartOnly = bCreateBilevelStartOnly;
                        bCreateBilevelStartOnly = (subs[1] == " true");
                        ReportBool(subs[0],
                            bCreateBilevelStartOnly,
                            wasbCreateBilevelStartOnly);
                        break;
                    case "bWeakLinkStartsEndwithBilevel":
                        // bWeakLinkStartsEndwithBilevel - weak link must start end with a bilevel cell
                        bool wasbWeakLinkStartsEndwithBilevel = bWeakLinkStartsEndwithBilevel;
                        bWeakLinkStartsEndwithBilevel = (subs[1] == " true");
                        ReportBool(subs[0],
                            bWeakLinkStartsEndwithBilevel,
                            wasbWeakLinkStartsEndwithBilevel);
                        break;
                    case "bDebugVersion4":
                        // bDebugVersion4 - display verbose information on dictionary usage in add
                        bool wasbDebugVersion4 = bDebugVersion4;
                        bDebugVersion4 = (subs[1] == " true");
                        ReportBool(subs[0], bDebugVersion4, wasbDebugVersion4);
                        break;
                    case "bCheckBilevelForContradiction":
                        // bCheckBilevelForContradiction - check other value for bilevel loops
                        bool wasbCheckBilevelForContradiction = bCheckBilevelForContradiction;
                        bCheckBilevelForContradiction = (subs[1] == " true");
                        ReportBool(subs[0], bCheckBilevelForContradiction, wasbCheckBilevelForContradiction);
                        break;
                    case "bDisplayContradictions":
                        // bDisplayContradictions - display contradictions when found 
                        bool wasbDisplayContradictions = bDisplayContradictions;
                        bDisplayContradictions = (subs[1] == " true");
                        ReportBool(subs[0], bDisplayContradictions, wasbDisplayContradictions);
                        break;
                    case "bDoTellC":
                        // bDoTellC -  
                        bool wasbDoTellC = bDoTellC;
                        bDoTellC = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellC, wasbDoTellC);
                        break;
                    case "bDoTellC1":
                        // bDoTellC1 -  
                        bool wasbDoTellC1 = bDoTellC1;
                        bDoTellC1 = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellC1, wasbDoTellC1);
                        break;
                    case "bDoTellD":
                        // bDoTellD -  
                        bool wasbDoTellD = bDoTellD;
                        bDoTellD = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellD, wasbDoTellD);
                        break;
                    case "bDoTellY":
                        // bDoTellY -  
                        bool wasbDoTellY = bDoTellY;
                        bDoTellY = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellY, wasbDoTellY);
                        break;
                    case "bDoTellI":
                        // bDoTellI -  
                        bool wasbDoTellI = bDoTellI;
                        bDoTellI = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellI, wasbDoTellI);
                        break;
                    case "bDoTellO":
                        // bDoTellO -  
                        bool wasbDoTellO = bDoTellO;
                        bDoTellO = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellO, wasbDoTellO);
                        break;
                    case "bDoTellQ":
                        // bDoTellQ -  
                        bool wasbDoTellQ = bDoTellQ;
                        bDoTellQ = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellQ, wasbDoTellQ);
                        break;
                    case "bDoTellS":
                        // bDoTellS -  
                        bool wasbDoTellS = bDoTellS;
                        bDoTellS = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellS, wasbDoTellS);
                        break;
                    case "bDoTellXYChain":
                        // bDoTellXYChain -  
                        bool wasbDoTellXYChain = bDoTellXYChain;
                        bDoTellXYChain = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellXYChain, wasbDoTellXYChain);
                        break;
                   case "bDoTellFPL":
                        // bDoTellFPL -  
                        bool wasbDoTellFPL = bDoTellFPL;
                        bDoTellFPL = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellFPL, wasbDoTellFPL);
                        break; 
                  case "bDoTellCB":
                        // bDoTellFPL -  
                        bool wasbDoTellCB = bDoTellCB;
                        bDoTellCB = (subs[1] == " true");
                        ReportBool(subs[0], bDoTellCB, wasbDoTellCB);
                        break;                                                               
                }
            }
        }
        public static string GetFileName()
        {
            return _fileName;
        }
    }
}
