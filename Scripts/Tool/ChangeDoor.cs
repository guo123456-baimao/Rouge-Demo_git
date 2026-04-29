using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeDoor : MonoBehaviour
{
    public GameObject nextRoomDoor;
    private Animator anim;
    private bool canUse =false;

    public int needKill;

    private void Awake()
    {
        anim = GetComponent<Animator>();
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerController>()&&PlayerController.Instance.playerModel.killNum>=needKill)
        {
            canUse = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerController>())
        {
            canUse = false;
        }
    }


    private void OnTriggerStay2D(Collider2D collision)
    {
        if (canUse==true&&Input.GetKeyDown(KeyCode.K))
        {
            StartCoroutine(ChangeRoom());
        }
    }

    IEnumerator ChangeRoom()                  //切换房间
    {
        if (nextRoomDoor!=null)
        {
            PlayerController.Instance.playerModel.killNum = 0;
            anim.SetBool("open",true);
            yield return new WaitForSeconds(1f);
            //打开显示加载中
            PlayerController.Instance.transform.position =RoomManager.Instance.door_02.transform.position;
            RoomManager.Instance.SwitchRoom(2);
            yield return null;
            //关闭显示加载中页面
        }
        else
        {
            Debug.Log("没有下一关了");
        }
    }

    public void SetOpenFalse()
    {
        anim.SetBool("open",false);
    }

}
