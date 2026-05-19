using System;
using System.Collections.Generic;
using UnityEngine;

public class BlockPooler : MonoBehaviour
{
   public static BlockPooler instance;
   public GameObject blockPrefab;
   private Queue<Block> blockPool; 

   private void Awake()
   {
      blockPool = new Queue<Block>();
      instance = this;
   }

   public Block GetBlockFromPool()
   {
      if (blockPool.Count > 0)
      {
         Block block = blockPool.Dequeue(); // pool'dan çıkan objeler için Dequeue
         block.gameObject.SetActive(true); // pool'dan çıkarken setactive true
         return block;
      }
      return Instantiate(blockPrefab).GetComponent<Block>(); 
   }

   public void ReturnBlockToPool(Block block)
   {
      block.gameObject.SetActive(false); // pool'a döndüğü için setactive false
      blockPool.Enqueue(block); // pool'a giren objeler için Enqueue
   }
}
