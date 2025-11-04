using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        public enum CellLinkType
        {
            None = 0,
            InBox = 1,
            Row = 2,
            Column = 3,
            InBoxWeak = 4,
            RowWeak = 5,
            ColumnWeak = 6 
        };

        private class CellLink
        {
            private Cell? _firstCell;
            private Cell? _secondCell;
            private int _value;

            private CellLinkType _cellLinkType;
            public CellLink()
            {
                //Debug.WriteLine("CellLink constructor no parameters");
                FirstCell = null;
                SecondCell = null;
                Value = -1;
                CellLinkType = CellLinkType.None;
            }

            public CellLink(Cell firstCell, Cell secondCell, int value, CellLinkType cellLinkType)
            {
                //Debug.WriteLine("CellLink constructor 4 parameters");
                FirstCell = firstCell;
                SecondCell = secondCell;
                Value = value;
                CellLinkType = cellLinkType;
            }

            public Cell? FirstCell
            {
                get
                {
                    return _firstCell;
                }   
                set
                {
                    _firstCell = value;
                }
            }

            public Cell? SecondCell
            {
                get
                {
                    return _secondCell;
                }
                set
                {
                    _secondCell = value;
                }
            }
            public int Value
            {
                get
                {
                    return _value;
                }
                set
                {
                    _value = value;
                }
            }

            public CellLinkType CellLinkType
            {
                get
                {
                    return _cellLinkType;
                }
                set
                {
                    _cellLinkType = value;
                }
            }
            public bool IsInitialized
            {
                get
                {
                    bool isInitialized = (FirstCell is not null) &&
                                         (SecondCell is not null) &&
                                         (Value != -1) &&
                                         (CellLinkType != CellLinkType.None);
                    return isInitialized;
                }
            }
        }

        // A strong link exists if
        // a) both cells are in the same box and they are the only
        //    cells in that box with the same value
        // b) cells are in different boxes and the two cells are
        //    in the same row or the same column
        private CellLinkType SetLinkType(Cell firstCell, Cell secondCell, int value)
        {
            CellLinkType ret = CellLinkType.None;
            // row column takes precedence over box
            if (firstCell.Row == secondCell.Row)
            {
                // rows match
                // these must be only two cells in the row with that value
                bool foundAnother = false;
                for (int cc = 0; (cc < 9) & !foundAnother; cc++)
                {
                    Cell testCell = _cells[9 * firstCell.Row + cc];
                    foundAnother =
                        (firstCell.Location != testCell.Location) &&
                        (secondCell.Location != testCell.Location) &&
                        testCell.Maybe[value];
                    if (foundAnother)
                    {

                    }
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.Row;
                }
                else
                {
                    ret = CellLinkType.RowWeak;
                }
            }
            else if (firstCell.Column == secondCell.Column)
            {
                // cols match
                // these must be only two cells in the col with that value
                bool foundAnother = false;
                for (int rr = 0; (rr < 9) & !foundAnother; rr ++)
                {
                    Cell testCell = _cells[firstCell.Column + 9 * rr];
                    foundAnother =
                        (firstCell.Location != testCell.Location) &&
                        (secondCell.Location != testCell.Location) &&
                        testCell.Maybe[value];
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.Column;
                }
                else
                {
                    ret = CellLinkType.ColumnWeak;
                }
            }
            else if (firstCell.Box == secondCell.Box)
            {
                // yes
                int boxrow = firstCell.Box / 3;
                int boxcol = firstCell.Box % 3;
                // then only these two cells in thDis box can have this value
                bool foundAnother = false;
                for (int rr = 0; (rr < 3) && !foundAnother; rr++)
                {
                    int cellRowOffset = 9 * (3 * boxrow + rr);
                    for (int cc = 0; (cc < 3) && !foundAnother; cc++)
                    {
                        int cellColOffset = 3 * boxcol + cc;
                        Cell testCell = _cells[cellRowOffset + cellColOffset];
                        foundAnother =
                            (firstCell.Location != testCell.Location) &&
                            (secondCell.Location != testCell.Location) &&
                            testCell.Maybe[value];
                    }
                }
                if (!foundAnother)
                {
                    ret = CellLinkType.InBox;
                }
                else
                {
                    ret = CellLinkType.InBoxWeak;
                }
            }
            return ret;
        }
    }
}
