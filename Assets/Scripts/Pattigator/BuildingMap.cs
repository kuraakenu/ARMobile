using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Pattigator
{
    [Serializable] public sealed class FloorData { public string id, name; }
    [Serializable] public sealed class RoomData { public string waypoint; }
    [Serializable] public sealed class WaypointData
    {
        public string id, name, floor, type, target;
        // Schematic axes: west is +X, north is +Y. Each floor has its own frame.
        public int x, y;
        public float width, normalBearing;
        public bool bearingCalibrated;
    }
    [Serializable] public sealed class RouteGraphEdge { public string from, to; }
    [Serializable] public sealed class VerticalConnector { public string id, type; }
    [Serializable] public sealed class MapData
    {
        public string dataset;
        public FloorData[] floors;
        public RoomData[] rooms;
        public WaypointData[] nodes;
        public RouteGraphEdge[] edges;
        public VerticalConnector[] connectors;
    }

    public sealed class Step
    {
        public WaypointData Next { get; }
        public string Direction { get; }
        public string Connector { get; }
        public int Cost { get; }

        public Step(WaypointData from, WaypointData to, string connector, string direction)
        {
            Next = to;
            Connector = connector;
            Direction = direction ?? (to.x > from.x ? "Barat" : to.x < from.x ? "Timur" :
                to.y > from.y ? "Utara" : "Selatan");
            Cost = connector == null ? Math.Abs(to.x - from.x) + Math.Abs(to.y - from.y) : 1;
        }
    }

    public sealed class BuildingMap
    {
        readonly Dictionary<string, WaypointData> targets = new Dictionary<string, WaypointData>();
        readonly Dictionary<WaypointData, List<Step>> neighbors = new Dictionary<WaypointData, List<Step>>();
        readonly Dictionary<string, WaypointData> ids;
        readonly Dictionary<string, int> levels;
        public MapData Data { get; }
        public WaypointData ById(string id) => ids[id];
        public string FloorName(string floor) => Data.floors[levels[floor]].name;

        public BuildingMap(MapData data)
        {
            Data = data ?? throw new InvalidDataException("Data denah kosong.");
            ids = data.nodes.ToDictionary(n => n.id);
            levels = data.floors.Select((f, i) => new { f.id, i }).ToDictionary(f => f.id, f => f.i);
            foreach (var place in data.nodes)
            {
                if (!string.IsNullOrEmpty(place.target)) targets.Add(place.target, place);
                neighbors.Add(place, new List<Step>());
            }
            foreach (var edge in data.edges)
            {
                var a = ids[edge.from];
                var b = ids[edge.to];
                if (a.floor != b.floor || (a.x == b.x) == (a.y == b.y))
                    throw new InvalidDataException("Segmen koridor tidak valid: " + edge.from);
                neighbors[a].Add(new Step(a, b, null, null));
                neighbors[b].Add(new Step(b, a, null, null));
            }
            foreach (var c in data.connectors)
                for (int i = 1; i < data.floors.Length; i++)
                {
                    var a = ids[data.floors[i-1].id + "_" + c.id];
                    var b = ids[data.floors[i].id + "_" + c.id];
                    if (a.type != c.type || b.type != c.type) throw new InvalidDataException(c.id);
                    neighbors[a].Add(new Step(a, b, c.type, "Naik"));
                    neighbors[b].Add(new Step(b, a, c.type, "Turun"));
                }
        }

        public WaypointData FindMarker(string target) =>
            target != null && targets.TryGetValue(target, out var place) ? place : null;

        public List<Step> Route(WaypointData start, WaypointData goal, bool useLift = false)
        {
            var remaining = new HashSet<WaypointData>(neighbors.Keys);
            var distance = new Dictionary<WaypointData, int> { [start] = 0 };
            var previous = new Dictionary<WaypointData, WaypointData>();
            var incoming = new Dictionary<WaypointData, Step>();
            while (remaining.Count > 0)
            {
                WaypointData closest = null;
                int best = int.MaxValue;
                foreach (var place in remaining)
                    if (distance.TryGetValue(place, out int cost) && cost < best)
                    {
                        closest = place;
                        best = cost;
                    }
                if (closest == null) return null;
                if (closest == goal) break;
                remaining.Remove(closest);
                foreach (var step in neighbors[closest])
                {
                    // Stair itineraries link the landings where travelers can scan the next poster.
                    if (step.Connector == "Stair" && (string.IsNullOrEmpty(closest.target) ||
                        string.IsNullOrEmpty(step.Next.target))) continue;
                    if (step.Connector != null && (step.Connector != (useLift ? "Lift" : "Stair") ||
                        Math.Abs(levels[goal.floor] - levels[step.Next.floor]) >=
                        Math.Abs(levels[goal.floor] - levels[closest.floor]))) continue;
                    int candidate = best + step.Cost;
                    if (!remaining.Contains(step.Next) ||
                        (distance.TryGetValue(step.Next, out int old) && old <= candidate)) continue;
                    distance[step.Next] = candidate;
                    previous[step.Next] = closest;
                    incoming[step.Next] = step;
                }
            }
            var route = new List<Step>();
            for (var p = goal; p != start; p = previous[p]) route.Add(incoming[p]);
            route.Reverse();
            return route;
        }
    }

    public sealed class Journey
    {
        readonly BuildingMap map;
        public WaypointData LastPlace { get; private set; }
        public WaypointData Destination { get; private set; }
        public bool Visible { get; private set; }
        public bool UseLift { get; private set; }
        public bool Arrived => Destination != null && LastPlace == Destination;
        public IReadOnlyList<Step> Route { get; private set; }
        public Journey(BuildingMap map) { this.map = map; }
        public bool See(string target) => Locate(map.FindMarker(target));
        public bool Locate(WaypointData place)
        {
            if (place == null || (Visible && place == LastPlace)) return false;
            LastPlace = place;
            Visible = true;
            Recalculate();
            return true;
        }
        public bool Lose(string target)
        {
            if (!Visible || LastPlace.target != target) return false;
            Visible = false;
            return true;
        }
        public void SetTransport(bool lift) { UseLift = lift; Recalculate(); }
        public bool Select(WaypointData room)
        {
            if (room == null || !map.Data.rooms.Any(r => r.waypoint == room.id)) return false;
            Destination = room;
            Recalculate();
            return true;
        }
        void Recalculate() => Route = Destination == null || LastPlace == null ? null :
            map.Route(LastPlace, Destination, UseLift);
    }
}
