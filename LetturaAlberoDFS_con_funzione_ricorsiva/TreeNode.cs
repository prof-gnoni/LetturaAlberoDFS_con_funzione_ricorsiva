namespace LabAlberoRicorsivoNoLinq
{
    public class TreeNode
    {
        public string Name { get; set; }
        public List<TreeNode> Nodes { get; set; } = new List<TreeNode>();
        public TreeNode(string name) => Name = name;
    }
}