using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Threading.Tasks;
using Unity.Collections;
using Unity.Networking.Transport;
using Unity.Networking.Transport.Error;
using Unity.Networking.Transport.Relay;
using Unity.Networking.Transport.Utilities;
using Unity.Services.Authentication;
using Unity.Services.Core;
using Unity.Services.Relay;
using Unity.Services.Relay.Models;
using UnityEngine;

// Unity Relay + Unity Transport (UTP 6.5) layer plugged directly underneath Oda.
// Preserves the existing host-authoritative Tur + Ses voice routing architecture without rewrite.
public partial class Oda {
    const int RelayMaxPayload = 16384;
    const int RelayReliableWindow = 128;

    public string OdaKodu { get; private set; } = "";
    public bool RelayMi => relayAktif || relayHazirlaniyor;

    NetworkDriver relayDriver;
    NetworkPipeline guvenilirHat, sesHat;
    readonly NetworkConnection[] relayConn = new NetworkConnection[3];
    readonly Queue<string>[] relayKuyruk = { new Queue<string>(), new Queue<string>(), new Queue<string>() };
    bool relayAktif, relayHazirlaniyor;
    int relayNesil;

    void RelayKapat() {
        relayNesil++;
        relayHazirlaniyor = false;
        relayAktif = false;
        OdaKodu = "";
        for (int i = 0; i < 3; i++) {
            if (relayDriver.IsCreated && relayConn[i].IsCreated) {
                try { relayDriver.Disconnect(relayConn[i]); } catch { }
            }
            relayConn[i] = default;
            relayKuyruk[i].Clear();
        }
        if (relayDriver.IsCreated) {
            try { relayDriver.ScheduleUpdate().Complete(); } catch { }
            try { relayDriver.Dispose(); } catch { }
            relayDriver = default;
        }
        guvenilirHat = default;
        sesHat = default;
    }

    static RelayServerEndpoint EndpointSec(List<RelayServerEndpoint> endpoints) {
        if (endpoints == null || endpoints.Count == 0) return null;
        RelayServerEndpoint dtls = null, udp = null;
        foreach (var ep in endpoints) {
            if (ep == null) continue;
            if (ep.ConnectionType == RelayServerEndpoint.ConnectionTypeDtls) dtls = ep;
            else if (ep.ConnectionType == RelayServerEndpoint.ConnectionTypeUdp) udp = ep;
        }
        return dtls ?? udp ?? endpoints[0];
    }

    void RelaySurucuAc(RelayServerData serverData) {
        var settings = new NetworkSettings();
        try {
            settings.WithRelayParameters(ref serverData, 3000);
            settings.WithFragmentationStageParameters(payloadCapacity: RelayMaxPayload);
            settings.WithReliableStageParameters(windowSize: RelayReliableWindow);
            relayDriver = NetworkDriver.Create(settings);
        } finally {
            settings.Dispose();
        }
        guvenilirHat = relayDriver.CreatePipeline(
            typeof(FragmentationPipelineStage),
            typeof(ReliableSequencedPipelineStage));
        sesHat = relayDriver.CreatePipeline(typeof(FragmentationPipelineStage));
    }

    static async Task UgsHazirlaAsync() {
        if (UnityServices.State != ServicesInitializationState.Initialized) {
            await UnityServices.InitializeAsync();
        }
        if (!AuthenticationService.Instance.IsSignedIn) {
            try {
                // Per-process profile avoids PlayerId collisions when testing multiple local builds on one PC.
                string profil = "u" + (Process.GetCurrentProcess().Id % 100000);
                AuthenticationService.Instance.SwitchProfile(profil);
            } catch { }
            await AuthenticationService.Instance.SignInAnonymouslyAsync();
        }
    }

    static string RelayHataMetni(Exception ex) {
        if (ex is RelayServiceException rex) {
            switch (rex.Reason) {
                case RelayExceptionReason.JoinCodeNotFound:
                case RelayExceptionReason.EntityNotFound:
                    return "Oda kodu bulunamadı. Kodu kontrol et.";
                case RelayExceptionReason.AllocationNotFound:
                    return "Oda kapanmış veya süresi dolmuş.";
                case RelayExceptionReason.InactiveProject:
                case RelayExceptionReason.Unauthorized:
                case RelayExceptionReason.Forbidden:
                    return "Unity Relay etkin değil veya proje yetkisi yok. Unity Dashboard'da Relay'i aç.";
                case RelayExceptionReason.RateLimited:
                    return "Çok sık deneme yapıldı, birkaç saniye bekle.";
                case RelayExceptionReason.NoSuitableRelay:
                case RelayExceptionReason.ServiceUnavailable:
                    return "Uygun Relay sunucusu bulunamadı, tekrar dene.";
                case RelayExceptionReason.NetworkError:
                case RelayExceptionReason.RequestTimeOut:
                    return "İnternet bağlantısı kurulamadı.";
            }
            return "Relay hatası: " + rex.Reason;
        }
        if (ex is RequestFailedException rfe) {
            return "Unity servis hatası (" + rfe.ErrorCode + "): " + rfe.Message;
        }
        return "Relay bağlantısı kurulamadı. İnternetini kontrol et.";
    }

