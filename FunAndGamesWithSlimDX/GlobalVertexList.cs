using SharpDX;
using System.Collections.Generic;

namespace DungeonHack
{
    public class GlobalVertexList
    {
        private readonly List<Vector3> _vectorList;
        private readonly object _lock = new object();
        private readonly object _lock2 = new object();

        public GlobalVertexList()
        {
            _vectorList = new List<Vector3>();
        }

        public int AddVectorToList(Vector3 vector)
        {
            lock (_lock)
            {
                if (_vectorList.Contains(vector))
                {
                    return _vectorList.IndexOf(vector);
                }

                _vectorList.Add(vector);
            }

            return _vectorList.IndexOf(vector);
        }

        public void ReplaceVectorAtIndex(int index, Vector3 newVector)
        {
            lock (_lock2)
            {
                _vectorList[index] = newVector;
            }
        }

        public int GetIndexOfVector(Vector3 vector)
        {
            return _vectorList.IndexOf(vector);
        }

        public Vector3 GetVector(int index)
        {
            return _vectorList[index];
        }

        public static string GenerateVertexKey(float x, float y, float z)
        {
            return $"{x} {y} {z}";
        }
    }
}
