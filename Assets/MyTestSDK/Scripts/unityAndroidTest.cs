using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System;
using UnityEngine.Android;

public class unityAndroidTest : MonoBehaviour
{
    // Start is called before the first frame update
    void Start() {
        // 调用 Android AAR 中的方法
        CallAndroidMethod();
    }

    void CallAndroidMethod() {
        #if UNITY_ANDROID && !UNITY_EDITOR
        // 获取 Android Java 类
        AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        AndroidJavaObject currentActivity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        
        // 替换为你的 AAR 中的类名
        AndroidJavaClass myAndroidClass = new AndroidJavaClass("com.fielong.unitylibrary.MainActivity");
        
        Debug.Log("开始进行Android静态方法的调用");
        // 调用静态方法（示例：调用  方法）
        try
        {
            myAndroidClass.CallStatic("showLog","hello android,from unity hahaha");
            Debug.Log("获取到了resourt的数值");
        }
        catch (System.Exception)
        {
            Debug.Log("获取到数值失败");
            throw;
        }
        
        // 或者调用实例方法
        // AndroidJavaObject myAndroidObject = myAndroidClass.Call<AndroidJavaObject>("<init>");
        // myAndroidObject.Call("instanceMethod", "parameter");
        #else
        Debug.Log("This code runs only on Android devices.");
        #endif
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // 供 Android 调用的静态方法：弹出提示
    public static void ShowToastFromUnity(string message) {
        Debug.Log("收到来自Android的消息");
        Debug.Log($"Unity 收到消息：{message}");
        
        // 在 Unity 中显示提示（示例：用 Debug 模拟，或使用 UI 文本）
        Debug.Log($"[Unity 提示] {message}");
        
        // 如需显示实际 Toast（需 Android 原生代码），可调用 Android 方法：
        // using UnityEngine.Android;
        // AndroidJavaClass unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
        // AndroidJavaObject activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
        // activity.Call("runOnUiThread", new AndroidJavaRunnable(() => {
        //     AndroidJavaClass toastClass = new AndroidJavaClass("android.widget.Toast");
        //     toastClass.CallStatic("makeText", activity, message, toastClass.GetStatic<int>("LENGTH_SHORT")).Call("show");
        // }));
    }

}
