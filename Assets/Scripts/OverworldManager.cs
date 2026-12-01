using UnityEngine;

public class OverworldManager : MonoBehaviour
{
    public enum GameState
    {
        SLIMETALK,
        PLAYERRESPOND,
        OVERVIEW
    }
    
    [SerializeField] GameObject overworldSimChar;
    public static int currentTalkID;
    public static GameState currentGameState;
    void Start()
    {
        currentGameState = GameState.OVERVIEW;
        for(int i = 0; i < CharacterManager.simCharIndex.Count; i++)
        {
            GameObject tempOverworldSimChar = Instantiate(overworldSimChar,transform);
            tempOverworldSimChar.transform.position += new Vector3(Random.Range(-4.0f, 5.0f), 0.0f, Random.Range(-7.0f, 3.0f));
            tempOverworldSimChar.GetComponent<OverworldCharacter>().mID = i;
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DefaultCurrentState()
    {
        currentGameState = GameState.OVERVIEW;
    }
}
