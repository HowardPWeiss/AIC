using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        private class Chain
        {
            private List<int> _linkIndices = new List<int>();
            private int _commonValue;

            private bool _terminal;

            private bool _bTestedForCircular;

            private bool _bCircular;

            public Chain(int commonValue)
            {
                _linkIndices = new List<int>();
                _commonValue = commonValue;
                _terminal = false;
                _bTestedForCircular = false;
                _bCircular = false;
            }

            public int CommonValue
            {
                get
                {
                    return _commonValue;
                }
            }

            public List<int> LinkIndices
            {
                get
                {
                    return _linkIndices;
                }
            }

            public bool Terminal
            {
                get
                {
                    return _terminal;
                }
                set
                {
                    _terminal = value;
                }
            }

            public bool bTestedForCircular
            {
                get
                {
                    return _bTestedForCircular;
                }
                set
                {
                    _bTestedForCircular = value;
                }
            }

            public bool bCircular
            {
                get
                {
                    return _bCircular;
                }
                set
                {
                    _bCircular = value;
                }
            }

            public bool IsCellInChain(List<CellLink> _cellLinks, Cell _test)
            {
                if (_linkIndices.Count == 0)
                {
                    return false;
                }

                if (_test.RowAndCol == _cellLinks[_linkIndices[_linkIndices.Count - 1]].SecondCell.RowAndCol)
                {
                    return true;
                }

                // Does this cell match the first cell of any link in the chain
                for (int ii = 0; ii < _linkIndices.Count; ii++)
                {
                    if (_test.RowAndCol == _cellLinks[_linkIndices[ii]].FirstCell.RowAndCol)

                    {
                        return true;
                    }
                }
                return false;
            }

            public bool DoesChainContainAWeakLink(List<CellLink> _cellLinks)
            {
                for (int ii = 0; ii < _linkIndices.Count; ii++)
                {
                    CellLinkType clt = _cellLinks[_linkIndices[ii]].CellLinkType;
                    // Debug.WriteLine(string.Format("[{0}] Index {1} Type {2}",
                    //     ii,  _linkIndices[ii], 
                    //     Enum.GetName(typeof(CellLinkType), clt)));
                    if ((clt == CellLinkType.InBoxWeak) ||
                        (clt == CellLinkType.RowWeak) ||
                        (clt == CellLinkType.ColumnWeak))
                    {
                        //Debug.WriteLine("DoesChainContainAWeakLink true");
                        return true;
                    }
                }
                //Debug.WriteLine("DoesChainContainAWeakLink false");
                return false;
            }

            public Cell? LastCell(List<CellLink> _cellLinks)
            {
                if (_linkIndices.Count == 0)
                {
                    return null;
                }
                return _cellLinks[_linkIndices[_linkIndices.Count - 1]].SecondCell;
            }

            public bool InitializeChain(int firstCellLinkIndex)
            {
                // first link must be a strong link
                _linkIndices.Add(firstCellLinkIndex);
                return true;
            }

            // row is used if an existing link in already in that row
            public bool UsesRow(int row, List<CellLink> cellLinks)
            {
                for (int ii = 0; ii < _linkIndices.Count; ii++)
                {
                    int rowInFirstCell = cellLinks[_linkIndices[ii]].FirstCell.Row;
                    int rowInSecondCell = cellLinks[_linkIndices[ii]].SecondCell.Row;
                    if ((rowInFirstCell == rowInSecondCell) && (row == rowInFirstCell))
                    {
                        return true;
                    }
                }
                return false;
            }

            // column is used if an existing link in already in that column
            public bool UsesColumn(int column, List<CellLink> cellLinks)
            {
                for (int ii = 0; ii < _linkIndices.Count; ii++)
                {
                    int columnInFirstCell = cellLinks[_linkIndices[ii]].FirstCell.Column;
                    int columnInSecondCell = cellLinks[_linkIndices[_linkIndices.Count - 1]].SecondCell.Column;
                    if ((columnInFirstCell == columnInSecondCell) && (column == columnInFirstCell))
                    {
                        return true;
                    }
                }
                return false;
            }


            // box is used if an existing link in already in that box  
            public bool UsesBox(int box, List<CellLink> cellLinks)
            {
                for (int ii = 0; ii < _linkIndices.Count; ii++)
                {
                    int boxInFirstCell = cellLinks[_linkIndices[ii]].FirstCell.Box;
                    int boxInSecondCell = cellLinks[_linkIndices[_linkIndices.Count - 1]].SecondCell.Box;
                    if ((boxInFirstCell == boxInSecondCell) && (box == boxInFirstCell))
                    {
                        return true;
                    }
                }
                return false;
            }
            public string CreateHashKey(List<CellLink> bilevelStrongLinks)
            {
                StringBuilder sb = new StringBuilder();
                for (int ii = 0; ii < LinkIndices.Count; ii++)
                {
                    CellLink thisLink = bilevelStrongLinks[LinkIndices[ii]];
                    sb.Append(thisLink.FirstCell.RowAndCol);
                }
                CellLink lastLink = bilevelStrongLinks[LinkIndices[LinkIndices.Count - 1]];
                sb.Append(lastLink.SecondCell.RowAndCol);
                return sb.ToString();
            }

            public List<Cell> CellList(List<CellLink> bilevelStrongLinks)
            {
                List<Cell> ret = new List<Cell>();
                for (int ii = 0; ii < LinkIndices.Count; ii++)
                {
                    CellLink thisLink = bilevelStrongLinks[LinkIndices[ii]];
                    ret.Add(thisLink.FirstCell);
                }
                CellLink lastLink = bilevelStrongLinks[LinkIndices[LinkIndices.Count - 1]];
                ret.Add(lastLink.SecondCell);
                return ret;
            }


        }
       
    }
}
