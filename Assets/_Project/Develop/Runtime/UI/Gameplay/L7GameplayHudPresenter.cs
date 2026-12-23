using Assets._Project.Develop.Runtime.UI.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Assets._Project.Develop.Runtime.UI.Gameplay
{
    public class L7GameplayHudPresenter : IPresenter
    {
        private readonly IReadOnlyList<IPresenter> _children;

        private int _initializedCount;

        public L7GameplayHudPresenter(IReadOnlyList<IPresenter> children)
        {
            _children = children ?? throw new ArgumentNullException(nameof(children));
        }

        public void Initialize()
        {
            if (_initializedCount != 0)
                return;

            try
            {
                foreach (IPresenter child in _children)
                {
                    _initializedCount++;
                    child.Initialize();
                }
            }
            catch
            {
                Dispose();

                throw;
            }
        }

        public void Dispose()
        {
            while (_initializedCount > 0)
            {
                _initializedCount--;

                try
                {
                    _children[_initializedCount].Dispose();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                }
            }
        }
    }
}
