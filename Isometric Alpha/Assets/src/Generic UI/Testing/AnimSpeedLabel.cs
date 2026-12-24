using TMPro;
using UnityEngine;

//shows whether AnimationData.animSpeedMod is slowing animations down. DisableOutsideEditor hides it in builds
public class AnimSpeedLabel : MonoBehaviour
{
    private const string slowText = "Slow";
    private const string normalText = "Norm";

    [SerializeField]
    private TextMeshProUGUI label;

    private void OnEnable()
    {
        AnimationData.OnAnimSpeedModChange.AddListener(updateText);

        updateText();
    }

    private void OnDisable()
    {
        AnimationData.OnAnimSpeedModChange.RemoveListener(updateText);
    }

    private void updateText()
    {
        label.text = AnimationData.animSpeedMod == AnimationData.slowAnimSpeedMod ? slowText : normalText;
    }
}
