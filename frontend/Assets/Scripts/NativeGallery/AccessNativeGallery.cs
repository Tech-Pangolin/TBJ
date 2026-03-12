using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BigJoker
{
    public class AccessNativeGallery : MonoBehaviour
    {
        public delegate void FetchImageCallback(Sprite sprite, string path, Texture2D texture2D);
        public static void FetchImage(FetchImageCallback callback)
        {
            // FetchMedia?.Invoke();
            PickImage(callback);
        }
        
        private static void PickImage(FetchImageCallback callback)
        {
            Sprite temp = null;
            NativeGallery.Permission permission = NativeGallery.GetImageFromGallery((path) =>
            {
                Debug.Log("Image path: " + path);
                if (path != null)
                {
                    // Create Texture from selected image
                    Texture2D texture = NativeGallery.LoadImageAtPath(path);
                    if (texture == null)
                    {
                        Debug.Log("Couldn't load texture from " + path);
                        return;
                    }

                    Sprite sprite = Sprite.Create(texture,
                        new Rect(Vector2.zero, new Vector2(texture.width, texture.height)), new Vector2(.5f, .5f));

                    temp = sprite;
                    callback?.Invoke(temp, path, texture);

                }
            });
            Debug.Log("Permission result: " + permission);
        }
    }
}