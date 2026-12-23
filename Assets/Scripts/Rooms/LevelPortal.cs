using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelPortal : MonoBehaviour
{
    [Header("Chế độ 1: Bật form Victory ngay tại màn cuối")]
    [SerializeField] private GameObject victoryScreen;
    [SerializeField] private bool showVictoryScreen = false;

    [Header("Chế độ 2: Chuyển sang màn tiếp theo (Level 1 -> Level 2 -> ...)")]
    [SerializeField] private string nextSceneName;

    [Header("Bắt buộc diệt hết quái mới qua màn?")]
    [SerializeField] private bool requireAllEnemiesDefeated = false;

    [Header("Âm thanh (không bắt buộc)")]
    [SerializeField] private AudioClip portalSound;

    private bool triggered = false;

    private void Awake()
    {
        // Đảm bảo màn hình Victory luôn tắt khi mới vào màn chơi
        if (victoryScreen != null)
            victoryScreen.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (triggered) return;
        if (!collision.CompareTag("Player")) return;

        if (requireAllEnemiesDefeated && HasAliveEnemy())
        {
            Debug.Log("Còn quái sống, chưa qua màn được!");
            return;
        }

        triggered = true;

        if (SoundManager.instance != null && portalSound != null)
            SoundManager.instance.PlaySound(portalSound);

        // Nếu tick Show Victory Screen -> bật form Victory và dừng game
        if (showVictoryScreen && victoryScreen != null)
        {
            victoryScreen.SetActive(true);
            Time.timeScale = 0f;
            return;
        }

        // Nếu không -> chuyển Scene bình thường
        Time.timeScale = 1f;

        if (!string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
        else
        {
            int nextIndex = SceneManager.GetActiveScene().buildIndex + 1;
            if (nextIndex < SceneManager.sceneCountInBuildSettings)
                SceneManager.LoadScene(nextIndex);
        }
    }

    private bool HasAliveEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in enemies)
        {
            if (enemy != null && enemy.activeInHierarchy)
            {
                Health hp = enemy.GetComponent<Health>();
                if (hp == null || hp.currentHealth > 0)
                    return true;
            }
        }
        return false;
    }
}