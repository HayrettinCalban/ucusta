using System;
using System.Collections.Generic;
using UnityEngine;

// MultiJet.json stores absolute mounting positions. Atolye.bytes stores pivot-local meshes.
public sealed partial class MultiJet {
    [Serializable] public sealed class Entry {
        public string name, station, parent;
        public Vector3 pos;
        public float grey;
        public bool hidden, tactile;
    }
    [Serializable] sealed class Layout {
        public Entry[] parts;
    }

    readonly Dictionary<string,Transform> parts = new Dictionary<string,Transform>();
    readonly List<GameObject> labels = new List<GameObject>();
    readonly Transform needle, fan, stethoscope;
    readonly Transform[] pulleys = new Transform[3];
    // The fan tilt is baked into the mesh by Export.py.
    static readonly Vector3 FanAxis = Quaternion.Euler(55,0,0) * Vector3.up;
    bool blind;

    public static Entry[] Yerlesim()=>JsonUtility.FromJson<Layout>(Resources.Load<TextAsset>("MultiJet").text).parts;
    public MultiJet(Func<string,float,Transform> model) {
        var root = new GameObject("1.3 D-Jet 16V").transform;
        var sections = new Dictionary<string,Transform>();
        var props = new MaterialPropertyBlock();
        foreach (var entry in Yerlesim()) {
            if (!sections.TryGetValue(entry.station, out var section)) {
                section = new GameObject(entry.station).transform;
                section.SetParent(root, false);
                sections.Add(entry.station, section);
            }
            var tr = model("MJ_"+entry.name, entry.grey);
            tr.SetParent(string.IsNullOrEmpty(entry.parent) ? section : parts[entry.parent], false);
            tr.position = entry.pos;
            tr.gameObject.SetActive(!entry.hidden);
            if (entry.tactile) {
                props.SetFloat("_Tactile", .23f);
                tr.GetComponent<Renderer>().SetPropertyBlock(props);
            }
            if (entry.name.EndsWith("Yazi", StringComparison.Ordinal)) labels.Add(tr.gameObject);
            parts.Add(entry.name, tr);
        }
        needle = parts["BasincGosterge"];
        stethoscope = parts["Stetoskop"];
        fan = parts["FanPervane"];
        for (int i=0; i<3; i++) pulleys[i] = parts["Kasnak"+(i+1)];
        Hazirla();
    }

    public void Equip(UstaFigur mechanic) {
        parts["StetoskopAskisi"].gameObject.SetActive(false);
        mechanic.StetoskopTak(stethoscope);
    }

    public void UpdateView(bool monochrome, float pressure, bool running) {
        if (blind != monochrome) {
            blind = monochrome;
            foreach (var label in labels) label.SetActive(!blind);
        }
        needle.localRotation = Quaternion.Euler(0, Mathf.Lerp(-86,86,pressure), 0);
        if (running) {
            float angle = 540 * Time.unscaledDeltaTime;
            fan.Rotate(FanAxis, angle);
            foreach (var pulley in pulleys) pulley.Rotate(Vector3.up, angle * .8f);
            Kayis(Time.unscaledDeltaTime);
        }
    }
}
