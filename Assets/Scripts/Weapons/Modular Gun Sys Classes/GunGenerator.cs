using System.Collections.Generic;
using UnityEngine;

namespace ProjectExiled
{
    public class GunGenerator : MonoBehaviour
    {
        [SerializeField] private BarrelDatabase database;
        [SerializeField] private SpriteRenderer barrelRenderer;

        public void GenerateBarrel(PistolType type)
        {
            if (database == null || barrelRenderer == null)
            {
                Debug.LogError("Assign barrel database and barrel SpriteRenderer.", this);
                return;
            }

            var options = new List<BarrelIdentity>();
            foreach (var barrel in database.Barrels)
            {
                if (barrel != null && barrel.PistolType == type)
                    options.Add(barrel);
            }

            if (options.Count == 0)
            {
                Debug.LogError($"No barrels are available for {type}.", this);
                return;
            }

            var chosen = options[Random.Range(0, options.Count)];
            barrelRenderer.sprite = chosen.Sprite;
        }
    }
}