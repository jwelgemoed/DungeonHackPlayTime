using DungeonHack.Entities.AreaEffect;
using DungeonHack.Octree;
using System.Collections.Generic;

namespace DungeonHack.CollisionDetection
{
    public class AreaEffectManager
    {
        private readonly OcTreeTraverser _ocTreeTraverser;

        private readonly IList<AreaOfEffect> _activeAreaOfEffect;
        private readonly IList<AreaOfEffect> _renderList;

        public AreaEffectManager(OcTreeTraverser ocTreeTraverser)
        {
            _ocTreeTraverser = ocTreeTraverser;
            _activeAreaOfEffect = new List<AreaOfEffect>();
            _renderList = new List<AreaOfEffect>();
        }

        public void RegisterAreaOfEffect(AreaOfEffect areaOfEffect)
        {
            _activeAreaOfEffect.Add(areaOfEffect);
            _renderList.Add(areaOfEffect);
        }

        public void RemoveAreaOfEffect(AreaOfEffect areaOfEffect)
        {
            _activeAreaOfEffect.Remove(areaOfEffect);
            _renderList.Remove(areaOfEffect);
        }

        public bool CanAddMoreAreaOfEffects()
        {
            return _activeAreaOfEffect.Count < 10;
        }

        public void UpdateAreaOfEffects()
        {
            for (var i= _activeAreaOfEffect.Count-1; i >= 0; i--) 
            {
                var areaOfEffect = _activeAreaOfEffect[i];
            }
        }

        public void RenderAreaOfEffects()
        {
            foreach (var areaOfEffect in _renderList)//_activeProjectileList)
            {
                areaOfEffect.Render();
            }
        }
    }
}
