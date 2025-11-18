using UnityEngine;
using TMPro;

public class Block : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int value;
    public Node Node;
    public Block mergingBlock;
    public bool merging;
    public Vector2 pos => transform.position;
    [SerializeField] public SpriteRenderer renderer;
    [SerializeField] public TextMeshPro tmp;
    public void init(BlockType type)
    {
        value = type.value;
        renderer.color = type.color;
        tmp.text = type.value.ToString();
    }
    public void setBlock(Node node)
    {
        if (Node != null)
            Node.occupiedBlock = null;
        Node = node;
        Node.occupiedBlock = this;
    }

    public void MergeBlock(Block blockToMergeWith)
    {
        mergingBlock = blockToMergeWith;
        Node.occupiedBlock = null;
        blockToMergeWith.merging = true;

    }

    public bool CanMerge(int valueInput) => valueInput == value && mergingBlock == null;
}
