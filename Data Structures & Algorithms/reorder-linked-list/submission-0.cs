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
    public void ReorderList(ListNode head) {
       List<int> list = new List<int>();
       List<int> res = new List<int>();

       ListNode temp = head;
       while(temp != null){
         list.Add(temp.val);
         temp = temp.next;
       }

       int j = 0;
       int index = list.Count - 1 ;
       
       for(int i = 0;i<list.Count;i++){
           if(i == 0 || i%2 == 0)
           {
              res.Add(list[j]);
              j++;
           }
           else if(i%2!=0)
           {
                
                res.Add(list[index]);
                index--;
           }

       }
       
       ListNode temp1 = head;
       int m =0;
       while(temp1 != null){
          temp1.val = res[m];
          temp1 = temp1.next;
          m++;
       }

        
    }
}
