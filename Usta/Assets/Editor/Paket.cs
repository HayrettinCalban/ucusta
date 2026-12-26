using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Build.Reporting;
using System.IO;

public static class Paket {
    [MenuItem("Üçler/Windows paketi oluştur")]
    public static void Yap(){
        var path="Assets/Garaj.unity";
        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        new GameObject("Üçler Oto").AddComponent<Oyun>();
        EditorSceneManager.SaveScene(scene,path);
        EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(path,true)};
        PlayerSettings.productName="USTA!";PlayerSettings.companyName="Üçler Oto";
        PlayerSettings.runInBackground=true;
        PlayerSettings.defaultScreenWidth=1440;PlayerSettings.defaultScreenHeight=900;
        PlayerSettings.fullScreenMode=FullScreenMode.Windowed;
        PlayerSettings.resizableWindow=true;
        PlayerSettings.allowFullscreenSwitch=true;
        AssetDatabase.SaveAssets();
        Guncelle();
    }

    // Varlık değişikliklerini mevcut sahneyi yeniden oluşturmadan derle.
    public static void Guncelle(){
        const string path="Assets/Garaj.unity";
        Kontrol.Dene();
        var sabit=KilavuzUretici.Uret(0);
        using(var dosya=new StreamWriter("../ServisKitabi.tsv")){
            for(int i=0;i<10;i++)dosya.WriteLine(string.Join("\t",KilavuzVeri.baslik[i],KilavuzVeri.kod[i],KilavuzVeri.adim[i],KilavuzVeri.uyari[i],string.Join("\t",sabit.Tablo(i))));
        }
        var sonuc=BuildPipeline.BuildPlayer(new[]{path},"../Windows/Usta.exe",BuildTarget.StandaloneWindows64,BuildOptions.None);
        if(sonuc.summary.result!=BuildResult.Succeeded)throw new System.Exception(sonuc.summary.result.ToString());
        Debug.Log("USTA BUILD OK");
    }
}
