using UnityEngine;
using System;
using System.Collections.Generic;

namespace IAASDKPRO
{
    public sealed class IAASDK
    {

        // ======================================
        // 对外公开的常量定义
        // ======================================
        #region (ccDevice 模块）
        /// <summary>
        /// 获取设备包名（对应字符串：ccDevice.package）
        /// </summary>
        public const string DePACKAGE = "ccDevice.package";
        
        /// <summary>
        /// 获取版本名（对应字符串：ccDevice.version）
        /// </summary>
        public const string DeVERSION = "ccDevice.version";

        /// <summary>
        /// 埋点（对应字符串：ccDevice.track）
        /// </summary>
        public const string DeTRACK = "ccDevice.track";
        
        /// <summary>
        /// 设备id（对应字符串：ccDevice.openCode）
        /// </summary>
        public const string DeOPENCODE = "ccDevice.openCode";

        /// <summary>
        /// 激励视频广告（对应字符串：ccDevice.Rewarded）
        /// </summary>
        public const string DeREWARDED = "ccDevice.Rewarded";

        /// <summary>
        /// 插屏视频广告（对应字符串：ccDevice.Inter）
        /// </summary>
        public const string DeINTER = "ccDevice.Inter";

        /// <summary>
        /// H5视频广告（对应字符串：ccDevice.H5）
        /// </summary>
        public const string DeH5 = "ccDevice.H5";

        /// <summary>
        /// 系统语言（对应字符串：ccDevice.country）
        /// </summary>
        public const string DeCOUNTRY = "ccDevice.country";

        /// <summary>
        /// 是否买量用户（对应字符串：ccDevice.isHome）
        /// </summary>
        public const string DeISHOME = "ccDevice.isHome";

        /// <summary>
        /// 存储图片到相册（对应字符串：ccDevice.photo）（需要传图片对应的路径）
        /// </summary>
        public const string DePHOTO = "ccDevice.photo";

        /// <summary>
        /// 获取游戏数据存储路径（对应字符串：ccDevice.configs）
        /// </summary>
        public const string DeCONFIGS = "ccDevice.configs";

        /// <summary>
        /// 获取游戏数据（对应字符串：ccDevice.gameString）(适用于短数据)
        /// </summary>
        public const string DeGAMESTR = "ccDevice.gameString";

        /// <summary>
        /// 横幅广告（对应字符串：ccDevice.Banner）
        /// </summary>
        public const string DeBANNER = "ccDevice.Banner";

        /// <summary>
        /// 关闭横幅广告（对应字符串：ccDevice.CloseBanner
        /// </summary>
        public const string DeCLOSEBANNER = "ccDevice.CloseBanner";

        #endregion

        private static readonly IAASDK _instance = new IAASDK();
        public static IAASDK Instance => _instance;
        AndroidJavaClass myAndroidClass;
        private int _snSeed = 0;

        private readonly Dictionary<int, ICallbackEntry> _callbackMap = new();

        private bool _inited;

        private IAASDK() { }

        // ===== 初始化 =====
        public void Init()
        {
            if (_inited) return;
            _inited = true;
            IAASDKBridge.Create();
#if UNITY_ANDROID && !UNITY_EDITOR
            myAndroidClass = new AndroidJavaClass("com.andNative.MainActivity");
#endif
        }

        // ===== 核心 Call =====
        public void Call<T>(
            string action,
            string args,
            Action<IAASDKResult<T>> callback,
            Func<string, T> parser = null
        )
        {
            int sn = NextSn();
            if (callback != null)
            {
                _callbackMap[sn] = new CallbackEntryWithResult<T>(callback, parser);
            }

            var msg = new UnityMessage { action = action, args = args, sn = sn };
            string json = JsonUtility.ToJson(msg);

#if UNITY_ANDROID && !UNITY_EDITOR
            myAndroidClass.CallStatic("onUnityMessage", json);
#else
            // Editor 模拟回调
            HandleAndroidMessage(sn, "editor-mock", true);
#endif
        }

        // ===== Android → Unity 回调处理 =====
        internal void HandleAndroidMessage(int sn, string data, bool success = true, string error = null)
        {
            if (_callbackMap.TryGetValue(sn, out var entry))
            {
                try
                {
                    entry.Invoke(data, success, error);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[IAASDK] Callback error: {e}");
                }
                finally
                {
                    _callbackMap.Remove(sn);
                }
            }
            else
            {
                Debug.LogWarning($"[IAASDK] Unknown sn: {sn}");
            }
        }
        private int NextSn()
        {
            _snSeed++;
            if (_snSeed == int.MaxValue)
                _snSeed = 1;
            return _snSeed;
        }

        [Serializable]
        private class UnityMessage
        {
            public string action;
            public string args;
            public int sn;
        }

        internal interface ICallbackEntry
        {
            void Invoke(string rawData, bool success = true, string error = null);
        }

        internal class CallbackEntryWithResult<T> : ICallbackEntry
        {
            private readonly Action<IAASDKResult<T>> _callback;
            private readonly Func<string, T> _parser;

            public CallbackEntryWithResult(Action<IAASDKResult<T>> callback, Func<string, T> parser)
            {
                _callback = callback;
                _parser = parser;
            }

            public void Invoke(string rawData, bool success = true, string error = null)
            {
                if (success)
                {
                    T value = _parser != null ? _parser(rawData) : (T)(object)rawData;
                    _callback?.Invoke(IAASDKResult<T>.Ok(value));
                }
                else
                {
                    _callback?.Invoke(IAASDKResult<T>.Fail(error));
                }
            }
        }


        //---------测试接口
        //使用String
        public void GetUUID(Action<IAASDKResult<string>> callback)
        {
            Call("ccDevice.getUUID", "", callback);
        }
        //使用int
        public void GetDeviceLevel(Action<IAASDKResult<int>> callback)
        {
            Call("ccDevice.getDeviceLevel", "",
                callback, raw => int.Parse(raw));
        }
    }
}
