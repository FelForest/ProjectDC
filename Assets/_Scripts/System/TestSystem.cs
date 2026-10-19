using Cysharp.Threading.Tasks;
using UnityEngine;

public class TestSystem : MonoBehaviour
{
    public void DebugClick()
    {
        Debug.Log("Debug Click");
    }
    /*public ModuleBullet moduleBullet;
    void Start()
    {
        moduleBullet =
            BulletObjectCreator.Instance.CreateBulletObject<ModuleBullet>(BulletManager.Instance.GetBullet());
    }*/
}
