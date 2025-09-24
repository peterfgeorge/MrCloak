using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueLine
{
    [TextArea(2, 5)] public string text;
    public bool typeOut = true;
    public int fontSize = 24;
    public TextAlignment alignment = TextAlignment.Left;
    public float duration = 3f;
}

[Serializable]
public class CutsceneImage
{
    [Header("Visuals")]
    public Sprite sprite;
    public bool transitionToBlack;

    [Header("Audio")]
    public AudioClip sfx;

    [Header("Dialogue/Text")]
    public List<DialogueLine> dialogueLines = new List<DialogueLine>();

    [Header("Timing")]
    public float duration = 3f;

    [Header("Animation")]
    public CutsceneAnim animation = CutsceneAnim.None;
}

public enum TextAlignment
{
    Left,
    Center,
    Right,
    MiddleCenter
}

public enum CutsceneAnim
{
    None,
    Fall
}
public class IntroCutsceneManager : MonoBehaviour
{
    [Header("Cutscene Frames")]
    public List<CutsceneImage> cutsceneImages = new List<CutsceneImage>();
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
