using System;
using System.Collections.Generic;
using System.Text;

namespace Hello.Presentation
{
    public class Cell
    {
        private bool [] _maybe = new bool[9];
        private string [] _background = new string[9];
        private bool _singleValueSeen;
        int _clearedValue;
        private bool _marked;
        private int _location;

        public Cell(int location)
        {
            for (int ii = 0; ii < 9; ii++)
                _maybe[ii] = true;
            for (int ii = 0; ii < 9; ii++)
                _background[ii] = "White";
            _singleValueSeen = false;
            _clearedValue = -1;
            _marked = false;
            _location = location;
        }

        public Cell(int location, int value)
        {
            for (int ii = 0; ii < 9; ii++)
                _maybe[ii] = false;
            for (int ii = 0; ii < 9; ii++)
                _background[ii] = "White";                
            _maybe[value - 1] = true;
            _location = location;
        }

        public Cell(int location, Cell source)
        {
            for (int ii = 0; ii < 9; ii++)
                _maybe[ii] = source.Maybe[ii];
            for (int ii = 0; ii < 9; ii++)
                _background[ii] = source.Background[ii];                
            _singleValueSeen = source.SingleValueSeen;
            _clearedValue = source.clearedValue;
            _marked = source.Marked;
            _location = location;
        }

        public Cell(Cell source)
        {
            for (int ii = 0; ii < 9; ii++)
                _maybe[ii] = source.Maybe[ii];
            for (int ii = 0; ii < 9; ii++)
                _background[ii] = source.Background[ii];
            _singleValueSeen = source.SingleValueSeen;
            _clearedValue = source.clearedValue;
            _marked = source.Marked;
            _location = source.Location;
        }

        public void Copy(Cell source)
        {
            for (int ii = 0; ii < 9; ii++)
                _maybe[ii] = source.Maybe[ii];
            for (int ii = 0; ii < 9; ii++)
            {
                _background[ii] = source.Background[ii];
            }
            _singleValueSeen = source.SingleValueSeen;
            _clearedValue = source.clearedValue;
            _marked = source.Marked;
            _location = source.Location;
        }



        public bool [] Maybe
        {
            get
            {
                return _maybe;
            }

            set
            {
                _maybe = value;
            }
        }

        public string [] Background
        {
            get
            {
                return _background;
            }

            set
            {
                _background = value;
            }
        }

        public bool SingleValueSeen
        {
            get
            {
                return _singleValueSeen;
            }
        }

        public int clearedValue
        {
            get
            {
                return _clearedValue;
            }
        }

        public void Reset()
        {
            _singleValueSeen = false;
            _clearedValue = -1;
            _marked = false;
        }

        public override bool Equals(object obj)
        {
            if (!(obj is Cell))
                return false;

            return Equals((Cell)obj);

        }

        private bool Equals(Cell cell)
        {
            for (int ii = 0; ii < 9; ii++)
            {
                if (Maybe[ii] != cell.Maybe[ii])
                    return false;
            }
            return true;
        }

        public static bool operator ==(Cell cell1, Cell cell2)
        {
            return cell1.Equals(cell2);
        }

        public static bool operator !=(Cell cell1, Cell cell2)
        {
            return !cell1.Equals(cell2);
        }

        public bool hasValue
        {
            get
            {
                if (ValueCount == 1)
                {
                    _singleValueSeen = true;
                    for (int ii = 0; ii < 9; ii++)
                    {
                        if (Maybe[ii])
                        {
                            _clearedValue = (ii + 1);
                            break;
                        }
                    }
                }
                return (ValueCount == 1);
            }
        }

        public int ValueCount
        {
            get
            {
                int maybeCount = 0;
                for (int ii = 0; ii < 9; ii++)
                {
                    if (Maybe[ii])
                    {
                        maybeCount++;
                    }
                }
                return maybeCount;
            }
        }

        public override int GetHashCode()
        {
            int hashcode = 0;
            int mask = 1;
            for (int ii = 0; ii < 9; ii++)
            {
                if (Maybe[ii])
                    hashcode += mask;
                mask *= 2;
            }
            return hashcode;

        }

        public int Value
        {
            get
            {
                if (hasValue)
                {
                    for (int ii = 0; ii < 9; ii++)
                    {
                        if (Maybe[ii])
                        {
                            return ii + 1;
                        }
                    }
                }
                return 0;
            }
            set
            {
                if ((value < 1) || (value > 9))
                {
                    for (int ii = 0; ii < 9; ii++)
                    {
                        Maybe[ii] = true;
                    }
                    return;
                }

                for (int ii = 0; ii < 9; ii++)
                {
                    Maybe[ii] = false;
                }
                Maybe[value - 1] = true;
            }
        }

        public static string CellToRowColumn(int cell)
        {
            int row = cell / 9;
            int column = cell % 9;
            char rowChar = (char)((int)'A' + ((row != 9) ? row : row + 1));
            return string.Format("[{0}{1}]", rowChar, column + 1);
        }

        public string RowAndCol
        {
            get
            {
                char rowChar = (char)((int)'A' + ((Row != 9) ? Row : Row + 1));
                return string.Format("[{0}{1}]", rowChar, Column + 1);
            }
        }


        public bool Marked
        {
            get
            {
                return _marked;
            }
            set
            {
                _marked = value;
            }
        }

        public int Location
        {
            get
            {
                return _location;
            }
        }

        public int Column
        {
            get
            {
                return _location % 9;
            }
        }

        public int Row
        {
            get
            {
                return _location / 9;
            }
        }

        // return a box number given the location of a cell
        // boxs are numbered 0 - 9
        // box row is box / 3
        // box cel is box % 3
        public int Box
        {
            get
            {
                int boxRow = Location / 27;
                int boxCol = (Location % 9) / 3;
                return boxRow * 3 + boxCol;
            }
        }

        public void  ClearBackground()
        {
            for (int ii = 0; ii < 9; ii++)
            {
                Background[ii] = "White";
            }
        }
    }
}
