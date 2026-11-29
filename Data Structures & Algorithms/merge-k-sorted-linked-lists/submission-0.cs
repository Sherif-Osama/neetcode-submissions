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
    public ListNode MergeKLists(ListNode[] lists)
    {
        if(lists.Length == 0)
            return null;
        else if(lists.Length == 1)
            return lists[0];

        ListNode HeadList1 = null;
        ListNode HeadList2 = null;
        var CurrentHead = new ListNode(0);
        var CurrentNode = CurrentHead;
        var MergedList = new List<ListNode>();

        while(lists.Length > 1)
        {
            for(int i = 0; i < lists.Length; i+=2)
            {
                if(i + 1 >= lists.Length)
                {
                    MergedList.Add(lists[i]);
                    continue;
                }
                else
                {
                    HeadList1 = lists[i];
                    HeadList2 = lists[i+1];
                }

                while(HeadList1 != null && HeadList2 != null)
                {
                    if(HeadList1.val <= HeadList2.val)
                    {
                        CurrentNode.next = HeadList1;
                        HeadList1 = HeadList1.next;
                        CurrentNode = CurrentNode.next;
                        CurrentNode.next = null;
                    }
                    else
                    {
                        CurrentNode.next = HeadList2;
                        HeadList2 = HeadList2.next;
                        CurrentNode = CurrentNode.next;
                        CurrentNode.next = null;
                    }
                }

                
            if(HeadList1 != null)
                CurrentNode.next = HeadList1;

            if(HeadList2 != null)
                CurrentNode.next = HeadList2;

                MergedList.Add(CurrentHead.next);

                CurrentHead = new ListNode(0);
                CurrentNode = CurrentHead;
            }
                lists = MergedList.ToArray();
                MergedList.Clear();
        }

        return lists[0];
    }
}

