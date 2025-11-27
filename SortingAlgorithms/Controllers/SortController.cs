using Microsoft.AspNetCore.Mvc;
using SortingAlgorithms.Models;
using System.Diagnostics;

namespace SortingAlgorithms.Controllers
{
    public class SortController : Controller
    {
        public ActionResult Index()
        {
            return View(new SortViewModel());
        }

        [HttpPost]
        public ActionResult Index(SortViewModel model)
        {
            int[] numbers;

            try
            {
                numbers = model.InputArray
                    .Split(new[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(int.Parse)
                    .ToArray();
            }
            catch
            {
                ModelState.AddModelError("", "Помилка: введіть коректний масив чисел.");
                return View(model);
            }

            var stopwatch = new Stopwatch();
            stopwatch.Start();

            switch (model.Algorithm)
            {
                case "merge":
                    model.Result = MergeSort(numbers);
                    break;
                case "insertion":
                    model.Result = InsertionSort(numbers);
                    break;
                case "bubble":
                    model.Result = BubbleSort(numbers);
                    break;
            }

            stopwatch.Stop();
            model.TimeTiks = stopwatch.ElapsedTicks;

            return View(model);
        }

        // ---------------- Sorting Algorithms ----------------

        private int[] BubbleSort(int[] array)
        {
            int[] arr = (int[])array.Clone();
            for (int i = 0; i < arr.Length - 1; i++)
                for (int j = 0; j < arr.Length - i - 1; j++)
                    if (arr[j] > arr[j + 1])
                        (arr[j], arr[j + 1]) = (arr[j + 1], arr[j]);
            return arr;
        }

        private int[] InsertionSort(int[] array)
        {
            int[] arr = (int[])array.Clone();
            for (int i = 1; i < arr.Length; i++)
            {
                int key = arr[i];
                int j = i - 1;
                while (j >= 0 && arr[j] > key)
                {
                    arr[j + 1] = arr[j];
                    j--;
                }
                arr[j + 1] = key;
            }
            return arr;
        }

        private int[] MergeSort(int[] array)
        {
            if (array.Length <= 1)
                return array;

            int mid = array.Length / 2;
            int[] left = MergeSort(array.Take(mid).ToArray());
            int[] right = MergeSort(array.Skip(mid).ToArray());

            return Merge(left, right);
        }

        private int[] Merge(int[] left, int[] right)
        {
            int[] result = new int[left.Length + right.Length];
            int i = 0, j = 0, k = 0;

            while (i < left.Length && j < right.Length)
            {
                if (left[i] < right[j])
                    result[k++] = left[i++];
                else
                    result[k++] = right[j++];
            }

            while (i < left.Length) result[k++] = left[i++];
            while (j < right.Length) result[k++] = right[j++];

            return result;
        }
    }
}
