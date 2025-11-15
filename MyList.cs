using System;

namespace MyListProject
{
    public class MyList
    {
        private object?[] _items;
        public int Count { get; private set; }
        public int Capacity => _items.Length;

        // Конструкторы
        public MyList()
        {
            _items = new object?[4];
            Count = 0;
        }

        public MyList(int capacity)
        {
            _items = new object?[capacity];
            Count = 0;
        }

        public MyList(object?[] collection)
        {
            if (collection == null)
                throw new ArgumentNullException(nameof(collection));
            
            _items = new object?[collection.Length];
            Array.Copy(collection, _items, collection.Length);
            Count = collection.Length;
        }

        // Индексатор
        public object? this[int index]
        {
            get
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();
                return _items[index];
            }
            set
            {
                if (index < 0 || index >= Count)
                    throw new IndexOutOfRangeException();
                _items[index] = value;
            }
        }

        // Основные методы
        public void Add(object? item)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }
            _items[Count++] = item;
        }

        public void AddToFront(object? item)
        {
            if (Count == _items.Length)
            {
                Array.Resize(ref _items, _items.Length * 2);
            }
            
            for (int i = Count; i > 0; i--)
            {
                _items[i] = _items[i - 1];
            }
            
            _items[0] = item;
            Count++;
        }

        public void RemoveFirst()
        {
            if (Count == 0)
                throw new InvalidOperationException("List is empty");
            
            for (int i = 0; i < Count - 1; i++)
            {
                _items[i] = _items[i + 1];
            }
            
            _items[Count - 1] = null;
            Count--;
        }

        public bool Contains(object? item)
        {
            for (int i = 0; i < Count; i++)
            {
                if (Equals(_items[i], item))
                    return true;
            }
            return false;
        }

        public void Clear()
        {
            Array.Clear(_items, 0, Count);
            Count = 0;
        }

        // Перегрузка оператора + (item + list) - добавить элемент в начало
        public static MyList operator +(object? item, MyList list)
        {
            if (list is null)
                throw new ArgumentNullException(nameof(list));
                
            MyList result = new MyList(list.ToArray());
            result.AddToFront(item);
            return result;
        }

        // Перегрузка оператора -- (--list) - удалить первый элемент
        public static MyList operator --(MyList list)
        {
            if (list is null)
                throw new ArgumentNullException(nameof(list));
                
            MyList result = new MyList(list.ToArray());
            result.RemoveFirst();
            return result;
        }

        // Перегрузка оператора != - проверка на неравенство
        public static bool operator !=(MyList? list1, MyList? list2)
        {
            return !(list1 == list2);
        }

        // Перегрузка оператора == - проверка на равенство
        public static bool operator ==(MyList? list1, MyList? list2)
        {
            if (ReferenceEquals(list1, list2))
                return true;
            if (list1 is null || list2 is null)
                return false;
            if (list1.Count != list2.Count)
                return false;
            
            for (int i = 0; i < list1.Count; i++)
            {
                if (!Equals(list1[i], list2[i]))
                    return false;
            }
            return true;
        }

        // Перегрузка оператора * - объединение двух списков
        public static MyList operator *(MyList list1, MyList list2)
        {
            if (list1 is null)
                throw new ArgumentNullException(nameof(list1));
            if (list2 is null)
                throw new ArgumentNullException(nameof(list2));
                
            MyList result = new MyList(list1.Count + list2.Count);
            
            for (int i = 0; i < list1.Count; i++)
            {
                result.Add(list1[i]);
            }
            
            for (int i = 0; i < list2.Count; i++)
            {
                result.Add(list2[i]);
            }
            
            return result;
        }

        // Вспомогательные методы
        public object?[] ToArray()
        {
            object?[] result = new object?[Count];
            Array.Copy(_items, result, Count);
            return result;
        }

        public override bool Equals(object? obj)
        {
            return this == (obj as MyList);
        }

        public override int GetHashCode()
        {
            return _items?.GetHashCode() ?? 0;
        }

        public void Print()
        {
            Console.Write("[");
            for (int i = 0; i < Count; i++)
            {
                Console.Write(_items[i]?.ToString() ?? "null");
                if (i < Count - 1)
                    Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }
}