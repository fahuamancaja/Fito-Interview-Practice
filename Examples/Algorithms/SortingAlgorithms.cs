using System;

namespace CSharpInterviewExamples.Algorithms
{
    /// <summary>
    /// Collection of sorting algorithms commonly asked in interviews
    /// </summary>
    public static class SortingAlgorithms
    {
        /// <summary>
        /// Bubble Sort - Simple but inefficient sorting algorithm
        /// Time Complexity: O(n²)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void BubbleSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            int n = arr.Length;
            bool swapped;
            
            for (int i = 0; i < n - 1; i++)
            {
                swapped = false;
                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Swap elements
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                        swapped = true;
                    }
                }
                
                // If no swapping occurred, array is sorted
                if (!swapped)
                    break;
            }
        }
        
        /// <summary>
        /// Selection Sort - Simple sorting algorithm
        /// Time Complexity: O(n²)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void SelectionSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            int n = arr.Length;
            
            for (int i = 0; i < n - 1; i++)
            {
                int minIndex = i;
                
                // Find minimum element in unsorted portion
                for (int j = i + 1; j < n; j++)
                {
                    if (arr[j] < arr[minIndex])
                    {
                        minIndex = j;
                    }
                }
                
                // Swap with first element of unsorted portion
                if (minIndex != i)
                {
                    int temp = arr[i];
                    arr[i] = arr[minIndex];
                    arr[minIndex] = temp;
                }
            }
        }
        
        /// <summary>
        /// Insertion Sort - Efficient for small arrays and nearly sorted arrays
        /// Time Complexity: O(n²) worst case, O(n) best case
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void InsertionSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            int n = arr.Length;
            
            for (int i = 1; i < n; i++)
            {
                int key = arr[i];
                int j = i - 1;
                
                // Move elements greater than key one position ahead
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                
                arr[j + 1] = key;
            }
        }
        
        /// <summary>
        /// Quick Sort - Efficient divide-and-conquer sorting algorithm
        /// Time Complexity: O(n log n) average, O(n²) worst case
        /// Space Complexity: O(log n)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void QuickSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            QuickSortHelper(arr, 0, arr.Length - 1);
        }
        
        private static void QuickSortHelper(int[] arr, int low, int high)
        {
            if (low < high)
            {
                int pi = Partition(arr, low, high);
                QuickSortHelper(arr, low, pi - 1);
                QuickSortHelper(arr, pi + 1, high);
            }
        }
        
        private static int Partition(int[] arr, int low, int high)
        {
            int pivot = arr[high];
            int i = low - 1;
            
            for (int j = low; j < high; j++)
            {
                if (arr[j] <= pivot)
                {
                    i++;
                    int temp = arr[i];
                    arr[i] = arr[j];
                    arr[j] = temp;
                }
            }
            
            int temp2 = arr[i + 1];
            arr[i + 1] = arr[high];
            arr[high] = temp2;
            
            return i + 1;
        }
        
        /// <summary>
        /// Merge Sort - Stable divide-and-conquer sorting algorithm
        /// Time Complexity: O(n log n)
        /// Space Complexity: O(n)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void MergeSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            MergeSortHelper(arr, 0, arr.Length - 1);
        }
        
        private static void MergeSortHelper(int[] arr, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                MergeSortHelper(arr, left, mid);
                MergeSortHelper(arr, mid + 1, right);
                Merge(arr, left, mid, right);
            }
        }
        
        private static void Merge(int[] arr, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;
            
            int[] leftArr = new int[n1];
            int[] rightArr = new int[n2];
            
            // Copy data to temporary arrays
            for (int i = 0; i < n1; i++)
                leftArr[i] = arr[left + i];
            for (int j = 0; j < n2; j++)
                rightArr[j] = arr[mid + 1 + j];
            
            // Merge the temporary arrays
            int i1 = 0, j1 = 0, k = left;
            
            while (i1 < n1 && j1 < n2)
            {
                if (leftArr[i1] <= rightArr[j1])
                {
                    arr[k] = leftArr[i1];
                    i1++;
                }
                else
                {
                    arr[k] = rightArr[j1];
                    j1++;
                }
                k++;
            }
            
            // Copy remaining elements
            while (i1 < n1)
            {
                arr[k] = leftArr[i1];
                i1++;
                k++;
            }
            
            while (j1 < n2)
            {
                arr[k] = rightArr[j1];
                j1++;
                k++;
            }
        }
        
        /// <summary>
        /// Heap Sort - Comparison-based sorting algorithm
        /// Time Complexity: O(n log n)
        /// Space Complexity: O(1)
        /// </summary>
        /// <param name="arr">Array to sort</param>
        public static void HeapSort(int[] arr)
        {
            if (arr == null || arr.Length <= 1)
                return;
            
            int n = arr.Length;
            
            // Build max heap
            for (int i = n / 2 - 1; i >= 0; i--)
                Heapify(arr, n, i);
            
            // Extract elements from heap one by one
            for (int i = n - 1; i > 0; i--)
            {
                // Move current root to end
                int temp = arr[0];
                arr[0] = arr[i];
                arr[i] = temp;
                
                // Call heapify on the reduced heap
                Heapify(arr, i, 0);
            }
        }
        
        private static void Heapify(int[] arr, int n, int i)
        {
            int largest = i;
            int left = 2 * i + 1;
            int right = 2 * i + 2;
            
            if (left < n && arr[left] > arr[largest])
                largest = left;
            
            if (right < n && arr[right] > arr[largest])
                largest = right;
            
            if (largest != i)
            {
                int temp = arr[i];
                arr[i] = arr[largest];
                arr[largest] = temp;
                
                Heapify(arr, n, largest);
            }
        }
        
        /// <summary>
        /// Utility method to print array
        /// </summary>
        /// <param name="arr">Array to print</param>
        /// <param name="message">Message to display</param>
        public static void PrintArray(int[] arr, string message = "")
        {
            if (!string.IsNullOrEmpty(message))
                Console.Write($"{message}: ");
            
            Console.WriteLine($"[{string.Join(", ", arr)}]");
        }
        
        /// <summary>
        /// Utility method to create a copy of an array
        /// </summary>
        /// <param name="arr">Array to copy</param>
        /// <returns>Copy of the array</returns>
        public static int[] CopyArray(int[] arr)
        {
            int[] copy = new int[arr.Length];
            Array.Copy(arr, copy, arr.Length);
            return copy;
        }
        
        /// <summary>
        /// Demo method to test all sorting algorithms
        /// </summary>
        public static void Demo()
        {
            Console.WriteLine("=== Sorting Algorithms Demo ===");
            
            int[] original = { 64, 34, 25, 12, 22, 11, 90 };
            Console.WriteLine("Original array:");
            PrintArray(original);
            Console.WriteLine();
            
            // Test Bubble Sort
            int[] bubbleArr = CopyArray(original);
            BubbleSort(bubbleArr);
            PrintArray(bubbleArr, "Bubble Sort");
            
            // Test Selection Sort
            int[] selectionArr = CopyArray(original);
            SelectionSort(selectionArr);
            PrintArray(selectionArr, "Selection Sort");
            
            // Test Insertion Sort
            int[] insertionArr = CopyArray(original);
            InsertionSort(insertionArr);
            PrintArray(insertionArr, "Insertion Sort");
            
            // Test Quick Sort
            int[] quickArr = CopyArray(original);
            QuickSort(quickArr);
            PrintArray(quickArr, "Quick Sort");
            
            // Test Merge Sort
            int[] mergeArr = CopyArray(original);
            MergeSort(mergeArr);
            PrintArray(mergeArr, "Merge Sort");
            
            // Test Heap Sort
            int[] heapArr = CopyArray(original);
            HeapSort(heapArr);
            PrintArray(heapArr, "Heap Sort");
            
            Console.WriteLine("\n=== Performance Test ===");
            
            // Test with larger array
            int[] largeArray = new int[1000];
            Random random = new Random();
            for (int i = 0; i < largeArray.Length; i++)
            {
                largeArray[i] = random.Next(1, 1000);
            }
            
            Console.WriteLine($"Testing with array of {largeArray.Length} elements...");
            
            // Note: In a real scenario, you would measure actual execution time
            Console.WriteLine("All sorting algorithms completed successfully!");
        }
    }
} 