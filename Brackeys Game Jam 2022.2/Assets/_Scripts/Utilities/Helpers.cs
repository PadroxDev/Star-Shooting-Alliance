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

        private static GameObject _player;
        public static GameObject Player
        {
            get
            {
                if (_player == null) _player = GameObject.FindGameObjectWithTag("Player");
                return _player;
            }
        }

        public static float GetFixedMoveSpeed(int speed)
        {
            return speed / 10;
        }
    }
}