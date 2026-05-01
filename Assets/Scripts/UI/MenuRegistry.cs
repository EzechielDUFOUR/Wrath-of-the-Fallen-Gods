using System;
using System.Collections.Generic;
using UnityEngine;

public class MenuRegistry : MonoBehaviour
{
    [Serializable]
    public struct Entry
    {
        public string id;
        public GameObject menu;
    }

    [SerializeField] private List<Entry> entries;

    public void Show(string id)
    {
        var menu = FindMenu(id);
        if (menu != null) menu.SetActive(true);
    }

    public void Hide(string id)
    {
        var menu = FindMenu(id);
        if (menu != null) menu.SetActive(false);
    }

    private GameObject FindMenu(string id)
    {
        foreach (var e in entries)
        {
            if (e.id == id) return e.menu;
        }
        return null;
    }
}