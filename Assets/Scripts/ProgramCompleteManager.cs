using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ProgramCompleteManager : MonoBehaviour
{
    [SerializeField] TMP_Text resultsText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (CalcCrewContentness() > 0)
        {
            resultsText.text = "Your final score is: " + CalcCrewContentness() + ".\n Your crew does not mutiny today.";
        }
        else
        {
            resultsText.text = "Your final score is: " + CalcCrewContentness() + ".\n A mutiny is soon to follow.";
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void RestartScene()
    {
        CharacterManager.interactionsLeft = 10;
        CharacterManager.ClearIndex();
        SceneManager.LoadScene("MainScene");
    }

    public float CalcCrewContentness()
    {
        float count = 0;
        float volatility = 0;
        for (int i = 0; i < CharacterManager.simCharIndex.Count; i++)
        {
            print(CharacterManager.simCharIndex[i].m_Emotion);
            switch (CharacterManager.simCharIndex[i].m_Emotion)
            {
                case CharacterManager.characterEmotion.Disheartened:
                    count -= 2 * volatility;
                    volatility = 0;
                    break;
                case CharacterManager.characterEmotion.Angry:
                    volatility = 2;
                    break;
                case CharacterManager.characterEmotion.Jovial:
                    count += 2 * volatility;
                    volatility = 2;
                    break;
                case CharacterManager.characterEmotion.Jealous:
                    count -= 1 * volatility;
                    volatility = 2;
                    break;
                case CharacterManager.characterEmotion.Nervous:
                    volatility = 0.5f;
                    break;
                case CharacterManager.characterEmotion.Hopeful:
                    count += 2 * volatility;
                    volatility = 0;
                    break;
            }
        }
        return count;
    }
}
