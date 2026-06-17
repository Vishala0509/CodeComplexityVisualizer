
## Code Complexity Visualizer

A lightweight C# console tool that analyzes the complexity of any `.cs` file.  
It reports useful metrics such as:

- Number of methods
- Longest method (by lines)
- Loop count (`for`, `foreach`, `while`)
- Conditional count (`if`, `else if`)
- Switch statements
- Estimated cyclomatic complexity

This project includes a `Sample.cs` file containing 10 algorithm problems (LeetCode style) to demonstrate the analyzer.

### Features :
------
- Detects method signatures using regex
- Measures method length using brace tracking
- Counts loops and conditionals
- Calculates simple cyclomatic complexity
- Works with any C# file
- Includes sample algorithms for testing

### Included Sample File :
-------
`Sample.cs` contains implementations of:
1. Two Sum  
2. Contains Duplicate  
3. Reverse String  
4. Valid Palindrome  
5. Valid Anagram  
6. Linked List Cycle  
7. Reverse Linked List  
8. Maximum Subarray  
9. Best Time to Buy/Sell Stock  
10. GetDayName (switch statement)

These provide a rich test case for complexity analysis.

### Sample Output :
-------
<img width="1242" height="337" alt="image" src="https://github.com/user-attachments/assets/e660eeda-a65f-4a5f-a129-62ff9195da1a" />


### Future Enhancements :
--------
- Analyze entire folders
- Detect nested loops
- Detect recursion
- Export results to JSON
- Visualize complexity with charts
- Add CLI menu options




