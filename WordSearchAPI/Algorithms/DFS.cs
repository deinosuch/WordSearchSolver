using System.Text;

namespace WordSearchAPI.Algorithms
{
    class WordSearchCore
    {
        private readonly char[,] _grid;
        private readonly int _rows, _cols;
        private readonly bool[,] _visited;
        private readonly Trie _trie;

        public WordSearchCore(char[,] grid, Trie trie)
        {
            _grid = grid;
            _rows = grid.GetLength(0);
            _cols = grid.GetLength(1);
            _visited = new bool[_rows, _cols];
            _trie = trie;
        }

        private readonly (int, int)[] _directions = new (int, int)[] {
            (-1, 1), (0, 1), (1, 1),
            (-1, 0),         (1, 0),
            (-1, -1), (0, -1), (1, -1)};

        private bool DFS(int row, int col, TrieNode node, (int, int) direction)
        {
            char c = _grid[row, col];
            bool wordFound = false;

            if (node.Children.TryGetValue(c, out TrieNode? child))
            {
                wordFound = child.IsEndOfWord;

                int newCol = col + direction.Item1;
                int newRow = row + direction.Item2;

                if (newCol >= 0 && newCol < _cols && 
                    newRow >= 0 && newRow < _rows) 
                {  
                    wordFound |= DFS(newRow, newCol, child, direction);
                }
            }

            _visited[row, col] |= wordFound;
            return wordFound;
        }

        public string Solve()
        {
            for (int row = 0; row < _rows; ++row)
            {
                for (int col = 0; col < _cols; ++col)
                {
                    foreach ((int, int) direction in _directions)
                    {
                        DFS(row, col, _trie.GetRoot(), direction);
                    }
                }
            }

            StringBuilder sb = new StringBuilder();
            for (int row = 0; row < _rows; ++row)
            {
                for (int col = 0; col < _cols; ++col)
                {
                    if (!_visited[row, col])
                    {
                        sb.Append(_grid[row, col]);
                    }
                }
            }

            return sb.ToString();
        }
    }
}
