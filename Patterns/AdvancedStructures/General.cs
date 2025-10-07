/*
Perfect 👌 — this is your **last core DSA pattern group** —
**“Advanced Structures → Segment Trees, Fenwick Tree, Tries, Heaps.”**
Let’s make it clean, structured, and *interview-focused (not competitive-programming crazy)*.

---

## 🧩 **PATTERNS OVERVIEW**

| Pattern                                | Core Idea                           | Key Use Cases                                                       |
| -------------------------------------- | ----------------------------------- | ------------------------------------------------------------------- |
| **Segment Tree**                       | Tree over array ranges              | Range queries & updates (sum, min, max, gcd, lazy propagation)      |
| **Fenwick Tree (Binary Indexed Tree)** | Compact prefix-sum tree             | Prefix/range sums with log N updates                                |
| **Trie (Prefix Tree)**                 | Tree over strings/prefixes          | Prefix search, autocomplete, XOR problems, dictionary word problems |
| **Heap (Priority Queue)**              | Select smallest/largest efficiently | Top-k problems, merging, scheduling, Dijkstra                       |

---

## 🗂️ **FOLDER STRUCTURE**

```
Solve/
 └── Patterns/
      └── AdvancedStructures/
           ├── SegmentTree/
           │    ├── Level1/
           │    │    ├── RangeSumQuery.cs
           │    │    ├── RangeMinQuery.cs
           │    │    └── BuildSegmentTree.cs
           │    ├── Level2/
           │    │    ├── RangeUpdateLazyPropagation.cs
           │    │    ├── CountOfSmallerAfterSelf.cs
           │    │    └── InversionCountSegmentTree.cs
           │    └── Level3/
           │         ├── MaximumSubarraySumSegmentTree.cs
           │         ├── 2DSegmentTree.cs
           │         └── DynamicSegmentTree.cs
           │
           ├── FenwickTree/
           │    ├── Level1/
           │    │    ├── PrefixSumFenwickTree.cs
           │    │    └── RangeSumQueryFenwickTree.cs
           │    ├── Level2/
           │    │    ├── CountSmallerElementsAfterSelf.cs
           │    │    └── KthSmallestNumberInStream.cs
           │    └── Level3/
           │         └── 2DFenwickTree.cs
           │
           ├── Trie/
           │    ├── Level1/
           │    │    ├── ImplementTrieInsertSearchStartsWith.cs
           │    │    └── WordBreakCheck.cs
           │    ├── Level2/
           │    │    ├── LongestWordWithAllPrefixes.cs
           │    │    ├── ReplaceWordsDictionary.cs
           │    │    └── AutoCompleteSuggestions.cs
           │    └── Level3/
           │         ├── MaximumXOROfTwoNumbers.cs
           │         ├── XORQueriesOfSubarrays.cs
           │         └── WordSearchIIUsingTrie.cs
           │
           └── Heap/
                ├── Level1/
                │    ├── KthLargestElement.cs
                │    ├── MergeKSortedLists.cs
                │    ├── TopKFrequentElements.cs
                │    └── KClosestPointsToOrigin.cs
                ├── Level2/
                │    ├── SlidingWindowMaximumUsingHeap.cs
                │    ├── FindMedianFromDataStream.cs
                │    └── ReorganizeString.cs
                └── Level3/
                     ├── TaskScheduler.cs
                     ├── TrappingRainWaterUsingHeap.cs
                     └── DijkstraShortestPathUsingHeap.cs
```

---

## 🧠 **LEVEL-WISE PROBLEMS**

### 🟩 **Level 1 (Basic Implementation)**

* Segment Tree: Build tree, range sum, range min.
* Fenwick Tree: Basic prefix sum, point updates.
* Trie: Insert, search, prefix check.
* Heap: K-th largest, top-K frequent, merge K sorted lists.

### 🟨 **Level 2 (Intermediate / Interview Core)**

* Segment Tree with Lazy Propagation.
* Fenwick Tree for counting inversions or “count smaller after self.”
* Trie for dictionary problems or longest word.
* Heap for dynamic data: median from data stream, sliding window max.

### 🟥 **Level 3 (Advanced / Hard)**

* Segment Tree with range updates and maximum subarray sum queries.
* Dynamic or 2-D Segment/Fenwick tree.
* Trie for XOR max pair or complex word search.
* Heap for scheduling, graph shortest paths (Dijkstra), or water trapping.

---

## ✅ **ARE THESE ENOUGH?**

Yes — **more than enough** for interviews.
If you can:

* Implement all 4 data structures cleanly
* Solve 2–3 questions per level →
  you’ll cover **>95 % of interview use-cases**.

---

Would you like me to give you **problem statements** (like before) for each *pattern group*
(e.g., all Segment Tree → Level 1 problems with real examples)?

 */