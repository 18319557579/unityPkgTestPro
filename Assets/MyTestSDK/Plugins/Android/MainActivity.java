package com.andNative;

import android.os.Bundle;
import android.util.Log;
import android.view.MotionEvent;
import android.view.WindowManager;
import android.widget.FrameLayout;

import com.andNative.unityaar.GameConfig;
import com.andNative.unityaar.GameManager;
import com.andNative.unityaar.bridge.callback.InteractionExitBack;
import com.unity3d.player.UnityPlayerActivity;
import com.unity3d.player.UnityPlayer;

public class MainActivity extends UnityPlayerActivity {

    private FrameLayout mFrameLayoutIn;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        mFrameLayoutIn = mUnityPlayer;

        GameManager.getInstance().setAppToken("rks1uggpli4g");
        GameManager.getInstance().setSdk_ad_completed("iplyx9");
        GameManager.getInstance().setVideo_complete5("7qj6ia");
        GameManager.getInstance().setVideo_complete10("lpz230");
        GameManager.getInstance().setAdjust_regular_event_value("ykbm5u");
        GameManager.getInstance().setFirst_play("kqrsoq");
        GameManager.getInstance().setFirst_video("fhfhbt");
        GameManager.getInstance().setSdk_ad_revenue2("gvngql");
        GameManager.getInstance().setMaxTOKEN("MPwgtTS_JR5flEMOp0WcTvnuCTT5_a8JH54abLuAPQ0mvO1h0tk7_TG6w6MdSkNqcJLA09D5yX4wg8DK2R3h36");
        GameManager.getInstance().setNetAPIUrl("https://sdk.solitairepokergame.com/");

        // 先初始化Activity
        GameConfig.INSTANCE.initActivity(this);
        // 强转自定义 Application 子类
        App myApp = (App) getApplication();
        GameManager.getInstance().initApplication(myApp);

        GameManager.getInstance().initActivity(this, mFrameLayoutIn, new InteractionExitBack() {

            @Override
            public void functionResponse(int i, String s) {
                Log.i("MainActivity","functionResponse" + i + s);
                UnityPlayer.UnitySendMessage("IAASDKBridge", "AwakenUnity", s);
            }

            @Override
            public void hideVirtualButton() {
                Log.i("MainActivity","hideVirtualButton");
            }

            @Override
            public void debugShowString(String s) {
                Log.i("MainActivity","debugShowString");
            }
        });

        // 添加安全窗口标记
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_SECURE,
                WindowManager.LayoutParams.FLAG_SECURE);

    }

    @Override
    public void onWindowAttributesChanged(WindowManager.LayoutParams params) {
        super.onWindowAttributesChanged(params);
        GameManager.getInstance().initOnWindowAttributesChanged();
    }

    @Override
    protected void onResume() {
        super.onResume();
        GameManager.getInstance().initOnResume();

        // 添加安全窗口标记
        getWindow().setFlags(WindowManager.LayoutParams.FLAG_SECURE,
                WindowManager.LayoutParams.FLAG_SECURE);

    }

    @Override
    public void onBackPressed() {
        GameManager.getInstance().initOnBackPressed();
        super.onBackPressed();
    }

    @Override
    protected void onDestroy() {
        super.onDestroy();
        GameManager.getInstance().initOnDestroy();
    }

    @Override
    public boolean dispatchTouchEvent(MotionEvent ev) {
        GameManager.getInstance().initDispatchTouchEvent(ev);
        return super.dispatchTouchEvent(ev);
    }

    @Override
    public void onRequestPermissionsResult(int requestCode, String[] permissions, int[] grantResults) {
        super.onRequestPermissionsResult(requestCode, permissions, grantResults);
        GameManager.getInstance().initOnRequestPermissionsResult(requestCode,permissions,grantResults);
    }

    public static void onUnityMessage(String unityMsg){
        // 处理来自 Unity 的消息
        Log.d("UnityCallback", "Received: " + unityMsg);
        GameManager.getInstance().awakenFunction(unityMsg);
    }

}
