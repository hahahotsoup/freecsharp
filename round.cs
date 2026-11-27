using System;
// Set up the game
int n = Convert.ToInt32(Console.ReadLine());
// Simulate playing rounds and log every score
List<int> scores = new List<int>();
string[] inputs = Console.ReadLine().Split('.');
foreach (string s in inputs)
{
    scores.Add(Convert.ToInt32(s));
}
// Build the Top 5 leaderboard array
scores.Sort();
scores.Reverse();
for (int i = 0; i < 5; i++) Console.Write($"{scores[i]} ");
// Print the leaderboard
