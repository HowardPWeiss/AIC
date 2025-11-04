#define LOCATE_METHODS

using System;
using System.Diagnostics;
using Hello.Presentation;
using System.Text.Json.Serialization.Metadata;

#if LOCATE_METHODS
using System.Reflection;
#endif

namespace Hello.Presentation
{
    // Routines to bridge to Actions
    public partial class Actions
    {
        public string EncodeCellsAsTextPublic(int depth, Cell[] _cells, int maxWidth)
        {
            return EncodeCellsAsText(depth, _cells, maxWidth);
        }

        public bool ProcessAlternatingInferenceChainsPublic()
        {
            return ProcessAlternatingInferenceChains();
        }

        public void SetCellsPublic(Cell[] cells)
        {
            _cells = cells;
        }

        public static int counter;

#if LOCATE_METHODS
        public static void LocateMethod(MethodInfo methodInfo)
        {
            try
            {
                // Ensure the method is JIT-compiled (optional, but good practice)
                System.Runtime.CompilerServices.RuntimeHelpers.PrepareMethod(methodInfo.MethodHandle);

                IntPtr functionPointer = methodInfo.MethodHandle.GetFunctionPointer();
#if DISPLAY_MEMORY_ADDRESS
                Console.WriteLine($" Memory address of {methodInfo.Name}: 0x{functionPointer.ToInt64():X}");
#endif                
            }
            catch (Exception ex)
            {
#if DISPLAY_MEMORY_ADDRESS                
                Console.WriteLine($" LocateMethod Failed For {methodInfo.Name}");
#endif                
            }
        }

        public static void LocateMethods()
        {

            Assembly[] loadedAssemblies = AppDomain.CurrentDomain.GetAssemblies();

#if DISPLAY_MEMORY_ADDRESS
            Console.WriteLine("Assemblies loaded in the current AppDomain:");
            foreach (Assembly assembly in loadedAssemblies)
            {
                Console.WriteLine($"- {assembly.FullName}");
            }
#endif            

            Assembly assemblyAIC = Assembly.Load("AIC");
#if DISPLAY_MEMORY_ADDRESS            
            Console.WriteLine($"Methods in Assembly: {assemblyAIC.FullName}");
#endif            

            try
            {
                foreach (Type type in assemblyAIC.GetTypes())
                {
#if DISPLAY_MEMORY_ADDRESS
                    Console.WriteLine($"  Type: {type.FullName}");
#endif                    

                    // Get all methods (public, non-public, static, instance)
                    MethodInfo[] methods = type.GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static);

                    foreach (MethodInfo method in methods)
                    {
                        // // Filter out property accessors and event handlers if desired
                        // if (method.IsSpecialName && (method.Name.StartsWith("get_") || method.Name.StartsWith("set_") || method.Name.StartsWith("add_") || method.Name.StartsWith("remove_")))
                        // {
                        //     continue;
                        // }

#if DISPLAY_MEMORY_ADDRESS
                        Console.WriteLine($"    - {method.Name} ({method.ReturnType.Name})");
#endif
                        LocateMethod(method);
                    }
                }
            }
            catch (ReflectionTypeLoadException ex)
            {
#if DISPLAY_MEMORY_ADDRESS
                Console.WriteLine("Error loading types from assembly:");
                foreach (Exception loaderEx in ex.LoaderExceptions)
                {
                    Console.WriteLine($"  - {loaderEx.Message}");
                }
#endif                
            }

