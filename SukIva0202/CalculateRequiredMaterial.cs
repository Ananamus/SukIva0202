using System;
using System.Collections.Generic;
using System.Data.Entity;

namespace SukIva0202
{
    internal class calculateRequiredMaterial
    {
        static SukIva0202Entities BD = new SukIva0202Entities();
        public static int CalculateRequiredMaterial(int productTypeId, int materialTypeId, int requiredQuantity, int stockQuantity, double param1, double param2)
        {
            // Проверки
            if (param1 <= 0 || param2 <= 0 || requiredQuantity < 0 || stockQuantity < 0) return -1;
            var productType = BD.TypeProducts.Find(productTypeId);
            var materialType = BD.TypeMaterials.Find(materialTypeId);
            if (productType == null || materialType == null) return -1;

            int toProduce = Math.Max(0, requiredQuantity - stockQuantity);
            if (toProduce == 0) return 0;

            double materialPerUnit = param1 * param2 * productType.Coefficient;
            double baseMaterial = materialPerUnit * toProduce;
            double defectRate = materialType.Percents / 100.0;
            if (defectRate >= 1) return -1; 

            double required = baseMaterial / (1 - defectRate);
            return (int)Math.Ceiling(required);
        }
    }
}
