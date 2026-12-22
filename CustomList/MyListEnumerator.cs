using System.Collections;

namespace CustomList
{
    public class MyListEnumerator<T> : IEnumerator
    {
        private MyList<T> _list;
        private int _position = -1;

        public MyListEnumerator(MyList<T> list)
        {
            _list = list;
        }
        
        public object Current => _list[_position];

        public bool MoveNext()
        {
            if (_position < _list.Count - 1)
            {
                _position++;
                return true;
            }
            Reset();
            return false;
        }
        
        public void Reset()
        {
            _position = -1;
        }
    }
}
