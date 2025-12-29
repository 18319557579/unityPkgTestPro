using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Android;


//对外接口类：普通静态类
public static class UnitypackageAAR
{
    public static void LinkAnd()
    
    {
        #if UNITY_ANDROID && !UNITY_EDITOR
        // 获取 Android Java 类
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        
        // 替换为你的 AAR 中的类名
        AndroidJavaClass myAndroidClass = new AndroidJavaClass("com.fielong.unitylibrary.MainActivity");
        
        Debug.Log("LinkAnd开始进行Android静态方法的调用");
        // 调用静态方法（示例：调用  方法）
        try
        {
            myAndroidClass.CallStatic("showToast","无消息12161216");
            Debug.Log("LinkAnd获取到了resourt的数值");
        }
        catch (System.Exception)
        {
            Debug.Log("LinkAnd获取到数值失败");
            throw;
        }
        
        // 或者调用实例方法
        // AndroidJavaObject myAndroidObject = myAndroidClass.Call<AndroidJavaObject>("<init>");
        // myAndroidObject.Call("instanceMethod", "parameter");
        #else
        Debug.Log("This code runs only on Android devices.");
        #endif
    }


}
