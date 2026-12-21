using System.Collections.Generic;
using System.Windows.Forms;

namespace HaberturkAnakumandaTicker.UI
{
    internal static class PanelTree
    {
        internal static void Populate(TreeView tree, string[] paths)
        {
            tree.BeginUpdate();
            try
            {
                tree.Nodes.Clear();
                var nodes = new Dictionary<string,TreeNode>();
                foreach (string path in paths)
                {
                    int i = path.LastIndexOf('$');
                    TreeNodeCollection siblings = tree.Nodes;
                    if (i > 0)
                    {
                        if (!nodes.TryGetValue(path.Substring(0,i),out var parent)) continue;
                        siblings = parent.Nodes;
                    }
                    var node = siblings.Add(path.Substring(i+1));
                    node.Tag = path;
                    nodes[path] = node;
                }
                foreach (TreeNode node in tree.Nodes) node.Expand();
            }
            finally { tree.EndUpdate(); }
        }
    }
}
