using Photon.Pun;
using UnityEngine;

public class SpawnPlayers : MonoBehaviour
{
    public GameObject Player;
    public float minX, minY, maxX, maxY;

    private void Start()
    {
        Vector2 randomPos = new Vector2(Random.Range(minX, minY), Random.Range(maxX, maxY));
        PhotonNetwork.Instantiate(Player.name, randomPos, Quaternion.identity);
    }
}
