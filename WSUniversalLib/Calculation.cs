using System;
using System.Collections.Generic;
using System.Text;

namespace WSUniversalLib
{
    public class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int inStock, decimal price, decimal discount)
        {
            if (categoryId < 1 || categoryId > 3)
                return -1;

            if (supplierId < 1 || supplierId > 2)
                return -1;

            if (inStock <= 0 || price <= 0 || discount < 0 || discount >= 100)
                return -1;

            decimal categoryCoef;
            if (categoryId == 1)
                categoryCoef = 1.15m;
            else if (categoryId == 2)
                categoryCoef = 1.4m;
            else
                categoryCoef = 2.05m;

            decimal supplierLoss;
            if (supplierId == 1)
                supplierLoss = 0.003m;
            else
                supplierLoss = 0.0012m;

            decimal baseVolume = inStock * ((decimal)price * (1m - (decimal)discount / 100m)) * categoryCoef;
            decimal totalVolume = baseVolume / (1m - supplierLoss);

            return (int)Math.Ceiling(totalVolume);
        }
    }
}