using NavMeshPlus.Components;
using System.Collections;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance;
    public GameObject room_01;
    public GameObject door_01;

    public GameObject room_02;
    public GameObject door_02;
    public int currentRoom = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }

        SwitchRoom(1);
        PlayerController.Instance.transform.position = door_01.transform.position;
    }

    private void Update()
    {
        if (currentRoom==2&&PlayerController.Instance.playerModel.killNum>=5)
        {
            Invoke("GameOver",1f);
        }
    }

    private void GameOver()
    {
        GameManager.Instance.SwitchUI(GameManager.Instance.gameOverStr);
    }


    public void SwitchRoom(int number)
    {
        if (currentRoom != number)
        {
            currentRoom = number;

            room_01.SetActive(false);
            room_02.SetActive(false);

            switch (number)
            {
                case 1:
                    room_01.SetActive(true);     
                    break;
                case 2:
                    room_02.SetActive(true);
                    break;
            }

        }
    }




}
