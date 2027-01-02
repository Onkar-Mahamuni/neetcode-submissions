public class Solution {
    public int NumRescueBoats(int[] people, int limit) {
        Array.Sort(people);
        int boats = 0, l = 0, r = people.Length - 1;

        while(l <= r){
            // If there if a lighter person which can be fit with the heaier, add thim
            if(people[l] + people[r] <= limit) l++;
            // Heaviest always leaves
            r--;
            // Count boat
            boats++; 
        }

        return boats;
    }
}