using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;


// La caméra vue du ciel. Ce script va sur un objet "pivot" posé au sol (CameraRig) :
// on déplace et on tourne le pivot, et la caméra, son enfant, recule ou avance pour zoomer.
public class CameraController : MonoBehaviour
{
    [Header("Références")] 
    [SerializeField] private Transform _cameraTransform;
    [SerializeField] private GridManager _grid;

    [Header("Déplacement")] 
    [SerializeField] private float _moveSpeed = 12f;
    [Tooltip("Multiplicateur quand on tient shift")]
    [SerializeField] private float _fastMultiplier = 2.5f;
    [SerializeField] private bool _useScreenEdges = false;

    [Tooltip("Épaisseur des bords de l'écran qui font bouger la caméra, en pixels")] 
    [SerializeField] private float _edgeSize = 15f;
    
    
    [Header("Rotation")]
    [Tooltip("Degrés par seconde")]
    [SerializeField] private float _rotationSpeed = 90f;
    
    [Header("Zoom")]
    [SerializeField] private float _startZoom = 20f;
    [SerializeField] private float _minZoom = 3f;
    [SerializeField] private float _maxZoom = 40f;
    [Tooltip("Distance gagnée ou perdue à chaque cran de molette")]
    [SerializeField] private float _zoomStep = 2f;
    [SerializeField] private float _zoomSmoothness = 8f;
    [Tooltip("Inclinaison de la caméra vers le sol, en degrés")]
    [SerializeField] private float _pitch = 55f;

    private float _targetZoom;
    private float _currentZoom;

    private void Start()
    {
        transform.position = (_grid.GetWorldMin() + _grid.GetWorldMax()) / 2;
        _targetZoom = _startZoom;
        _currentZoom = _startZoom;
        ApplyZoom();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Mouse mouse = Mouse.current;
        
        if (keyboard == null || mouse == null) 
            return;
        
        float deltaTime = Time.deltaTime;

        Move(keyboard, mouse, deltaTime);
        Rotate(keyboard, deltaTime);
        Zoom(mouse, deltaTime);
    }

    private void Move(Keyboard keyboard,Mouse mouse, float deltaTime)
    {
        Vector2 input = Vector2.zero;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
            input.y += 1f;
        if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
            input.y -= 1f;
        if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
            input.x += 1f;
        if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
            input.x -= 1f;
        
        if (_useScreenEdges)
            input += GetSceenEdgeInput(mouse);
        
        input = Vector2.ClampMagnitude(input, 1f);
        float speed = _moveSpeed; 
        
        if (keyboard.leftShiftKey.isPressed) 
            speed *=_fastMultiplier;
        
        Vector3 direction = transform.forward * input.y + transform.right * input.x;
        Vector3 position =  transform.position + speed * deltaTime * direction;
        Vector3 min = _grid.GetWorldMin();
        Vector3 max = _grid.GetWorldMax();
        position.x = Mathf.Clamp(position.x, min.x, max.x);
        position.z = Mathf.Clamp(position.z, min.z, max.z);

        transform.position = position;
    }

    private Vector2 GetSceenEdgeInput(Mouse mouse)
    {
        Vector2 mousePosition = mouse.position.ReadValue();
        Vector2 input = Vector2.zero;
        
        if (mousePosition.x <= _edgeSize)
        {
            input.x -= 1f;
        }
        else if (mousePosition.x >= Screen.width - _edgeSize)
        {
            input.x += 1f;
        }
        if (mousePosition.y <= _edgeSize)
        {
            input.y -= 1f;
        }
        else if (mousePosition.y >= Screen.height - _edgeSize)
        {
            input.y += 1f;
        }
        return input;
    }

    private void Rotate(Keyboard keyboard, float deltaTime)
    {
        float rotation = 0f;
        if (keyboard.qKey.isPressed)
        {
            rotation -= 1f;
        }
        if (keyboard.eKey.isPressed)
        {
            rotation += 1f;
        }
        transform.Rotate(0f, rotation * _rotationSpeed * deltaTime, 0f, Space.World);
    }
    private void Zoom(Mouse mouse, float deltaTime)
    {
        float scroll = mouse.scroll.ReadValue().y;
        if (scroll != 0f)
        {
            // Mathf.Sign donne 1 ou -1 : un cran de molette = un pas, quelle que soit la souris
            _targetZoom -= Mathf.Sign(scroll) * _zoomStep;
            _targetZoom = Mathf.Clamp(_targetZoom, _minZoom, _maxZoom);
        }
        // Lerp : on se rapproche un peu de la cible à chaque image, le zoom est donc doux
        _currentZoom = Mathf.Lerp(_currentZoom, _targetZoom, _zoomSmoothness * deltaTime);
        ApplyZoom();
    }
    private void ApplyZoom()
    {
        _cameraTransform.localRotation = Quaternion.Euler(_pitch, 0f, 0f);
        _cameraTransform.localPosition = _cameraTransform.localRotation * new Vector3(0f, 0f, -_currentZoom);
    }


    
}
