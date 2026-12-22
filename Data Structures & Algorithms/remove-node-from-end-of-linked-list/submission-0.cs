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

public class Solution {
    public ListNode RemoveNthFromEnd(ListNode head, int n) {
        ListNode dummy = head;
        ListNode prev = null;

        while(dummy != null){
            ListNode temp2 = dummy.next;
            dummy.next = prev;
            prev = dummy;
            dummy = temp2;
        }

        int m = 0;
        ListNode dummy1 = new ListNode(0, prev);
        ListNode temp = dummy1;
        for (int i = 1; i < n; i++) {
            temp = temp.next;
        }

        temp.next = temp.next.next;
        
        dummy1 = dummy1.next;
        ListNode prev1 = null;

        while(dummy1 != null){
            ListNode temp1 = dummy1.next;
            dummy1.next = prev1;
            prev1 = dummy1;
            dummy1 = temp1;
        }

        return prev1;;

    }


}
