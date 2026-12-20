using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RoomManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Transform _gridContainer;
    [SerializeField] private RoomPanel _roomPanelPrefab;
    [SerializeField] private Button _runButton;
    [SerializeField] private Button _resetButton;

    [Header("Init")]
    [SerializeField] private int _initialCount = 5;

    private readonly List<Room> _rooms = new List<Room>();

    private void Start()
    {
        _runButton.onClick.AddListener(RunAll);
        _resetButton.onClick.AddListener(ResetRooms);
        ResetRooms();
    }

    private void ResetRooms()
    {
        foreach (var r in _rooms)
            if (r.Panel != null) Destroy(r.Panel.gameObject);
        _rooms.Clear();

        for (int i = 0; i < _initialCount; i++)
        {
            var panel = Instantiate(_roomPanelPrefab, _gridContainer);
            panel.SetValues(i + 1, $"Жилец {i + 1}", false);
            _rooms.Add(new Room { Number = i + 1, Name = $"Жилец {i + 1}", HasPet = false, Panel = panel });
        }
    }

    private void RunAll()
    {
        SyncFromUI();
        CountWithPets();
        CountNamedSmith();
        CountSingleDigitRooms();
        ReverseResidents();
        RemoveRoomsDivisibleBy3();
        SwapLastPetWithSmallestRoom();
    }

    private void SyncFromUI()
    {
        foreach (var r in _rooms)
        {
            if (r.Panel == null) continue;
            r.Number = r.Panel.Number;
            r.Name = r.Panel.Name;
            r.HasPet = r.Panel.HasPet;
        }
    }

    private void CountWithPets()
    {
        int count = 0;
        foreach (var r in _rooms) if (r.HasPet) count++;
        Debug.Log($"Количество жильцов с животными: {count}");
    }

    private void CountNamedSmith()
    {
        int count = 0;
        foreach (var r in _rooms) if (r.Name == "Смит") count++;
        Debug.Log($"Количество жильцов с именем \"Смит\": {count}");
    }

    private void CountSingleDigitRooms()
    {
        int count = 0;
        foreach (var r in _rooms) if (r.Number >= 1 && r.Number <= 9) count++;
        Debug.Log($"Количество комнат с однозначными номерами: {count}");
    }

    private void ReverseResidents()
    {
        int n = _rooms.Count;
        for (int i = 0; i < n / 2; i++)
        {
            var a = _rooms[i];
            var b = _rooms[n - 1 - i];
            (a.Name, b.Name) = (b.Name, a.Name);
            (a.HasPet, b.HasPet) = (b.HasPet, a.HasPet);

            if (a.Panel != null) a.Panel.SetValues(a.Number, a.Name, a.HasPet);
            if (b.Panel != null) b.Panel.SetValues(b.Number, b.Name, b.HasPet);
        }
        Debug.Log("Жильцы в комнатах перевёрнуты в обратный порядок.");
    }

    private void RemoveRoomsDivisibleBy3()
    {
        int removed = 0;
        for (int i = _rooms.Count - 1; i >= 0; i--)
        {
            if (_rooms[i].Number % 3 == 0)
            {
                if (_rooms[i].Panel != null) Destroy(_rooms[i].Panel.gameObject);
                _rooms.RemoveAt(i);
                removed++;
            }
        }
        Debug.Log($"Удалено комнат с номерами кратными 3: {removed}");
    }

    private void SwapLastPetWithSmallestRoom()
    {
        Room lastPet = null;
        for (int i = _rooms.Count - 1; i >= 0; i--)
        {
            if (_rooms[i].HasPet) { lastPet = _rooms[i]; break; }
        }

        Room smallest = null;
        foreach (var r in _rooms)
        {
            if (smallest == null || r.Number < smallest.Number)
                smallest = r;
        }

        if (lastPet == null || smallest == null || lastPet == smallest)
        {
            Debug.Log("Нет подходящей пары для обмена (нужен жилец с животным и другая комната).");
            return;
        }

        (lastPet.Name, smallest.Name) = (smallest.Name, lastPet.Name);
        (lastPet.HasPet, smallest.HasPet) = (smallest.HasPet, lastPet.HasPet);

        if (lastPet.Panel != null) lastPet.Panel.SetValues(lastPet.Number, lastPet.Name, lastPet.HasPet);
        if (smallest.Panel != null) smallest.Panel.SetValues(smallest.Number, smallest.Name, smallest.HasPet);

        Debug.Log($"Обмен: {lastPet.Name} (комната {lastPet.Number}) ↔ {smallest.Name} (комната {smallest.Number})");
    }
}
