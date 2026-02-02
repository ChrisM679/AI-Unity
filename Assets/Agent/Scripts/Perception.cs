using UnityEngine;

public abstract class Perception : MonoBehaviour
{
    [SerializeField] string info;

    [SerializeField] protected LayerMask layerMask = Physics.AllLayers;

    [SerializeField] protected string tagName;
    [SerializeField] protected float maxDistance;
    [SerializeField] protected float maxHalfAngle;
    [SerializeField, Range(0,180)] public float fov;

    [Header("Debug")]
    [SerializeField] protected bool debug = false;
    [SerializeField] protected Color debugColor = Color.white;

    public abstract GameObject[] GetGameObjects();

    public virtual GameObject GetGameObjectDirection(Vector3 direction) { return null; }
    public virtual bool GetOpenDirection(ref Vector3 direction) { return false; }

}
