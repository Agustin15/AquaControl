using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data;
using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;


namespace DAL
{
    public class UserDeviceTokenRepository
    {

        public async Task Add(UserDeviceToken userDeviceToken)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"AddUserDeviceToken @idUserDevice={userDeviceToken.Id}, @idUser={userDeviceToken.User.Id}, @token={userDeviceToken.Token}");

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }
            }

        }

        public async Task Update(UserDeviceToken userDeviceToken)
        {

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    await context.Database.ExecuteSqlAsync($"UpdateUserDeviceToken @idUserDevice={userDeviceToken.Id},@token={userDeviceToken.Token}");

                }
                catch (SqlException ex)
                {
                    throw new Exception(ex.Message);
                }

            }

        }


        public async Task<List<UserDeviceToken>> GetUserDevicesTokensByIdUser(int idUser)
        {

            UserDeviceToken userDeviceToken = null;
            List<UserDeviceToken> userDevicesTokens = new List<UserDeviceToken>();

            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    userDevicesTokens = await context.UserDevicesTokens.Where(udt => udt.User.Id == idUser).Include(udt => udt.User).ToListAsync();
                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

                return userDevicesTokens;
            }
        }
        public async Task<UserDeviceToken> GetUserDeviceTokenById(string idUserDevice)
        {

            UserDeviceToken userDeviceToken = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {

                    userDeviceToken = await context.UserDevicesTokens.Where(udt => udt.Id == idUserDevice).Include(udt => udt.User).FirstOrDefaultAsync();

                }
                catch (Exception ex)
                {
                    throw new Exception(ex.Message);
                }

            }
            return userDeviceToken;

        }
    }
}