    public void KurRelay() {
        Kapat();
        int nesil = relayNesil;
        relayHazirlaniyor = true;
        bas = Time.realtimeSinceStartup;
        bilgi = "Unity Relay bağlantısı kuruluyor…";
        _ = RelayKurAsync(nesil);
    }

    async Task RelayKurAsync(int nesil) {
        try {
            await UgsHazirlaAsync();
            if (nesil != relayNesil) return;

            bilgi = "Oda kodu alınıyor…";
            Allocation alloc = null;
            foreach (string bolge in new[] { "europe-central2", "europe-west4", null }) {
                try {
                    alloc = await RelayService.Instance.CreateAllocationAsync(2, bolge);
                    break;
                } catch (RelayServiceException rex) when (bolge != null && (rex.Reason == RelayExceptionReason.RegionNotFound || rex.Reason == RelayExceptionReason.NoSuitableRelay)) {
                    continue;
                }
            }
            if (nesil != relayNesil) return;

            string kod = await RelayService.Instance.GetJoinCodeAsync(alloc.AllocationId);
            if (nesil != relayNesil) return;

            var ep = EndpointSec(alloc.ServerEndpoints);
            if (ep == null) throw new InvalidOperationException("Relay sunucu adresi alınamadı.");
            var rsd = new RelayServerData(
                ep.Host, (ushort)ep.Port,
                alloc.AllocationIdBytes, alloc.ConnectionData, alloc.ConnectionData,
                alloc.Key, ep.Secure, ep.ConnectionType == RelayServerEndpoint.ConnectionTypeWss);

            RelaySurucuAc(rsd);
            if (relayDriver.Bind(NetworkEndpoint.AnyIpv4) != 0 || relayDriver.Listen() != 0) {
                throw new InvalidOperationException("Relay portu bağlanamadı.");
            }

            relayAktif = true;
            relayHazirlaniyor = false;
            OdaKodu = kod.Trim().ToUpperInvariant();
            sunucu = new Tur();
            sunucu.Baglan(0, true);
            ben = 0;
            d = sunucu.d;
            d.senaryo = 0;
            simdi = Time.realtimeSinceStartup;
            son = 0;
            bilgi = "";
            UnityEngine.Debug.Log("RELAY HOST OK kod=" + OdaKodu + " region=" + alloc.Region + " ep=" + ep.ConnectionType);
        } catch (Exception ex) {
            if (nesil != relayNesil) return;
            UnityEngine.Debug.LogError("RELAY HOST HATA: " + ex);
            Kapat(RelayHataMetni(ex));
        }
    }

    public void GirRelay(string kod) {
        Kapat();
        string temiz = (kod ?? "").Trim().ToUpperInvariant();
        if (temiz.Length < 4 || temiz.Length > 12) {
            bilgi = "Geçerli bir oda kodu gir (örn: A7K9XP).";
            return;
        }
        int nesil = relayNesil;
        relayHazirlaniyor = true;
        OdaKodu = temiz;
        bas = Time.realtimeSinceStartup;
        bilgi = "Oda koduna bağlanılıyor…";
        _ = RelayGirAsync(temiz, nesil);
    }

    async Task RelayGirAsync(string kod, int nesil) {
        try {
            await UgsHazirlaAsync();
            if (nesil != relayNesil) return;

            bilgi = "Oda aranıyor (" + kod + ")…";
            JoinAllocation join = await RelayService.Instance.JoinAllocationAsync(kod);
            if (nesil != relayNesil) return;

            var ep = EndpointSec(join.ServerEndpoints);
            if (ep == null) throw new InvalidOperationException("Relay sunucu adresi alınamadı.");
            var rsd = new RelayServerData(
                ep.Host, (ushort)ep.Port,
                join.AllocationIdBytes, join.ConnectionData, join.HostConnectionData,
                join.Key, ep.Secure, ep.ConnectionType == RelayServerEndpoint.ConnectionTypeWss);

            RelaySurucuAc(rsd);
            if (relayDriver.Bind(NetworkEndpoint.AnyIpv4) != 0) {
                throw new InvalidOperationException("Relay istemci portu bağlanamadı.");
            }
            relayConn[0] = relayDriver.Connect();
            if (!relayConn[0].IsCreated) {
                throw new InvalidOperationException("Oda sahibine bağlanılamadı.");
            }

            relayAktif = true;
            relayHazirlaniyor = false;
            OdaKodu = kod;
            bas = Time.realtimeSinceStartup;
            bilgi = "Odaya giriliyor…";
            UnityEngine.Debug.Log("RELAY CLIENT BIND OK kod=" + kod + " region=" + join.Region + " ep=" + ep.ConnectionType);
        } catch (Exception ex) {
            if (nesil != relayNesil) return;
            UnityEngine.Debug.LogError("RELAY CLIENT HATA: " + ex);
            Kapat(RelayHataMetni(ex));
        }
    }

