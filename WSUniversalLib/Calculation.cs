using System;
using System.Collections.Generic;
using System.Text;

namespace WSUniversalLib
{
    internal class Calculation
    {
        public int GetQuantityForOrder(int categoryId, int supplierId, int inStock, float price, float discount)
        {
            if (categoryId < 1 || categoryId > 3)
                return -1;

            if (supplierId < 1 || supplierId > 2)
                return -1;

            if (inStock <= 0 || price <= 0 || discount < 0 || discount >= 100)
                return -1;

            double categoryCoef;
            if (categoryId == 1)
                categoryCoef = 1.15;
            else if (categoryId == 2)
                categoryCoef = 1.4;
            else
                categoryCoef = 2.05;

            double supplierLoss;
            if (supplierId == 1)
                supplierLoss = 0.003;
            else
                supplierLoss = 0.0012;

            double baseVolume = inStock * (price * (1.0 - discount / 100.0)) * categoryCoef;
            double totalVolume = baseVolume / (1.0 - supplierLoss);

            return (int)Math.Ceiling(totalVolume);
        }
    }
}
