public class Solution {
    public int RemoveDuplicates(int[] nums) {
        
        var UniqueNumbers = nums.Distinct().OrderBy(x => x).ToArray();
         Array.Copy(UniqueNumbers, nums, UniqueNumbers.Length);

        return UniqueNumbers.Length;

    }
}