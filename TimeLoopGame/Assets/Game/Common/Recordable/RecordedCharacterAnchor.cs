using System;
using System.Collections.Generic;
using UnityEngine;

public class RecordedCharacterAnchor : MonoBehaviour, IRecordedCharacterAnchor
{
    public int anchorId = -1;
    public int AnchorId => anchorId;

    public XRRecordPlayer player;
    public XRRecordPlayer Player => player;
}

public interface IRecordedCharacterAnchor
{
    int AnchorId { get; }
    XRRecordPlayer Player { get; }
}
