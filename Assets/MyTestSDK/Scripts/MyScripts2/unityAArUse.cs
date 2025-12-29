using System;
using System.Collections;
using System.Collections.Generic;
using IAASDKPRO;
using UnityEngine;

public class unityAArUse : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        Debug.Log("linkandroid");
        // #if UNITY_ANDROID && !UNITY_EDITOR
        // Debug.Log("linkandroid2");
        // // 获取 Android Java 类
        // AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        // AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        
        // Debug.Log("linkandroid3");
        // // 替换为你的 AAR 中的类名
        // AndroidJavaClass myAndroidClass = new AndroidJavaClass("com.andNative.MainActivity");
        
        // Debug.Log("linkandroid4");
        
        // Debug.Log("开始进行Android静态方法的调用");
        // // 调用静态方法（示例：调用  方法）
        // try
        // {
        //     myAndroidClass.CallStatic("onUnityMessage", "{\"action\":\"ccDevice.package\",\"args\":\"\",\"sn\":4}");
        //     Debug.Log("LinkAnd获取到了resourt的数值");
        // }
        // catch (System.Exception)
        // {
        //     Debug.Log("LinkAnd获取到数值失败");
        //     throw;
        // }
        
        // // 或者调用实例方法
        // // AndroidJavaObject myAndroidObject = myAndroidClass.Call<AndroidJavaObject>("<init>");
        // // myAndroidObject.Call("instanceMethod", "parameter");
        // #else
        // Debug.Log("This code runs only on Android devices.");
        // #endif

        IAASDK.Instance.Init();
        IAASDK.Instance.Call<String>(
            IAASDK.DePACKAGE,
            "",
            result =>
            {
                if (result.Success)
                {
                    Debug.Log("Successxxxx+++++" + result.Data);
                }
                else
                {
                    Debug.Log("Failxxxx-----");
                }
            }
        );

        // IAASDK.Instance.Call<int>(
        //     "ccDevice.package2",
        //     "",
        //     result =>
        //     {
        //         if (result.Success)
        //         {
        //             Debug.Log("xxxx+++++");
        //         }
        //         else
        //         {
        //             Debug.Log("xxxx-----");
        //         }
        //     },
        //     raw => int.Parse(raw)
        // );
        // 0000000
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
