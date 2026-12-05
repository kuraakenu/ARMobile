using System.IO;
using System.Linq;
using Newtonsoft.Json;
using NUnit.Framework;
using Pattigator;

public class PattigatorTests
{
    BuildingMap map;

    [SetUp]
    public void Load()
    {
        var json = File.ReadAllText("Assets/Resources/Pattigator/gedung.json");
        map = new BuildingMap(JsonConvert.DeserializeObject<MapData>(json));
    }

    [TestCase("poniman_entry", "pattimura_1_lab_jaringan", 1)]
    [TestCase("poniman_hub", "pattimura_1_patt_1_2b", 1)]
    [TestCase("pattimura_1_hub", "pattimura_3_lab_cloud_computing", 2)]
    [TestCase("pattimura_3_hub", "pattimura_2_patt_2_3c", 1)]
    [TestCase("pattimura_2_hub", "poniman_lab_mekanika_batuan", 2)]
    [TestCase("pattimura_3_lab_a", "pattimura_3_patt_3_2d", 0)]
    public void RoutesUseOnlySelectedTransfers(string from, string to, int transfers)
    {
        foreach (bool lift in new[] { true, false })
        {
            var route = map.Route(map.ById(from), map.ById(to), lift);
            Assert.That(route.Last().Next.id, Is.EqualTo(to));
            var vertical = route.Where(s => s.Connector != null).ToArray();
            Assert.That(vertical.Length, Is.EqualTo(transfers));
            Assert.That(vertical.All(s => s.Connector == (lift ? "Lift" : "Stair")), Is.True);
        }
    }

    [Test]
    public void EveryDestinationIsReachableAndEveryMarkerHasAnImage()
    {
        Assert.That(map.Data.floors.Length, Is.EqualTo(4));
        Assert.That(map.Data.connectors.Length, Is.EqualTo(5));
        foreach (var room in map.Data.rooms)
            Assert.That(map.Route(map.ById("poniman_entry"), map.ById(room.waypoint)), Is.Not.Null);
        foreach (var p in map.Data.nodes.Where(p => !string.IsNullOrEmpty(p.target)))
            Assert.That(File.Exists("Assets/Resources/Pattigator/Markers/" + p.target + ".png"), Is.True);
    }

    [Test]
    public void DefaultJourneyUsesEverySouthCenterPosterInFloorOrder()
    {
        var trip = new Journey(map);
        trip.See("tangga");
        trip.Select(map.ById("pattimura_3_lab_cloud_computing"));
        Assert.That(trip.UseLift, Is.False);
        var floors = map.Data.floors;
        var posters = new[] { "tangga", "simpang", "r31", "r32" };
        for (int i = 0; i < posters.Length; i++)
            Assert.That(map.FindMarker(posters[i]).id, Is.EqualTo(floors[i].id + "_stair_south_center"));
        Assert.That(trip.Route.Where(s => s.Connector != null).Select(s => s.Next.target),
            Is.EqualTo(posters.Skip(1)));
        trip.See("r32");
        Assert.That(trip.Route.All(s => s.Connector == null), Is.True);
    }

    [Test]
    public void UnknownStartLossAndArrival()
    {
        var trip = new Journey(map);
        var destination = map.FindMarker("r32");
        Assert.That(trip.Select(destination), Is.True);
        Assert.That(trip.See("unknown"), Is.False);
        Assert.That(trip.Route, Is.Null);
        trip.See("tangga");
        Assert.That(trip.Route.Count, Is.GreaterThan(0));
        trip.Lose("tangga");
        Assert.That(trip.Visible, Is.False);
        trip.See("r31");
        Assert.That(trip.Route.Count(s => s.Connector != null), Is.EqualTo(1));
        trip.See("r32");
        Assert.That(trip.Arrived, Is.True);
        Assert.That(trip.Route, Is.Empty);
    }
}
