using UnityEditor;
using UnityEngine;

[InitializeOnLoad]
public class PublishingSettings
{
    private static string KeystoreAliasName = "thebigjokerreleasealias";
    private static string KeystorePassword = "123456";

    static PublishingSettings()
    {
        PlayerSettings.Android.useCustomKeystore = true;
        PlayerSettings.Android.keystorePass = KeystorePassword;
        PlayerSettings.Android.keyaliasName = KeystoreAliasName;
        PlayerSettings.Android.keyaliasPass = KeystorePassword;
    }
    
}