using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class HandControllerAnimator : MonoBehaviour
{
    [SerializeField] private InputActionProperty gripAction;
    [SerializeField] private InputActionProperty triggerAction;

    private Animator _animator;
    private static readonly int GripHash = Animator.StringToHash("Grip");

    private void Awake() => _animator = GetComponent<Animator>();

    private void OnEnable()
    {
        gripAction.action?.Enable();
        triggerAction.action?.Enable();
    }

    private void Update()
    {
        float grip = gripAction.action != null ? gripAction.action.ReadValue<float>() : 0f;
        float trigger = triggerAction.action != null ? triggerAction.action.ReadValue<float>() : 0f;
        _animator.SetFloat(GripHash, Mathf.Max(grip, trigger));
    }
}