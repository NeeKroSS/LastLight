using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Keyboard and mouse share one highlight: hovering a button selects it.
[RequireComponent(typeof(Button))]
public class UiButtonFx : MonoBehaviour, ISelectHandler, IDeselectHandler, IPointerEnterHandler
{
    private Button button;
    private TMP_Text label;
    private string baseText;
    private bool selected;

    private void Awake()
    {
        button = GetComponent<Button>();
        label = GetComponentInChildren<TMP_Text>();
        if (label != null) baseText = label.text;
    }

    private void OnEnable()
    {
        selected = EventSystem.current != null && EventSystem.current.currentSelectedGameObject == gameObject;
        Refresh();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (button.interactable) button.Select();
    }

    public void OnSelect(BaseEventData eventData)
    {
        if (!selected && gameObject.activeInHierarchy) Sfx.Play(Sfx.Id.Type, 0.8f);
        selected = true;
        Refresh();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        selected = false;
        Refresh();
    }

    private void Refresh()
    {
        if (!selected) transform.localScale = Vector3.one;
        if (label == null) return;
        label.text = selected ? $"> {baseText} <" : baseText;
        label.color = selected ? UiFactory.Accent : UiFactory.TextDim;
    }

    private void Update()
    {
        if (!selected) return;
        float pulse = 1f + 0.03f * Mathf.Sin(Time.unscaledTime * 8f);
        transform.localScale = new Vector3(pulse, pulse, 1f);
    }

    private void OnDisable()
    {
        transform.localScale = Vector3.one;
    }
}
