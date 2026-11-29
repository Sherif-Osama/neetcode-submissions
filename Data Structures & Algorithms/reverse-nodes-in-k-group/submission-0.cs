/**
 * Definition for singly-linked list.
 * public class ListNode {
 *     public int val;
 *     public ListNode next;
 *     public ListNode(int val=0, ListNode next=null) {
 *         this.val = val;
 *         this.next = next;
 *     }
 * }
 */

public class Solution
{
    public ListNode ReverseKGroup(ListNode head, int k)
    {
        if(head == null || head.next == null)
            return head;

        int Steps = 0;
        var CurrentNode = head;
        ListNode NextNode = null;
        ListNode PreNode = null;
        ListNode NewHead = head;
        ListNode LastHead = head;
        var StartPoint = head;
        
        while(Steps < k - 1)
        {
            if(NewHead == null || NewHead.next == null)
                return head;

            NewHead = NewHead.next;
            Steps++;
        }
        Steps = 0;

        while(StartPoint != null && Steps < k)
        {
            StartPoint = StartPoint.next;
            Steps++;
            if(Steps == k)
            {
                LastHead = CurrentNode;
                while(CurrentNode != StartPoint)
                {
                    NextNode = CurrentNode.next;
                    CurrentNode.next = PreNode;
                    PreNode = CurrentNode;
                    CurrentNode = NextNode;
                }

                if(PreNode != NewHead)
                {
                    head.next = PreNode;
                    head = LastHead;    
                }
                LastHead.next = StartPoint;
                PreNode = null;
                Steps = 0;
            }
        }

        return NewHead;
    }
}
