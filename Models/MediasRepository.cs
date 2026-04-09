using DAL;
using System.Collections.Generic;
using System.Linq;

namespace Models
{
    public class MediasRepository : Repository<Media>
    {
        public List<string> MediasCategories()
        {
            List<string> Categories = new List<string>();
            foreach (Media media in ToList().OrderBy(m => m.Category))
            {
                if (Categories.IndexOf(media.Category) == -1)
                {
                    Categories.Add(media.Category);
                }
            }
            return Categories;
        }

        public List<User> MediasOwners()
        {
            return ToList()
                .Select(m => m.OwnerId)
                .Distinct()
                .Select(id => DB.Users.Get(id))
                .Where(u => u != null)
                .OrderBy(u => u.Name)
                .ToList();
        }
    }
}