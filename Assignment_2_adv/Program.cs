using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_2_adv
{
    internal class Program
    {
        #region 1
        //static void OptimizedBubbleSort(int[] arr)
        //{
        //    int n = arr.Length;
        //    bool swapped;

        //    for (int i = 0; i < n - 1; i++)
        //    {
        //        swapped = false;

        //        for (int j = 0; j < n - i - 1; j++)
        //        {
        //            if (arr[j] > arr[j + 1])
        //            {
        //                int temp = arr[j];
        //                arr[j] = arr[j + 1];
        //                arr[j + 1] = temp;
        //                swapped = true;
        //            }
        //        }

        //        if (!swapped)
        //            break; 
        //    }
        //}
        #endregion
        #region 2
        //static void ReverseArrayList(ArrayList list)
        //{
        //    int left = 0;
        //    int right = list.Count - 1;

        //    while (left < right)
        //    {
        //        object temp = list[left];
        //        list[left] = list[right];
        //        list[right] = temp;
        //        left++;
        //        right--;
        //    }
        //}
        #endregion
        #region 5
        //static void ReverseQueue(Queue<int> q)
        //{
        //    Stack<int> s = new Stack<int>();
        //    while (q.Count > 0)
        //        s.Push(q.Dequeue());

        //    while (s.Count > 0)
        //        q.Enqueue(s.Pop());
        //}
        #endregion
        #region 6
        //static bool IsBalanced(string s)
        //{
        //    Stack<char> stack = new Stack<char>();

        //    foreach (char c in s)
        //    {
        //        if (c == '(' || c == '[' || c == '{')
        //            stack.Push(c);
        //        else
        //        {
        //            if (stack.Count == 0) return false;
        //            char top = stack.Pop();
        //            if ((c == ')' && top != '(') ||
        //                (c == ']' && top != '[') ||
        //                (c == '}' && top != '{'))
        //                return false;
        //        }
        //    }

        //    return stack.Count == 0;
        //}

        #endregion
        #region 7
        //static int[] RemoveDuplicates(int[] arr)
        //{
        //    HashSet<int> unique = new HashSet<int>(arr);
        //    return new List<int>(unique).ToArray();
        //}

        #endregion
        #region 8
        //static void RemoveOdd(ArrayList list)
        //{
        //    for (int i = list.Count - 1; i >= 0; i--)
        //    {
        //        int num = Convert.ToInt32(list[i]);
        //        if (num % 2 != 0)
        //            list.RemoveAt(i);
        //    }
        //}

        #endregion
        static void Main(string[] args)
        {
            #region 1
            //int[] arr = { 5, 1, 4, 2, 8 };
            //OptimizedBubbleSort(arr);
            //Console.WriteLine(string.Join(" ", arr));
            #endregion
            #region 2

            //ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5 };
            //ReverseArrayList(arr);
            //foreach (var i in arr)
            //    Console.Write(i + " ");



            #endregion
            #region 4
            //int n = int.Parse(Console.ReadLine());
            //int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

            //bool isPal = true;
            //for (int i = 0; i < n / 2; i++)
            //{
            //    if (arr[i] != arr[n - i - 1])
            //    {
            //        isPal = false;
            //        break;
            //    }
            //}

            //Console.WriteLine(isPal ? "YES" : "NO");
            #endregion
            #region 5
            //Queue<int> q = new Queue<int>();
            //q.Enqueue(1);
            //q.Enqueue(2);
            //q.Enqueue(3);

            //ReverseQueue(q);
            //Console.WriteLine(string.Join(", ", q));
            #endregion
            #region 6
            //string input = "[()]{ }";
            //Console.WriteLine(IsBalanced(input) ? "Balanced" : "Not Balanced");

            #endregion
            #region 7
            //int[] arr = { 1, 2, 2, 3, 3, 4 };
            //Console.WriteLine(string.Join(" ", RemoveDuplicates(arr)));

            #endregion
            #region 8
            //ArrayList arr = new ArrayList() { 1, 2, 3, 4, 5, 6 };
            //RemoveOdd(arr);
            //foreach (var x in arr) Console.Write(x + " ");
            #endregion
            #region 9
            //Queue q = new Queue();
            //q.Enqueue(1);
            //q.Enqueue("Apple");
            //q.Enqueue(5.28);

            //foreach (var item in q)
            //    Console.WriteLine(item);

            #endregion
            #region 10
            //Stack<int> stack = new Stack<int>();
            //for (int i = 1; i <= 10; i++) stack.Push(i);

            //Console.Write("Enter target: ");
            //int target = int.Parse(Console.ReadLine());

            //int count = 0;
            //bool found = false;

            //while (stack.Count > 0)
            //{
            //    count++;
            //    int val = stack.Pop();
            //    if (val == target)
            //    {
            //        Console.WriteLine($"Target was found successfully and the count = {count}");
            //        found = true;
            //        break;
            //    }
            //}

            //if (!found)
            //    Console.WriteLine("Target was not found");

            #endregion
        }
    }
}
