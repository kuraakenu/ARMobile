using TMPro;
using UnityEngine;

namespace Pattigator
{
    public sealed class RouteOverlay : MonoBehaviour
    {
        Transform anchor, symbol, dots, pin, check;
        TextMeshPro label;
        Material signal, arrival;
        Camera viewer;
        Journey journey;
        float relativeBearing;
        bool vertical;
        bool showDirection;
        readonly Transform[] trail = new Transform[7];

        public void Prepare(Camera cameraView)
        {
            viewer = cameraView;
            var shader = Resources.Load<Shader>("Pattigator/Guide");
            signal = new Material(shader) { color = new Color(1f, .79f, .18f) };
            arrival = new Material(shader) { color = new Color(.29f, 1f, .62f) };
            symbol = Child("Panah", transform);
            Model("Arrow", symbol, signal);
            pin = Model("RoomPin", transform, signal);
            pin.localPosition = new Vector3(-.064f, .012f, .045f);
            pin.localScale = Vector3.one * .55f;
            check = Child("Tiba", transform);
            Bar(check, new Vector3(-.012f, .01f, -.004f), -45, .03f, arrival);
            Bar(check, new Vector3(.009f, .01f, .005f), 40, .056f, arrival);
            dots = Child("Jalur", transform);
            for (int i = 0; i < trail.Length; i++)
            {
                var dot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                Destroy(dot.GetComponent<Collider>());
                dot.transform.SetParent(dots, false);
                dot.GetComponent<Renderer>().sharedMaterial = signal;
                trail[i] = dot.transform;
            }
            label = Child("Nama ruang dan jarak", transform).gameObject.AddComponent<TextMeshPro>();
            label.fontSize = .22f;
            label.alignment = TextAlignmentOptions.Center;
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.rectTransform.sizeDelta = new Vector2(.4f, .06f);
            var tap = label.gameObject.AddComponent<BoxCollider>();
            tap.size = new Vector3(.22f, .048f, .015f);
            gameObject.SetActive(false);
        }

        static Transform Child(string title, Transform parent)
        {
            var child = new GameObject(title).transform;
            child.SetParent(parent, false);
            return child;
        }

        static Transform Model(string name, Transform parent, Material material)
        {
            var model = Instantiate(Resources.Load<GameObject>("Pattigator/Models/" + name), parent, false);
            model.transform.localRotation = Quaternion.Euler(90, 0, 0);
            var renderer = model.GetComponentInChildren<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.gameObject.AddComponent<BoxCollider>();
            return model.transform;
        }

        static void Bar(Transform parent, Vector3 position, float angle, float length, Material material)
        {
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.transform.SetParent(parent, false);
            bar.transform.localPosition = position;
            bar.transform.localRotation = Quaternion.Euler(0, angle, 0);
            bar.transform.localScale = new Vector3(.013f, .008f, length);
            bar.GetComponent<Renderer>().sharedMaterial = material;
        }

        public void Show(Journey current, Transform marker, bool practice = false)
        {
            anchor = marker;
            journey = current;
            bool visible = marker != null && current.Visible && current.Destination != null && current.Route != null;
            gameObject.SetActive(visible);
            if (!visible) return;
            bool arrived = current.Arrived;
            var step = arrived ? null : current.Route[0];
            vertical = step?.Connector != null;
            showDirection = !arrived && (vertical || practice || current.LastPlace.bearingCalibrated);
            symbol.gameObject.SetActive(showDirection);
            dots.gameObject.SetActive(showDirection && !vertical);
            check.gameObject.SetActive(arrived);
            pin.gameObject.SetActive(arrived);
            pin.GetComponentInChildren<MeshRenderer>().sharedMaterial = arrived ? arrival : signal;
            if (step != null && !vertical)
            {
                var from = current.LastPlace;
                // Bearing clockwise from geographic north. +X on the plan is west.
                relativeBearing = Mathf.Atan2(from.x - step.Next.x, step.Next.y - from.y) * Mathf.Rad2Deg
                    - from.normalBearing;
            }
            label.text = current.Destination.name + " · " + current.Destination.floor.Replace("_", " ") +
                (arrived ? " · Tiba" : vertical ? " · " + step.Direction : "");
            label.color = arrived ? arrival.color : Color.white;
            LateUpdate();
        }

        void LateUpdate()
        {
            if (anchor == null || viewer == null) { gameObject.SetActive(false); return; }
            transform.SetPositionAndRotation(anchor.position, anchor.rotation);
            label.transform.localPosition = new Vector3(0, .018f, .062f);
            label.transform.rotation = Quaternion.LookRotation(label.transform.position - viewer.transform.position, viewer.transform.up);
            if (!showDirection) return;
            // Vuforia upright image: local +Y is the outward poster normal.
            Vector3 normal = Vector3.ProjectOnPlane(anchor.up, Vector3.up);
            if (!vertical && normal.sqrMagnitude < .01f)
            {
                symbol.gameObject.SetActive(false);
                dots.gameObject.SetActive(false);
                return;
            }
            symbol.gameObject.SetActive(true);
            dots.gameObject.SetActive(!vertical);
            Vector3 forward = vertical
                ? (journey.Route[0].Direction == "Naik" ? Vector3.up : Vector3.down)
                : Quaternion.AngleAxis(relativeBearing, Vector3.up) * normal.normalized;
            symbol.rotation = Quaternion.LookRotation(forward, vertical ? anchor.up : Vector3.up);
            symbol.position = anchor.position + anchor.up * .035f;
            if (vertical) return;
            for (int i = 0; i < trail.Length; i++)
            {
                // A compact directional glyph, not a measured trail on the building floor.
                trail[i].position = symbol.position + forward * (.045f + i * .014f);
                trail[i].localScale = Vector3.one * .006f;
            }
        }

        void OnDestroy()
        {
            if (signal != null) Destroy(signal);
            if (arrival != null) Destroy(arrival);
        }
    }
}
