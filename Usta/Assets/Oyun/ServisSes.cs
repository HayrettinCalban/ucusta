using UnityEngine;
using System;

// Short synthesized workshop sounds. No runtime file I/O or microphone input.
public sealed partial class Ses {
    AudioSource akisKaynak;
    int sonOlay,sonTork;
    void ServisSesleri(GameObject g){
        akisKaynak=g.AddComponent<AudioSource>();
        akisKaynak.loop=true;akisKaynak.playOnAwake=false;
        var rng=new System.Random(13);
        double Sin(double hz,double t)=>Math.Sin(Math.PI*2*hz*t);
        double Noise()=>rng.NextDouble()*2-1;
        void Klip(string ad,float uzunluk,Func<double,double> ornek){
            int n=(int)(Hz*uzunluk);
            var veri=new float[n];
            for(int i=0;i<n;i++){
                float fade=Mathf.Clamp01(Mathf.Min(i,n-1-i)/(Hz*.003f));
                veri[i]=Mathf.Clamp((float)ornek(i/(double)Hz)*fade,-1,1);
            }
            var ses=AudioClip.Create(ad,n,1,Hz,false);ses.SetData(veri,0);dosya[ad]=ses;
        }
        double Metal(double t,double f)=>(.44*Sin(f,t)+.28*Sin(f*2.31,t)+.22*Noise())*Math.Exp(-43*t);
        Klip("tork",.155f,t=>Metal(t,1180)+(t<.029?0:Metal(t-.029,677)*.78));
        Klip("bipOlcum",.21f,t=>.28*Sin(1030,t)+.05*Sin(2060,t));
        Klip("uymaz",.28f,t=>.46*Sin(215-192*t,t)*Math.Exp(-10*t)+.09*Noise()*Math.Exp(-21*t));
        Klip("al",.14f,t=>Metal(t,526));
        Klip("birak",.18f,t=>Metal(t,297));
        Klip("tak",.19f,t=>Metal(t,836));
        Klip("firca",.44f,t=>Noise()*(.09+.07*Sin(7,t)));
        for(int j=0;j<3;j++){
            int count=j+1;
            Klip("uc"+j,.14f*count,t=>Metal(t%.14,750+170*count));
        }
        Klip("ritim",1.1f,t=>Metal(t%.25,352)*.62);
        Klip("vuruntu",1.1f,t=>Metal(t%.22,663)+Metal(t%.37,1387)*.8);
        Klip("hava",.72f,t=>Noise()*.1*Math.Sin(t*Math.PI/.72));
        Klip("sprey",1,t=>Noise()*(.135+.019*Sin(7,t)));
        Klip("vakum",1,t=>.18*Sin(101,t)+.056*Sin(307,t)+Noise()*.091);
        Klip("yag",1,t=>.19*Sin(285,t+.003*Sin(7,t))*(.62+.38*Sin(5,t))+.064*Noise());
    }
    void ServisDinle(Servis s){
        if(sonTork!=s.tork){
            if(s.tork>sonTork)fx.PlayOneShot(dosya["tork"],.87f);
            sonTork=s.tork;
        }
        if(sonOlay!=s.olay){
            sonOlay=s.olay;
            if(s.ses=="bitti")fx.PlayOneShot(cozulduKlip,.47f);
            else if(s.ses!="sessiz"&&dosya.TryGetValue(s.ses=="bip"?"bipOlcum":s.ses,out var klip))
                fx.PlayOneShot(klip,.72f);
        }
        if(s.islem!="sprey"&&s.islem!="vakum"&&s.islem!="yag"){
            if(akisKaynak.isPlaying)akisKaynak.Stop();
            return;
        }
        var loop=dosya[s.islem];
        if(!akisKaynak.isPlaying||akisKaynak.clip!=loop){
            akisKaynak.clip=loop;akisKaynak.Play();
        }
        akisKaynak.pitch=s.islem=="yag"?.76f+s.sure*.21f:s.islem=="vakum"?1+s.sure*.095f:1;
    }
}
