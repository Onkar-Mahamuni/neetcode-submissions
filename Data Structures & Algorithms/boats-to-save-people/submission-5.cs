public class Solution {
    public int NumRescueBoats(int[] people, int limit) {
        Array.Sort(people, (x, y) => y.CompareTo(x));
        int boats = 0, l = 0, r = people.Length - 1;

        while(l <= r){
            if(people[l] == limit){
                boats++;
                l++;
                continue;
            }

            if(people[l] + people[r] <= limit){
                boats++;
                l++; r--;
                continue;
            }

            boats++; l++;
        }

        return boats;
    }
}