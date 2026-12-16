using UnityEngine;

public class EntityAnimationEvents : MonoBehaviour
{
    private Entity entity;

    private void Awake()
    {
        entity = GetComponentInParent<Entity>();
    }

    // Se llama desde un evento en el último frame de la animación
    public void AnimationTrigger()
    {
        entity.CurrentStateAnimationTrigger();
    }

    // Se llama desde un evento en el frame exacto del golpe
    public void DamageTargets()
    {
        entity.DamageTargets();
    }
}