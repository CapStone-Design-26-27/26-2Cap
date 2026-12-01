using UnityEngine;

public class UIManager : MonoBehaviour
{
    // 바구니 집중 중에만 보이는 전체 보기 버튼
    [SerializeField] private GameObject btnOverview;

    private void OnEnable()
    {
        CameraFocusController.OnFocusChanged += UpdateCameraUI;
    }

    private void OnDisable()
    {
        CameraFocusController.OnFocusChanged -= UpdateCameraUI;
    }

    private void Start()
    {
        UpdateCameraUI(GameManager.Inst.FocusedBasket);
    }

    private void UpdateCameraUI(Basket focused)
    {
        if (btnOverview != null)
            btnOverview.SetActive(focused != null);
    }
}
