#if UNITY_ANDROID
using System.IO;
using System.Xml.Linq;
using UnityEditor.Android;

public sealed class PattigatorAndroidManifest : IPostGenerateGradleAndroidProject
{
    public int callbackOrder => 1000;

    public void OnPostGenerateGradleAndroidProject(string path)
    {
        var file = Path.Combine(path, "src", "main", "AndroidManifest.xml");
        var document = XDocument.Load(file);
        XNamespace android = "http://schemas.android.com/apk/res/android";
        var manifest = document.Root;
        foreach (string name in new[] { "android.permission.CAMERA", "android.permission.ACCESS_COARSE_LOCATION" })
        {
            if (!System.Linq.Enumerable.Any(manifest.Elements("uses-permission"), e => (string)e.Attribute(android + "name") == name))
                manifest.AddFirst(new XElement("uses-permission", new XAttribute(android + "name", name)));
        }
        var application = manifest.Element("application");
        const string key = "unityplayer.SkipPermissionsDialog";
        var entry = System.Linq.Enumerable.FirstOrDefault(application.Elements("meta-data"), e => (string)e.Attribute(android + "name") == key);
        if (entry == null)
        {
            entry = new XElement("meta-data", new XAttribute(android + "name", key));
            application.Add(entry);
        }
        entry.SetAttributeValue(android + "value", "true");
        document.Save(file);
    }
}
#endif
