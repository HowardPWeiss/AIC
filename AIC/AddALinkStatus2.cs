using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
#if !DUMP_XYCHAIN
        private class AddALinkStatus
        {
            private int _valuesChanged;
            private bool _bEliminatedCellChangedBilevelStatus;
            private bool _bCircularChain;


            // create a class containing the two values in a bilevel cell
            public AddALinkStatus()
            {
                _valuesChanged = 0;
                _bEliminatedCellChangedBilevelStatus = false; 
                _bCircularChain = false;  
            }
            public int ValuesChanged
            {
                get
                {
                    return _valuesChanged;
                }
                set
                {
                    _valuesChanged = value;
                }
            }

            public bool bEliminatedCellChangedBilevelStatus
            {
                get
                {
                    return _bEliminatedCellChangedBilevelStatus;
                }
                set
                {
                    _bEliminatedCellChangedBilevelStatus = value;
                }
            }
            public bool bCircularChain
            {
                get
                {
                    return _bCircularChain;
                }
                set
                {
                    _bCircularChain = value;
                }
            }
        }
#endif
        private class AddALinkStatus2
        {
            private int _valuesChanged;
            private bool _bEndOfChain;
            private bool _bCircularChain;
            private bool _bExtendsChain;
            private bool _bEliminatedCellChangedBilevelStatus;


            // create a class containing the two values in a bilevel cell
            public AddALinkStatus2()
            {
                
                _bEndOfChain = false; 
                _bCircularChain = false;  
                _bExtendsChain = false;
                _bEliminatedCellChangedBilevelStatus = false;
                _valuesChanged = 0;
            }
            
            public bool bEndOfChain
            {
                get
                {
                    return _bEndOfChain;
                }
                set
                {
                    _bEndOfChain = value;
                }
            }
            public bool bCircularChain
            {
                get
                {
                    return _bCircularChain;
                }
                set
                {
                    _bCircularChain = value;
                }
            }

            public bool bExtendsChain
            {
                get
                {
                    return _bExtendsChain;
                }
                set
                {
                    _bExtendsChain = value;
                }
            }
             public int ValuesChanged
            {
                get
                {
                    return _valuesChanged;
                }
                set
                {
                    _valuesChanged = value;
                }
            }

            public bool bEliminatedCellChangedBilevelStatus
            {
                get
                {
                    return _bEliminatedCellChangedBilevelStatus;
                }
                set
                {
                    _bEliminatedCellChangedBilevelStatus = value;
                }
            }
        }
    }
}
