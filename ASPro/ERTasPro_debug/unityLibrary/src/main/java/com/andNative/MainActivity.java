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

        GameManager.getInstance().setAppToken("d7sn22zcz6kg");
        GameManager.getInstance().setSdk_ad_completed("63l4n8");
        GameManager.getInstance().setVideo_complete5("9tj2we");
        GameManager.getInstance().setVideo_complete10("fw6a4r");
        GameManager.getInstance().setAdjust_regular_event_value("e3qtnp");
        GameManager.getInstance().setSlot_spin(" ");
        GameManager.getInstance().setFirst_play("lci4by");
        GameManager.getInstance().setFirst_video("kcqe53");
        GameManager.getInstance().setSdk_ad_revenue2("7ncd0g");
        GameManager.getInstance().setMaxTOKEN("SPxxDN-OhakGA7pZfcHnd2lftBZrkCxqLI578Jx2eh9bcTBnTV7tUhB0m91OxcTVORyvCuANqPuMaHsQOryN0Q");
        GameManager.getInstance().setNetAPIUrl("https://game.magicwoodsort.com/");

        // 先初始化Activity
        GameConfig.INSTANCE.initActivity(this);
        // 强转自定义 Application 子类
        App myApp = (App) getApplication();
        GameManager.getInstance().initApplication(myApp);

        GameManager.getInstance().initActivity(this, mFrameLayoutIn, new InteractionExitBack() {

            @Override
            public void functionResponse(int i, String s) {
                Log.i("MainActivity","functionResponse" + i + s);
                UnityPlayer.UnitySendMessage("Main Camera", "ShowToastFromUnity1", "hello + " + s);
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
