using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class UserRepository
    {

        public async Task<int> Add(User user)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    int idGenerated = await context.Database.ExecuteSqlAsync($"EXEC AddUser @username={user.Username},@email={user.Email},@password={user.Password},@role={user.Role}");

                    return idGenerated;
                }
                catch (SqlException ex)
                {

                    throw new Exception(ex.Message);
                }
            }
        }

        public async Task<int> AddWithTransaction(User user, AquaControlContext context)
        {

            try
            {

                int idGenerated = await context.Database.ExecuteSqlAsync($"EXEC AddUser @username={user.Username},@email={user.Email},@password={user.Password},@role={user.Role}");

                return idGenerated;

            }
            catch (Exception ex)
            {

                throw ex;
            }
        }

        public async Task UpdateUser(User user)
        {
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    await context.Database.ExecuteSqlAsync($"EXEC UpdateUser @idUser={user.Id},@username={user.Username},@email={user.Email},@password={user.Password},@role={user.Role}");

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task<List<User>> GetAllUsers()
        {

            List<User> users = new List<User>();
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    users = await context.Users.ToListAsync();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }

            return users;
        }

        public async Task<User> GetUserByUsername(string username)
        {

            User user = null;

            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {

                    user = await context.Users.Where(u => u.Username == username).FirstOrDefaultAsync();

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }

            return user;
        }


        public async Task<User> GetUserByEmail(string email)
        {

            User user = null;


            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    user = await context.Users.Where(u => u.Email == email).FirstOrDefaultAsync();

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }

            return user;
        }

        public async Task<User> GetUserById(int idUser)
        {
            User user = null;

            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    user = await context.Users.Where(u => u.Id == idUser).FirstOrDefaultAsync();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }

            }

            return user;
        }

        public async Task<List<User>> GetUsersMatchByText(string text)
        {

            List<User> users = new List<User>();
            User user = null;


            using (AquaControlContext context = new AquaControlContext())
            {

                try
                {
                    users = await context.Users.Where(u => u.Username.Contains(text)).ToListAsync();

                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }


            return users;
        }

    }

}
