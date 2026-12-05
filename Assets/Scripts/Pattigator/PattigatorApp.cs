using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace Pattigator
{
    public sealed class PattigatorApp : MonoBehaviour
    {
        enum Page { Home, Permission, Scan, Rooms, Plan, Detail, Help, Error }
        BuildingMap map;
        Journey trip;
        MarkerCamera scanner;
        Camera cameraView;
        RouteOverlay overlay;
        Transform anchor, practicePoster;
        PanelSettings panel;
        VisualElement root, content;
        Page page, beforeHelp;
        bool practice, starting;
        WaypointData lastArrival;
        string shownFloor = "poniman";
        bool choosingStart, manualPosition, zoomPlan;
        Page planReturn = Page.Home;
        string error, search = "";

        void Awake()
        {
            cameraView = GetComponent<Camera>();
            cameraView.backgroundColor = new Color(.045f, .08f, .12f);
            scanner = gameObject.AddComponent<MarkerCamera>();
            scanner.Found += OnFound;
            scanner.Lost += OnLost;
            scanner.Ready += OnReady;
            scanner.Problem += OnProblem;
            overlay = new GameObject("Petunjuk rute").AddComponent<RouteOverlay>();
            overlay.Prepare(cameraView);
            panel = ScriptableObject.CreateInstance<PanelSettings>();
            panel.themeStyleSheet = Resources.Load<ThemeStyleSheet>("Pattigator/Theme");
            panel.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            panel.referenceResolution = new Vector2Int(390, 844);
            panel.match = .45f;
            var document = gameObject.AddComponent<UIDocument>();
            document.panelSettings = panel;
            root = document.rootVisualElement;
            root.styleSheets.Add(Resources.Load<StyleSheet>("Pattigator/Navigation"));
            root.AddToClassList("app");
            root.pickingMode = PickingMode.Ignore;
            var json = Resources.Load<TextAsset>("Pattigator/gedung");
            map = new BuildingMap(JsonUtility.FromJson<MapData>(json.text));
            trip = new Journey(map);
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Render(Page.Home);
        }

        void Render(Page next)
        {
            page = next;
            root.Clear();
            bool cameraPage = next == Page.Scan;
            root.EnableInClassList("opaque", !cameraPage);
            var top = Box(root, "header");
            Text(top, "Pattigator", "brand");
            Button(top, "Bantuan", () => {
                if (page == Page.Help) { Render(beforeHelp); return; }
                beforeHelp = page; Render(Page.Help);
            }, "link");
            var body = new ScrollView(ScrollViewMode.Vertical);
            body.AddToClassList(cameraPage ? "sheet" : "body");
            root.Add(body);
            content = body.contentContainer;
            Text(content, practice ? "LATIHAN MANUAL  /  DENAH SKEMATIS" : "GEDUNG PATTIMURA  /  DENAH SKEMATIS", "eyebrow");
            switch (page)
            {
                case Page.Home:
                    Text(content, "Temukan ruang kelas", "title");
                    Text(content, "Pindai poster di bordes Tangga Selatan-Tengah, lalu pilih ruang tujuan.");
                    Button(content, "Lihat denah", () => OpenPlan(Page.Home), "secondary");
                    Button(content, "Mulai navigasi", () => Render(Page.Permission));
                    Button(content, "Latihan tanpa kamera", StartPractice, "secondary");
                    break;
                case Page.Permission:
                    Text(content, "Izin perangkat", "title");
                    Text(content, "Kamera digunakan untuk membaca poster. Aplikasi juga meminta izin lokasi perkiraan sesuai rancangan. Posisi di dalam gedung ditentukan dari poster.");
                    Button(content, "Lanjut ke pemindaian", BeginCamera);
                    Button(content, "Kembali", () => Render(Page.Home), "secondary");
                    break;
                case Page.Scan: DrawScan(); break;
                case Page.Rooms: DrawRooms(); break;
                case Page.Plan: DrawPlan(); break;
                case Page.Detail: DrawDetail(); break;
                case Page.Help:
                    Text(content, "Cara menggunakan", "title");
                    Text(content, "1. Arahkan kamera ke poster sampai nama lokasi muncul.\n\n2. Pilih kelas dari daftar ruang. Ikuti petunjuk arah dan denah.\n\n3. Setelah naik atau turun, pindai poster di bordes Tangga Selatan-Tengah lantai itu untuk memperbarui rute. Pada titik tanpa poster, cocokkan lokasi dengan denah lalu konfirmasi langkah secara manual.");
                    Text(content, "Bila arah hilang, pindai marker terdekat. Coba ubah jarak, sudut kamera, atau pencahayaan.", "note");
                    Button(content, "Kembali", () => Render(beforeHelp));
                    break;
                case Page.Error:
                    Text(content, "Pemindaian belum tersedia", "title");
                    Text(content, error);
                    Button(content, "Coba lagi", BeginCamera);
#if UNITY_ANDROID && !UNITY_EDITOR
                    Button(content, "Pengaturan aplikasi", MarkerCamera.OpenSettings, "secondary");
#endif
                    Button(content, "Ke beranda", () => UnityEngine.SceneManagement.SceneManager.LoadScene("Pattigator"), "secondary");
                    break;
            }
        }

        void BeginCamera()
        {
            starting = true;
            Render(Page.Scan);
            scanner.StartScanning(map.Data);
        }

        void StartPractice()
        {
            practice = true;
            practicePoster = new GameObject("Poster latihan manual").transform;
            practicePoster.SetParent(transform, false);
            practicePoster.localPosition = Vector3.forward * .45f;
            practicePoster.localRotation = Quaternion.Euler(-90, 0, 0);
            Render(Page.Scan);
        }

        void DrawScan()
        {
            if (starting) { Text(content, "Menyiapkan kamera…", "title"); return; }
            Button(content, "Denah dan rute", () => OpenPlan(Page.Scan), "secondary");
            if (trip.LastPlace == null)
            {
                Text(content, "Posisi awal belum diketahui", "title");
                if (trip.Destination != null) Text(content, "Tujuan: " + trip.Destination.name + " · " + map.FloorName(trip.Destination.floor));
                Text(content, "Arahkan kamera ke poster atau stiker Pattigator. Coba ubah jarak, sudut, atau pencahayaan.");
            }
            else
            {
                Text(content, (manualPosition ? "Lokasi pilihan: " : trip.Visible ? "Marker: " : "Marker terakhir: ") + trip.LastPlace.name + " · " + map.FloorName(trip.LastPlace.floor), "note");
                if (!trip.Visible)
                {
                    Text(content, "Pindai marker kembali", "title");
                    Text(content, "Pindai poster terdekat untuk memperbarui posisi dan arahan.");
                }
                else if (trip.Destination == null)
                {
                    Text(content, "Pilih ruang tujuan", "title");
                }
                else if (trip.Arrived)
                {
                    Text(content, "Tiba di " + trip.Destination.name, "title");
                    Text(content, map.FloorName(trip.Destination.floor) + (manualPosition ? " · Konfirmasi manual" : " · Marker terdeteksi"));
                }
                else if (trip.Route != null)
                {
                    var step = trip.Route[0];
                    Text(content, Instruction(step), "title");
                    Text(content, trip.Destination.name + " · " + map.FloorName(trip.Destination.floor));
                    if (!manualPosition && !trip.LastPlace.bearingCalibrated)
                        Text(content, "Arah fisik poster belum dikalibrasi. Ikuti jalur di denah.", "note");
                }
                else Text(content, "Rute ke ruang ini belum tersedia.", "title");
                if (trip.Route != null && trip.Route.Count > 0)
                {
                    var next = trip.Route[0].Next;
                    Button(content, "Saya sudah di " + next.name + " · " + map.FloorName(next.floor),
                        () => LocateManually(next), "secondary");
                }
                if (trip.Destination != null) Button(content, "Rincian rute", () => Render(Page.Detail), "secondary");
            }
            Button(content, trip.Destination == null ? "Pilih tujuan" : "Ganti tujuan", () => OpenPlaces(false));
            Button(content, "Lokasi manual dari denah", () => OpenPlaces(true), "secondary");
            Button(content, trip.UseLift ? "Antarlantai: Lift · gunakan Tangga Selatan-Tengah" : "Antarlantai: Tangga Selatan-Tengah · gunakan lift",
                () => { trip.SetTransport(!trip.UseLift); RefreshRoute(); Render(Page.Scan); }, "secondary");
            if (practice)
            {
                Button(content, "Akhiri latihan", () => {
                    practice = false; manualPosition = false;
                    trip = new Journey(map);
                    anchor = null;
                    overlay.Show(trip, null);
                    lastArrival = null;
                    Destroy(practicePoster.gameObject);
                    Render(Page.Home);
                }, "link");
            }
        }

        void OpenPlaces(bool start)
        {
            choosingStart = start;
            shownFloor = (start ? trip.LastPlace : trip.Destination)?.floor ?? trip.LastPlace?.floor ?? "poniman";
            search = "";
            Render(Page.Rooms);
        }

        void LocateManually(WaypointData point)
        {
            trip.Locate(point);
            manualPosition = true;
            anchor = practice ? practicePoster : null;
            RefreshRoute();
            Render(Page.Scan);
        }

        void FloorButtons()
        {
            var row = Box(content, "choices");
            foreach (var floor in map.Data.floors)
                Button(row, floor.name, () => { shownFloor = floor.id; Render(page); },
                    floor.id == shownFloor ? "primary" : "chip");
        }

        void OpenPlan(Page source)
        {
            planReturn = source;
            shownFloor = trip.LastPlace?.floor ?? trip.Destination?.floor ?? "poniman";
            Render(Page.Plan);
        }

        void DrawPlan()
        {
            Text(content, map.FloorName(shownFloor), "title");
            FloorButtons();
            var plan = new VisualElement();
            Button(content, zoomPlan ? "Perkecil denah" : "Perbesar denah", () => {
                zoomPlan = !zoomPlan;
                Render(Page.Plan);
            }, "secondary");
            var viewport = new ScrollView(ScrollViewMode.Horizontal);
            content.Add(viewport);
            viewport.Add(plan);
            viewport.RegisterCallback<GeometryChangedEvent>(e => {
                float width = Mathf.Max(1, e.newRect.width) * (zoomPlan ? 3 : 1);
                plan.style.width = width;
                plan.style.height = width * 420f / 1170f;
            });
            plan.style.flexShrink = 0;
            plan.style.backgroundImage = Resources.Load<Texture2D>("Pattigator/Plans/" + shownFloor);
            plan.generateVisualContent += ctx => {
                var pen = ctx.painter2D;
                Vector2 Pixel(WaypointData n) => new Vector2(n.x * plan.contentRect.width / 1170f,
                    n.y * plan.contentRect.height / 420f);
                var previous = trip.LastPlace;
                pen.strokeColor = new Color(.08f, .33f, .78f);
                pen.lineWidth = 3;
                if (previous != null && trip.Route != null)
                    foreach (var step in trip.Route)
                    {
                        if (previous.floor == shownFloor && step.Next.floor == shownFloor)
                        { pen.BeginPath(); pen.MoveTo(Pixel(previous)); pen.LineTo(Pixel(step.Next)); pen.Stroke(); }
                        previous = step.Next;
                    }
                void Dot(WaypointData n, Color color)
                {
                    if (n == null || n.floor != shownFloor) return;
                    pen.fillColor = color;
                    pen.BeginPath(); pen.Arc(Pixel(n), 4, Angle.Degrees(0), Angle.Degrees(360)); pen.Fill();
                }
                Dot(trip.LastPlace, Color.cyan);
                Dot(trip.Destination, new Color(.85f,.2f,.16f));
            };
            Text(content, "Atas Selatan · Bawah Utara · Kiri Timur · Kanan Barat", "note");
            if (trip.LastPlace != null) Text(content, "Biru muda · lokasi terakhir: " + trip.LastPlace.name);
            if (trip.Destination != null) Text(content, "Merah · tujuan: " + trip.Destination.name);
            Button(content, "Kembali", () => Render(planReturn));
        }

        string Instruction(Step step) => step.Connector == null ? step.Direction + " ke " + step.Next.name :
            step.Direction + " dengan " + step.Next.name + " ke " + map.FloorName(step.Next.floor);

        void DrawRooms()
        {
            Text(content, choosingStart ? "Konfirmasi lokasi manual" : "Pilih tujuan", "title");
            FloorButtons();
            var field = new TextField { value = search };
            field.label = "Cari nama ruang";
            content.Add(field);
            var list = Box(content, "rooms");
            Action refresh = () => {
                list.Clear();
                foreach (var entry in map.Data.rooms)
                {
                    var room = map.ById(entry.waypoint);
                    if (room.floor != shownFloor || room.name.IndexOf(search, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    Button(list, room.name, () => {
                        if (choosingStart) { LocateManually(room); return; }
                        if (!trip.Select(room)) return;
                        RefreshRoute(); Render(Page.Scan);
                    }, "secondary");
                }
                if (list.childCount == 0) Text(list, "Ruang tidak ditemukan.");
            };
            field.RegisterValueChangedCallback(e => { search = e.newValue.Trim(); refresh(); });
            refresh();
            Button(content, "Kembali", () => Render(Page.Scan), "link");
        }

        void DrawDetail()
        {
            Text(content, trip.Destination.name, "title");
            Text(content, map.FloorName(trip.Destination.floor));
            Text(content, "Dari " + trip.LastPlace.name + " · " + map.FloorName(trip.LastPlace.floor), "note");
            if (trip.Route != null)
                foreach (var step in trip.Route) Text(content, Instruction(step));
            Button(content, "Kembali ke navigasi", () => Render(Page.Scan));
        }

        void OnFound(string target, Transform pose)
        {
            var place = map.FindMarker(target);
            if (place == null || (!trip.Locate(place) && !manualPosition)) return;
            manualPosition = false;
            anchor = pose;
            if (!practice && !trip.Arrived) Vibrate();
            RefreshRoute();
            if (page == Page.Scan || page == Page.Detail || page == Page.Plan) Render(page);
        }

        void OnLost(string target)
        {
            if (manualPosition || !trip.Lose(target)) return;
            anchor = null;
            RefreshRoute();
            if (page == Page.Scan) Render(page);
        }

        void RefreshRoute()
        {
            if (!trip.Arrived) lastArrival = null;
            else if (lastArrival != trip.Destination && trip.Visible)
            {
                lastArrival = trip.Destination;
                if (!practice) Vibrate();
            }
            overlay.Show(trip, anchor, practice);
        }

        static void Vibrate()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            Handheld.Vibrate();
#endif
        }

        void OnReady() { starting = false; if (page == Page.Scan) Render(page); }
        void OnProblem(string message) { starting = false; error = message; Render(Page.Error); }

        void Update()
        {
            if (page != Page.Scan || !overlay.gameObject.activeSelf || Pointer.current == null ||
                !Pointer.current.press.wasPressedThisFrame) return;
            var point = Pointer.current.position.ReadValue();
            var screen = new Vector2(point.x, Screen.height - point.y);
            var hitUI = root.panel.Pick(RuntimePanelUtils.ScreenToPanel(root.panel, screen));
            if (hitUI != null && hitUI != root && root.Contains(hitUI)) return;
            if (Physics.Raycast(cameraView.ScreenPointToRay(point), out var hit) && hit.transform.IsChildOf(overlay.transform))
                Render(Page.Detail);
        }

        static VisualElement Box(VisualElement parent, string css)
        {
            var box = new VisualElement();
            box.AddToClassList(css);
            parent.Add(box);
            return box;
        }

        static void Text(VisualElement parent, string value, string css = "copy")
        {
            var label = new Label(value);
            label.AddToClassList(css);
            parent.Add(label);
        }

        static void Button(VisualElement parent, string title, Action click, string css = "primary")
        {
            var button = new Button(click) { text = title };
            button.AddToClassList(css);
            parent.Add(button);
        }

        void OnDestroy()
        {
            if (scanner != null)
            {
                scanner.Found -= OnFound; scanner.Lost -= OnLost;
                scanner.Ready -= OnReady; scanner.Problem -= OnProblem;
            }
            if (overlay != null) Destroy(overlay.gameObject);
            if (panel != null) Destroy(panel);
        }
    }
}
