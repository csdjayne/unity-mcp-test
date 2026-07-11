using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class SkywaySprintValidator
{
    public static void Validate()
    {
        const string scenePath = "Assets/Scenes/SkywaySprint.unity";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        if (!scene.IsValid()) throw new Exception("Skyway Sprint scene could not be opened.");

        Require("Player", typeof(PlatformerPlayer), typeof(CharacterController));
        Require("Main Camera", typeof(Camera), typeof(FollowCamera));
        Require("Game Manager", typeof(PlatformerGameManager));
        Require("HUD Canvas", typeof(Canvas));
        Require("Gold Finish Pad", typeof(GoalTrigger));
        Require("Gem One", typeof(RotatingGem));
        Require("Gem Two", typeof(RotatingGem));
        Require("Gem Three", typeof(RotatingGem));
        Require("Start Deck", typeof(BoxCollider));
        Require("Azure Step", typeof(BoxCollider));
        Require("Violet Step", typeof(BoxCollider));
        Require("Cloud Step", typeof(BoxCollider));
        Require("Finish Deck", typeof(BoxCollider));

        bool included = false;
        foreach (EditorBuildSettingsScene buildScene in EditorBuildSettings.scenes)
        {
            if (buildScene.path == scenePath && buildScene.enabled)
            {
                included = true;
                break;
            }
        }

        if (!included) throw new Exception("Skyway Sprint scene is not enabled in Build Settings.");
        Debug.Log("Skyway Sprint validation passed: scene structure and build settings are valid.");
    }

    private static void Require(string objectName, params Type[] componentTypes)
    {
        GameObject gameObject = GameObject.Find(objectName);
        if (gameObject == null) throw new Exception("Missing scene object: " + objectName);
        foreach (Type type in componentTypes)
        {
            if (gameObject.GetComponent(type) == null)
            {
                throw new Exception("Missing " + type.Name + " on " + objectName);
            }
        }
    }
}
