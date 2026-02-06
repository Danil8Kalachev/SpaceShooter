using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Game : MonoBehaviour
{
    private void Update()
    {
        if (FindDiedEnemys())
            StartCoroutine(LoadNextScene());

        ExitMenu();
    }

    private bool FindDiedEnemys()
    {
        Enemy[] enemys = FindObjectsOfType<Enemy>();

        return enemys.Length == 0;
    }

    private IEnumerator LoadNextScene()
    {
        yield return new WaitForSeconds(2);

        int searthActiveScene = SceneManager.GetActiveScene().buildIndex;

        SceneManager.LoadScene(searthActiveScene + 1);
    }

    private void ExitMenu()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
            SceneManager.LoadScene(Constants.NUMBERMENUSCENE);
    }
}