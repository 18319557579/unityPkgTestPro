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

public class MainActivity extends UnityPlayerActivity {

    private FrameLayout mFrameLayoutIn;


    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        mFrameLayoutIn = mUnityPlayer;

        // 先初始化Activity
        GameConfig.INSTANCE.initActivity(this);
        // 强转自定义 Application 子类
        App myApp = (App) getApplication();
        GameManager.getInstance().initApplication(myApp);

        GameManager.getInstance().initActivity(this, mFrameLayoutIn, new InteractionExitBack() {

            @Override
            public void functionResponse(int i, String s) {
                Log.i("MainActivity","functionResponse");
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
