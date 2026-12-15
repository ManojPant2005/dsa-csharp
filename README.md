## 3. Folder structure

| Path | What goes in it |
| --- | --- |
| `Dsa/Arrays/` | Solution classes for array problems |
| `Dsa/Strings/` | String problems |
| `Dsa/HashMaps/` | Hashing problems |
| `Dsa/TwoPointers/`, `Dsa/SlidingWindow/` | Pattern folders |
| `Dsa/Trees/`, `Dsa/Graphs/`, `Dsa/DP/` | Later topics |
| `Dsa.Tests/<Topic>/` | One test file per solution |
| `sql/` | SQL practice queries, one `.sql` file per problem |
| `docs/day-notes/` | Weekly notes (section 6) |
| `README.md` | Progress table (section 4) |

## 4. README.md for the dsa-csharp repo

Copy this into the repo README:

```markdown
# DSA in C#

My daily data structures and algorithms practice in C#, with unit tests for every solution.

## How to run
| Command | What it does |
|---|---|
| `dotnet build` | Builds the solution |
| `dotnet test` | Runs all tests |

## Progress
| Topic | Solved | Target |
|---|---|---|
| Arrays | 0 | 20 |
| Strings | 0 | 15 |
| Hash maps | 0 | 15 |
| Two pointers / sliding window | 0 | 15 |
| Stack / queue / linked list | 0 | 15 |
| Trees / graphs | 0 | 20 |
| DP basics | 0 | 10 |

## Solutions
| # | Problem | Topic | Difficulty | Time | Space | Link | Date |
|---|---|---|---|---|---|---|---|
| 1 | Two Sum | Hash maps | Easy | O(n) | O(n) | LeetCode link | 2026-12-15 |

## Notes
Weekly learning notes are in [docs/day-notes](docs/day-notes).
```

Add one row to the Solutions table with every solved problem and update the Progress counts each Sunday.

## 5. Solution and test templates

Solution file `Dsa/HashMaps/TwoSum.cs`:

```csharp
namespace Dsa.HashMaps;

// Problem: Two Sum (LeetCode 1) | Easy
// Approach: store each number's index in a dictionary; look up target - current.
// Time: O(n) | Space: O(n)
public static class TwoSum
{
    public static int[] Solve(int[] nums, int target)
    {
        var seen = new Dictionary<int, int>();
        for (int i = 0; i < nums.Length; i++)
        {
            int need = target - nums[i];
            if (seen.TryGetValue(need, out int j)) return new[] { j, i };
            seen[nums[i]] = i;
        }
        return Array.Empty<int>();
    }
}
```

Test file `Dsa.Tests/HashMaps/TwoSumTests.cs`:

```csharp
using Dsa.HashMaps;
using Xunit;

namespace Dsa.Tests.HashMaps;

public class TwoSumTests
{
    [Fact]
    public void FindsPair() =>
        Assert.Equal(new[] { 0, 1 }, TwoSum.Solve(new[] { 2, 7, 11, 15 }, 9));

    [Fact]
    public void ReturnsEmptyWhenNoPair() =>
        Assert.Empty(TwoSum.Solve(new[] { 1, 2 }, 10));
}
```

## 6. Notes templates

Create one file per week in `docs/day-notes/`, named like `2026-w51.md`.

```markdown
# Week 51 (14 Dec - 20 Dec 2026)

## Goal
One line: what this week is about.

## Daily log
| Day | What I did | What confused me | How I fixed it | Tomorrow |
|---|---|---|---|---|
| Mon | | | | |
| Tue | | | | |
| Wed | | | | |
| Thu | | | | |
| Fri | | | | |
| Sat | | | | |
| Sun | | | | |

## Numbers
| DSA problems | SQL problems | Commits | Hours |
|---|---|---|---|
| | | | |
