using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public sealed class CampusFox : MonoBehaviour
{
    public enum Behavior { Patrol, Investigate, Chase, Search, DoorWait }

    public Transform head;
    public Behavior State => waitingDoor != null ? Behavior.DoorWait : behavior;
    public Vector3 LastHeardPosition { get; private set; }

    const float ViewDistance = 8f;
    const float DoorDelay = 3f;
    static readonly Vector3[] PatrolPoints = {
        new Vector3(0, 0, -10), new Vector3(0, 0, 20),
        new Vector3(34, 0, 20), new Vector3(34, 0, -18),
        new Vector3(0, 0, -18)
    };
    static readonly Vector3[] Corners = {
        new Vector3(0, 0, -18), new Vector3(0, 0, 20),
        new Vector3(34, 0, 20), new Vector3(34, 0, -18)
    };
    CharacterController controller;
    CampusDoor[] doors;
    Behavior behavior = Behavior.Patrol;
    CampusDoor waitingDoor;
    CampusDoor crossingDoor;
    Vector3 crossingEnd;
    Vector3 destination;
    float lastSightTime;
    float searchUntil;
    float doorOpenTime;
    float doorSwingUntil;
    int patrolIndex;
    Quaternion headRest;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        doors = FindObjectsByType<CampusDoor>(FindObjectsSortMode.None);
        if (head != null) headRest = head.localRotation;
    }

    void OnEnable() { CampusNoise.Emitted += Hear; }
    void OnDisable() { CampusNoise.Emitted -= Hear; }

    void Update()
    {
        var session = CampusSession.Instance;
        if (session == null || !session.Started || session.Paused || session.Finished) return;

        var player = session.player;
        if (CanSee(player))
        {
            behavior = Behavior.Chase;
            destination = player.transform.position;
            lastSightTime = Time.time;
        }
        else if (behavior == Behavior.Chase && Time.time - lastSightTime > .4f)
        {
            behavior = Behavior.Investigate;
        }

        Vector3 flatToPlayer = player.transform.position - transform.position;
        flatToPlayer.y = 0;
        if (Mathf.Abs(player.transform.position.y - transform.position.y) < 2.2f &&
            flatToPlayer.sqrMagnitude < .85f * .85f && ClearSight(player))
        {
            session.Fail();
            return;
        }

        if (behavior == Behavior.Search)
        {
            if (Time.time >= searchUntil) behavior = Behavior.Patrol;
            else
            {
                transform.Rotate(0, 35f * Time.deltaTime, 0);
                controller.Move(Vector3.down * (2f * Time.deltaTime));
                return;
            }
        }

        if (behavior == Behavior.Patrol)
        {
            destination = PatrolPoints[patrolIndex];
            if (FlatDistance(transform.position, destination) < .4f)
            {
                patrolIndex = (patrolIndex + 1) % PatrolPoints.Length;
                destination = PatrolPoints[patrolIndex];
            }
        }
        else if (behavior == Behavior.Investigate && FlatDistance(transform.position, destination) < .55f)
        {
            behavior = Behavior.Search;
            searchUntil = Time.time + 4f;
        }

        Vector3 waypoint = Waypoint(destination);
        float speed = behavior == Behavior.Chase ? 3.25f : behavior == Behavior.Investigate ? 1.8f : 1.4f;
        Move(waypoint, speed);
    }

    void Hear(Vector3 position, float radius)
    {
        var session = CampusSession.Instance;
        if (session == null || !session.Started || session.Paused || session.Finished) return;
        if (Mathf.Abs(position.y - transform.position.y) > 2.2f ||
            Vector3.Distance(transform.position, position) > radius) return;
        LastHeardPosition = position;
        if (behavior == Behavior.Chase && CanSee(session.player)) return;
        destination = position;
        behavior = Behavior.Investigate;
    }

    bool CanSee(FirstPersonExplorer player)
    {
        if (Mathf.Abs(player.transform.position.y - transform.position.y) > 2.2f) return false;
        Vector3 toward = player.transform.position - transform.position;
        toward.y = 0;
        if (toward.sqrMagnitude > ViewDistance * ViewDistance) return false;
        if (toward.sqrMagnitude > 1.5f * 1.5f && Vector3.Dot(transform.forward, toward.normalized) < .35f) return false;
        return ClearSight(player);
    }

    bool ClearSight(FirstPersonExplorer player)
    {
        Vector3 eye = transform.position + Vector3.up * 1.5f;
        Vector3 toward = player.view.transform.position - eye;
        // The player uses Ignore Raycast, so any hit before their eyes is cover.
        return !Physics.Raycast(eye, toward.normalized, toward.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    Vector3 Waypoint(Vector3 target)
    {
        if (crossingDoor != null)
        {
            if (FlatDistance(transform.position, crossingEnd) > .18f) return crossingEnd;
            crossingDoor = null;
        }
        CampusDoor from = RoomDoor(transform.position);
        CampusDoor to = RoomDoor(target);
        if (from != null)
        {
            if (from == to) { waitingDoor = null; return target; }
            return ThroughDoor(from, true);
        }
        if (to != null)
        {
            Vector3 stage = DoorStage(to, false);
            Vector3 approach = CorridorWaypoint(stage);
            Vector3 passage = NorthPassageWaypoint(approach);
            if (FlatDistance(passage, approach) > .01f) return passage;
            if (FlatDistance(approach, stage) > .01f) return approach;
            return ThroughDoor(to, false);
        }
        return NorthPassageWaypoint(CorridorWaypoint(target));
    }

    CampusDoor RoomDoor(Vector3 point)
    {
        int lane = 0;
        if (point.x > -2.4f && point.x < 22 && point.z > 22.55f && point.z < 30.2f) lane = 4;
        else if (point.x > 22 && point.x < 36 && point.z > 22.55f && point.z < 35.5f) lane = 3;
        else if (point.x > 7 && point.x < 31.6f && point.z < -20.55f && point.z > -28.2f) lane = 5;
        else if (point.x > 36.55f && point.z > -19 && point.z < 18) lane = 2;
        else if (point.z > -14.5f && point.z < 14.5f)
        {
            if (point.x < -2.55f) lane = -1;
            else if (point.x > 2.55f && point.x < 11) lane = 1;
        }
        if (lane == 0) return null;
        CampusDoor closest = null;
        float score = float.MaxValue;
        foreach (var door in doors)
        {
            if (door == null || door.exitDoor) continue;
            Vector3 passage = door.PassageCenter;
            if (Mathf.Abs(passage.y - transform.position.y) > 2.2f) continue;
            float x = passage.x;
            if (lane == -1 && x > -1.5f || lane == 1 && (x < 1.5f || x > 3) ||
                lane == 2 && x < 36 || lane == 3 && (x < 28 || x > 30 || passage.z < 22) ||
                lane == 4 && (passage.z < 22 || x > 22) ||
                lane == 5 && (passage.z > -20 || x < 7 || x > 31.6f)) continue;
            float distance = lane >= 4 ? Mathf.Abs(x - point.x) : Mathf.Abs(passage.z - point.z);
            if (distance >= score) continue;
            score = distance;
            closest = door;
        }
        return closest;
    }

    Vector3 CorridorWaypoint(Vector3 target)
    {
        Vector3 here = transform.position;
        if (here.x < 7 && target.x < 7 && here.z < -20.4f && target.z < -20.4f)
            return target;

        Project(here, out int fromEdge, out Vector3 fromPoint, out float fromOffset);
        Project(target, out int toEdge, out Vector3 toPoint, out float toOffset);
        if (fromEdge == toEdge)
        {
            if (fromOffset > 2.2f) return fromPoint;
            if (toOffset > 2.2f && FlatDistance(here, toPoint) > .25f) return toPoint;
            return target;
        }

        float best = float.MaxValue;
        int firstNode = 0, lastNode = 0, direction = 1;
        for (int from = 0; from < 2; from++)
        {
            int start = (fromEdge + from) % 4;
            float startDistance = FlatDistance(fromPoint, Corners[start]);
            for (int to = 0; to < 2; to++)
            {
                int end = (toEdge + to) % 4;
                float route = RingDistance(start, end, out int way);
                float length = fromOffset + startDistance + route +
                    FlatDistance(Corners[end], toPoint) + toOffset;
                if (length >= best) continue;
                best = length;
                firstNode = start;
                lastNode = end;
                direction = way;
            }
        }

        if (FlatDistance(here, fromPoint) > .25f) return fromPoint;
        if (FlatDistance(here, Corners[firstNode]) > .25f) return Corners[firstNode];
        int node = firstNode;
        while (node != lastNode)
        {
            node = (node + direction + 4) % 4;
            if (FlatDistance(here, Corners[node]) > .25f) return Corners[node];
        }
        if (FlatDistance(here, toPoint) > .25f) return toPoint;
        return target;
    }

    static void Project(Vector3 point, out int edge, out Vector3 nearest, out float offset)
    {
        edge = 0;
        nearest = Corners[0];
        offset = float.MaxValue;
        for (int i = 0; i < 4; i++)
        {
            Vector3 start = Corners[i];
            Vector3 delta = Corners[(i + 1) % 4] - start;
            float t = Mathf.Clamp01(((point.x - start.x) * delta.x + (point.z - start.z) * delta.z) /
                                    (delta.x * delta.x + delta.z * delta.z));
            Vector3 projected = start + delta * t;
            float distance = FlatDistance(point, projected);
            if (distance >= offset) continue;
            edge = i;
            nearest = projected;
            offset = distance;
        }
    }

    static float RingDistance(int from, int to, out int direction)
    {
        float clockwise = 0, counterclockwise = 0;
        for (int node = from; node != to; node = (node + 1) % 4)
            clockwise += FlatDistance(Corners[node], Corners[(node + 1) % 4]);
        for (int node = from; node != to; node = (node + 3) % 4)
            counterclockwise += FlatDistance(Corners[node], Corners[(node + 3) % 4]);
        direction = clockwise <= counterclockwise ? 1 : -1;
        return Mathf.Min(clockwise, counterclockwise);
    }

    Vector3 DoorStage(CampusDoor door, bool fromRoom)
    {
        Vector3 passage = door.PassageCenter;
        if (Mathf.Abs(passage.x) < .5f && Mathf.Abs(passage.z - 14) < .5f ||
            passage.z > 22)
        {
            Vector3 northStage = passage + Vector3.forward * (fromRoom ? .73f : -.73f);
            northStage.y = transform.position.y;
            return northStage;
        }
        if (passage.z < -20 && passage.x > 7 && passage.x < 31.6f)
        {
            Vector3 southStage = passage + Vector3.forward * (fromRoom ? -.73f : .73f);
            southStage.y = transform.position.y;
            return southStage;
        }
        float side = Mathf.Sign(passage.x);
        Vector3 stage = passage + Vector3.right * (side * (fromRoom ? .73f : -.73f));
        stage.y = transform.position.y;
        return stage;
    }

    Vector3 NorthPassageWaypoint(Vector3 next)
    {
        if (Mathf.Abs(transform.position.x) > 2.2f) return next;
        bool goingNorth = transform.position.z < 14 && next.z > 14.2f;
        bool goingSouth = transform.position.z > 14 && next.z < 13.8f;
        if (!goingNorth && !goingSouth) return next;
        foreach (var door in doors)
        {
            if (door == null || door.exitDoor) continue;
            Vector3 point = door.PassageCenter;
            if (Mathf.Abs(point.x) < .5f && Mathf.Abs(point.z - 14) < .5f)
                return ThroughDoor(door, goingSouth);
        }
        return next;
    }

    Vector3 ThroughDoor(CampusDoor door, bool fromRoom)
    {
        if (door == null) return destination;
        Vector3 near = DoorStage(door, fromRoom);
        Vector3 far = DoorStage(door, !fromRoom);
        if (FlatDistance(transform.position, near) > .32f)
        {
            waitingDoor = null;
            return near;
        }
        if (!door.IsOpen)
        {
            if (waitingDoor != door)
            {
                waitingDoor = door;
                doorOpenTime = Time.time + DoorDelay;
            }
            if (Time.time >= doorOpenTime)
            {
                door.ForceOpenForFox();
                waitingDoor = null;
                doorSwingUntil = Time.time + .8f;
            }
            return transform.position;
        }
        waitingDoor = null;
        if (Time.time < doorSwingUntil) return transform.position;
        crossingDoor = door;
        crossingEnd = far;
        return far;
    }

    void Move(Vector3 point, float speed)
    {
        Vector3 direction = point - transform.position;
        direction.y = 0;
        if (direction.sqrMagnitude > .03f)
        {
            Quaternion facing = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, facing, 1 - Mathf.Exp(-8f * Time.deltaTime));
            direction.Normalize();
        }
        else direction = Vector3.zero;
        controller.Move((direction * speed + Vector3.down * 2f) * Time.deltaTime);
    }

    void LateUpdate()
    {
        var session = CampusSession.Instance;
        if (head == null || session == null || !session.Started || session.Paused || session.Finished) return;
        Vector3 direction = transform.InverseTransformDirection(session.player.transform.position - transform.position);
        float yaw = direction.sqrMagnitude < 25 && direction.z > 0
            ? Mathf.Clamp(Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg, -25, 25) : 0;
        Vector3 axis = head.parent.InverseTransformDirection(transform.up);
        Quaternion target = Quaternion.AngleAxis(yaw, axis) * headRest;
        head.localRotation = Quaternion.Slerp(head.localRotation, target, 1 - Mathf.Exp(-4f * Time.deltaTime));
    }

    static float FlatDistance(Vector3 a, Vector3 b)
    {
        a.y = b.y = 0;
        return Vector3.Distance(a, b);
    }
}
