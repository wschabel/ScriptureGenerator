using System;
using System.Collections.Generic;
using System.Text;
using ScriptureGenerator.Models;
using ScriptureGenerator.Repositories;

namespace ScriptureGenerator.Services
{
    internal class ScriptureService
    {
        private readonly ScriptureRepository _repository;

        internal ScriptureService(ScriptureRepository repository)
        {
            _repository = repository;
        }

        internal Scripture? GetRandomScripture(string type)
        {
            IReadOnlyList<Scripture> scriptures = _repository.GetByType(type);

            if (scriptures.Count == 0)
            {
                return null;
            }

            int index = Random.Shared.Next(scriptures.Count);

            return scriptures[index];
        }
    }
}
