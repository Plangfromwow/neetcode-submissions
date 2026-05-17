public class Solution {
    public bool IsValid(string s) {
        
        List<char> myChars = new List<char>();
        
        List<char> OpenChars = new List<char>() {'(','{','['};
        List<char> CloseChars = new List<char>() {')','}',']'};

        
        Dictionary<char,char> myDict = new ();

        myDict.Add('}','{');
        myDict.Add(']','[');
        myDict.Add(')','(');
        
        foreach(char c in s){
            if (OpenChars.Contains(c)){
                myChars.Add(c);
            }
            else if(CloseChars.Contains(c)){
                if(myChars.Count() == 0){
                    return false;
                }
                if(myDict[c] == myChars[myChars.Count() - 1]){
                    myChars.RemoveAt(myChars.Count() - 1);
                }else{
                    return false;
                }
            }
        }

        return myChars.Count() == 0;
    }
}
