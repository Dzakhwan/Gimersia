using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MainMenuButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    private float hoverScale = 1.05f;
    private Color hoverColor = Color.white;

    private Button button;
    private Vector3 baseScale;
    private Color baseColor;
    private Graphic targetGraphic;
    private MainMenuController menu;

    public void Initialize(MainMenuController owner)
    {
        menu = owner;
        button = GetComponent<Button>();
        targetGraphic = button.targetGraphic;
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

        menu?.PlayButtonSound();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        ResetVisual();
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        menu?.PlayClickSound();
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
