public class Solution {
    public bool hasDuplicate(int[] nums) {
        
        Dictionary<int,int> hashMap = new ();

        foreach(var num in nums){
            if(hashMap.ContainsKey(num)){
                return true;
            }else{
                hashMap[num] = 1;
            }
        }

        return false;


    }
}