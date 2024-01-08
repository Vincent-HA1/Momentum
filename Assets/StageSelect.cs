using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class StageSelect : MonoBehaviour
{
    [SerializeField] UIInputs uiInputs;
    [SerializeField] private Transform Player;
    [SerializeField] private float moveAmount = 3.75f;
    [SerializeField] private float moveSpeed = 5;

    private float moveLerp = 1;
    private Vector3 startPos;
    private Vector3 endPos;
    // Start is called before the first frame update
    void Start()
    {
        startPos = Player.transform.position;
        endPos = Player.transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        MovePlayerIcon();
    }

    private void LateUpdate()
    {
        uiInputs.moveDir = new Vector2(0, 0);
    }

    void MovePlayerIcon()
    {
        if (uiInputs.moveDir.x != 0)
        {
            print("set");
            Vector3 oldEndPos = endPos;
            endPos = new Vector3(endPos.x + uiInputs.moveDir.x * moveAmount, endPos.y, endPos.z);
            startPos = oldEndPos;
            moveLerp = 0;
        }
        if (moveLerp < 1)
        {
            Player.position = Vector3.Lerp(startPos, endPos, moveLerp);
            moveLerp += moveSpeed * Time.deltaTime;
        }

    }

    public void LoadStage(int stageNumber)
    {
        SceneManager.LoadScene("Stage" + stageNumber);
    }
}
