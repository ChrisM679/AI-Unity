using UnityEngine;

public abstract class Preception : MonoBehaviour
{
    public string tagName;
    public float maxDistance;
    public float maxAngle;

    public abstract GameObject[] GetGameObjects();
}
