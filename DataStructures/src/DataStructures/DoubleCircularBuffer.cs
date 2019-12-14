namespace DataStructures
{
    public class DoubleCircularBuffer
    {
        private double[] _buffer;
        private int _start;
        private int _end;
        public int Capacity
        {
            get{
                return _buffer.Length;
            }
        }

        public bool IsFull
        {
            get
            {
                return (_end+1) % Capacity == _start;
            }
        }

        public bool IsEmpty 
        { 
            get
            {
                return _start == _end;
            }
        }

        public DoubleCircularBuffer() : this(capacity: 10)
        {
        }

        public DoubleCircularBuffer(int capacity)
        {
            _buffer = new double[capacity + 1];
            _start = 0;
            _end = 0;
        }

        public void Write(double value)
        {
            _buffer[_end] = value;
            _end = (_end + 1) % Capacity;
            if (_end == _start)
            {
                _start = (_start + 1) % Capacity;
            }
        }

        public double Read()
        {
            var result = _buffer[_start];
            _start = (_start + 1) % Capacity;
            return result;
        }
    }
}