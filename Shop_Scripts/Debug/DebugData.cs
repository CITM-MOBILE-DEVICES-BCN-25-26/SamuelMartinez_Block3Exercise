using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

namespace Shop
{
    public sealed class DebugData : MonoBehaviour
    {

            [SerializeField] private Button resetButton;
            [SerializeField] private Button levelUpButton;

            private void Awake()
            {
                if (resetButton != null)
                {
                    resetButton.onClick.AddListener(ResetData);
                }

                if (levelUpButton != null)
                {
                    levelUpButton.onClick.AddListener(LevelUp);
                }
            }

            private void OnDestroy()
            {
                if (resetButton != null)
                {
                    resetButton.onClick.RemoveListener(ResetData);
                }

                if (levelUpButton != null)
                {
                    levelUpButton.onClick.RemoveListener(LevelUp);
                }
            }

            private void ResetData()
            {
                PlayerPrefs.DeleteKey("Coins");
                PlayerPrefs.DeleteKey("PlayerLevel");
                PlayerPrefs.DeleteKey("BombUses");
                PlayerPrefs.DeleteKey("ShieldUses");
                PlayerPrefs.DeleteKey("HasDoubleCoins");
                PlayerPrefs.Save();

                ReloadScene();
            }

            private void LevelUp()
            {
                int currentLevel = PlayerPrefs.GetInt("PlayerLevel", 1);
                PlayerPrefs.SetInt("PlayerLevel", currentLevel + 1);
                PlayerPrefs.Save();

                ReloadScene();
            }

            private void ReloadScene()
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            }
        }
    }
