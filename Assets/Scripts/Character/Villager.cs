using UnityEngine.UI;
using UnityEngine;

public enum ItemTypes
{
    None,
    Wood,
    Meat
}

public class Villager : Destroyable
{
    [SerializeField] private Slider _fullnessSlider;
    [SerializeField] private Image _carriedItemIcon;
    [SerializeField] private Sprite _woodSprite;
    [SerializeField] private Sprite _meatSprite;

    [SerializeField] private float _energyBurnRate = 0.5f;
    [SerializeField] private float _fullness = 1f;

    private ItemTypes _carriedItem;

    public float Fullness
    {
        get => _fullness;
        set
        {
            _fullness = Mathf.Clamp01(value);

            if (_fullnessSlider != null)
                _fullnessSlider.value = _fullness;

            if (_fullness <= 0f)
                DestroySelf();
        }
    }

    public ItemTypes CarriedItem
    {
        get => _carriedItem;
        set
        {
            _carriedItem = value;

            if (_carriedItemIcon == null)
                return;

            if (_carriedItem == ItemTypes.None)
            {
                _carriedItemIcon.enabled = false;
                return;
            }

            _carriedItemIcon.enabled = true;

            switch (_carriedItem)
            {
                case ItemTypes.Wood:
                    _carriedItemIcon.sprite = _woodSprite;
                    break;
                case ItemTypes.Meat:
                    _carriedItemIcon.sprite = _meatSprite;
                    break;
            }
        }
    }

    private void Awake()
    {
        Fullness = 1f;
        CarriedItem = ItemTypes.None;
    }

    private void Update()
    {
        Fullness -= Time.deltaTime * _energyBurnRate / 60f;
    }

    public void EatMeat()
    {
        if (CarriedItem != ItemTypes.Meat)
            return;

        CarriedItem = ItemTypes.None;
        Fullness += 1f;
    }
}