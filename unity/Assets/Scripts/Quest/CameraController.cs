using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;
using System.Collections.Generic;

// Class to control the game camera
// Used to pan/zoom around the board
public class CameraController : MonoBehaviour {

    // True if the board is selected and we can zoom into the scene
    bool scrollEnabled = false;
    // How fast to move the screen when arrows used
    static float keyScrollRate = 0.3f;
    // How much to zoom in/out with wheel
    static int mouseWheelScrollRate = 15;
    // Max zoom in
    static int maxZoom = -1;
    // Max zoom out
    static int minZoom = -25;
    // Pinch zoom speed
    static float pinchZoomSpeed = 0.05f;

    public bool minLimit = false;
    public bool maxLimit = false;
    // These are defaults, replaced by the quest
    public int minPanX = -50;
    public int minPanY = -50;
    public int maxPanX = 50;
    public int maxPanY = 50;

    // Units to move per second
    public static float autoPanSpeed = 12;
    // camera pan disable
    public static bool panDisable = false;

    // Are we moving to a target position?
    private bool targetSet = false;

    private bool dragging = false;

    private bool pinching = false;

    // Target position
    public Vector3 camTarget;

    // Camera position on mouse down
    public Vector3 mouseDownCamPosition;
    // Mouse position on mouse down
    public Vector2 mouseDownMousePosition;

    public Texture2D screenShot;

    public Game game;
    public static Vector2 lastEventLocation = Vector2.zero;
    public static bool hasLastEventLocation = false;

    // Called by Unity
    void Awake()
    {
        mouseDownCamPosition = gameObject.transform.position;
        camTarget = gameObject.transform.position;
        mouseDownMousePosition = Vector2.zero;
        game = Game.Get();
    }

