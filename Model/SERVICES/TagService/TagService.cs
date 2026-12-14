using System;
using System.Collections.Generic;
using System.Linq;
using Es.Udc.DotNet.ModelUtil.Transactions;
using Es.Udc.DotNet.PracticaMAD.Model.TagDao;

namespace Es.Udc.DotNet.PracticaMAD.Model.SERVICES
{
    public class TagService : ITagService
    {
        private readonly ITagDao tagDao;

        public TagService(ITagDao tagDao)
        {
            this.tagDao = tagDao;
        }

        /// <summary>
        /// Obtiene las etiquetas mas utilizadas, paginadas.
        /// </summary>
        [Transactional]
        public Block<Tag> GetMostUsedTags(
            int maxTags, int startIndex, int count)
        {
            if (maxTags <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxTags));

            if (startIndex < 0)
                throw new ArgumentOutOfRangeException(nameof(startIndex));

            if (count <= 0)
                throw new ArgumentOutOfRangeException(nameof(count));

            // No se devuelven etiquetas fuera del limite maxTags.
            if (startIndex >= maxTags)
                return new Block<Tag>(new List<Tag>(), false);

            int remaining = maxTags - startIndex;
            int fetchCount = count < remaining ? count + 1 : remaining;
            List<Tag> tags = tagDao.GetMostUsedTags(startIndex, fetchCount);

            bool existsMoreItems = tags.Count > count;
            if (existsMoreItems)
                tags.RemoveAt(count);

            return new Block<Tag>(tags, existsMoreItems);
        }

        /// <summary>
        /// Obtiene todas las etiquetas con su frecuencia de uso.
        /// </summary>
        [Transactional]
        public List<TagVO> GetAllTags()
        {
            return tagDao.FindAllWithFrequency()
                .Select(t => new TagVO(
                    t.TagId,
                    t.TagName,
                    t.Frequency))
                .ToList();
        }

        /// <summary>
        /// Obtiene las etiquetas asociadas a un producto.
        /// </summary>
        [Transactional]
        public List<TagVO> FindTagsByProductId(long productId)
        {
            return tagDao.FindByProductId(productId)
                .Select(t => new TagVO(t.tagId, t.tagName))
                .ToList();
        }
    }
}
