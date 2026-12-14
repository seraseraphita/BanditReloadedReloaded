using System.IO;
using UnityEngine;

namespace BanditReloadedReloaded.Modules
{
    internal static class Assets
    {
        internal static AssetBundle mainAssetBundle;

        private const string assetbundleName = "classicbanditassetbundle"; 

        internal static void Initialize()
        {
            string dir = Path.GetDirectoryName(typeof(Assets).Assembly.Location);
            string path = Path.Combine(dir, "AssetBundles", assetbundleName);

            mainAssetBundle = AssetBundle.LoadFromFile(path);
            if (!mainAssetBundle)
            {
                Debug.LogError("Failed to load assetbundle at: " + path);
            }
        }
    }
}