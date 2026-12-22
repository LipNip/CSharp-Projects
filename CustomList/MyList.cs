using System.Collections;

namespace CustomList
{
    public class MyList<T> : IEnumerable
    {
        private T[] _items;
        private int _count;
        public int Count => _count;     // властивість лише для читання
        public int Capacity => _items.Length;

        public MyList()
        {
            _items = new T[4];  //за замовчуванням 4, в оригінальному List так само, тільки коли є перший Add (за зомовчуванням 0)
        }

        public MyList(int capacity)
        {
            if (capacity < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(capacity), capacity, "Capacity cannot be negative");       // ArgumentOutOfRangeException(paramName, actualValue, message); nameof перетворює назву змінної на рядок
            }
            _items = new T[capacity];
        }

        public T this[int index]
        {
            get
            {
                CheckIndex(index);
                return _items[index];
            }
            set
            {
                CheckIndex(index);
                _items[index] = value;
            }
        }

        public void Add(T item)
        {
            if (_count == _items.Length)     // якщо List заповнений будемо збільшувати розмір в 2 рази, так само працює оригінальний List
            {
                Resize(_items.Length == 0 ? 4 : _items.Length * 2);     // якщо в пустий List додаємо елемент то множити на 2 не вийде бо буде 0
            }
            _items[_count] = item;
            _count++;
        }

        public void RemoveAt(int index)
        {
            CheckIndex(index);

            for (int i = index; i < _count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            _count--;
            _items[_count] = default!;       // default занулює будь який тип даних (в нас MyList<T>), ! забирає підкреслення
        }

        private void Resize(int newSize)
        {
            T[] newArr = new T[newSize];
            for (int i = 0; i < _count; i++)
            {
                newArr[i] = _items[i];
            }
            _items = newArr;
        }
       
        private void CheckIndex(int index)
        {
            if (index < 0 || index >= _count)
            {
                throw new ArgumentOutOfRangeException(nameof(index), index, "Index was out of range");
            }
        }

        public IEnumerator GetEnumerator()
        {
            return new MyListEnumerator<T>(this);
        }

        // або, тоді можна без MyListEnumerator.cs
        //public IEnumerator GetEnumerator()
        //{
        //    for (int i = 0; i < _count; i++)
        //    {
        //        yield return _items[i];
        //    }
        //}
    }
}
