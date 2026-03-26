using System.Diagnostics;
using static System.Net.Mime.MediaTypeNames;

namespace Assignment_11._2
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val = 0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }

        public static ListNode BuildList(int[] values)
        {
            if (values == null || values.Length == 0)
                return null;

            ListNode head = new ListNode(values[0]);
            ListNode curr = head;

            for (int i = 1; i < values.Length; i++)
            {
                curr.next = new ListNode(values[i]);
                curr = curr.next;
            }

            return head;
        }

    }

    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("----- Max Profit -----");
            int[] prices = [7, 1, 5, 3, 6, 4];
            MaxProfit(prices);

            Console.WriteLine("\n----- Reverse List -----");
            int[] head = { 1, 2, 3, 4, 5 };
            ReversedList(head);
        }

        #region Question 1
        /*
        You are given an array prices where prices[i] is the price of a given stock on the ith day.
        You want to maximize your profit by choosing a single day to buy one stock and choosing a different day in the future to sell that stock.
        Return the maximum profit you can achieve from this transaction. If you cannot achieve any profit, return 0.
        */ 
        #endregion
        public static void MaxProfit(int[] prices)
        {            
            Console.WriteLine("prices = [" + string.Join(", ",prices) + "]");

            int l = 0, r = 1;
            int maxP = 0;

            while (r < prices.Length)
            {
                if (prices[l] < prices[r])
                {
                    int profit = prices[r] - prices[l];
                    maxP = Math.Max(maxP, profit);
                }
                else
                {
                    l = r;
                }
                r++;
            }
            Console.WriteLine($"Output: {maxP}");
        }

        #region Question 2
        /*
        Given the head of a singly linked list, reverse the list, and return the reversed list.
        */ 
        #endregion
        public static void ReversedList(int[] arr)
        {
            var head = ListNode.BuildList(arr);
            Console.WriteLine("Original list: ");
            var current = head;
            while (current != null)
            {
                Console.Write(current.val);
                if (current.next != null)
                    Console.Write(" -> ");

                current = current.next;
            }

            Console.WriteLine("\nAfter reversal: ");
            ListNode prev = null;
            ListNode curr = head;

            while (curr != null)
            {
                ListNode nextTemp = curr.next;
                curr.next = prev;
                prev = curr;
                curr = nextTemp;
            }

            while (prev != null)
            {
                Console.Write(prev.val);
                if (prev.next != null)
                    Console.Write(" -> ");

                prev = prev.next;
            }
        }
    }
}
