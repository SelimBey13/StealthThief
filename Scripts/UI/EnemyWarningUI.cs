using System.Collections.Generic;
using UnityEngine;

public class EnemyWarningUI : MonoBehaviour
{
    [SerializeField] GameObject warningPrefab;
    [SerializeField] Transform canvasTransform;
    [SerializeField] Camera mainCamera;
    [SerializeField] float heightOffset = 3f;

    List<Enemy> warnedEnemies = new List<Enemy>();
    List<GameObject> warningIcons = new List<GameObject>();

    private void OnEnable()
    {
        EnemyVision.OnEnemyFoundDeadBody += ActivateWarningUI;
        GameManager.OnChallengeCompletedSuccesfully += ClearWarnings;
        Enemy.OnThisEnemyDied += RemoveWarning;
    }
    private void OnDisable()
    {
        EnemyVision.OnEnemyFoundDeadBody -= ActivateWarningUI;
        GameManager.OnChallengeCompletedSuccesfully -= ClearWarnings;
        Enemy.OnThisEnemyDied -= RemoveWarning;
    }

    void RemoveWarning(Enemy enemy)
    {
        int index = warnedEnemies.IndexOf(enemy);
        if(index == -1) { return; }

        Destroy(warningIcons[index]);
        warningIcons.RemoveAt(index);
        warnedEnemies.RemoveAt(index);
    }

    void ClearWarnings(bool value)
    {
        foreach(GameObject icon in warningIcons)
        {
            Destroy(icon);
        }
        warningIcons.Clear();
        warnedEnemies.Clear();
    }

    void ActivateWarningUI(Enemy enemy)
    {
        if(warnedEnemies.Contains(enemy)) { return; }

        warnedEnemies.Add(enemy);
        warningIcons.Add(Instantiate(warningPrefab, canvasTransform));
    }

    private void LateUpdate()
    {
        for(int i = 0; i < warnedEnemies.Count; i++)
        {
            GameObject icon = warningIcons[i];

            if(!warnedEnemies[i].gameObject.activeInHierarchy)
            {
                icon.SetActive(false);
                continue;
            }

            Vector3 worldPosition = warnedEnemies[i].transform.position + Vector3.up * heightOffset;
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(worldPosition);

            if(screenPosition.z < 0f)
            {
                icon.SetActive(false);
                continue;
            }

            icon.SetActive(true);
            icon.transform.position = screenPosition;
        }
    }
}