            // int nMethods = methodNames.Length;
            // for (int ii = 0; ii < methodNames.Length; ii++)
            // {
            //     LocateMethod(methodNames[ii]);
            // }
        }
#endif        
    }
   
    public partial class MainViewModel
    {

        private Model? theModel;
        public Actions? theActions;

        string[] gameboard = new string[] {
            "WXYZ Exemplar AIC 1 2025.06.25 2020",
            "18 6 189 1589 2 4 7 3 158",
            "5 4 189 3 7 89 2 6 18",
            "2 3 7 1568 15 568 159 189 4",
            "7 125 12 59 3 259 8 4 6",
            "6 25 3 4 8 1 59 279 57",
            "9 8 4 57 6 257 15 12 3",
            "3 12 128 1678 14 678 46 5 9",
            "148 7 5 68 9 3 46 18 2",
            "148 9 6 2 145 58 3 178 178"
        };


        public static MainViewModel? MainViewModelInstance = null;

        private bool _bRepressDebug;
        public bool bRepressDebug
        {
            get
            {
                return _bRepressDebug;
            }
            set
            {
                _bRepressDebug = value;
            }
        }

        public MainViewModel()
        {
            if (MainViewModelInstance != null)
            {
                return;
            }

            MainViewModelInstance = this;
            _bRepressDebug = true;
            theModel = new Model();
            theActions = new Actions();

#if LOCATE_METHODS
            Actions.LocateMethods();
#endif            

            Actions.LoadParameters();
            Actions.NewJournal();

#if DEBUG
            Actions.JWriteLine(string.Format("Debug Configuration {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
#else 
            Actions.JWriteLine(string.Format("Release Configuration {0}", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")));
#endif                                   

            Cell[] _cells = theModel.Cells;
            theActions.SetCellsPublic(_cells);

            ProcessGameboard(gameboard);

            int maxWidth = -1;
            for (int ii = 0; ii < 81; ii++)
            {
                if (_cells[ii].ValueCount > maxWidth)
                {
                    maxWidth = _cells[ii].ValueCount;
                }
            }

            string cellsAsText = theActions.EncodeCellsAsTextPublic(0, _cells, maxWidth);

            Debug.WriteLine(string.Format("cells as Text\n{0}\n", cellsAsText));

            bool status = theActions.ProcessAlternatingInferenceChainsPublic();

            Actions.ReportCallTracker();
        }

        private void ProcessGameboard(string[] gameboard)
        {
            int cellCount = 0;
            int counter = 1;  // first line is title
            bool newFormat;
            Cell[] _cells = theModel.Cells;

            int lastLine = 10;
            if (gameboard.Length < lastLine)
            {
                lastLine = gameboard.Length;
            }
            for (int idx = 1; idx < lastLine; idx++)
            {
                string line = gameboard[idx];

                if (counter > 0)
                {
                    // old format or new format
                    // old format - rows contain only numbers (cells have a single value) or - for empty cells]
                    // new format rows contain 9 sets of numbers separated by spaces which represent the possible values for each cell

                    newFormat = line.Contains(" ");

                    if (newFormat)
                    {
                        string[] cellValues = line.Split(' ');
                        int row = counter - 1;
                        for (int col = 0; col < 9; col++)
                        {
                            Cell theCell = _cells[9 * row + col];
                            for (int kk = 0; kk < 9; kk++)
                            {
                                string test = string.Format("{0}", kk + 1);
                                if (cellValues[col].Contains(test))
                                {
                                    theCell.Maybe[kk] = true;
                                }
                                else
                                {
                                    theCell.Maybe[kk] = false;
                                }
                            }
                        }
                    }
                    else
                    {
                        for (int jj = 0; jj < 9; jj++)
                        {
                            int value = 0;
                            try
                            {
                                string ch = line.Substring(jj, 1);
                                if (char.IsDigit(ch[0]))
                                {
                                    value = Convert.ToInt32(ch);
                                }
                            }
                            catch { }
                            _cells[cellCount].Value = value;

                            if (value != 0)
                            {
                                for (int kk = 0; kk < 9; kk++)
                                {
                                    _cells[cellCount].Maybe[kk] = (kk == (value - 1)) ? true : false;
                                }
                            }
                            cellCount++;
                        }

                    }
                }
                counter++;
            }
        }

        public void SolveClick()
        {
            Debug.WriteLine("SolveClick not implemented");
        }
        public void SimpleColoringClick()
        {
            Debug.WriteLine("SimpleColoring not implemented");
        }
        public void XWingClick()
        {
            Debug.WriteLine("XWing not implemented");
        }
        public void YWingClick()
        {
            Debug.WriteLine("YWing not implemented");
        }
        public void XYChainClick()
        {
            Debug.WriteLine("XYChain not implemented");
        }
        public void XYZWingClick()
        {
            Debug.WriteLine("XYZWing not implemented");
        }
        public void WXYZWingClick()
        {
            Debug.WriteLine("WXYZWing not implemented");
        }
        public void SwordfishClick()
        {
            Debug.WriteLine("SwordfishZWingColoring not implemented");
        }
        public void Medusa3DClick()
        {
            Debug.WriteLine("Medusa3D not implemented");
        }
        public void AlignedPairExclusionClick()
        {
            Debug.WriteLine("AlignedPairExclusion not implemented");
        }
        public void AlternatingInferenceChainsClick()
        {
            Debug.WriteLine("AlternatingInferenceChains not implemented");
        }
        public void ChuteRemotePairsClick()
        {
            Debug.WriteLine("ChuteRemotePairs not implemented");
        }

    }
    class Program
    {
        public class JitOptimizationExample
        {
            // A small, simple method that is a prime candidate for inlining
            private static int GetMultiplier()
            {
                return 5;
            }

            // A method that will be called inside a hot loop
            private static int CalculateTotal(int value)
            {
                return value * GetMultiplier();
            }

            public void OptimizedRun()
            {
                int total = 0;
                for (int i = 0; i < 1_000_000; i++)
                {
                    total += CalculateTotal(i);
                }
            }

            public void UnoptimizedRun()
            {
                int total = 0;
                for (int i = 0; i < 1_000_000; i++)
                {
                    total += i * 5;
                }
            }
            public static void JitOptimizationTest()
            {
                JitOptimizationExample jitOptimizationExample = new JitOptimizationExample();

                Stopwatch sw = new Stopwatch();
                sw.Start();
                Console.WriteLine("Optimized");
                TimeSpan preOptimized = sw.Elapsed;
                jitOptimizationExample.OptimizedRun();
                TimeSpan postOptimized = sw.Elapsed;
                Console.WriteLine("Unoptimized");
                TimeSpan preUnoptimized = sw.Elapsed;
                jitOptimizationExample.UnoptimizedRun();
                TimeSpan postUnoptimized = sw.Elapsed;
                sw.Stop();

                Console.WriteLine(string.Format("preOptimized {0} postOptimized {1} Duration {2}",
                    preOptimized.TotalMicroseconds,
                    postOptimized.TotalMicroseconds,
                    (postOptimized - preOptimized).TotalMicroseconds));
                Console.WriteLine(string.Format("preUnotimized {0} postUnoptimized {1} Duration {2}",
                    preUnoptimized.TotalMicroseconds,
                    postUnoptimized.TotalMicroseconds,
                    (postUnoptimized - preUnoptimized).TotalMicroseconds));

            }
        }

        static void Main(string[] args)
        {
            //MultipleAsyncTasksClass.MultipleAsyncTasks().Wait();

            Debug.WriteLine("Hello, World From AIC!");
            Console.WriteLine(string.Format("{0} args", args.Length));
            for (int ii = 0; ii < args.Length; ii++)
            {
                Console.WriteLine(string.Format("args[{0}]: {1}", ii, args[ii]));
            }

            int localCounter = -1;
            try
            {
                localCounter = Convert.ToInt32(args[0]);
            }
            catch (Exception ex)
            {
            }

            // for (int ii = 0; ii < 20; ii++)
            // {
            //     JitOptimizationExample.JitOptimizationTest();
            // }

            Actions.counter = localCounter;
            // run AIC in isolation
            //
            // 1) initialize cell array
            // 2) call public bool ProcessAlternatingInferenceChains()
            // 3) report updated cell array
            //
            // probably need to call 
            // Actions.NewJournal();
            // Actions.LoadParameters();
            // InitializeEnableDisable();
            // Initialize BLC
            // add parameters.txt
            //
            // NB: This is a console application and should run on both Linux and Windows 11
            //
            // To create this application, entire .cs files were copied from Hello_New when
            // only a class definition or a subset of the methods are needed
            //
            // Since the unneeded methods willl neverbe called, they do not create a 
            // problem which needs to be solved
            //
            // the purpose of this exercise is to determine what, if antyhing, can be done to speed
            // up AIC
            // 
            // Thoughts:
            // Allocate StrongWeakElements and StrongWeakLists from pool to avoid memory allocation
            // and deallocation overhead.  Before investing a lot of effort in this, we should
            // determine when minor and major faults are occurring in the current implementation
            // - in particular, do the occur before any iteration? what iteration(s) do they
            // occur in.  Assumption: removing faults (particularly major faults which require disk
            // access to load a page into memoMainViewModel theMainViewModel = new MainViewModel();ry) cause execution delays
            //
            // TBD: Check with GC allows fixing heap pages in memory

              MainViewModel theMainViewModel = new MainViewModel();

            

        }
    }
}