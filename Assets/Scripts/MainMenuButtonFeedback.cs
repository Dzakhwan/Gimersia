using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private float hoverScale = 1.05f;
    private Color hoverColor = Color.white;

    private Button button;
    private Vector3 baseScale;
    private Color baseColor;
    private Graphic targetGraphic;

    public void Initialize()
    {
        button = GetComponent<Button>();
        targetGraphic = button != null ? button.targetGraphic : null;
        baseScale = transform.localScale;
        baseColor = targetGraphic != null ? targetGraphic.color : Color.white;
    }

    private void OnDisable()
    {
        ResetVisual();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button == null || !button.interactable)
        {
            return;
        }

        transform.localScale = baseScale * hoverScale;
        if (targetGraphic != null)
        {
            targetGraphic.color = hoverColor;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetVisual();
    }

    private void ResetVisual()
    {
        if (baseScale != Vector3.zero)
        {
            transform.localScale = baseScale;
        }

        if (targetGraphic != null)
        {
            targetGraphic.color = baseColor;
        }
    }
}
