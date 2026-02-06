using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFinish : MonoBehaviour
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
        yield return new WaitForSeconds(3);
        SceneManager.LoadScene(Constants.NUMBERWINSCENE);
    }

    private void ExitMenu()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
            SceneManager.LoadScene(Constants.NUMBERMENUSCENE);
    }
}