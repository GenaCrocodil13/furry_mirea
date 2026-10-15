using System;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Import authored takes and keep the runtime controller shared in structure.
public static class CampusAnimationAssets
{
    const string Folder = "Assets/Characters/Animated/";
    static readonly string[] CommonTakes = { "Idle", "Walk", "Run", "Listen", "Greet", "Headphones", "Alert" };
    static string[] Takes(string stem) => stem == "dog_nikita"
        ? new[] { "Idle", "Walk", "Run", "Listen", "Greet", "Headphones", "Alert", "Dance" }
        : CommonTakes;
    static string[] Gestures(string stem) => stem == "dog_nikita"
        ? new[] { "Greet", "Headphones", "Alert", "Dance" }
        : new[] { "Greet", "Headphones", "Alert" };

    public static GameObject Model(string stem)
    {
        foreach (string take in Takes(stem))
        {
            string path = Folder + stem + "_" + take + ".fbx";
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer == null) throw new Exception("Missing animated character: " + path);
            importer.animationType = ModelImporterAnimationType.Generic;
            importer.avatarSetup = ModelImporterAvatarSetup.CreateFromThisModel;
            importer.motionNodeName = "Root";
            importer.importAnimation = true;
            importer.importBlendShapes = false;
            importer.optimizeGameObjects = false;
            importer.animationCompression = ModelImporterAnimationCompression.KeyframeReduction;
            importer.materialImportMode = ModelImporterMaterialImportMode.None;
            var clips = importer.defaultClipAnimations;
            if (clips.Length != 1) throw new Exception("Expected one animation take: " + path);
            clips[0].name = take;
            clips[0].loopTime = take == "Idle" || take == "Walk" || take == "Run" || take == "Listen";
            clips[0].loopPose = clips[0].loopTime;
            clips[0].keepOriginalOrientation = true;
            clips[0].keepOriginalPositionXZ = true;
            clips[0].keepOriginalPositionY = true;
            clips[0].lockRootRotation = true;
            clips[0].lockRootPositionXZ = true;
            clips[0].lockRootHeightY = true;
            importer.clipAnimations = clips;
            importer.SaveAndReimport();
        }
        return AssetDatabase.LoadAssetAtPath<GameObject>(Folder + stem + "_Idle.fbx");
    }

    public static RuntimeAnimatorController Controller(string stem)
    {
        string path = Folder + stem + ".controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null) controller = AnimatorController.CreateAnimatorControllerAtPath(path);
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            if (asset is BlendTree) UnityEngine.Object.DestroyImmediate(asset, true);
        var machine = controller.layers[0].stateMachine;
        foreach (var state in machine.states) machine.RemoveState(state.state);
        foreach (var transition in machine.anyStateTransitions) machine.RemoveAnyStateTransition(transition);
        controller.parameters = Array.Empty<AnimatorControllerParameter>();
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);
        controller.AddParameter("Listening", AnimatorControllerParameterType.Bool);
        foreach (string take in Gestures(stem))
            controller.AddParameter(take, AnimatorControllerParameterType.Trigger);

        var locomotion = machine.AddState("Locomotion");
        var tree = new BlendTree { name = "Idle Walk Run", blendType = BlendTreeType.Simple1D,
            blendParameter = "Speed", useAutomaticThresholds = false };
        AssetDatabase.AddObjectToAsset(tree, controller);
        tree.AddChild(Clip(stem, "Idle"), 0);
        tree.AddChild(Clip(stem, "Walk"), 1.4f);
        tree.AddChild(Clip(stem, "Run"), 3.25f);
        locomotion.motion = tree;
        machine.defaultState = locomotion;
        var listen = machine.AddState("Listen");
        listen.motion = Clip(stem, "Listen");
        var enterListen = locomotion.AddTransition(listen);
        enterListen.hasExitTime = false; enterListen.duration = .18f;
        enterListen.AddCondition(AnimatorConditionMode.If, 0, "Listening");
        enterListen.AddCondition(AnimatorConditionMode.Less, .15f, "Speed");
        var leaveListen = listen.AddTransition(locomotion);
        leaveListen.hasExitTime = false; leaveListen.duration = .18f;
        leaveListen.AddCondition(AnimatorConditionMode.IfNot, 0, "Listening");
        var moveAgain = listen.AddTransition(locomotion);
        moveAgain.hasExitTime = false; moveAgain.duration = .12f;
        moveAgain.AddCondition(AnimatorConditionMode.Greater, .2f, "Speed");
        foreach (string take in Gestures(stem))
        {
            var state = machine.AddState(take);
            state.motion = Clip(stem, take);
            var enter = machine.AddAnyStateTransition(state);
            enter.hasExitTime = false; enter.duration = .16f; enter.canTransitionToSelf = false;
            enter.AddCondition(AnimatorConditionMode.If, 0, take);
            var leave = state.AddTransition(locomotion);
            leave.hasExitTime = true; leave.exitTime = 1; leave.duration = .18f;
        }
        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        return controller;
    }

    static AnimationClip Clip(string stem, string take)
    {
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(Folder + stem + "_" + take + ".fbx"))
            if (asset is AnimationClip clip && !clip.name.StartsWith("__preview__")) return clip;
        throw new Exception("Missing animation clip: " + stem + " " + take);
    }
}
