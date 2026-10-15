using UnityEngine;

// A small post-animation correction for the generic rig on stair treads.
// The authored cycle still controls foot swing and world movement stays with AI.
[DefaultExecutionOrder(150)]
public sealed class CampusFootPlacement : MonoBehaviour
{
    sealed class Leg
    {
        public Transform thigh, shin, foot;
        public float upper, lower;
        public Vector3 ankle, target, pole;
        public Quaternion rotation;
        public bool grounded;
    }
    readonly RaycastHit[] hits = new RaycastHit[12];
    Leg left, right;
    Transform hips;
    SkinnedMeshRenderer skin;
    Animator animator;
    public float MaximumCorrection { get; private set; }

    void Awake()
    {
        skin = GetComponentInChildren<SkinnedMeshRenderer>();
        animator = GetComponentInChildren<Animator>();
        foreach (var bone in GetComponentsInChildren<Transform>()) if (bone.name == "Hips") hips = bone;
        left = FindLeg("L"); right = FindLeg("R");
    }
    Leg FindLeg(string side)
    {
        var leg = new Leg();
        foreach (var bone in GetComponentsInChildren<Transform>())
        {
            if (bone.name == "Thigh."+side) leg.thigh = bone;
            if (bone.name == "Shin."+side) leg.shin = bone;
            if (bone.name == "Foot."+side) leg.foot = bone;
        }
        if (leg.thigh == null || leg.shin == null || leg.foot == null) return null;
        leg.upper = Vector3.Distance(leg.thigh.position, leg.shin.position);
        leg.lower = Vector3.Distance(leg.shin.position, leg.foot.position);
        return leg;
    }

    void LateUpdate()
    {
        var session = CampusSession.Instance;
        if (hips == null || left == null || right == null || session == null ||
            !session.Started || session.Paused || session.Finished) return;
        // A culled Animator does not reset its pose; avoid accumulating IK on it.
        if (skin != null && !skin.isVisible && animator != null && animator.cullingMode != AnimatorCullingMode.AlwaysAnimate) return;
        Sample(left); Sample(right);
        if (!left.grounded && !right.grounded) return;
        float pelvisDrop = Mathf.Min(RequiredDrop(left), RequiredDrop(right));
        hips.position += Vector3.up*Mathf.Clamp(pelvisDrop, -.14f, 0);
        Solve(left); Solve(right);
    }

    void Sample(Leg leg)
    {
        leg.ankle = leg.foot.position;
        leg.target = leg.ankle;
        leg.rotation = leg.foot.rotation;
        leg.pole = leg.shin.position-leg.thigh.position;
        leg.grounded = false;
        int count = Physics.RaycastNonAlloc(leg.ankle+Vector3.up*.35f, Vector3.down, hits, .85f,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            if (hit.transform.IsChildOf(transform) || hit.normal.y < .75f || hit.distance >= nearest) continue;
            float height = hit.point.y-transform.position.y;
            if (Mathf.Abs(height) > .4f) continue;
            nearest = hit.distance;
            leg.target = leg.ankle+Vector3.up*height;
            leg.grounded = true;
        }
    }

    static float RequiredDrop(Leg leg)
    {
        if (!leg.grounded) return 0;
        Vector3 delta = leg.target-leg.thigh.position;
        float flat = delta.x*delta.x+delta.z*delta.z;
        float reach = leg.upper+leg.lower-.008f;
        float maximumHip = leg.target.y+Mathf.Sqrt(Mathf.Max(0, reach*reach-flat));
        return Mathf.Min(0, maximumHip-leg.thigh.position.y);
    }

    void Solve(Leg leg)
    {
        // Also preserve the original swing target when the other leg lowers the pelvis.
        Vector3 target = leg.grounded ? leg.target : leg.ankle;
        Vector3 start = leg.thigh.position;
        Vector3 delta = target-start;
        float distance = Mathf.Clamp(delta.magnitude, .05f, leg.upper+leg.lower-.001f);
        Vector3 direction = delta.normalized;
        target = start+direction*distance;
        Vector3 pole = Vector3.ProjectOnPlane(leg.pole, direction);
        if (pole.sqrMagnitude < .001f) pole = Vector3.ProjectOnPlane(transform.forward, direction);
        float along = (leg.upper*leg.upper-leg.lower*leg.lower+distance*distance)/(2*distance);
        Vector3 knee = start+direction*along+pole.normalized*Mathf.Sqrt(Mathf.Max(0, leg.upper*leg.upper-along*along));
        leg.thigh.rotation = Quaternion.FromToRotation(leg.shin.position-start, knee-start)*leg.thigh.rotation;
        leg.shin.rotation = Quaternion.FromToRotation(leg.foot.position-leg.shin.position, target-leg.shin.position)*leg.shin.rotation;
        leg.foot.rotation = leg.rotation;
        MaximumCorrection = Mathf.Max(MaximumCorrection, Vector3.Distance(leg.ankle, leg.foot.position));
    }
}
