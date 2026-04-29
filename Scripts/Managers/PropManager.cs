using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PropManager : MonoBehaviour
{
    public static PropManager instance;
    public List<Skill> skills = new List<Skill>();
    public List<DateModify> dates = new List<DateModify>();

    public Image prop1_Image;
    public TextMeshProUGUI text1;
    public Image prop2_Image;
    public TextMeshProUGUI text2;
    public Image prop3_Image;
    public TextMeshProUGUI text3;

    public Transform skillsPos;
    public Transform datePos;

    private Skill skillFirst;
    private DateModify dateFirst;
    private DateModify dateSecond;
    private DateModify dateThrid;


    private void Awake()
    {
        if (instance==null)
        {
            instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        ResManager.Instance.AssetLoadAsync<GameObject>("ThunderSkill", (hd) =>
        {
            Instantiate<GameObject>(hd.Result,skillsPos);
        });
        ResManager.Instance.AssetLoadAsync<GameObject>("DashSkill", (hd) =>
        {
            Instantiate<GameObject>(hd.Result,skillsPos);
        });
        ResManager.Instance.AssetLoadAsync<GameObject>("SwordSkill", (hd) =>
        {
            Instantiate<GameObject>(hd.Result, skillsPos);
        }); 


        ResManager.Instance.AssetLoadAsync<GameObject>("AddCurrentHp", (hd) =>
        {
            Instantiate<GameObject>(hd.Result, datePos);
        }); 
        ResManager.Instance.AssetLoadAsync<GameObject>("AddMaxHp", (hd) =>
        {
            Instantiate<GameObject>(hd.Result, datePos);
        });
        ResManager.Instance.AssetLoadAsync<GameObject>("AddBulletSpeed", (hd) =>
        {
            Instantiate<GameObject>(hd.Result, datePos);
        });
        ResManager.Instance.AssetLoadAsync<GameObject>("AddMoveSpeed", (hd) =>
        {
            Instantiate<GameObject>(hd.Result,datePos);
        }); 
        ResManager.Instance.AssetLoadAsync<GameObject>("AddBulletCapacity", (hd) =>
        {
            Instantiate<GameObject>(hd.Result, datePos);
        });

    }

    public Skill GetRandomSkill()
    {
        if (skills.Count == 0)
            return null;

        int rd = Random.Range(0,skills.Count);
        Skill randomSkill = skills[rd];
        skills.RemoveAt(rd);
        return randomSkill;
    }

    public void AddSkillToList(Skill skill)
    {
        skills.Add(skill);
    }




    public DateModify GetRandomDate()
    {
        if (dates.Count == 0)
            return null;
        int rd =Random.Range(0,dates.Count);
        DateModify randomDate =dates[rd];
        dates.RemoveAt(rd);
        return randomDate;
    }

    public void AddDateToList(DateModify date)
    {
        dates.Add(date);
    }

    public void SetUpProp()
    {
        if (skills.Count>0)
        {
            skillFirst = GetRandomSkill();
            prop1_Image.sprite = skillFirst.image.sprite;
            text1.text = skillFirst.skillName;
            dateFirst = null;
        }
        else
        {
            dateFirst = GetRandomDate();
            prop1_Image.sprite = dateFirst.image.sprite;
            text1.text = dateFirst.propName;
        }

        dateSecond = GetRandomDate();
        prop2_Image.sprite = dateSecond.image.sprite;
        text2.text = dateSecond.propName;

        dateThrid = GetRandomDate();
        prop3_Image.sprite = dateThrid.image.sprite;
        text3.text = dateThrid.propName;
    }

    public void SwitchSkill()
    {
        if (dateFirst == null)
        {
            skillFirst.canUse = true;
        }
        else
        {
            dateFirst.useed = true;
            dates.Add(dateFirst);
        }
        dates.Add(dateSecond);
        dates.Add(dateThrid);
        GameManager.Instance.SwitchUI(GameManager.Instance.inGameUiStr);
    }

    public void SwitchDateSecond()
    {
        dateSecond.useed = true;
        dates.Add(dateSecond);
        if (dateFirst == null)
        {
            skills.Add(skillFirst);
        }
        else
        {
            dates.Add(dateFirst);
        }
        dates.Add(dateThrid);
        GameManager.Instance.SwitchUI(GameManager.Instance.inGameUiStr);
    }

    public void SwitchDateThrid()
    {
        dateThrid.useed = true;
        dates.Add(dateThrid);
        if (dateFirst == null)
        {
            skills.Add(skillFirst);
        }
        else
        {
            dates.Add(dateFirst);
        }
        dates.Add(dateSecond);
        GameManager.Instance.SwitchUI(GameManager.Instance.inGameUiStr);
    }
}
