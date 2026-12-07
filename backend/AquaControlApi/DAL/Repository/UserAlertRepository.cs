using Entity;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class UserAlertRepository
    {
        internal async Task Add(Alert alert, AlertUser userOfAlert, AquaControlContext context)
        {

            try
            {
                await context.Database.ExecuteSqlAsync($"EXEC AddUserOfAlert @idAlert={alert.Id},@idUser={userOfAlert.User.Id},@seen={userOfAlert.Seen}");

            }
            catch (SqlException ex)
            {

                throw ex;
            }
        }

        public async Task UpdateAlertUserState(Alert alert, AlertUser userOfAlert)
        {


            try
            {

                using (AquaControlContext context = new AquaControlContext())
                {
                    await context.Database.ExecuteSqlAsync($"EXEC UpdateAlertUserState @idAlert={alert.Id}, @idUser={userOfAlert.User.Id}, @seen={(userOfAlert.Seen == true ? 1 : 0)}");
                }

            }
            catch (SqlException ex)
            {
                throw new Exception(ex.Message);

            }

        }

    }
}
