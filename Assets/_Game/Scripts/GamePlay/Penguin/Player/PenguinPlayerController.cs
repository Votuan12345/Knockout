using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Game.Penguin
{
    public class PenguinPlayerController : PenguinController
    {
        [SerializeField] private PlayerSkinManager playerArrowManager;
        [SerializeField] private PlayerSkinManager playerModelPenguinManager;
        
        protected readonly Dictionary<Renderer, Material[]> mapFadeMaterials = new Dictionary<Renderer, Material[]>();
        protected readonly Dictionary<Renderer, Material[]> mapOrginalMaterials = new Dictionary<Renderer, Material[]>();

        public override void Init()
        {
            base.Init();
            GameplayManager.Instance.OnTierChange += force.SetTier;
        }

        private void Start()
        {
            playerArrowManager.Init();
            playerModelPenguinManager.Init();
            
            mapFadeMaterials.Clear();
            mapOrginalMaterials.Clear();
            
            List<Renderer> list = new List<Renderer>();
            list.AddRange(playerArrowManager.Renderers);
            list.AddRange(playerModelPenguinManager.Renderers);

            foreach (var item in list)
            {
                mapOrginalMaterials.Add(item, item.sharedMaterials);
                var newMaterials = CreateFadeMaterials(item.sharedMaterials, alphaInvimcible);
                mapFadeMaterials.Add(item, newMaterials);
            }
        }

        public void SetDefaultForce()
        {
            force.SetTier(3);
        }
        
        public void ApplyFade()
        {
            foreach (var kvp in mapFadeMaterials)
            {
                var renderer = kvp.Key;
                var mats = kvp.Value;

                renderer.materials = mats;
            }
        }
        
        public void RestoreMaterials()
        {
            foreach (var kvp in mapOrginalMaterials)
            {
                var renderer = kvp.Key;
                var mats = kvp.Value;
                
                renderer.sharedMaterials = mats;
            }
        }

        private void OnDestroy()
        {
            if(GameplayManager.Instance != null)
                GameplayManager.Instance.OnTierChange -= force.SetTier;
        }
    }
}