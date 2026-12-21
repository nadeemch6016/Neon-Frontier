using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using NeonFrontier.Vehicle;

namespace NeonFrontier
{
    // Add this component to an empty GameObject in a blank scene, then press Play.
    // It creates a greybox road, a four-wheel-driveable prototype car, camera and touch UI.
    public class PrototypeSceneBootstrap : MonoBehaviour
    {
        [SerializeField] private bool createMobileControls = true;
        [SerializeField] private bool createKeyboardInput = false;

        private void Start()
        {
            BuildLighting();
            BuildTrack();
            GameObject car = BuildCar();
            BuildCamera(car.transform);

            if (createMobileControls) BuildMobileUI(car.GetComponent<MobileVehicleInput>());

            Debug.Log("NEON FRONTIER prototype scene created. Test throttle, steering, braking and reverse.");
        }

        private void BuildLighting()
        {
            RenderSettings.ambientLight = new Color(0.48f, 0.51f, 0.58f);
            var lightObject = new GameObject("Prototype Sun");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.15f;
            lightObject.transform.rotation = Quaternion.Euler(48f, -32f, 0f);
        }

        private void BuildTrack()
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "Test Ground";
            ground.transform.position = new Vector3(0f, -0.05f, 35f);
            ground.transform.localScale = new Vector3(12f, 1f, 18f);
            ground.GetComponent<Renderer>().material = MakeMaterial(new Color(0.16f, 0.19f, 0.22f));

            CreateBlock("Road Stripe", new Vector3(0f, 0.015f, 35f),
                new Vector3(0.12f, 0.02f, 65f), new Color(0.95f, 0.72f, 0.12f));

            for (int i = 0; i < 14; i++)
            {
                float z = i * 5f + 5f;
                CreateBlock("Left Road Marker", new Vector3(-5.2f, 0.15f, z),
                    new Vector3(0.22f, 0.3f, 0.7f), new Color(0.0f, 0.85f, 1f));
                CreateBlock("Right Road Marker", new Vector3(5.2f, 0.15f, z),
                    new Vector3(0.22f, 0.3f, 0.7f), new Color(1f, 0.18f, 0.55f));
            }
        }

        private GameObject BuildCar()
        {
            var car = new GameObject("Titan 4x4 - Prototype");
            car.transform.position = new Vector3(0f, 0.72f, 2f);

            var body = car.AddComponent<Rigidbody>();
            body.mass = 1450f;
            body.interpolation = RigidbodyInterpolation.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
            body.drag = 0.025f;
            body.angularDrag = 0.5f;

            GameObject chassis = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chassis.name = "Chassis";
            chassis.transform.SetParent(car.transform, false);
            chassis.transform.localPosition = new Vector3(0f, 0.38f, 0f);
            chassis.transform.localScale = new Vector3(1.8f, 0.62f, 3.8f);
            chassis.GetComponent<Renderer>().material = MakeMaterial(new Color(0.06f, 0.72f, 0.82f));

            MonoBehaviour input = createMobileControls
                ? (MonoBehaviour)car.AddComponent<MobileVehicleInput>()
                : car.AddComponent<VehicleInput>();
            WheelCollider fl = MakeWheelCollider(car.transform, "WheelCollider FL", -0.78f, 1.22f);
            WheelCollider fr = MakeWheelCollider(car.transform, "WheelCollider FR", 0.78f, 1.22f);
            WheelCollider rl = MakeWheelCollider(car.transform, "WheelCollider RL", -0.78f, -1.22f);
            WheelCollider rr = MakeWheelCollider(car.transform, "WheelCollider RR", 0.78f, -1.22f);

            Transform flv = MakeWheelVisual(car.transform, "Wheel FL", -0.78f, 1.22f);
            Transform frv = MakeWheelVisual(car.transform, "Wheel FR", 0.78f, 1.22f);
            Transform rlv = MakeWheelVisual(car.transform, "Wheel RL", -0.78f, -1.22f);
            Transform rrv = MakeWheelVisual(car.transform, "Wheel RR", 0.78f, -1.22f);

            var controller = car.AddComponent<VehicleController>();
            controller.Configure(input, fl, fr, rl, rr, flv, frv, rlv, rrv);
            controller.SetDriveMode(VehicleDriveMode.AllWheelDrive);
            return car;
        }

