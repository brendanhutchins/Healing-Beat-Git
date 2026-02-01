using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VRScreenTracker : MonoBehaviour
{
    public bool isLerping = true;

    [SerializeField]
    protected Transform target;

    [SerializeField]
    protected Vector3 offset;
    [SerializeField]
    protected Vector3 rotationOffset;

    [SerializeField]
    float moveThreshold;

    [SerializeField]
    protected float speed;

    Vector3 targetPos;

    protected virtual void Start()
    {
        target = Camera.main.transform;
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        if (isLerping)
        {
            //targetPos = target.position + target.forward * offset.z + target.right * offset.x + target.up * offset.y;
            targetPos = target.position + new Vector3(target.forward.x, 0, target.forward.z) * offset.z + target.right * offset.x + target.up * offset.y;
            //Debug.Log(targetPos);
            float sqrDistance = (transform.position - targetPos).sqrMagnitude;
            if (sqrDistance > moveThreshold * moveThreshold)
            {
                float step = speed * Time.deltaTime;
                targetPos = Vector3.Lerp(transform.position, targetPos, step);

                transform.position = targetPos;
            }
            //transform.rotation = Quaternion.Euler(target.rotation.eulerAngles + rotationOffset);
            transform.rotation = Quaternion.Euler(0 + rotationOffset.x, target.rotation.eulerAngles.y + rotationOffset.y, 0 + rotationOffset.z);
        }
    }

    protected virtual void ChangePosition(Vector3 value)
    {
        offset = value;
    }
}