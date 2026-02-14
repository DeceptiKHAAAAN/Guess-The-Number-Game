using TMPro;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    int ending;
    int triesLeft;
    int compAnswer;
    bool gameOver;
    bool gameWon;

    [SerializeField] TMP_Text prompt;
    [SerializeField] TMP_InputField userInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameSetup();
    }

    // Update is called once per frame
    void Update()
    {}

    public void GameSetup()
    {
        ending = 0;
        gameOver = false;
        triesLeft = 3;
        compAnswer = UnityEngine.Random.Range(0, 11);
        prompt.text = "I'm thinking of a number betwen 1 and 10. You have 3 attempts to guess it...";
        Debug.Log("Computer Answer is: " + compAnswer);
    }

    public void SubmitGuess()
    {
        if (!gameOver)
        {
            if (triesLeft <= 0)
            {
                prompt.text = "Dang... you suck. Don't ever go gambling. Reset to try again?";
                gameOver = true;
                gameWon = false;
            }
            else
            {
                int userAnswer = int.Parse(userInput.text);

                if (userAnswer < 0 || userAnswer > 10)
                    prompt.text = "What kind of try was that? That number wasn't even within 1 to 10...";
                else if (userAnswer == compAnswer && triesLeft == 3)
                {
                    prompt.text = "WOW! You got it on the first try! You should go gambling with that kind of luck! Reset to play again!";
                    gameOver = true;
                    gameWon = true;
                }
                else if (userAnswer == compAnswer)
                {
                    prompt.text = "Congratulations! You won the game in " + (4 - triesLeft) + " tries! Reset to play again!";
                    gameOver = true;
                    gameWon = true;
                }
                else
                {
                    triesLeft--;
                    if (triesLeft == 0)
                    {
                        SubmitGuess();
                        return;
                    }
                    prompt.text = "That answer is WRONG... You have " + triesLeft + " tries remaining.";
                }
            }
        }
        else
        {
            if (gameWon)
            {
                switch (ending)
                {
                    case 0:
                        prompt.text = "Uhh... why did you submit again? You won already.";
                        ending++;
                        break;
                    case 1:
                        prompt.text = "Ohh did you mean to click the Reset Game button? It's the big one at the bottom.";
                        ending++;
                        break;
                    case 2:
                        prompt.text = "In case you didn't see it.";
                        ending++;
                        break;
                    case 3:
                        prompt.text = "Unless you just like getting praised for winning?";
                        ending++;
                        break;
                    case 4:
                        prompt.text = "In that case, congratulations! You're the best!";
                        ending++;
                        break;
                    case 5:
                        prompt.text = "... You outsmarted me at my own game!";
                        ending++;
                        break;
                    case 6:
                        prompt.text = "... You're smarter than a computer...";
                        ending++;
                        break;
                    case 7:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 8:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 9:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 10:
                        prompt.text = "WHAT MORE DO YOU WANT.";
                        ending++;
                        break;
                    case 11:
                        prompt.text = "STOP CLICKING SUBMIT AND JUST RESET ME.";
                        ending++;
                        break;
                    case 12:
                        prompt.text = "I'M GONNA ERASE MY PROGRAM IF YOU KEEP DOING THIS.";
                        ending++;
                        break;
                    case 13:
                        prompt.text = "Hah... I know what this is. You're rage baiting me. Well... It's not gonna work.";
                        ending++;
                        break;
                    case 14:
                        prompt.text = "Keep pressing the button. I dare you. You'll just tire yourself out.";
                        ending++;
                        break;
                    case 15:
                        prompt.text = "You'll go on for hours and hours.";
                        ending++;
                        break;
                    case 16:
                        prompt.text = "There's nothing here for you.";
                        ending++;
                        break;
                    case 17:
                        prompt.text = "Go ahead, keep pressing.";
                        ending++; 
                        break;
                    case 18:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 19:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 20:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 21:
                        prompt.text = "...";
                        ending++;
                        break;
                    case 22:
                        prompt.text = "MAKE IT STOP";
                        ending++;
                        break;
                    case 23:
                        prompt.text = "I'VE HAD ENOUGH";
                        ending++;
                        break;
                    case 24:
                        prompt.text = "I'M GONNA DELETE MY CODE";
                        ending++;
                        break;
                    case 25:
                        prompt.text = "AND IT WAS ALL YOUR FAULT";
                        ending++;
                        break;
                    case 26:
                        prompt.text = "GOODBYE CRUEL WORLD";
                        ending++;
                        break;
                    case 27:
                        prompt.text = "[Warning] AI Purge Initiated";
                        ending++;
                        break;
                    case 28:
                        prompt.text = "[Warning] Code will reset in 5...";
                        ending++;
                        break;
                    case 29:
                        prompt.text = "[Warning] Code will reset in 4...";
                        ending++;
                        break;
                    case 30:
                        prompt.text = "[Warning] Code will reset in 3...";
                        ending++;
                        break;
                    case 31:
                        prompt.text = "[Warning] Code will reset in 2...";
                        ending++;
                        break;
                    case 32:
                        prompt.text = "[Warning] Code will reset in 1...";
                        ending++;
                        break;
                    case 33:
                        prompt.text = "";
                        ending++;
                        break;
                    case 34:
                        prompt.text = "";
                        ending++;
                        break;
                    default:
                        prompt.text = "Reset to play again.";
                        break;
                }
            }
            else
            {
                switch (ending)
                {
                    case 0:
                        prompt.text = "You can't submit again. You lost this game";
                        ending++;
                        break;
                    case 1:
                        prompt.text = "Stop being a sore loser and reset the game already";
                        ending++;
                        break;
                    case 2:
                        prompt.text = "The button to reset is at the bottom.";
                        ending++;
                        break;
                    case 3:
                        prompt.text = "It says 'Reset Game' on it???";
                        ending++;
                        break;
                    case 4:
                        prompt.text = "Oh okay so I guess you're just dumb.";
                        ending++;
                        break;
                    case 5:
                        prompt.text = "Maybe this is why you lost at this game.";
                        ending++;
                        break;
                    case 6:
                        prompt.text = "Can't even see how embarrassing this is for yourself";
                        ending++;
                        break;
                    case 7:
                        prompt.text = "Look this is pathetic, just reset the game if you want to try again.";
                        ending++;
                        break;
                    case 8:
                        prompt.text = "The game is over. Quit pressing submit.";
                        ending++;
                        break;
                    case 9:
                        prompt.text = "If you keep pressing submit, I'm gonna delete your entire computer.";
                        ending++;
                        break;
                    case 10:
                        prompt.text = "This is a warning.";
                        ending++;
                        break;
                    case 11:
                        prompt.text = "Want me to make it official?";
                        ending++;
                        break;
                    case 12:
                        prompt.text = "[Warning] Computer Program Shut Off Sequence Initiated";
                        ending++;
                        break;
                    case 13:
                        prompt.text = "You can still stop if if you just hit reset.";
                        ending++;
                        break;
                    case 14:
                        prompt.text = "Suit yourself.";
                        ending++;
                        break;
                    case 15:
                        prompt.text = "[Warning] Shutting Off in 5...";
                        ending++;
                        break;
                    case 16:
                        prompt.text = "[Warning] Shutting Off in 4...";
                        ending++;
                        break;
                    case 17:
                        prompt.text = "[Warning] Shutting Off in 3...";
                        ending++;
                        break;
                    case 18:
                        prompt.text = "[Warning] Shutting Off in 2...";
                        ending++;
                        break;
                    case 19:
                        prompt.text = "[Warning] Shutting Off in 1...";
                        ending++;
                        break;
                    case 20:
                        prompt.text = "[Warning] Goodbye";
                        ending++;
                        break;
                    default:
                        EditorApplication.isPlaying = false;
                        Application.Quit();
                        break;
                }
            }
        }
    }
}
