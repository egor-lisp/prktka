using System;

namespace TRZBD
{
    /// <summary>
    /// Класс для расчета количества материала, необходимого для производства продукции
    /// </summary>
    public static class MaterialCalculator
    {
        /// <summary>
        /// Рассчитывает количество материала, необходимого для производства указанного количества продукции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <param name="productQuantity">Количество получаемой продукции</param>
        /// <param name="productParameter1">Первый параметр продукции</param>
        /// <param name="productParameter2">Второй параметр продукции</param>
        /// <returns>Количество необходимого материала с учетом брака или -1 при ошибке</returns>
        public static int CalculateMaterialQuantity(int productTypeId, int materialTypeId, int productQuantity, 
            double productParameter1, double productParameter2)
        {
            try
            {
                // Проверка входных параметров
                if (productTypeId <= 0 || materialTypeId <= 0 || productQuantity <= 0 || 
                    productParameter1 <= 0 || productParameter2 <= 0)
                {
                    return -1;
                }

                // Получение коэффициента типа продукции
                double productCoefficient = GetProductTypeCoefficient(productTypeId);
                if (productCoefficient == -1)
                {
                    return -1; // Тип продукции не найден
                }

                // Получение процента брака материала
                double materialWastePercent = GetMaterialWastePercent(materialTypeId);
                if (materialWastePercent == -1)
                {
                    return -1; // Тип материала не найден
                }

                // Расчет количества материала на одну единицу продукции
                double materialPerUnit = productParameter1 * productParameter2 * productCoefficient;

                // Расчет общего количества материала без учета брака
                double totalMaterialWithoutWaste = materialPerUnit * productQuantity;

                // Учет брака материала
                double totalMaterialWithWaste = totalMaterialWithoutWaste * (1 + materialWastePercent / 100);

                // Округление до целого числа в большую сторону
                int requiredMaterial = (int)Math.Ceiling(totalMaterialWithWaste);

                return requiredMaterial;
            }
            catch (Exception)
            {
                return -1; // Ошибка в расчетах
            }
        }

        /// <summary>
        /// Получает коэффициент типа продукции
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <returns>Коэффициент или -1 при ошибке</returns>
        private static double GetProductTypeCoefficient(int productTypeId)
        {
            // В реальном приложении эти данные должны браться из базы данных
            // Для демонстрации используем фиксированные значения
            switch (productTypeId)
            {
                case 1: return 1.2; // Ламинат
                case 2: return 1.5; // Паркет
                case 3: return 1.0; // Линолеум
                case 4: return 1.8; // Керамическая плитка
                case 5: return 1.3; // Ковролин
                default: return -1; // Неизвестный тип продукции
            }
        }

        /// <summary>
        /// Получает процент брака материала в зависимости от его типа
        /// </summary>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <returns>Процент брака или -1 при ошибке</returns>
        private static double GetMaterialWastePercent(int materialTypeId)
        {
            // В реальном приложении эти данные должны браться из базы данных
            // Для демонстрации используем фиксированные значения
            switch (materialTypeId)
            {
                case 1: return 5.0;  // Древесина - 5% брака
                case 2: return 3.0;  // Пластик - 3% брака
                case 3: return 8.0;  // Керамика - 8% брака
                case 4: return 2.0;  // Металл - 2% брака
                case 5: return 4.0;  // Текстиль - 4% брака
                default: return -1; // Неизвестный тип материала
            }
        }

        /// <summary>
        /// Получает информацию о типе продукции по идентификатору
        /// </summary>
        /// <param name="productTypeId">Идентификатор типа продукции</param>
        /// <returns>Название типа продукции или null при ошибке</returns>
        public static string GetProductTypeName(int productTypeId)
        {
            switch (productTypeId)
            {
                case 1: return "Ламинат";
                case 2: return "Паркет";
                case 3: return "Линолеум";
                case 4: return "Керамическая плитка";
                case 5: return "Ковролин";
                default: return null;
            }
        }

        /// <summary>
        /// Получает информацию о типе материала по идентификатору
        /// </summary>
        /// <param name="materialTypeId">Идентификатор типа материала</param>
        /// <returns>Название типа материала или null при ошибке</returns>
        public static string GetMaterialTypeName(int materialTypeId)
        {
            switch (materialTypeId)
            {
                case 1: return "Древесина";
                case 2: return "Пластик";
                case 3: return "Керамика";
                case 4: return "Металл";
                case 5: return "Текстиль";
                default: return null;
            }
        }
    }
}
