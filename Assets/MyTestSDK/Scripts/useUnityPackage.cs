using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class useUnityPackage : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("开始进行Android静态方法的调用");
        UnitypackageAAR.LinkAnd();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
