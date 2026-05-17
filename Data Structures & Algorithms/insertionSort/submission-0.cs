public class Solution {
    public List<List<Pair>> InsertionSort(List<Pair> pairs) {
        
        if(pairs.Count == 0){
            return new();
        }

        List<List<Pair>> ListOfList = new();
        
        for(var i = 0; i < pairs.Count; i++){
            
            for(var j = i - 1; j >= 0; j--){
                if( pairs[j + 1].Key < pairs[j].Key){
                    var temp = pairs[j+1];
                    pairs[j+1] = pairs[j];
                    pairs[j] = temp;
                }
            }
            ListOfList.Add(new List<Pair>(pairs));
        }

        return ListOfList;
        
    }
}