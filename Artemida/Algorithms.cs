

namespace Artemida
{
    internal static class Algorithms
    {
        public static int LinearSearch<T>(IReadOnlyList<T> items, Predicate<T> condition)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(condition);

            for (int i = 0; i < items.Count; i++)
            {
                if (condition(items[i]))
                    return i;
            }

            return -1;
        }

        public static int BinarySearch<T>(T[] items, T target, IComparer<T> comparer)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(comparer);

            int left = 0;
            int right = items.Length - 1;

            while (left <= right)
            {
                int middle = left + (right - left) / 2;
                int comparison = comparer.Compare(items[middle], target);

                if (comparison == 0)
                    return middle;

                if (comparison < 0)
                    left = middle + 1;
                else
                    right = middle - 1;
            }

            return -1;
        }

        public static void QuickSort<T>(T[] items, IComparer<T> comparer)
        {
            ArgumentNullException.ThrowIfNull(items);
            ArgumentNullException.ThrowIfNull(comparer);

            QuickSort(items, 0, items.Length - 1, comparer);
        }

        private static void QuickSort<T>(T[] items, int left, int right, IComparer<T> comparer)
        {
            if (left >= right)
                return;

            int i = left;
            int j = right;
            T pivot = items[left + (right - left) / 2];

            while (i <= j)
            {
                while (comparer.Compare(items[i], pivot) < 0)
                    i++;

                while (comparer.Compare(items[j], pivot) > 0)
                    j--;

                if (i <= j)
                {
                    (items[i], items[j]) = (items[j], items[i]);
                    i++;
                    j--;
                }
            }

            if (left < j)
                QuickSort(items, left, j, comparer);

            if (i < right)
                QuickSort(items, i, right, comparer);
        }
    }
}

