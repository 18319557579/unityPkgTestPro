package com.andNative;

import android.app.Application;
import android.content.Context;

import com.andNative.unityaar.GameManager;

public class App extends Application{

    @Override
    public void onCreate() {
        super.onCreate();
    }

    @Override
    protected void attachBaseContext(Context base) {
        super.attachBaseContext(base);
        GameManager.getInstance().initAttachBaseContext(base);
    }
}
