using System;
using System.Collections.Generic;

namespace Assets._Project.Develop.Runtime.Utilities.DataManagment.KeysStorage
{
    public class MapDataKeysStorage : IDataKeysStorage
    {
        private const string PlayerDataKey = "PlayerData";

        private readonly Dictionary<Type, string> _keys = new Dictionary<Type, string>()
        {
            {typeof(PlayerData), PlayerDataKey },
        };

        public string GetKeyFor<TData>() where TData : ISaveData
            => _keys[typeof(TData)];
    }
}
