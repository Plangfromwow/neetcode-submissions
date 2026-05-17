public class Solution {
    public int[] GetConcatenation(int[] nums) {
        
        var myArray = new int[(nums.Length * 2)];
        var nums2xPointer = nums.Length;

        for(var i = 0; i < nums.Length; i++){
            myArray[i] = nums[i];
            myArray[nums2xPointer] = nums[i];
            nums2xPointer++;
        }


        return myArray;

    }
}