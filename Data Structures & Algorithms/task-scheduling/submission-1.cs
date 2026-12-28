public class Solution
{
    public int LeastInterval(char[] tasks, int n)
    {
        var maxHeap = new PriorityQueue<char, int>(Comparer<int>.Create((a,b) => b.CompareTo(a)));
        int[] frequencyCount = new int[26];
        
        foreach(var task in tasks)
            frequencyCount[task - 'A']++;

        for (int i = 0; i < frequencyCount.Length; i++)
        {
            if (frequencyCount[i] > 0)
                maxHeap.Enqueue((char)('A' + i), frequencyCount[i]);
        }

        var cooldown = new Queue<(char task, int frequency, int availableAt)>();

        int time = 0;

        while (maxHeap.Count > 0 || cooldown.Count > 0)
        {
            if (cooldown.Count > 0 && cooldown.Peek().availableAt <= time)
            {
                var item = cooldown.Dequeue();
                maxHeap.Enqueue(item.task, item.frequency);
            }

            if(maxHeap.Count > 0)
            {
                var task = maxHeap.Dequeue();
                frequencyCount[task - 'A']--;

                if(frequencyCount[task - 'A'] > 0)
                    cooldown.Enqueue((task,frequencyCount[task - 'A'], time + n + 1));
            }

             time++;
        }

        return time;
    }
}