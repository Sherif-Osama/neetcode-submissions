public class Twitter 
{
    private Dictionary<int, LinkedList<(int tweetId, int time)>> usersTweets = null;
    private Dictionary<int, HashSet<int>> usersFollowing = null;
    private int time = 0;

    public Twitter()
    {
        usersTweets = new Dictionary<int, LinkedList<(int tweetId, int time)>>();
        usersFollowing = new Dictionary<int, HashSet<int>>();
    }
    
    public void PostTweet(int userId, int tweetId)
    {
        if(!usersTweets.ContainsKey(userId))
            usersTweets.Add(userId, new LinkedList<(int tweetId, int time)>());

        usersTweets[userId].AddFirst((tweetId, time));

        time++;
    }
    
    public List<int> GetNewsFeed(int userId)
    {
        var result = new List<int>();
        var feeds = new PriorityQueue<int, int>();

        var users = new HashSet<int> { userId };

        if (usersFollowing.ContainsKey(userId))
        {
            foreach (var user in usersFollowing[userId])
                users.Add(user);
        }

        foreach(var user in users)
        {
            if (!usersTweets.ContainsKey(user))
                continue;

            foreach(var tweet in usersTweets[user])
            {
                feeds.Enqueue(tweet.tweetId, tweet.time);

                if(feeds.Count > 10)
                    feeds.Dequeue();
            }
        }

        while(feeds.Count > 0)
            result.Add(feeds.Dequeue());

        result.Reverse();

        return result;
    }
    
    public void Follow(int followerId, int followeeId)
    {
        if(!usersFollowing.ContainsKey(followerId))
            usersFollowing.Add(followerId, new HashSet<int>());

        usersFollowing[followerId].Add(followeeId);
    }
    
    public void Unfollow(int followerId, int followeeId)
    {
        if(!usersFollowing.ContainsKey(followerId))
            return;

        usersFollowing[followerId].Remove(followeeId);
    }
}
