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
        [SerializeField] private CloningClonePool cloningClonePool;

        protected readonly Dictionary<Renderer, Material[]> mapFadeMaterials = new Dictionary<Renderer, Material[]>();

        protected readonly Dictionary<Renderer, Material[]>
            mapOrginalMaterials = new Dictionary<Renderer, Material[]>();

        public bool IsCloningTechnique => EffectState.IsCloningTechnique;

        public readonly List<PenguinClone> cloneActives = new List<PenguinClone>();

        private const int cloneCount = 2;

        public override void Init()
        {
            base.Init();
            GameplayManager.Instance.OnTierChange += force.SetTier;
            cloningClonePool.Init(cloneCount);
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

        public override void ExecuteAction()
        {
            base.ExecuteAction();

            if (IsCloningTechnique && IsAlive && cloneActives.Count > 0)
            {
                foreach (var item in cloneActives)
                {
                    item.Launch();
                }
            }
        }

        public override void ShowArrow(bool show)
        {
            base.ShowArrow(show);

            if (IsCloningTechnique && IsAlive && cloneActives.Count > 0)
            {
                foreach (var penguinClone in cloneActives)
                {
                    penguinClone.ShowArrow(show);
                }
            }
        }

        public void PlayPenguinCloneHideEffect(Vector3 position)
        {
            cloningClonePool.PlaySmokeEffect(position);
        }

        public void SetDefaultForce()
        {
            force.SetTier(3);
        }
        
        public int GetCloneCount() => cloneCount;
        
        public PenguinClone GetClone()
        {
            var clone = cloningClonePool.GetPenguinClone();
            if(!cloneActives.Contains(clone)) cloneActives.Add(clone);
            return clone;
        }
        
        public void ReturnAllClones(bool animated)
        {
            cloningClonePool.ReturnAllPenguinClone(animated);
            cloneActives.Clear();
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