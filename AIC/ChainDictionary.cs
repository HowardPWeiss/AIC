using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public class HashChains
        {
            public static HashSet<string> chainKeys;
            
            public HashChains()
            {
                chainKeys = new HashSet<string>();
            }

            public static int ChainsHashed = 0;
            public static int ChainsUnique = 0;
            
            public static bool HashTheChain(string hashKey)
            {
                ChainsHashed++;
                if (!chainKeys.Contains(hashKey))
                {
                    chainKeys.Add(hashKey);
                    ChainsUnique++;
                    return false;
                }
                return true;
            }

            public static void ReportHashResults()
            { 
                if (ChainsHashed != 0)
                {
                    Debug.WriteLine("HashResults ChainsHashed {0} ChainsUnique {1} Count {2}",
                        ChainsHashed, ChainsUnique, chainKeys.Count);
                }
            }
        }       
    }
}    
