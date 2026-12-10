using UnityEngine;
using UnityEngine.UI;

public class SelectRole : MonoBehaviour
{
    public GameObject RolePhapSu;
    public GameObject RoleXaThu;
    public GameObject RoleDauSi;
    public Transform PointSpawn;

    public GameObject UiSelectRole;
    public CameraFollow cameraFollow;

    public Slider healthBarCharacter;
    public GameObject UiEndCHaracter;
  
    private void Start()
    {
        Select();
    
    }
    public void Select()
    {
        if(cameraFollow.target == null)
        {
            UiSelectRole.SetActive(true);
        }
        else
        {
            UiSelectRole.SetActive(false);
        }
        UiEndCHaracter.SetActive(false);
    }

    public void SelectRolePhapSu()
    {
        GameObject role = Instantiate(RolePhapSu, PointSpawn.position, Quaternion.identity);
        cameraFollow.target = role.transform;
        Character ch = role.GetComponent<Character>();
        ch.healthBar = healthBarCharacter;
        ch.UiEnd = UiEndCHaracter;
        UiSelectRole.SetActive(false);

    }

    public void SelectRoleXaThu()
    {
        GameObject role = Instantiate(RoleXaThu, PointSpawn.position, Quaternion.identity);
        cameraFollow.target = role.transform;
        Character ch = role.GetComponent<Character>();
        ch.healthBar = healthBarCharacter;
        ch.UiEnd = UiEndCHaracter;
        UiSelectRole.SetActive(false);

    }

    public void SelectRoleDauSi()
    {
        GameObject role = Instantiate(RoleDauSi, PointSpawn.position, Quaternion.identity);
        cameraFollow.target = role.transform;
        Character ch = role.GetComponent<Character>();
        ch.healthBar = healthBarCharacter;
        ch.UiEnd = UiEndCHaracter;
        UiSelectRole.SetActive(false);

    }
}
