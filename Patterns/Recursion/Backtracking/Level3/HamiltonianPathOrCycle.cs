using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Solve.Patterns.Recursion.Backtracking.Level3
{
    public class HamiltonianPathOrCycle
    {
    }
}
/*
    Here’s a detailed **problem statement** for **Hamiltonian Path / Hamiltonian Cycle** using **Backtracking**:

---

### **Problem: Hamiltonian Path / Cycle**

**Problem Statement:**
Given an **undirected graph** represented as an adjacency matrix or adjacency list, determine if there exists a **Hamiltonian Path** or **Hamiltonian Cycle** in the graph.

* A **Hamiltonian Path** is a path that visits each vertex **exactly once**.
* A **Hamiltonian Cycle** is a Hamiltonian Path that **starts and ends at the same vertex**.

You must find **one valid path/cycle** or determine that none exists.

---

### **Function Signature (C#):**

```csharp
bool HamiltonianPath(int[][] graph, out List<int> path);
bool HamiltonianCycle(int[][] graph, out List<int> cycle);
```

---

### **Input:**

* `graph` → adjacency matrix (`graph[i][j] = 1` if edge exists, else `0`)
* Number of vertices: `n` (graph is `n × n`)

---

### **Output:**

* `HamiltonianPath`: `true` if a Hamiltonian Path exists, and output the path in `path`.
* `HamiltonianCycle`: `true` if a Hamiltonian Cycle exists, and output the cycle in `cycle`.

---

### **Example 1 (Hamiltonian Path):**

```
Input:
graph = [
 [0,1,1,0],
 [1,0,1,1],
 [1,1,0,1],
 [0,1,1,0]
]

Output: true, path = [0,1,3,2] (or any valid path visiting all vertices once)
```

### **Example 2 (Hamiltonian Cycle):**

```
Input:
graph = [
 [0,1,1,0],
 [1,0,1,1],
 [1,1,0,1],
 [0,1,1,0]
]

Output: true, cycle = [0,1,3,2,0] (starts and ends at same vertex)
```

---

### **Constraints:**

* 1 ≤ n ≤ 20 (because Hamiltonian Path is NP-complete, large n is infeasible for naive backtracking)

---

### **Hints / Approach (Backtracking):**

1. **Recursive Backtracking Template:**

   * Start from any vertex (or vertex 0).
   * Keep a **path list** and a **visited set/array**.
   * At each step, for the last vertex in the path:

     * Try all **adjacent vertices** that are not visited.
     * Add the vertex to the path, mark visited, and recurse.
     * Backtrack: remove the vertex and mark unvisited.

2. **Base Case:**

   * If the path contains all `n` vertices:

     * For **Hamiltonian Path**, return true.
     * For **Hamiltonian Cycle**, check if there is an edge from the last vertex to the first vertex.

3. **Optimizations:**

   * Early pruning: stop exploring if the next vertex cannot connect to unvisited vertices.
   * Use adjacency list for faster iteration over neighbors.

---

### **Why this is great for Backtracking:**

* Classic **graph exploration problem**.
* Teaches **recursive exploration with constraints**.
* Foundation for **NP-complete problems**, combinatorial optimization, and Hamiltonian-related puzzles.

---

If you want, I can **write the full C# backtracking implementation for both Hamiltonian Path and Hamiltonian Cycle**, ready to run with adjacency matrices.

Do you want me to do that?
    
*/