    bool RelayPaketYolla(int i, string json, bool opsiyonel) {
        if (!relayAktif || !relayDriver.IsCreated || !relayConn[i].IsCreated) return false;
        if (relayDriver.GetConnectionState(relayConn[i]) != NetworkConnection.State.Connected) {
            if (!opsiyonel && relayKuyruk[i].Count < 120) relayKuyruk[i].Enqueue(json);
            return false;
        }
        byte[] bytes = Encoding.UTF8.GetBytes(json);
        if (bytes.Length + 4 > RelayMaxPayload) return true;
        var hat = opsiyonel ? sesHat : guvenilirHat;
        int rc = relayDriver.BeginSend(hat, relayConn[i], out var writer, bytes.Length + 4);
        if (rc != 0) {
            if (!opsiyonel && rc == (int)StatusCode.NetworkSendQueueFull && relayKuyruk[i].Count < 120) {
                relayKuyruk[i].Enqueue(json);
            }
            return false;
        }
        writer.WriteInt(bytes.Length);
        writer.WriteBytes(bytes.AsSpan());
        int endRc = relayDriver.EndSend(writer);
        if (endRc < 0) {
            if (!opsiyonel && endRc == (int)StatusCode.NetworkSendQueueFull && relayKuyruk[i].Count < 120) {
                relayKuyruk[i].Enqueue(json);
            }
            return false;
        }
        return true;
    }

    void RelayYaz(int i, string json, bool opsiyonel) {
        if (!opsiyonel && relayKuyruk[i].Count > 0) {
            if (relayKuyruk[i].Count < 120) relayKuyruk[i].Enqueue(json);
            return;
        }
        RelayPaketYolla(i, json, opsiyonel);
    }

    void RelayKuyrukBosalt(int i) {
        while (relayKuyruk[i].Count > 0) {
            string s = relayKuyruk[i].Peek();
            if (!RelayPaketYolla(i, s, false)) break;
            relayKuyruk[i].Dequeue();
        }
    }

    static bool RelayMesajOku(ref DataStreamReader reader, out string json) {
        json = null;
        if (reader.Length < 4) return false;
        int len = reader.ReadInt();
        if (len < 1 || len > RelayMaxPayload || len > reader.Length - reader.GetBytesRead()) return false;
        byte[] buf = new byte[len];
        reader.ReadBytes(buf.AsSpan());
        json = Encoding.UTF8.GetString(buf);
        return true;
    }

    void RelayGuncelle(float t) {
        if (!relayAktif || !relayDriver.IsCreated) return;
        relayDriver.ScheduleUpdate().Complete();

        var durum = relayDriver.GetRelayConnectionStatus();
        if (durum == RelayConnectionStatus.AllocationInvalid) {
            Kapat("Unity Relay oturumu kapandı.");
            return;
        }

        if (Kurucu) {
            NetworkConnection gelen;
            while ((gelen = relayDriver.Accept()) != default) {
                int slot = !relayConn[1].IsCreated ? 1 : !relayConn[2].IsCreated ? 2 : -1;
                if (slot < 0) {
                    relayDriver.Disconnect(gelen);
                } else {
                    relayConn[slot] = gelen;
                    relayKuyruk[slot].Clear();
                    sunucu.Baglan(slot, true);
                    son = 0;
                    bilgi = "";
                }
            }
            for (int i = 1; i <= 2; i++) {
                if (!relayConn[i].IsCreated) continue;
                RelayKuyrukBosalt(i);
                NetworkEvent.Type ev;
                while ((ev = relayDriver.PopEventForConnection(relayConn[i], out var reader)) != NetworkEvent.Type.Empty) {
                    if (ev == NetworkEvent.Type.Data) {
                        if (RelayMesajOku(ref reader, out var m)) {
                            try { Isle(i, JsonUtility.FromJson<Ileti>(m)); }
                            catch { relayDriver.Disconnect(relayConn[i]); }
                        }
                    } else if (ev == NetworkEvent.Type.Disconnect) {
                        relayConn[i] = default;
                        relayKuyruk[i].Clear();
                        sunucu.Baglan(i, false);
                        bilgi = "Bir usta ayrıldı. Hazırlıklar sıfırlandı.";
                        son = 0;
                        break;
                    }
                }
            }
        } else {
            if (!relayConn[0].IsCreated) {
                Kapat("Bağlantı kapandı.");
                return;
            }
            if (relayDriver.GetConnectionState(relayConn[0]) == NetworkConnection.State.Connected) {
                RelayKuyrukBosalt(0);
            }
            NetworkEvent.Type ev;
            while ((ev = relayDriver.PopEventForConnection(relayConn[0], out var reader)) != NetworkEvent.Type.Empty) {
                if (ev == NetworkEvent.Type.Connect) {
                    bilgi = "";
                } else if (ev == NetworkEvent.Type.Data) {
                    if (RelayMesajOku(ref reader, out var m)) {
                        try { Yanit(JsonUtility.FromJson<Ileti>(m)); }
                        catch { Kapat("Veri okuma hatası."); return; }
                    }
                } else if (ev == NetworkEvent.Type.Disconnect) {
                    Kapat(ben < 0 ? "Oda dolu veya bağlantı kapandı." : "Oda sahibi ayrıldı. Tur iptal edildi.");
                    return;
                }
            }
        }
    }
}
