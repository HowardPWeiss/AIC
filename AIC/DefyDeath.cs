using System;
using System.Collections.Generic;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public partial class Actions
    {
        // Candidate Cells are all cells which have not yet been assigned a value
        private List<Cell> FindCandidateCells()
        {
            // first make a list of all candidate cells - cells which do no have
            //
            List<Cell> ret = new List<Cell>();
            for (int ii = 0; ii < 81; ii++)
            {
                if (!(_cells[ii].hasValue))
                {
                    ret.Add(_cells[ii]);
                }
            }
            return ret;
        }
        
    }
}
