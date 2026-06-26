using Hotel.Data;
using Hotel.Models;
using Microsoft.EntityFrameworkCore;
using System.Numerics;

namespace Hotel.Repo
{
    public class StaffRepo : Generic<Staff>
    {
        public StaffRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public override async Task<Staff?> GEtById(int id)
        {
            return await _Connection.Staffs.Include(x => x.Department).FirstOrDefaultAsync(x => x.Id == id);
        }
    }
}
