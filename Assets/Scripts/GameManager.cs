using Unity.Mathematics;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public Transform Spawner;
    public float 
        xoffset,
        yoffset,
        zoffset,
        SpawnedObjects;

    public GameObject
        Target,
        Ammo;


    void Update()
    {
        for (int i = 0;SpawnedObjects < 5;i++ ) 
        {
            float Rand = UnityEngine.Random.Range(1,3);
            if(Rand == 1)
            {
                Vector3 SpawnLocation = new Vector3(XoffsetPosition(),YoffsetPosition(),ZoffsetPosition());
                Instantiate(Target,SpawnLocation,quaternion.identity);
                SpawnedObjects++;
                
            }
            else if(Rand == 2)
            {
                Vector3 SpawnLocation = new Vector3(XoffsetPosition(),YoffsetPosition(),ZoffsetPosition());
                Instantiate(Ammo,SpawnLocation,quaternion.identity);
                SpawnedObjects++;
                
            }
        }
    }

    float XoffsetPosition()
    {
        return UnityEngine.Random.Range(Spawner.position.x - xoffset,Spawner.position.x + xoffset);
        
    }
    float YoffsetPosition()
    {
        return UnityEngine.Random.Range(Spawner.position.y - yoffset,Spawner.position.y + yoffset);
        
    }
    float ZoffsetPosition()
    {
        return UnityEngine.Random.Range(Spawner.position.z - zoffset,Spawner.position.z + zoffset);
        
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        
        Vector3 Size = new Vector3(xoffset * 2,yoffset * 2,zoffset * 2);
        Gizmos.DrawWireCube(Spawner.position,Size);
    }
}
