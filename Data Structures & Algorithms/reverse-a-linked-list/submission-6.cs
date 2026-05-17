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
    public ListNode ReverseList(ListNode head) {
        
        if(head == null){
            return head;
        }

        ListNode a = null;
        ListNode b = head;

        while(b != null){

            var temp = b.next;

            b.next = a;


            a = b;
            b = temp;
            
        }
        return a;
        return b;
    }


    }

