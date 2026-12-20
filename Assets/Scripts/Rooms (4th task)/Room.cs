using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Room
{
    public int Number;
    public string Name;
    public bool HasPet;
    public RoomPanel Panel;
}

public class RoomPanel : MonoBehaviour
{
    [SerializeField] private TMP_InputField _numberInput;
    [SerializeField] private TMP_InputField _nameInput;
    [SerializeField] private Toggle _petToggle;

    public int Number => int.TryParse(_numberInput.text, out int n) ? n : 0;
    public string Name => _nameInput.text;
    public bool HasPet => _petToggle.isOn;

    public void SetValues(int number, string name, bool hasPet)
    {
        _numberInput.text = number.ToString();
        _nameInput.text = name;
        _petToggle.isOn = hasPet;
    }
}
