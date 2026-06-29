using System;
using UnityEngine;

public class FloorModule : MonoBehaviour
{
    [SerializeField] ConfigurableJoint joint;
    [SerializeField] Rigidbody rb;
    [SerializeField] private AudioSource floorSlamSound;
    private bool isFreeFalling = false;

    public event Action<FloorModule> OnFloorModuleCollision;
    public event Action OnBoundarieCollision;

    public void SetSnap(Rigidbody pivot)
    {
        joint.connectedBody = pivot;

        joint.xMotion = ConfigurableJointMotion.Locked;
        joint.yMotion = ConfigurableJointMotion.Locked;
        joint.zMotion = ConfigurableJointMotion.Locked;

        joint.angularXMotion = ConfigurableJointMotion.Locked;
        joint.angularYMotion = ConfigurableJointMotion.Locked;
        joint.angularZMotion = ConfigurableJointMotion.Locked;

        rb.freezeRotation = false;
    }

    public void SetLanding()
    {
        //Sets connectedBody as the world itself
        joint.connectedBody = null;

        joint.xMotion = ConfigurableJointMotion.Free;
        joint.yMotion = ConfigurableJointMotion.Free;
        joint.zMotion = ConfigurableJointMotion.Free;

        joint.angularXMotion = ConfigurableJointMotion.Free;
        joint.angularYMotion = ConfigurableJointMotion.Free;
        joint.angularZMotion = ConfigurableJointMotion.Free;

        rb.freezeRotation = true;
    }

    public void SetFalling()
    {
        joint.connectedBody = null;

        joint.xMotion = ConfigurableJointMotion.Free;
        joint.yMotion = ConfigurableJointMotion.Free;
        joint.zMotion = ConfigurableJointMotion.Free;

        joint.angularXMotion = ConfigurableJointMotion.Free;
        joint.angularYMotion = ConfigurableJointMotion.Free;
        joint.angularZMotion = ConfigurableJointMotion.Free;

        rb.freezeRotation = false;

        isFreeFalling = true;
    }

    public bool IsJointConnected()
    {
        return joint.connectedBody != null;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("FloorModule"))
        {
            FloorModuleCollision(collision);
        }
        else if (collision.gameObject.CompareTag("Boundarie"))
        {
            BoundarieCollision();
        }
    }

    private void FloorModuleCollision(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<FloorModule>(out var floorModule))
        {
            OnFloorModuleCollision?.Invoke(floorModule);
        }
    }

    private void BoundarieCollision()
    {
        OnBoundarieCollision?.Invoke();
        floorSlamSound.Play();
    }

    // Suggestion: el 'private set { }' vacio no hace nada; usar una propiedad solo-lectura (=> rb) es mas claro.
    public Rigidbody RigidBody { get { return rb; } private set { } }

    // Warning: GetComponent<BoxCollider>() dentro de un getter se ejecuta en cada acceso (varias veces por colocacion); cachear el BoxCollider en Awake.
    public Vector3 ColliderGlobalSize { get { return GetComponent<BoxCollider>().size * transform.localScale.y; } }

    // Warning: idem
    public Vector3 ColliderGlobalExtents { get { return (GetComponent<BoxCollider>().size * transform.localScale.y) / 2; } }

    public bool IsFreeFalling { get { return isFreeFalling; } private set { } }
}
