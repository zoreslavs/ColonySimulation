using UnityEngine.UI;
using UnityEngine;

public class Storage : MonoBehaviour
{
    [SerializeField] private Text _woodText;
    [SerializeField] private Text _meatText;

    private int _wood;
    private int _meat;

    public int Wood
    {
        get => _wood;
        set
        {
            _wood = Mathf.Max(0, value);

            if (_woodText != null)
                _woodText.text = _wood.ToString();
        }
    }

    public int Meat
    {
        get => _meat;
        set
        {
            _meat = Mathf.Max(0, value);

            if (_meatText != null)
                _meatText.text = _meat.ToString();
        }
    }
}