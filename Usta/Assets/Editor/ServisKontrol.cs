using UnityEngine;
using System;

public static partial class Kontrol {
    static void ServisAletleri(){
        EmirAc(2);
        var s=d.servis;
        void Kullan(string key){
            var p=ServisHedef.Merkez(key);
            Is(0,"kullan",0,p);
        }
        void Raf()=>Is(0,"rafa");
        var obd=Is(1,"oku");
        Dogru(obd.tip=="obd"&&obd.metin.Contains("P0380")&&Is(0,"oku")==null&&Is(2,"oku")==null,"Servis • özel OBD yanıtı");
        Is(2,"kullan",0,ServisHedef.Merkez("Lokma"));
        Dogru(s.alet=="","Servis • rol sınırı");
        foreach(var entry in MultiJet.Yerlesim()){
            if(!ServisHedef.Rafta(entry.name))continue;
            Kullan(entry.name);
            Dogru(s.alet==(entry.name.StartsWith("Lokma")?"Lokma":entry.name),"Servis • erişim "+entry.name+" / "+s.alet);
            Raf();
        }
        Kullan("Lokma8");Is(0,"uc",-1);Dogru(s.uc==2,"Servis • 8 → 27");
        Is(0,"uc",1);Dogru(s.uc==0,"Servis • 27 → 8");
        Raf();
        var klon=JsonUtility.FromJson<Durum>(JsonUtility.ToJson(d));
        Dogru(klon.senaryo==2&&klon.Toplam==3,"Servis • ağ serileştirme");
    }
}
