public class TimeMap {

    public TimeMap() 
    {
        TimeMapKays = new Dictionary<string,List<(string Val, int TS)>>();
    }

    Dictionary<string,List<(string Val, int TS)>> TimeMapKays;

    public void Set(string key, string value, int timestamp) 
    {
        if(!TimeMapKays.ContainsKey(key))
            TimeMapKays[key] = new List<(string Val, int TS)>();
        
        TimeMapKays[key].Add((value,timestamp));   
    }
    
    public string Get(string key, int timestamp)
    {
        if(!TimeMapKays.ContainsKey(key))
         return "";

        var TimeStampList =  TimeMapKays[key];
        int Left = 0;
        int Right = TimeStampList.Count() - 1;
        int Mid = 0;
        string timestamp_prev = "";

        while(Left <= Right)
        {
            Mid = Left + (Right - Left) / 2;

            if(TimeStampList[Mid].TS == timestamp)
                return TimeStampList[Mid].Val;
            else if(TimeStampList[Mid].TS > timestamp)
                Right = Mid - 1;
             else if(TimeStampList[Mid].TS < timestamp)
             {
                timestamp_prev = TimeStampList[Mid].Val;
                Left = Mid + 1;
             }
        }

        return timestamp_prev;
    }
}

