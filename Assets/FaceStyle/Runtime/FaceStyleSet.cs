using System;
using System.Collections.Generic;
using UnityEngine;

// One merged face (a base topology with face style blendshapes) and the style DNA that reproduces each source character.
// Written by the editor's FaceStyleBuilder (sd face_build); read when spawning a character with its style face.
public class FaceStyleSet : ScriptableObject
{
    [Serializable]
    public class Preset
    {
        public string model;
        public string prefix;
        [Tooltip("UMA DNA value (0..1, 0.5 = base face) per entry of dnaNames.")]
        public float[] dna;
    }

    [Tooltip("Race the style DNA converter is attached to.")]
    public string race;
    [Tooltip("Character whose face mesh is the base topology (DNA 0.5 on every entry).")]
    public string baseModel;
    [Tooltip("DNA names, one per PCA component, largest variance first.")]
    public string[] dnaNames = new string[0];
    [Tooltip("Shape offset (in base-face units) reached at DNA 0 / 1 per component: the largest |coordinate| among the characters.")]
    public float[] range = new float[0];
    public List<Preset> presets = new List<Preset>();

    public Preset Find(string model) => presets.Find(p => p.model == model || p.prefix == model);
}
