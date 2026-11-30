/**
 * Definition for a binary tree node.
 * public class TreeNode {
 *     public int val;
 *     public TreeNode left;
 *     public TreeNode right;
 *     public TreeNode(int val=0, TreeNode left=null, TreeNode right=null) {
 *         this.val = val;
 *         this.left = left;
 *         this.right = right;
 *     }
 * }
 */

public class Solution {
    public bool IsSameTree(TreeNode p, TreeNode q) {
        Queue<TreeNode> p1 = new Queue<TreeNode>();
        Queue<TreeNode> q1 = new Queue<TreeNode>();
        p1.Enqueue(p);
        q1.Enqueue(q);
        while(q1.Count>0 && p1.Count>0){
            TreeNode nodeP = p1.Dequeue();
            TreeNode nodeQ = q1.Dequeue();
            if(nodeP==null && nodeQ==null){
                continue;
            }
            if(nodeP==null || nodeQ==null){
                return false;
            }
            if(nodeP.val!=nodeQ.val){
                return false;
            }
            p1.Enqueue(nodeP.left);
            q1.Enqueue(nodeQ.left);

            p1.Enqueue(nodeP.right);
            q1.Enqueue(nodeQ.right);

        }
        return true;


    }
}
