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
    public bool IsPalindrome(ListNode head) {
        ListNode temp = head;
        List<int> list = new List<int>();
        while(temp != null){
            list.Add(temp.val);
            temp = temp.next;
        }
        int right = list.Count - 1;
        
        if(right == 0) return true;

        int left = 0;
        while(left<right){
             if(list[left] != list[right]){
                return false;
            }
            right--;
            left++;
        }
        return true;
    }
}