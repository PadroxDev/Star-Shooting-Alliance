using System.Collections.Generic;
using UnityEngine;

namespace Padrox
{
    public static class Helpers
    {
        private static Camera _camera;
        public static Camera Camera
        {
            get
            {
                if (_camera == null) _camera = Camera.main;
                return _camera;
            }
        }

        public static float GetFixedStat(int stat)
        {
            return stat / 10;
        }
    }
}