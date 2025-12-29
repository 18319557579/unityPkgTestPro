using UnityEngine;
using System;

namespace IAASDKPRO
{
    public class IAASDKBridge : MonoBehaviour
    {
        public const string ObjectName = "IAASDKBridge";
        private static IAASDKBridge _instance;

        // 静态创建入口
        public static void Create()
        {
            if (_instance != null) return;

            var go = new GameObject(ObjectName);
            DontDestroyOnLoad(go);
            _instance = go.AddComponent<IAASDKBridge>();
        }

        // Android 回调入口
        public void AwakenUnity(string json)
        {
            try
            {
                var msg = JsonUtility.FromJson<UnityRespone>(json);
                IAASDK.Instance.HandleAndroidMessage(msg.sn, msg.result,msg.status == 0);
            }
            catch (Exception e)
            {
                Debug.LogError($"[IAASDKBridge] Parse error: {e}");
            }
        }

        [Serializable]
        private class UnityRespone
        {
            public int status;
            public int sn;
            public string result;
        }
    }
}