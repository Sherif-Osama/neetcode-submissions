public class Solution 
{
    int[] states = null;
    List<int>[] graph = null;

    private bool CanFinish(int course)
    {
        if(states[course] == 1)
            return false;
            
        if (states[course] == 2)
            return true;

        states[course] = 1;

        for (int i = 0; i < graph[course].Count; i++)
            if (!CanFinish(graph[course][i]))
                return false;
        
        states[course] = 2;
        return true;
    }

    public bool CanFinish(int numCourses, int[][] prerequisites) 
    {
        states = new int[numCourses];

        graph = new List<int>[numCourses];

        for (int i = 0; i < numCourses; i++)
        {
            graph[i] = new List<int>();
        }

        foreach(var prerequisite in prerequisites)
        {
            int prerequisiteCourse = prerequisite[1];
            int currentCourse = prerequisite[0];

            graph[prerequisiteCourse].Add(currentCourse);
        }

        for(int i = 0; i < numCourses; i++)
        {
            if(states[i] == 0 && !CanFinish(i))
                return false;
        }

        return true;
    }
}
