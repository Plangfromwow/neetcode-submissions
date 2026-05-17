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

        ListNode a = head;
        ListNode b = null;

        while(a != null){

            var temp = a.next;

            a.next = b;


            b = a;
            a = temp;
            
        }
        return b;
        
    }


    }

