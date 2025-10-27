namespace WordSearchAPI.Algorithms
{
    public class TrieNode
    {
        public Dictionary<char, TrieNode> Children { get; } = new();
        public bool IsEndOfWord { get; set; } = false;

        public void Print(int level = 0)
        {
            foreach (KeyValuePair<char, TrieNode> kvp in Children)
            {
                TrieNode child = kvp.Value;
                Console.WriteLine(new string(' ', level * 2) + kvp.Key + " -> " +
                                  child.IsEndOfWord);
                child.Print(level + 1);
            }
        }
    }

    public class Trie
    {
        private readonly TrieNode _root = new();

        public void Insert(string word)
        {
            TrieNode current = _root;
            foreach (char c in word)
            {
                if (!current.Children.ContainsKey(c))
                    current.Children[c] = new TrieNode();
                current = current.Children[c];
            }
            current.IsEndOfWord = true;
        }

        public TrieNode GetRoot()
        {
            return _root;
        }

        public void Print() { _root.Print(); }
    }
}
