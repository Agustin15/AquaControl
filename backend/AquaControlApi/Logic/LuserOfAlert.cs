using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LuserOfAlert
    {
        public async Task UpdateAlertUserState(Alert alert,AlertUser userOfAlert) {

            await new UserAlertRepository().UpdateAlertUserState(alert,userOfAlert);

        }
    }
}
