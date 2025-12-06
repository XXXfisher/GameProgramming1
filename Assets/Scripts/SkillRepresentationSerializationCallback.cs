using UnityEngine;
using System;
using System.Collections.Generic;
using Player;
using TMPro;

public class SkillRepresentationSerializationCallback : MonoBehaviour, ISerializationCallbackReceiver
{
    public List<TMP_Text> keys= new();
    public List<ScriptableObjectSkillRepresentation> values = new();

    // Create a Dictionary. The Unity serializer doesn't support Dictionary types.
    public Dictionary<TMP_Text, ScriptableObjectSkillRepresentation>  myDictionary = new Dictionary<TMP_Text, ScriptableObjectSkillRepresentation>();

    public void OnBeforeSerialize()
    {
        // keys.Clear();
        // values.Clear();
        // For each key/value pair in the dictionary, add the key to the keys list and the value to the values list
        // foreach (var kvp in myDictionary)
        // {
        //     keys.Add(kvp.Key);
        //     values.Add(kvp.Value);
        // }
    }

    public void OnAfterDeserialize()
    {

            myDictionary = new Dictionary<TMP_Text, ScriptableObjectSkillRepresentation>();
            // Loop through the list of keys and values and add each key/value pair to the dictionary
            for (int i = 0; i != Math.Min(keys.Count, values.Count); i++)
                if (keys[i] != null && values[i] != null)
                {
                    myDictionary.Add(keys[i], values[i]);
                }

    }

    void OnGUI()
    {
        foreach (var kvp in myDictionary)
            GUILayout.Label("Key: " + kvp.Key + " value: " + kvp.Value);
    }

    public void Awake()
    {
        foreach (var kvp in myDictionary)
            kvp.Key.text = kvp.Value.name;
    }
}