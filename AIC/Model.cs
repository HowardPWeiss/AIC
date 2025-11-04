using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Diagnostics;

namespace Hello.Presentation
{
    public class Model
    {
        private Cell[] _cells;

        public Model()
        {
         
            _cells = new Cell[81];
            for (int ii = 0; ii < 81; ii++)
            {
                _cells[ii] = new Cell(ii);
            }
        }

        public Cell [] Cells 
        {
            get
            {
                return _cells;
            }
        }
    }
}
