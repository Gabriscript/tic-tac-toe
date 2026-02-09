using UnityEngine;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI.Table;

public class GeneratorManager : MonoBehaviour
{
    GameManager gm;
    public GameObject tilePrefabs;
    public GameObject tileO;
    public GameObject tileX;
    bool isXTurn = true;
    [HideInInspector]
    public bool gameEnded = false;
    int moveCount = 0;

    int [,] gameField = new int[3, 3];
    void Awake()
    {
        transform.position = new Vector3(-1, 1, 0);

        float offset = 1.05f;

        for (int y = 0; y < 3; y++)
        {
            for (int x = 0; x < 3; x++)
            {
                Vector3 spawnPos = new Vector3(
                    transform.position.x + (x * offset),
                    transform.position.y - (y * offset),
                    0
                );
                GameObject newTile = Instantiate(tilePrefabs, spawnPos, Quaternion.identity);
                Tile tileScript = newTile.GetComponent<Tile>();
                tileScript.Setup(y, x, this);
            }
        }
        gm = FindFirstObjectByType<GameManager>();
        gm.turnDisplay.gameObject.SetActive(true);
    }
    public void OnTileClick(Tile clickedTile)
    {
        if (gameEnded || gameField[clickedTile.row, clickedTile.col] != 0)
            return;

        int currentPlayer = isXTurn ? 1 : 2;
        gameField[clickedTile.row, clickedTile.col] = currentPlayer;

        GameObject symbolToSpawn = isXTurn ? tileX : tileO;
        Instantiate(symbolToSpawn, clickedTile.transform.position, Quaternion.identity);

        if (CheckWinner(currentPlayer))
        {
            gameEnded = true;
            gm.EndGame();
            return;
        }
        moveCount++;
        if (moveCount == 9)
        { 
            gameEnded = true;
            gm.EndGame();
            return;
        }
        isXTurn = !isXTurn;
        gm.turnDisplay.text = isXTurn ? "Turn: X" : "Turn: O";
    }
    private bool CheckWinner(int player)
    {
        for (int i = 0;i < 3; i++)
        {
            if ((gameField[i, 0] == player && gameField[i, 1] == player && gameField[i, 2] == player) ||
                (gameField[0, i] == player && gameField[1, i] == player && gameField[2, i] == player))
                return true;             
        }
        if ((gameField[0, 0] == player && gameField[1, 1] == player && gameField[2, 2] == player) ||
            (gameField[2, 0] == player && gameField[1, 1] == player && gameField[0, 2] == player))
            return true;

        return false;
    }
}
