namespace Sum_of_Left_Leaves
{
    internal class Program
    {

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

        private static int sumOfLeftLeaves = 0;

        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public static int SumOfLeftLeaves(TreeNode root)
        {
            DFS(root, false);
            return sumOfLeftLeaves;
        }

        private static void DFS(TreeNode node, bool isLeft)
        {
            if (node is null)
            {
                return;
            }

            if (node.left is null && node.right is null)
            {
                if (isLeft)
                {
                    sumOfLeftLeaves += node.val;
                }
                return;
            }

            DFS(node.left!, true);
            DFS(node.right, false);
        }
    }
}
