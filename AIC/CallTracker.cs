using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        // keep track of how many times routines are called
        public static Dictionary<string, int> callTracker = new Dictionary<string, int>();

        public void InitializeCallTracker()
        {
            callTracker = new Dictionary<string, int>();
        }

        public static bool _bTrackCallEnabled = true;
        public static void SetTrackCallEnabled(bool bTrackCallEnabled)
        {
            _bTrackCallEnabled = bTrackCallEnabled;
        }

        public static void TrackCall(string routineName)
        {
            if (_bTrackCallEnabled)
            {
                if (callTracker.ContainsKey(routineName))
                {
                    callTracker[routineName]++;
                    return;
                }

                callTracker.Add(routineName, 1);
            }
        }

        public static void ReportCallTracker()
        {
            List<string> routineNames = new List<string>();

            int maxRoutineNameLength = -1;
            int maxCountLength = -1;
            foreach (KeyValuePair<string, int> entry in callTracker)
            {
                routineNames.Add(entry.Key);
                if (entry.Key.Length > maxRoutineNameLength)
                {
                    maxRoutineNameLength = entry.Key.Length;
                }
                string encodeCount = string.Format("{0}", entry.Value);
                if (encodeCount.Length > maxCountLength)
                {
                    maxCountLength = encodeCount.Length;
                }
            }

            List<string> routineNamesSorted = routineNames.OrderBy(o => o).ToList();

            JWriteLine("\n>>>>> CallTracker Start <<<<<\n");

            for (int ii = 0; ii < routineNamesSorted.Count; ii++)
            {
                JWriteLine(string.Format("{0} calls {1}",
                    routineNamesSorted[ii].PadLeft(maxRoutineNameLength),
                    string.Format("{0}", callTracker[routineNamesSorted[ii]]).PadLeft(maxCountLength)));
            }

            JWriteLine("\n>>>>> CallTracker End <<<<<\n");

            FlushJournal();
            FlushJournal2();
        }
    }
}
