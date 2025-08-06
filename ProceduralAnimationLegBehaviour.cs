using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ProceduralAnimationLegBehaviour : MonoBehaviour
{
    [Header("Settings"), Space(5)]
    public Color rayColor;
    public Color indicatorFalseColor;
    public LayerMask canGroundLayer;
    [Space(5)]
    public float legFromBodyDistance;
    public float maxLegDistance;
    public float legTRot;
    public Vector3 legForwardOffset;
    public bool amIFirst;

    [Space(5), Header("Leg Move Settings")]
    [Space(10)]
    public float height = 2f;
    public AnimationCurve heightCurve = AnimationCurve.EaseInOut(0, 0, 1, 0);
    [Space(5)]
    public float legMoveSpeed = 1f;
    [Space(10), Header("Indicators"), Space(5)]

    public Transform legTargetPoint;
    public Transform indicator;
    public Transform indicatorHelper;
    public Transform rayFirePoint;
    public Transform root;
    public grounded areGrounded;

    [Space(10), Header("Indicators"), Space(5)]
    [SerializeField] private float legDistance;

    //Private Varibles
    private Vector3 offset = new Vector3(0, 0, 0);
    private Vector3 stickPos;
    private bool stuck;
    public bool groune;
    private RaycastHit stick;
    private RaycastHit ground;
    private bool waited;
    private bool moveLeg;
    private ZigSagHandler _zigSag;

    void Update()
    {
        PALegTipReference _legRefScript = legTargetPoint.GetComponent<PALegTipReference>();
        float distance = Vector3.Distance(_legRefScript.tip.transform.position, _legRefScript.bottom.transform.position);

        offset.y = distance;

        if(Physics.Raycast(legTargetPoint.transform.position, Vector3.down, out ground))
        {
            Debug.DrawLine(legTargetPoint.transform.position, ground.point, rayColor);

            StickToGround(legTargetPoint);
        }

        float legDistance = Vector3.Distance(indicator.transform.position, indicatorHelper.transform.position);

        if(legDistance < maxLegDistance) {
            Debug.DrawLine(indicator.transform.position, indicatorHelper.transform.position, rayColor);
        }
        else if (legDistance > maxLegDistance) {
            if(waited) {
            Debug.DrawLine(indicator.transform.position, indicatorHelper.transform.position, Color.red);
            ChangeStickPoint();
            }
        }

        legTargetPoint.transform.rotation = Quaternion.Euler(legTRot, 0, 0);

        groune = areGrounded.ground;
    }

    private void Awake()
    {
        groune = true;
        _zigSag = root.GetComponent<ZigSagHandler>();
        indicator.transform.position = new Vector3 (legTargetPoint.transform.position.x + legForwardOffset.x, ground.point.y + offset.y, root.transform.position.z + legFromBodyDistance);
    }

    //Wait To Move Leg
    private void Start() 
    {
        StartCoroutine(Wait());
    }

    private void StickToGround(Transform leg)
    {
        if(!stuck) {
            if(Physics.Raycast(leg.transform.position, Vector3.down, out stick))
            {
                stickPos = new Vector3(stick.point.x, stick.point.y + offset.y, root.transform.position.z + legFromBodyDistance);
            }
            stuck = true;
        }
        if(!moveLeg)
            leg.transform.position = stickPos;
    
        RaycastHit indicatorRay;
        if(Physics.Raycast(rayFirePoint.transform.position, Vector3.down, out indicatorRay, canGroundLayer))
        {
            
        }

        indicator.transform.position = new Vector3(indicator.position.x, indicatorRay.point.y, indicator.position.z);
    }

    private void ChangeStickPoint()
    {
        if(amIFirst == true && _zigSag.first == false) {
            stickPos = new Vector3(indicator.position.x, indicator.position.y + offset.y, indicator.position.z);
            StartCoroutine(MoveLeg());
            moveLeg = true;
        }

        if(amIFirst == false && _zigSag.first == true) {
            stickPos = new Vector3(indicator.position.x, indicator.position.y + offset.y, indicator.position.z);
            StartCoroutine(MoveLeg());
            moveLeg = true;
        }
    }

    private IEnumerator Wait()
    {
        yield return new WaitForSeconds(0.2f);
        waited = true;
    }

    private IEnumerator MoveLeg()
    {
        groune = false;
        Vector3 startPos = legTargetPoint.transform.position;
        startPos = new Vector3(legTargetPoint.transform.position.x, legTargetPoint.transform.position.y, legTargetPoint.transform.position.z);

        float elapsedTime = 0f;

        while (elapsedTime < legMoveSpeed)
        {
            Vector3 endPos = stickPos;
            float t = elapsedTime / legMoveSpeed;
            Vector3 horizontal = Vector3.Lerp(startPos, endPos, t);
            float yOffset = heightCurve.Evaluate(t);
            legTargetPoint.transform.position = new Vector3(horizontal.x, horizontal.y + yOffset, horizontal.z);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        stickPos = new Vector3(legTargetPoint.position.x, legTargetPoint.position.y, legTargetPoint.position.z);
        moveLeg = false;
        if(amIFirst == true) {
            _zigSag.first = true;
            groune = true;
        }
        else if (amIFirst == false)
        {
            _zigSag.first = false;
            groune = true;
        }
    }
}
