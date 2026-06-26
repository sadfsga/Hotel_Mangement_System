using Hotel.Data;
using Hotel.Models;
using Microsoft.EntityFrameworkCore;

namespace Hotel.Repo
{
    public class GuestRepo : Generic<Guest>
    {
        public GuestRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        //Get 
        public override async Task<IEnumerable<Guest>> GetAll()
        {
            return await _Connection.Guests.Include(x => x.Staffs).Include(x => x.Room).ToListAsync();
        }

        //post

        public override async Task Add(Guest entity)
        {
            if (entity.Room != null)
            {
                //add room
                await _Connection.Rooms.AddAsync(entity.Room);
            }

            await _Connection.Guests.AddAsync(entity);
            await _Connection.SaveChangesAsync();
        }


        //Get By id In update Guest
        public virtual async Task<Guest?> GEtById(int id)
        {
            return await _Connection.Guests.Include(x => x.Staffs).Include(x => x.Room).FirstOrDefaultAsync(x => x.Id == id);
        }

    }
}
