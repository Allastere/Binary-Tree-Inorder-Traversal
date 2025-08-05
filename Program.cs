Solution solution = new Solution();
TreeNode root = new TreeNode(1);
root.right = new TreeNode(2);
root.right.left = new TreeNode(3);
Console.WriteLine(solution.InorderTraversal(root));

public class Solution
{
    public void helper(TreeNode root, IList<int> arr)
    {
        if(root == null)return;
        helper(root.left, arr);
        arr.Add(root.val);
        helper(root.right, arr);
    }
    public IList<int> InorderTraversal(TreeNode root)
    {

        List<int> arr = new List<int>();
        if(root == null) return arr;
        helper(root, arr);
        return arr;
    }
}
public class TreeNode
{
    public int val;
    public TreeNode left;
    public TreeNode right;

    public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
    {
        this.val = val;
        this.left = left;
        this.right = right;
    }
}
