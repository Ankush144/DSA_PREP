/*using System.Data.SqlTypes;
using System.Drawing;

Absolutely! I’ll give you a **curated list of Sliding Window problems** categorized by difficulty (Level 1 → Easy, Level 2 → Medium, Level 3 → Hard). I’ll also briefly describe the pattern for each.

---

## **Level 1 (Easy)** – Practice basics and fixed-size windows

1. **Maximum Sum Subarray of Size K**

   * Find the maximum sum of any contiguous subarray of size `k`.
   * Pattern: Fixed - size window.

2. * *Minimum Sum Subarray of Size K**

   * Similar to max sum but find minimum.

3. **Average of All Subarrays of Size K**

   * Output the average of every contiguous subarray of size `k`.

4. **Sliding Window Maximum (small version)**

   * Find the max element in every subarray of size `k`.
   * Pattern: Fixed - size window with queue/Deque (advanced version).

5. **Count Occurrences of Anagrams in a String**

   * Count how many substrings are anagrams of a given pattern.
   * Pattern: Fixed - size window + frequency map.

---

## **Level 2 (Medium)** – Variable-size window

1. * *Longest Substring Without Repeating Characters**

   * Find the length of the longest substring with all unique characters.

2. **Longest Substring with At Most K Distinct Characters**

   * Keep a window with ≤ K distinct characters.

3. **Minimum Size Subarray Sum ≥ Target**

   * Find smallest subarray whose sum ≥ `target`.
   * Pattern: Variable - size sliding window.

4. * *Fruit Into Baskets / Longest Subarray with At Most 2 Different Numbers**

   * Find the longest contiguous subarray with at most 2 distinct elements.

5. **Permutation in String**

   * Check if one string’s permutation exists as a substring in another.

---

## **Level 3 (Hard)** – Advanced and tricky sliding window

1. **Maximum of All Subarrays of Size K (Optimized Deque)**

   * Use Deque to maintain max efficiently (classic hard window problem).

2. **Longest Substring with At Most K Repeating Characters**

   * Similar to medium, but handle frequencies carefully.

3. **Substring with Concatenation of All Words**

   * Complex string window problem; combine multiple windows.

4. **Minimum Window Substring**

   * Find the smallest substring containing all characters of another string.

5. **Sliding Window Median**

   * Find the median of every subarray of size `k` (requires multiset or two heaps).

---

💡 **Tip for practice:**

*Start * *Level 1 * *until you’re comfortable with adding/removing elements in a fixed window.
* Move to **Level 2** to handle variable windows with `left` and `right` pointers.
* Finally, **Level 3** will test your optimization skills and handling of maps/queues/sets in windows.

---

If you want, I can **make a structured 2-week sliding window practice plan** with problems for each day so you can **master it quickly**.

Do you want me to do that?
*/