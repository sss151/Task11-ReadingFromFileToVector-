using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace task11
{
    class Program
    {
        static void Main()
        {

            Console.WriteLine("=== Тестирование MyVector<T> ===");

            // Тестирование различных конструкторов
            Console.WriteLine("\n1. Создание вектора с начальной емкостью 3:");
            MyVector<int> vector = new MyVector<int>(3, 0);

            Console.WriteLine("2. Добавление элементов:");
            vector.Add(10);
            vector.Add(20);
            vector.Add(30);
            vector.Add(40);
            vector.Add(50);

            Console.WriteLine($"   Размер вектора: {vector.Size()}");
            Console.Write("   Содержимое: ");
            DisplayVector(vector);

            Console.WriteLine("\n3. Вставка элемента на позицию 2:");
            vector.Add(2, 99);
            DisplayVector(vector);

            Console.WriteLine($"\n4. Удаление элемента с позиции 3: {vector.Remove(3)}");
            DisplayVector(vector);

            Console.WriteLine("\n5. Добавление массива элементов:");
            int[] newElements = { 100, 200 };
            vector.AddAll(newElements);
            DisplayVector(vector);

            Console.WriteLine($"\n6. Первый элемент: {vector.FirstElement()}");
            Console.WriteLine($"   Последний элемент: {vector.LastElement()}");

            Console.WriteLine($"\n7. Поиск элементов:");
            Console.WriteLine($"   Индекс 99: {vector.IndexOf(99)}");
            Console.WriteLine($"   Последний индекс 100: {vector.LastIndexOf(100)}");

            Console.WriteLine("\n8. Создание подсписка (1-4):");
            MyVector<int> subVector = vector.SubList(1, 4);
            DisplayVector(subVector);

            Console.WriteLine("\n9. Удаление диапазона элементов (1-3):");
            vector.RemoveRange(1, 3);
            DisplayVector(vector);

            Console.WriteLine("\n10. Проверка наличия элементов:");
            Console.WriteLine($"    Содержит 99? {vector.Contains(99)}");
            Console.WriteLine($"    Содержит 999? {vector.Contains(999)}");

            Console.WriteLine("\n11. Очистка вектора:");
            vector.Clear();
            Console.WriteLine($"    Пустой? {vector.IsEmpty()}");
            Console.WriteLine($"    Размер: {vector.Size()}");

            Console.WriteLine("\n12. Дополнительное тестирование:");
            MyVector<string> strVector = new MyVector<string>();
            strVector.Add("Hello");
            strVector.Add("World");
            strVector.Add("!");
            Console.Write("    Строковый вектор: ");
            DisplayVector(strVector);

            Console.WriteLine("\n=== Тестирование завершено ===");

            // Решение задачи 11
            SolveTask11();
        }

        static void SolveTask11()
        {
            Console.WriteLine("\n=== Решение задачи 11 ===");

            try
            {
                // 1. Чтение всех строк из файла в MyVector
                MyVector<string> lines = ReadLinesFromFile("input.txt");
                Console.WriteLine($"Прочитано строк из файла: {lines.Size()}");

                // 2. Поиск корректных IP-адресов без пересечений
                MyVector<string> ipAddresses = FindValidIPAddresses(lines);
                Console.WriteLine($"Найдено корректных IP-адресов: {ipAddresses.Size()}");

                // 3. Запись результата в файл
                WriteIPsToFile("output.txt", ipAddresses);
                Console.WriteLine("Результат записан в output.txt");

                // 4. Вывод найденных IP-адресов в консоль для проверки
                Console.WriteLine("Найденные IP-адресы:");
                for (int i = 0; i < ipAddresses.Size(); i++)
                {
                    Console.WriteLine($"  {ipAddresses.Get(i)}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }

        static MyVector<string> ReadLinesFromFile(string filePath)
        {
            MyVector<string> lines = new MyVector<string>();

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Файл {filePath} не найден.");
            }

            using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
            {
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    lines.Add(line);
                }
            }

            return lines;
        }

        static MyVector<string> FindValidIPAddresses(MyVector<string> lines)
        {
            MyVector<string> ipAddresses = new MyVector<string>();

            for (int i = 0; i < lines.Size(); i++)
            {
                string line = lines.Get(i);
                FindIPsInLine(line, ipAddresses);
            }

            return ipAddresses;
        }

        static void FindIPsInLine(string line, MyVector<string> ipAddresses)
        {
            for (int i = 0; i < line.Length; i++)
            {
                // Ищем начало потенциального IP-адреса (цифра)
                if (char.IsDigit(line[i]))
                {
                    int start = i;
                    int end = i;

                    // Ищем конец последовательности, которая может быть IP-адресом
                    while (end < line.Length && (char.IsDigit(line[end]) || line[end] == '.'))
                    {
                        end++;
                    }

                    // Проверяем, является ли найденная подстрока корректным IP-адресом
                    string potentialIP = line.Substring(start, end - start);
                    if (IsValidIPv4(potentialIP) && !HasOverlap(line, start, end - 1))
                    {
                        ipAddresses.Add(potentialIP);
                    }

                    i = end - 1; // Продолжаем поиск с позиции после найденного адреса
                }
            }
        }

        static bool IsValidIPv4(string ipString)
        {
            // Разделяем строку по точкам
            string[] parts = ipString.Split('.');

            // Должно быть ровно 4 части
            if (parts.Length != 4)
                return false;

            // Проверяем каждую часть
            foreach (string part in parts)
            {
                // Часть не должна быть пустой
                if (string.IsNullOrEmpty(part))
                    return false;

                // Проверяем, что часть состоит только из цифр
                foreach (char c in part)
                {
                    if (!char.IsDigit(c))
                        return false;
                }

                // Проверяем, что число в диапазоне 0-255
                if (!int.TryParse(part, out int number))
                    return false;

                if (number < 0 || number > 255)
                    return false;

                // Проверяем, что нет ведущих нулей (кроме "0")
                if (part.Length > 1 && part[0] == '0')
                    return false;
            }

            return true;
        }

        static bool HasOverlap(string line, int start, int end)
        {
            // Проверяем, есть ли пересечение с другими IP-адресами или числами

            // Проверяем символ перед началом (если есть)
            if (start > 0)
            {
                char prevChar = line[start - 1];
                // Если перед IP-адресом цифра или точка, значит есть пересечение
                if (char.IsDigit(prevChar) || prevChar == '.')
                    return true;
            }

            // Проверяем символ после конца (если есть)
            if (end < line.Length - 1)
            {
                char nextChar = line[end + 1];
                // Если после IP-адреса цифра или точка, значит есть пересечение
                if (char.IsDigit(nextChar) || nextChar == '.')
                    return true;
            }

            return false;
        }

        static void WriteIPsToFile(string filePath, MyVector<string> ipAddresses)
        {
            using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
            {
                for (int i = 0; i < ipAddresses.Size(); i++)
                {
                    writer.WriteLine(ipAddresses.Get(i));
                }
            }
        }

        static void DisplayVector<T>(MyVector<T> vector)
        {
            Console.Write("[");
            for (int i = 0; i < vector.Size(); i++)
            {
                Console.Write(vector.Get(i));
                if (i < vector.Size() - 1) Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }
    public class MyVector<T>
    {
        private T[] _storage;
        private int _elementsCount;
        private int _capacityStep;

        private const int StandardCapacity = 10;

        // Конструкторы
        public MyVector(int initialCapacity, int increment)
        {
            if (initialCapacity < 0) initialCapacity = StandardCapacity;
            _storage = new T[initialCapacity];
            _elementsCount = 0;
            _capacityStep = Math.Max(0, increment);
        }

        public MyVector(int initialCapacity) : this(initialCapacity, 0) { }

        public MyVector() : this(StandardCapacity, 0) { }

        public MyVector(T[] sourceArray)
        {
            if (sourceArray == null)
            {
                _storage = new T[StandardCapacity];
                _elementsCount = 0;
                _capacityStep = 0;
            }
            else
            {
                _storage = new T[sourceArray.Length];
                Array.Copy(sourceArray, _storage, sourceArray.Length);
                _elementsCount = sourceArray.Length;
                _capacityStep = 0;
            }
        }

        // Вспомогательные методы
        private void ExpandIfNecessary()
        {
            if (_elementsCount < _storage.Length) return;

            int newLength;
            if (_capacityStep > 0)
            {
                newLength = _storage.Length + _capacityStep;
            }
            else
            {
                newLength = _storage.Length == 0 ? 1 : _storage.Length * 2;
            }

            T[] newStorage = new T[newLength];
            Array.Copy(_storage, newStorage, _storage.Length);
            _storage = newStorage;
        }

        private void ValidatePosition(int position, bool allowEndPosition = false)
        {
            int maxPosition = allowEndPosition ? _elementsCount : _elementsCount - 1;
            if (position < 0 || position > maxPosition)
                throw new ArgumentOutOfRangeException(nameof(position));
        }

        private void ShiftRightFrom(int startPosition, int shiftAmount = 1)
        {
            if (_elementsCount + shiftAmount > _storage.Length) ExpandIfNecessary();

            for (int i = _elementsCount - 1; i >= startPosition; i--)
            {
                _storage[i + shiftAmount] = _storage[i];
            }
            _elementsCount += shiftAmount;
        }

        private void ShiftLeftFrom(int startPosition, int shiftAmount = 1)
        {
            for (int i = startPosition; i < _elementsCount - shiftAmount; i++)
            {
                _storage[i] = _storage[i + shiftAmount];
            }

            for (int i = _elementsCount - shiftAmount; i < _elementsCount; i++)
            {
                _storage[i] = default;
            }
            _elementsCount -= shiftAmount;
        }

        // Публичные методы (оставляем оригинальные названия)
        public void Add(T item)
        {
            ExpandIfNecessary();
            _storage[_elementsCount++] = item;
        }

        public void AddAll(T[] items)
        {
            if (items == null) return;

            foreach (var item in items)
            {
                Add(item);
            }
        }

        public void Add(int index, T item)
        {
            ValidatePosition(index, true);
            ShiftRightFrom(index);
            _storage[index] = item;
        }

        public void AddAll(int index, T[] items)
        {
            ValidatePosition(index, true);
            if (items == null || items.Length == 0) return;

            for (int i = 0; i < items.Length; i++)
            {
                Add(index + i, items[i]);
            }
        }

        public T Get(int index)
        {
            ValidatePosition(index);
            return _storage[index];
        }

        public void Set(int index, T value)
        {
            ValidatePosition(index);
            _storage[index] = value;
        }

        public T Remove(int index)
        {
            ValidatePosition(index);
            T removedItem = _storage[index];
            ShiftLeftFrom(index);
            return removedItem;
        }

        public void RemoveElementAt(int position) => Remove(position);

        public bool Remove(T item)
        {
            int position = IndexOf(item);
            if (position == -1) return false;

            Remove(position);
            return true;
        }

        public void RemoveAll(T[] items)
        {
            if (items == null) return;

            foreach (var item in items)
            {
                while (Remove(item)) { }
            }
        }

        public void RemoveRange(int begin, int end)
        {
            if (begin < 0) begin = 0;
            if (end > _elementsCount) end = _elementsCount;
            if (begin >= end) return;

            int elementsToRemove = end - begin;
            ShiftLeftFrom(begin, elementsToRemove);
        }

        public void RetainAll(T[] items)
        {
            if (items == null)
            {
                Clear();
                return;
            }

            int destinationIndex = 0;
            for (int sourceIndex = 0; sourceIndex < _elementsCount; sourceIndex++)
            {
                bool shouldRetain = false;
                foreach (var item in items)
                {
                    if (Equals(_storage[sourceIndex], item))
                    {
                        shouldRetain = true;
                        break;
                    }
                }

                if (shouldRetain)
                {
                    _storage[destinationIndex++] = _storage[sourceIndex];
                }
            }

            for (int i = destinationIndex; i < _elementsCount; i++)
            {
                _storage[i] = default;
            }
            _elementsCount = destinationIndex;
        }

        public int IndexOf(T item)
        {
            for (int i = 0; i < _elementsCount; i++)
            {
                if (Equals(_storage[i], item)) return i;
            }
            return -1;
        }

        public int LastIndexOf(T item)
        {
            for (int i = _elementsCount - 1; i >= 0; i--)
            {
                if (Equals(_storage[i], item)) return i;
            }
            return -1;
        }

        public bool Contains(T item) => IndexOf(item) != -1;

        public bool ContainsAll(T[] items)
        {
            if (items == null) return true;

            foreach (var item in items)
            {
                if (!Contains(item)) return false;
            }
            return true;
        }

        public MyVector<T> SubList(int fromIndex, int toIndex)
        {
            if (fromIndex < 0) fromIndex = 0;
            if (toIndex > _elementsCount) toIndex = _elementsCount;

            MyVector<T> resultList = new MyVector<T>();
            for (int i = fromIndex; i < toIndex; i++)
            {
                resultList.Add(_storage[i]);
            }
            return resultList;
        }

        public T[] ToArray()
        {
            T[] resultArray = new T[_elementsCount];
            Array.Copy(_storage, resultArray, _elementsCount);
            return resultArray;
        }

        public T[] ToArray(T[] array)
        {
            if (array == null || array.Length < _elementsCount)
                return ToArray();

            Array.Copy(_storage, array, _elementsCount);
            return array;
        }

        public void Clear()
        {
            Array.Clear(_storage, 0, _elementsCount);
            _elementsCount = 0;
        }

        public int Size() => _elementsCount;

        public bool IsEmpty() => _elementsCount == 0;

        public T FirstElement() => _elementsCount > 0 ? _storage[0] : default;

        public T LastElement() => _elementsCount > 0 ? _storage[_elementsCount - 1] : default;

        // Дополнительные вспомогательные методы
        public void OptimizeStorage()
        {
            if (_elementsCount < _storage.Length * 0.9)
            {
                T[] optimizedStorage = new T[_elementsCount];
                Array.Copy(_storage, optimizedStorage, _elementsCount);
                _storage = optimizedStorage;
            }
        }

        public void PrintToConsole()
        {
            Console.Write("[");
            for (int i = 0; i < _elementsCount; i++)
            {
                Console.Write(_storage[i]);
                if (i < _elementsCount - 1) Console.Write(", ");
            }
            Console.WriteLine("]");
        }
    }
}