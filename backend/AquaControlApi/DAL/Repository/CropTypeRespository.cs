using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using System.Data;
using Entity;
using Microsoft.EntityFrameworkCore;

namespace DAL
{
    public class CropTypeRepository
    {

        public async Task<List<CropType>> GetAllCropsTypes()
        {
            List<CropType> cropsTypes = new List<CropType>();
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    cropsTypes = await context.CropsTypes.ToListAsync();
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }
            return cropsTypes;

        }

        public async Task<CropType> GetCropTypeByName(string name)
        {
            CropType cropType = null;
            using (AquaControlContext context = new AquaControlContext())
            {
                try
                {
                    cropType = await context.CropsTypes.FirstOrDefaultAsync(c => c.Name == name);
                }
                catch (Exception ex)
                {

                    throw new Exception(ex.Message);
                }
            }
            return cropType;

        }
    }
}
