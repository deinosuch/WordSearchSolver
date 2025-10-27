namespace WordSearchAPI.Algorithms
{
    public class WordSearchSolver
    {
        public string Solve(List<string> gridLines, List<string> words)
        {
            Trie trie = new();
            foreach (var word in words)
                trie.Insert(word);

            int rows = gridLines.Count();
            int cols = gridLines[0].Length;

            char[,] grid = new char[rows, cols];

            for (int i = 0; i < rows; ++i)
            {
                for (int j = 0; j < cols; ++j)
                {
                    grid[i, j] = gridLines[i].Trim()[j];
                }
            }

            WordSearchCore wss = new WordSearchCore(grid, trie);
            return wss.Solve();
        }
    }
}