    bool ScrollEnabled()
    {
        PointerEventData pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;

        List<RaycastResult> raycastResults = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, raycastResults);
        if (raycastResults.Count > 0)
        {
            foreach (RaycastResult hit in raycastResults)
            {
                if (!hit.gameObject.tag.Equals(Game.BOARD)) return false;
            }
        }
        return true;
    }

    // FixedUpdate is not tied to frame rate
    // Scrolling by keys go here to be at a fixed rate
    void FixedUpdate ()
    {
        if (scrollEnabled)
        {
            bool zoomed = false;
            // Check if the scroll wheel has moved
            float mouseAxis = Input.GetAxis("Mouse ScrollWheel");
            if (mouseAxis != 0)
            {
                zoomed = true;

                // Translate the camera up/down
                gameObject.transform.Translate(new Vector3(0, 0, mouseAxis * mouseWheelScrollRate), Space.World);
            }
            // reset the pinching only when no more touch is present to avoid moving the scene, when one touch is raised.
            if (Input.touchCount == 0)
            {
                pinching = false;
            }
            // If there are at least two touches on the device...
            if (Input.touchCount > 1)
            {
                zoomed = true;
                pinching = true;

                // Store both touches.
                Touch touchZero = Input.GetTouch(0);
                Touch touchOne = Input.GetTouch(1);

                // Find the position in the previous frame of each touch.
                Vector2 touchZeroPrevPos = touchZero.position - touchZero.deltaPosition;
                Vector2 touchOnePrevPos = touchOne.position - touchOne.deltaPosition; 

                // Find the magnitude of the vector (the distance) between the touches in each frame.
                float prevTouchDeltaMag = (touchZero.position - touchOne.position).magnitude;
                float touchDeltaMag = (touchZeroPrevPos - touchOnePrevPos).magnitude;

                // Find the difference in the distances between each frame.
                float deltaMagnitudeDiff = prevTouchDeltaMag - touchDeltaMag;

                gameObject.transform.Translate(new Vector3(0, 0, deltaMagnitudeDiff * pinchZoomSpeed), Space.World);
            }
            if (zoomed)
            {
                // disable automatic translating to avoid loops
                targetSet = false;

                // Limit how high/low the camera can go
                if (gameObject.transform.position.z > maxZoom)
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, maxZoom);
                if (gameObject.transform.position.z < minZoom)
                    gameObject.transform.position = new Vector3(gameObject.transform.position.x, gameObject.transform.position.y, minZoom);
            }
        }

        if (!panDisable)
        {
            // Check for arrow keys and move camera around
            if (Input.GetKey(KeyCode.UpArrow))
            {
                gameObject.transform.Translate(new Vector3(0, keyScrollRate, 0), Space.World);
                // disable automatic translating to avoid loops
                targetSet = false;
            }
            if (Input.GetKey(KeyCode.DownArrow))
            {
                gameObject.transform.Translate(new Vector3(0, -keyScrollRate, 0), Space.World);
                // disable automatic translating to avoid loops
                targetSet = false;
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                gameObject.transform.Translate(new Vector3(-keyScrollRate, 0, 0), Space.World);
                // disable automatic translating to avoid loops
                targetSet = false;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                gameObject.transform.Translate(new Vector3(keyScrollRate, 0, 0), Space.World);
                // disable automatic translating to avoid loops
                targetSet = false;
            }
        }

        // Mouse edge of screen scrolling and/or click-drag should go here

        // Limit camera movement
        Vector3 pos = gameObject.transform.position;
        if (minLimit)
        {
            if (pos.x < minPanX) pos.x = minPanX;
            if (pos.y < minPanY) pos.y = minPanY;
        }
        if (maxLimit)
        {
            if (pos.x > maxPanX) pos.x = maxPanX;
            if (pos.y > maxPanY) pos.y = maxPanY;
        }
        gameObject.transform.position = pos;
    }

    // Called by unity every frame
    // Scrolling by mouse/scripts goes here, rate is fixed, display needs to be smooth
    void Update()
    {
        scrollEnabled = ScrollEnabled();

        // latch positions on mouse down
        if (Input.GetMouseButtonDown(0) && scrollEnabled)
        {
            mouseDownCamPosition = gameObject.transform.position;
            mouseDownMousePosition = GetMouseBoardPlane();
            dragging = true;
        }
        // If mouse is held down and we are not pinching update camera. 
        // If we wouldn't check for pinching here, the position would move when we pinch and raise one touch.
        if (Input.GetMouseButton(0) && !pinching)
        {
            if (dragging)
            {
                Vector2 bPos = GetMouseBoardPlane();
                gameObject.transform.Translate(new Vector3(mouseDownMousePosition.x - bPos.x,
                    mouseDownMousePosition.y - bPos.y, 0), Space.World);
                // dragging disables target moving
                targetSet = false;
            }
        }
        else
        {
            dragging = false;
        }

        // Limit camera position
        Vector3 pos = gameObject.transform.position;
        if (minLimit)
        {
            if (pos.x < minPanX) pos.x = minPanX;
            if (pos.y < minPanY) pos.y = minPanY;
        }
        if (maxLimit)
        {
            if (pos.x > maxPanX) pos.x = maxPanX;
            if (pos.y > maxPanY) pos.y = maxPanY;
        }
        gameObject.transform.position = pos;

        // any shift to cancel targets
        if (Input.GetKey(KeyCode.LeftShift) ||
            Input.GetKey(KeyCode.RightShift)) {
            targetSet = false;
        }

        // If we are moving to a target position
        if (targetSet)
        {
            // Calculate distance to target
            float camJumpDist = Vector3.Distance(gameObject.transform.position, camTarget);
            // Are we close?
            if (camJumpDist > 0.1f)
            {
                // How many units to move this frame
                float moveDist = Time.deltaTime * autoPanSpeed;
                gameObject.transform.position = Vector3.MoveTowards(gameObject.transform.position, camTarget, moveDist);
            }
            else
            { // Close enough to target, finish move
                targetSet = false;
            }
        }

        if (game != null && game.CurrentQuest != null && !game.editMode &&
            GameObject.FindGameObjectWithTag(Game.DIALOG) == null)
        {
            if (Input.GetKeyDown(KeyCode.Home)) JumpToLastEvent();
            if (Input.GetKeyDown(KeyCode.M)) BoardMinimap.Toggle();
        }
    }

    /// <summary>Snaps the camera back to the latest event or activation location.</summary>
    public static void JumpToLastEvent()
    {
        if (hasLastEventLocation)
        {
            SetCamera(lastEventLocation);
        }
    }

    // Get mouse position in board space coordinates, rounded for tile location
    public Vector2 GetMouseTile()
    {
        Vector2 bPos = GetMouseBoardPlane();

        // return rounded results
        return new Vector2(Mathf.Round(bPos.x), Mathf.Round(bPos.y));
    }

    // Get mouse position in board space coordinates, rounded to arbitrary distance
    public Vector2 GetMouseBoardRounded(float round)
    {
        // Get position divided by rounding
        Vector2 bPos = GetMouseBoardPlane() / round;

        // Return rounded results, re multiplied
        return new Vector2(Mathf.Round(bPos.x), Mathf.Round(bPos.y)) * round;
    }

    // Get mouse position in board space coordinates
    public Vector2 GetMouseBoardPlane()
    {
        // Ray from mouse position
        Ray ray = gameObject.GetComponent<Camera>().ScreenPointToRay(Input.mousePosition);
        // Plane at board
        Plane basePlane = new Plane(Vector3.forward, Vector3.zero);
        float rayDistance = 0;
        // Find intersection of plane and ray
        basePlane.Raycast(ray, out rayDistance);

        // Get coordinates of intersection
        Vector3 clickPoint = ray.GetPoint(rayDistance);

        return new Vector2(clickPoint.x, clickPoint.y);
    }

    // Update minimum camera pan
    public static void SetCameraMin(Vector2 min)
    {
#if UNITY_2022_2_OR_NEWER
        CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
        CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
        cc.minPanX = Mathf.RoundToInt(min.x);
        cc.minPanY = Mathf.RoundToInt(min.y);
        cc.minLimit = true;
    }

    // Update maximum camera pan
    public static void SetCameraMax(Vector2 max)
    {
#if UNITY_2022_2_OR_NEWER
        CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
        CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
        cc.maxPanX = Mathf.RoundToInt(max.x);
        cc.maxPanY = Mathf.RoundToInt(max.y);
        cc.maxLimit = true;
    }

    // Set camera target position
    public static void SetCamera(Vector2 pos)
    {
        lastEventLocation = pos;
        hasLastEventLocation = true;
        if (Game.Get().config.data.Get("UserConfig", "viewLock") == "1" && !Game.Get().editMode) 
        {
            return;
        }

#if UNITY_2022_2_OR_NEWER
        CameraController cc = Object.FindAnyObjectByType<CameraController>();
#else
        CameraController cc = GameObject.FindObjectOfType<CameraController>();
#endif
        cc.targetSet = true;

        cc.camTarget = new Vector3(pos.x, pos.y, cc.gameObject.transform.position.z);

        // If not in editor reset zoom
        if (!Game.Get().editMode)
        {
            cc.camTarget.z = -8;
        }

        if (cc.minLimit)
        {
            if (cc.camTarget.x < cc.minPanX) cc.camTarget.x = cc.minPanX;
            if (cc.camTarget.y < cc.minPanY) cc.camTarget.y = cc.minPanY;
        }
        if (cc.maxLimit)
        {
            if (cc.camTarget.x > cc.maxPanX) cc.camTarget.x = cc.maxPanX;
            if (cc.camTarget.y > cc.maxPanY) cc.camTarget.y = cc.maxPanY;
        }
    }

    public void TakeScreenshot(UnityEngine.Events.UnityAction call)
    {
        StartCoroutine(IETakeScreenshot(call));
    }

    public IEnumerator IETakeScreenshot(UnityEngine.Events.UnityAction call)
    {
        yield return new WaitForEndOfFrame();
        screenShot = new Texture2D(Screen.width, Screen.height, TextureFormat.RGB24, false);
        screenShot.ReadPixels(new Rect(0, 0, Screen.width, Screen.height), 0, 0);
        screenShot.Apply();
        call();
    }
}