        private WheelCollider MakeWheelCollider(Transform parent, string objectName, float x, float z)
        {
            var wheelObject = new GameObject(objectName);
            wheelObject.transform.SetParent(parent, false);
            wheelObject.transform.localPosition = new Vector3(x, -0.34f, z);
            var wheel = wheelObject.AddComponent<WheelCollider>();
            wheel.radius = 0.38f;
            wheel.suspensionDistance = 0.22f;
            wheel.mass = 22f;
            wheel.wheelDampingRate = 1.2f;
            JointSpring spring = wheel.suspensionSpring;
            spring.spring = 35000f;
            spring.damper = 4500f;
            spring.targetPosition = 0.52f;
            wheel.suspensionSpring = spring;
            WheelFrictionCurve forward = wheel.forwardFriction;
            forward.stiffness = 1.35f;
            wheel.forwardFriction = forward;
            WheelFrictionCurve sideways = wheel.sidewaysFriction;
            sideways.stiffness = 1.7f;
            wheel.sidewaysFriction = sideways;
            return wheel;
        }

        private Transform MakeWheelVisual(Transform parent, string objectName, float x, float z)
        {
            GameObject wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            wheel.name = objectName;
            wheel.transform.SetParent(parent, false);
            wheel.transform.localPosition = new Vector3(x, -0.34f, z);
            wheel.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            wheel.transform.localScale = new Vector3(0.72f, 0.19f, 0.72f);
            wheel.GetComponent<Renderer>().material = MakeMaterial(new Color(0.035f, 0.04f, 0.05f));
            Destroy(wheel.GetComponent<Collider>());
            return wheel.transform;
        }

        private void BuildCamera(Transform target)
        {
            var cameraObject = new GameObject("Vehicle Chase Camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.tag = "MainCamera";
            camera.fieldOfView = 65f;
            cameraObject.AddComponent<AudioListener>();
            var follow = cameraObject.AddComponent<VehicleChaseCamera>();
            follow.SetTarget(target);
            cameraObject.transform.position = target.position + new Vector3(0f, 4.2f, -7.5f);
            cameraObject.transform.LookAt(target.position + Vector3.up);
        }

        private void BuildMobileUI(MobileVehicleInput input)
        {
            if (!FindObjectOfType<EventSystem>())
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));

            var canvasObject = new GameObject("Mobile Driving UI", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Canvas canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            AddButton(canvas.transform, input, "LEFT", HoldButton.Action.Left, new Vector2(0.08f, 0.17f));
            AddButton(canvas.transform, input, "RIGHT", HoldButton.Action.Right, new Vector2(0.19f, 0.17f));
            AddButton(canvas.transform, input, "BRAKE", HoldButton.Action.Brake, new Vector2(0.79f, 0.17f));
            AddButton(canvas.transform, input, "REVERSE", HoldButton.Action.Reverse, new Vector2(0.79f, 0.34f));
            AddButton(canvas.transform, input, "DRIVE", HoldButton.Action.Throttle, new Vector2(0.91f, 0.17f));
            AddButton(canvas.transform, input, "HANDBRAKE", HoldButton.Action.Handbrake, new Vector2(0.91f, 0.34f));
        }

        private void AddButton(Transform parent, MobileVehicleInput input, string label,
            HoldButton.Action action, Vector2 anchor)
        {
            var button = new GameObject(label + " Button", typeof(RectTransform), typeof(Image), typeof(HoldButton));
            button.transform.SetParent(parent, false);
            RectTransform rect = button.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.sizeDelta = new Vector2(150f, 120f);
            Image image = button.GetComponent<Image>();
            image.color = new Color(0.04f, 0.12f, 0.18f, 0.78f);
            button.GetComponent<HoldButton>().Setup(input, action);

            var textObject = new GameObject("Label", typeof(RectTransform), typeof(Text));
            textObject.transform.SetParent(button.transform, false);
            RectTransform textRect = textObject.GetComponent<RectTransform>();
            textRect.anchorMin = Vector2.zero; textRect.anchorMax = Vector2.one;
            textRect.offsetMin = Vector2.zero; textRect.offsetMax = Vector2.zero;
            Text text = textObject.GetComponent<Text>();
            text.text = label;
            text.alignment = TextAnchor.MiddleCenter;
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = 25;
            text.color = Color.white;
        }

        private void CreateBlock(string objectName, Vector3 position, Vector3 scale, Color color)
        {
            GameObject block = GameObject.CreatePrimitive(PrimitiveType.Cube);
            block.name = objectName;
            block.transform.position = position;
            block.transform.localScale = scale;
            block.GetComponent<Renderer>().material = MakeMaterial(color);
        }

        private Material MakeMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Lit");
            if (!shader) shader = Shader.Find("Standard");
            var material = new Material(shader);
            material.color = color;
            return material;
        }
    }
}