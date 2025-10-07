//using System.Diagnostics;
//using System.Runtime.Intrinsics.X86;

//Perfect question 👌 Prefix Sum is a *super hot* pattern in interviews because it helps cut down brute-force $O(n²)$ subarray problems into $O(n)$.

//Here are the **famous problems** (both easy → hard) that you should master:

//---

//### 🔹 **Level 1 (Basics)**

//1. **Range Sum Query**

//   * Given an array, answer queries like: "What’s the sum from index `L` to `R`?"
//   * Trick: `prefix[R] - prefix[L-1]`

//2. **Equilibrium Index (Pivot Index)**

//   * Find an index where the sum of left side == sum of right side.
//   * Trick: total sum - prefix\[i] == prefix\[i-1]

//---

//### 🔹 **Level 2 (Intermediate)**

//3. **Subarray Sum Equals K**

//   * Count subarrays that sum to exactly `k`.
//   * Trick: use prefix sum + hashmap of seen sums.

//4. **Maximum Subarray Sum of Fixed Length K**

//   * Sliding window + prefix sum hybrid.

//5. **Minimum Size Subarray Sum ≥ Target**

//   * Classic sliding window but prefix sums can help.

//---

//### 🔹 **Level 3 (Advanced)**

//6. **Maximum Subarray (Kadane vs Prefix)**

//   * Kadane’s is famous, but prefix sums can also solve it.

//7. **Binary Array – Subarray with Equal 0s and 1s**

//   * Convert 0 → -1, then use prefix sums to detect zero-sum subarrays.

//8. **Longest Subarray with Sum K**

//   * Variation of Subarray Sum = K but maximize length.

//9. **2D Prefix Sum (Matrix problems)**

//   * Range sum in a matrix, max sum submatrix problems.

//---

//👉 If you can do:

//* **Range Sum Query**
//* **Subarray Sum = K**
//* **Longest Subarray with Sum K**
//* **Equal 0s & 1s**

//… you’ll crush 80% of prefix-sum interview questions 🔥

//---

//Do you want me to **pick one and walk you through coding it** step by step (with prefix sum array)? Maybe start with the easiest → **Range Sum Query**?
//Perfect question 👌 Prefix Sum is a *super hot* pattern in interviews because it helps cut down brute-force $O(n²)$ subarray problems into $O(n)$.

//Here are the **famous problems** (both easy → hard) that you should master:

//---

//### 🔹 **Level 1 (Basics)**

//1. **Range Sum Query**

//   * Given an array, answer queries like: "What’s the sum from index `L` to `R`?"
//   * Trick: `prefix[R] - prefix[L-1]`

//2. **Equilibrium Index (Pivot Index)**

//   * Find an index where the sum of left side == sum of right side.
//   * Trick: total sum - prefix\[i] == prefix\[i-1]

//---

//### 🔹 **Level 2 (Intermediate)**

//3. **Subarray Sum Equals K**

//   * Count subarrays that sum to exactly `k`.
//   * Trick: use prefix sum + hashmap of seen sums.

//4. **Maximum Subarray Sum of Fixed Length K**

//   * Sliding window + prefix sum hybrid.

//5. **Minimum Size Subarray Sum ≥ Target**

//   * Classic sliding window but prefix sums can help.

//---

//### 🔹 **Level 3 (Advanced)**

//6. **Maximum Subarray (Kadane vs Prefix)**

//   * Kadane’s is famous, but prefix sums can also solve it.

//7. **Binary Array – Subarray with Equal 0s and 1s**

//   * Convert 0 → -1, then use prefix sums to detect zero-sum subarrays.

//8. **Longest Subarray with Sum K**

//   * Variation of Subarray Sum = K but maximize length.

//9. **2D Prefix Sum (Matrix problems)**

//   * Range sum in a matrix, max sum submatrix problems.

//---

//👉 If you can do:

//* **Range Sum Query**
//* **Subarray Sum = K**
//* **Longest Subarray with Sum K**
//* **Equal 0s & 1s**

//… you’ll crush 80% of prefix-sum interview questions 🔥

//---

//Do you want me to **pick one and walk you through coding it** step by step (with prefix sum array)? Maybe start with the easiest → **Range Sum Query**?
