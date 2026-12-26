using System;
using Concentus.Enums;
using Concentus.Structs;

// 20 ms mono. Header: version, sequence, length of current frame.
// A second copy of the preceding frame repairs an isolated datagram loss.
public sealed class KonusmaKodlayici {
    public const int Hz=48000, N=960, Max=240, Header=7;
    readonly OpusEncoder encoder=OpusEncoder.Create(Hz,1,OpusApplication.OPUS_APPLICATION_VOIP);
    readonly byte[] packet=new byte[Header+2*Max], previous=new byte[Max];
    int length, sequence;
    public KonusmaKodlayici(){
        encoder.Bitrate=48000;
        encoder.Complexity=6;
        encoder.UseVBR=true;
        encoder.SignalType=OpusSignal.OPUS_SIGNAL_VOICE;
    }
    public void Ara(){length=0;}
    public string Kodla(short[] samples){
        int n=encoder.Encode(samples,0,N,packet,Header,Max);
        packet[0]=1;
        ++sequence;
        for(int i=0;i<4;i++)packet[1+i]=(byte)(sequence>>(8*i));
        packet[5]=(byte)n;packet[6]=(byte)(n>>8);
        Buffer.BlockCopy(previous,0,packet,Header+n,length);
        string result=Convert.ToBase64String(packet,0,Header+n+length);
        Buffer.BlockCopy(packet,Header,previous,0,n);
        length=n;
        return result;
    }
}

public sealed class KonusmaAlici {
    const int N=KonusmaKodlayici.N, Header=KonusmaKodlayici.Header, Max=KonusmaKodlayici.Max;
    readonly OpusDecoder decoder=OpusDecoder.Create(KonusmaKodlayici.Hz,1);
    readonly short[] samples=new short[N];
    public readonly SesTampon tampon=new SesTampon();
    public int Kurtarilan {get;private set;}
    public int Gizlenen {get;private set;}
    int last;
    bool active;
    float time;
    byte[] waiting;
    float due;
    public void BekleyeniIsle(float now){
        if(waiting!=null&&now>=due){
            var b=waiting;waiting=null;
            IsleyerekAl(b,now);
        }
    }
    public void Sil(){
        waiting=null;active=false;decoder.ResetState();tampon.Sil();
    }
    float Coz(byte[] data,int offset,int length){
        int count=decoder.Decode(data,offset,length,samples,0,N,false);
        if(count!=N)throw new ArgumentException("Opus frame size");
        return tampon.Ekle(samples);
    }
    public float Al(string value,float now){
        if(string.IsNullOrEmpty(value)||value.Length>652)return -1;
        try{
            byte[] b=Convert.FromBase64String(value);
            if(b.Length<=Header||b[0]!=1)return -1;
            int seq=BitConverter.ToInt32(b,1), n=b[5]+256*b[6], prev=b.Length-Header-n;
            if(n<1||n>Max||prev<0||prev>Max)return -1;
            // Wait briefly for an out-of-order packet before declaring a burst loss.
            if(waiting!=null){
                int pending=BitConverter.ToInt32(waiting,1);
                if(pending==seq)return -1;
                if(unchecked(seq-pending)>0){due=now;BekleyeniIsle(now);}
            }
            if(active&&unchecked(seq-last)==3&&now-time<.25f&&waiting==null){
                waiting=b;due=now+.023f;return 0;
            }
            float rms=IsleyerekAl(b,now);
            if(waiting!=null&&unchecked(BitConverter.ToInt32(waiting,1)-last)<=2){
                var next=waiting;waiting=null;IsleyerekAl(next,now);
            }
            return rms;
        }catch(FormatException){return -1;}
    }
    float IsleyerekAl(byte[] b,float now){
        try{
            int seq=BitConverter.ToInt32(b,1),n=b[5]+256*b[6],prev=b.Length-Header-n;
            int gap=unchecked(seq-last-1);
            if(active&&gap<0&&now-time<1f)return -1;
            if(active&&(gap>4||gap<0||now-time>1f)){Sil();}
            if(active){
                while(gap>1){Coz(null,0,0);Gizlenen++;gap--;}
                if(gap==1&&prev>0){Coz(b,Header+n,prev);Kurtarilan++;}
                else if(gap==1){Coz(null,0,0);Gizlenen++;}
            }else if(prev>0){Coz(b,Header+n,prev);}
            float level=Coz(b,Header,n);
            time=now;last=seq;active=true;
            return level;
        }catch(ArgumentException){Sil();return -1;}
        catch(Concentus.OpusException){Sil();return -1;}
    }
}

// Main thread writes decoded frames. Audio thread requests exactly one mixer block.
public sealed class SesTampon {
    const int N=KonusmaKodlayici.N;
    readonly float[] data=new float[12*N];
    readonly object sync=new object();
    int head,count;
    double phase;
    float tail;
    bool running;
    public int Doluluk {get{lock(sync)return count;}}
    public int Kesinti {get;private set;}
    public void Sil(){lock(sync){head=count=0;phase=tail=0;running=false;}}
    public float Ekle(short[] samples){
        double sum=0;
        lock(sync){
            if(count+N>data.Length){
                head=(head+count-5*N)%data.Length;
                count=5*N;
            }
            int start=(head+count)%data.Length;
            for(int i=0;i<N;i++){
                float x=samples[i]/32768f;
                data[(start+i)%data.Length]=x;sum+=x*x;
            }
            count+=N;
            if(count>=5*N)running=true;
        }
        return (float)Math.Sqrt(sum/N);
    }
    public void Oku(float[] output,int channels,int rate){
        lock(sync){
            double step=(double)KonusmaKodlayici.Hz/rate;
            // Small drift correction for independent microphone and speaker clocks.
            if(count>7*N)step*=1.006;
            else if(count<2*N)step*=.996;
            for(int i=0;i<output.Length;i+=channels){
                if(running&&count>=Math.Max(2,(int)step+1)){
                    float a=data[head];
                    tail=a+(data[(head+1)%data.Length]-a)*(float)phase;
                    phase+=step;
                    int used=(int)phase;phase-=used;
                    head=(head+used)%data.Length;count-=used;
                }else{
                    if(running){running=false;Kesinti++;phase=0;head=count=0;}
                    tail=Math.Abs(tail)<.00001f?0:tail*.94f;
                }
                for(int c=0;c<channels;c++)output[i+c]=tail;
            }
        }
    }
}

