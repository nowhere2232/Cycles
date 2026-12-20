using TMPro;
using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private TMP_Text _logText;

    [Header("Color")]
    [SerializeField] private float _speedThreshold = 1f;
    [SerializeField] private Color _normalColor = Color.white;
    [SerializeField] private Color _slowColor = Color.red;

    private Rigidbody _rb;
    private Renderer _renderer;
    private bool _isSlow;
    private float _slowTimer;

    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _renderer = GetComponent<Renderer>();
        _renderer.material.color = _normalColor;
    }

    private void Update()
    {
        float speed = _rb.linearVelocity.magnitude;

        if (speed < _speedThreshold && !_isSlow)
        {
            _isSlow = true;
            _slowTimer = 0f;
            _renderer.material.color = _slowColor;
        }
        else if (speed >= _speedThreshold && _isSlow)
        {
            _isSlow = false;
            _renderer.material.color = _normalColor;

            float elapsed = 0f;
            do
            {
                elapsed += Time.deltaTime;
            } while (elapsed < _slowTimer);

            if (_logText != null)
                _logText.text = $"Время ниже порога: {_slowTimer:F2} с";
            Debug.Log($"Время ниже порога: {_slowTimer:F2} с");
        }

        if (_isSlow)
            _slowTimer += Time.deltaTime;
    }
}
