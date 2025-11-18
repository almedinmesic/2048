using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using Random = UnityEngine.Random;

public class GameManager : MonoBehaviour
{
    [SerializeField] private int width = 4;
    [SerializeField] private int height = 4;
    [SerializeField] public Node nodePrefab;
    [SerializeField] public SpriteRenderer boradPrefab;
    [SerializeField] public Block blockPrefab;
    [SerializeField] private List<BlockType> types;
    [SerializeField] public float travelTime = 0.2f;
    [SerializeField] public int winCondition = 2048;
    [SerializeField] private GameObject winScreen, LoseScreen;
    private BlockType GetBlockType(int value) => types.First(t => t.value == value);
    private List<Node> nodes;
    private List<Block> blocks;
    private GameState state;
    private int round;
    private void Start()
    {
        ChangeState(GameState.GenerateLevel);
    }

    private void ChangeState(GameState newState)
    {
        state = newState;
        switch (state)
        {
            case GameState.GenerateLevel:
                GenerateGrid();
                break;
            case GameState.SpawningBlocks:
                spawnBlock(round++ == 0 ? 2 : 1);
                break;
            case GameState.WaitingInput:
                break;
            case GameState.Moving:
                break;
            case GameState.Win:
                winScreen.SetActive(true);
                break;
            case GameState.Lose:
                LoseScreen.SetActive(true);
                break;
        }
    }


    void Update()
    {
        if (state != GameState.WaitingInput)
            return;
        else if (Input.GetKeyDown(KeyCode.LeftArrow))
            Shift(Vector2.left);
        else if (Input.GetKeyDown(KeyCode.RightArrow))
            Shift(Vector2.right);
        else if (Input.GetKeyDown(KeyCode.UpArrow))
            Shift(Vector2.up);
        else if (Input.GetKeyDown(KeyCode.DownArrow))
            Shift(Vector2.down);
    }
    private void GenerateGrid()
    {
        round = 0;
        nodes = new List<Node>();
        blocks = new List<Block>();
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Node node = Instantiate(nodePrefab, new Vector2(x, y), Quaternion.identity);
                nodes.Add(node);
            }
        }
        var center = new Vector2((float)width / 2 - 0.5f, (float)height / 2 - 0.5f);
        var board = Instantiate(boradPrefab, center, Quaternion.identity);
        board.size = new Vector2(width, height);
        Camera.main.transform.position = new Vector3(center.x, center.y, -10);
        ChangeState(GameState.SpawningBlocks);

    }

    private void spawnBlock(int amount)
    {
        var freeNodes = nodes.Where(n => n.occupiedBlock == null).OrderBy(b => Random.value).ToList();
        foreach (var node in freeNodes.Take(amount))
        {
            SpawnBlockMerge(node, Random.value > 0.8f ? 4 : 2);
        }
        if (freeNodes.Count() == 1)
        {
            ChangeState(GameState.Lose);
            return;
        }
        ChangeState(blocks.Any(b=>b.value == winCondition) ? GameState.Win : GameState.WaitingInput);
    }

    void SpawnBlockMerge(Node node, int value)
    {
         Block block = Instantiate(blockPrefab, node.pos, Quaternion.identity);
        block.init(GetBlockType(value));
        block.setBlock(node);
        blocks.Add(block);
    }
    private void Shift(Vector2 dir)
    {
        ChangeState(GameState.Moving);

        var orderedBlocks = blocks.OrderBy(b => b.pos.x).ThenBy(b => b.pos.y).ToList();
        if (dir == Vector2.right || dir == Vector2.up)
            orderedBlocks.Reverse();
        
        foreach (var block in orderedBlocks)
        {
            var next = block.Node;
            do
            {  
                block.setBlock(next);
                var possibleNode = getNodeAtPosition(next.pos + dir);
                if (possibleNode != null)
                {
                    if(possibleNode.occupiedBlock != null && possibleNode.occupiedBlock.value == block.value)
                    {
                        block.MergeBlock(possibleNode.occupiedBlock);
                    }
                    else if (possibleNode.occupiedBlock == null)
                        next = possibleNode;
                }
            }while(next != block.Node);
            
        }
        var sequence = DOTween.Sequence();
        foreach(var block in orderedBlocks)
        {
            var movePoint = block.mergingBlock != null ? block.mergingBlock.Node.pos : block.Node.pos;
            sequence.Insert(0,block.transform.DOMove(movePoint,travelTime));
        }
        sequence.OnComplete(() =>
        {
            foreach(var block in orderedBlocks.Where(b=>b.mergingBlock != null))
            {
                MergeBlocks(block.mergingBlock, block);
            }
            ChangeState(GameState.SpawningBlocks);
        });
    }

    void MergeBlocks(Block baseBlock, Block mergingBlock)
    {
        SpawnBlockMerge(baseBlock.Node, baseBlock.value*2);
        RemoveBlock(baseBlock);
        RemoveBlock(mergingBlock);
    }

    void RemoveBlock(Block block)
    {
        blocks.Remove(block);
        Destroy(block.gameObject);
    }
    
    Node getNodeAtPosition(Vector2 pos)
    {
        return nodes.FirstOrDefault(n => n.pos == pos);
    }
}



[Serializable]
public struct BlockType
{
    public int value;
    public Color color;
}

public enum GameState
{
    GenerateLevel,
    SpawningBlocks,
    WaitingInput,
    Moving,
    Win,
    Lose
}
    

   
