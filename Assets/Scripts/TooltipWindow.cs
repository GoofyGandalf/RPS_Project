using TMPro;
using UnityEngine;
using System;

public class TooltipWindow : MonoBehaviour
{
    [SerializeField]
    private GameObject tooltipWindow;

    [SerializeField]
    private TMP_Text tooltipText;

    public event Action TooltipDismissed;

    private void Awake()
    {
        if (tooltipWindow == gameObject)
        {
            Debug.LogError("TooltipWindow must be on an active object outside the tooltip panel.", this);
            return;
        }

        tooltipWindow.SetActive(false);
    }

    public void ShowTooltip()
    {
        tooltipWindow.SetActive(true);
    }

    public void ShowTooltipWithMessage(string message)
    {
        tooltipText.text = $"<mark=#000000FF>{message}</mark>";
        ShowTooltip();
    }

    public void DismissTooltip()
    {
        tooltipWindow.SetActive(false);
        TooltipDismissed?.Invoke();
    }
}
