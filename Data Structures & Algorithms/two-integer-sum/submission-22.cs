public class Solution {
    public int[] TwoSum(int[] nums, int target) {
        Dictionary<int,int> myMap = new Dictionary<int,int>();

        for(var i = 0; i < nums.Length; i++){
            var diff = target - nums[i];

            if(myMap.ContainsKey(diff)){
                return [myMap[diff],i];
            }

            myMap[nums[i]] = i;
        }

    return null;


    }
}
