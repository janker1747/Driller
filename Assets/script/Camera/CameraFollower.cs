using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    [SerializeField] private Player _target;
    [SerializeField] private Vector3 _offset;

    private void Update()
    {
        this.transform.position = _target.transform.position + _offset;
    }
}
