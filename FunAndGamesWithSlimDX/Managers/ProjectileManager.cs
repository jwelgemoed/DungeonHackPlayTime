using DungeonHack.Entities.Projectiles;
using DungeonHack.Octree;
using System.Collections.Generic;

namespace DungeonHack.CollisionDetection
{
    public class ProjectileManager
    {
        private readonly OcTreeTraverser _ocTreeTraverser;

        private readonly IList<Projectile> _activeProjectileList;
        private readonly IList<Projectile> _renderList;

        public ProjectileManager(OcTreeTraverser ocTreeTraverser)
        {
            _ocTreeTraverser = ocTreeTraverser;
            _activeProjectileList = new List<Projectile>();
            _renderList = new List<Projectile>();
        }

        public void RegisterProjectile(Projectile projectile)
        {
            _activeProjectileList.Add(projectile);
            _renderList.Add(projectile);
        }

        public bool CanAddMoreProjectiles()
        {
            return _activeProjectileList.Count < 10;
        }

        public void UpdateProjectiles()
        {
            for (var i=_activeProjectileList.Count-1; i >= 0; i--) 
            {
                var projectile = _activeProjectileList[i];

                projectile.UpdatePosition();

                var boundingSphere = projectile.GetBoundingSphere();
                var node = _ocTreeTraverser.FindCurrentLeafNodeForBoundingSphere(boundingSphere);

                if (node == null)
                {
                    continue;
                }

                foreach (var polygon in node.Polygons)
                {
                    if (!polygon.BoundingBox.ContainsOrIntersectsBoundingSphere(boundingSphere)) 
                        continue;
                    
                    projectile.OnCollision(polygon);
                    _activeProjectileList.RemoveAt(i);
                    //_renderList.Remove(projectile);
                    //projectile.Dispose();
                    
                    break;
                }
            }
        }

        public void RenderProjectiles()
        {
            foreach (var projectile in _renderList)//_activeProjectileList)
            {
                projectile.Render();
            }
        }
    }
}
