//two pointers approach
using System.Text;

void PatternApproach()
{
    //var Palindrome = new Solve.Patterns.ArrayAndString.TwoPointers.Level1.Palindrome("racecar");
    //var ReverseString = new Solve.Patterns.ArrayAndString.TwoPointers.Level1.ReverseString("Ankush");
    //var RemoveDuplicatedFromSortedArray = new Solve.Patterns.ArrayAndString.TwoPointers.Level1.RemoveDuplicatesFromSortedArray(new int[] { 1, 1, 1, 1, 3, 3, 4, 4, 4, 5, 6, 7, 7, 9, 9, 10, 11, 14, 15, 17, 17 });
    //var MergeTwoSortedArray = new Solve.Patterns.ArrayAndString.TwoPointers.Level1.MergeTwoSortedArray(new int[] { 1, 5, 7, 10, 15, 20 }, new int[] { 2, 3, 8, 13, 18, 25 });
    //var TwoSum = new Solve.Patterns.ArrayAndString.TwoPointers.Level2.TwoSum(new int[] { 1, 2 }, 3);
    //var SquaresOfSortedArray = new Solve.Patterns.ArrayAndString.TwoPointers.Level2.SquaresOfSortedArray(new int[] { -10, -9, -6, -5, -1, 0, 1, 4, 8, 9 });
    //var MoveZeroesToRight = new Solve.Patterns.ArrayAndString.TwoPointers.Level2.MoveZeroesToRight(new int[] { 9, 1, 0, 2, 0, 1, 0, 3, 0, 1 });
    //var SortColorsDutchNationalFlag = new Solve.Patterns.ArrayAndString.TwoPointers.Level2.SortColorsDutchNationalFlag(new int[] { 0, 0, 1, 1, 2, 2 });
    //var ThreeSum = new Solve.Patterns.ArrayAndString.TwoPointers.Level3.ThreeSum(new int[] { 0, 0, 1, 1, 2, 2 }, 4);
    //var ContainerWithMostWater = new Solve.Patterns.ArrayAndString.TwoPointers.Level3.ContainerWithMostWater(new int[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 });
    //var TrappingRainWater = new Solve.Patterns.ArrayAndString.TwoPointers.Level3.TrappingRainWater(new int[] { 1, 8, 6, 2, 5, 4, 8, 3, 7 });   //please revise this question understand this, that what is Trapping Rain Water 

    //sliding window pattern
    //var MaximumSumSubArrayOfSizeK = new Solve.Patterns.ArrayAndString.SlidingWindow.Level1.MaximumSumSubArrayOfSizeK(new int[] { 2, 1, 5, 1, 3, 2 }, 3);
    //var MinimumSumSubarraOfSizeK = new Solve.Patterns.ArrayAndString.SlidingWindow.Level1.MinimumSumSubarraOfSizeK(new int[] { 2, 1, 5, 1, 3, 2 }, 3);
    //var AverageofAllSubarraysofSizeK = new Solve.Patterns.ArrayAndString.SlidingWindow.Level1.AverageofAllSubarraysofSizeK(new int[] { 2, 1, 5, 1, 3, 2 }, 3);
    //var SlidingWindowMaximumSmallVersion = new Solve.Patterns.ArrayAndString.SlidingWindow.Level1.SlidingWindowMaximumSmallVersion(new int[] { 2, 1, 5, 1, 3, 2 }, 3);
    //var CountOccurrencesofAnagramsInAString = new Solve.Patterns.ArrayAndString.SlidingWindow.Level1.CountOccurrencesofAnagramsInAString("forxxorfxdofr", "for");
    //var LongestSubstringWithoutRepeatingCharacters = new Solve.Patterns.ArrayAndString.SlidingWindow.Level2.LongestSubstringWithoutRepeatingCharacters("abcdeafgh");
    //var LongestSubstringWithAtMostKDistinctCharacters = new Solve.Patterns.ArrayAndString.SlidingWindow.Level2.LongestSubstringWithAtMostKDistinctCharacters("eceba", 2);
    //var MinimumSizeSubarraySumGreaterThanOrEqaultoTarget = new Solve.Patterns.ArrayAndString.SlidingWindow.Level2.MinimumSizeSubarraySumGreaterThanOrEqaultoTarget(new int[] { 1, 4, 4 }, 4);
    //var FruitIntoBaskets = new Solve.Patterns.ArrayAndString.SlidingWindow.Level2.FruitIntoBaskets(new int[] { 0, 1, 2, 2 });
    //var PermutationInString = new Solve.Patterns.ArrayAndString.SlidingWindow.Level2.PermutationInString("eidboaoo", "ab");
    //var MaximumofAllSubarraysofSizeK = new Solve.Patterns.ArrayAndString.SlidingWindow.Level3.MaximumofAllSubarraysofSizeK(new int[] { 1, 3, 2, 6, 4, 5 }, 4);
    //var LongestSubstringWithAtMostKRepeatingCharacters = new Solve.Patterns.ArrayAndString.SlidingWindow.Level3.LongestSubstringWithAtMostKRepeatingCharacters("aaabbaaac", 3);

    //prefix sum    
    //var EquilibriumIndex = new Solve.Patterns.ArrayAndString.PrefixSum.Level1.EquilibriumIndex(new int[] {-7, 1, 5, 2, -4, 3, 0 });
    //var RangeSumQuery = new Solve.Patterns.ArrayAndString.PrefixSum.Level1.RangeSumQuery(new int[] { -2, 0, 3, -5, 2, -1 },0,5);
      var SubarraySumEqualsK = new Solve.Patterns.ArrayAndString.PrefixSum.Level2.SubarraySumEqualsK(new int[] { 1, 2, 1, 2, 1 }, 3);
    //kadane
}


//calling functions
PatternApproach();

//some things to keep in mind 

/*

Recommended Learning Flow (Series for Strong Foundation)
Arrays & Strings → Two pointers, sliding window, prefix sum, Kadane.
Sorting & Searching → Binary search, binary search on answer, greedy + sorting.
Recursion → Simple → divide & conquer → backtracking.
Hashing & Sets → Frequency maps, subarrays, uniqueness.
Linked Lists → Fast/slow pointers, reversals, merges.
Stacks & Queues → Monotonic stack, deque, expression problems.
Graphs → DFS/BFS → topological sort → shortest paths → MST → DSU.
Dynamic Programming → Fibonacci → knapsack → grid → palindrome → interval → bitmask.
Advanced Structures → Segment trees, Fenwick tree, tries, heaps.

 */

/*
1️⃣ Fast - Paced Approach

Problems/day: 5

Time per problem: ~30–45 min(including coding + dry run + debugging)

Days needed: 310 ÷ 5 ≈ 62 days(~2 months)

2️⃣ Moderate Approach(recommended for retention)

Problems / day: 3

Time per problem: ~45–60 min

Days needed: 310 ÷ 3 ≈ 104 days(~3.5 months)

3️⃣ Slow & Deep Approach(for mastery & interviews)

    Problems / day: 2

Time per problem: 1–1.5 hours

Days needed: 310 ÷ 2 ≈ 155 days(~5 months)*/




