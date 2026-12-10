using DAL;
using Entity;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Logic
{
    public class LcropType
    {
        public async Task<List<CropType>> GetAllCropsTypes()
        {
            return await new CropTypeRepository().GetAllCropsTypes();
        }

        public async Task<CropType> GetCropTypeByName(string name)
        {
            return await new CropTypeRepository().GetCropTypeByName(name);
        }
    }
}
