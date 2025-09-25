using System;

namespace TRZBD
{
    /// <summary>
    /// Класс для расчета индивидуальной скидки для партнера
    /// </summary>
    public static class DiscountCalculator
    {
        /// <summary>
        /// Рассчитывает процент скидки на основе общего объема продаж партнера
        /// </summary>
        /// <param name="totalSales">Общий объем продаж партнера</param>
        /// <returns>Процент скидки</returns>
        public static decimal CalculateDiscountPercent(decimal totalSales)
        {
            if (totalSales >= 300000)
                return 15; // 15% скидка для объемов свыше 300,000
            else if (totalSales >= 50000)
                return 10; // 10% скидка для объемов от 50,000 до 300,000
            else if (totalSales >= 10000)
                return 5;  // 5% скидка для объемов от 10,000 до 50,000
            else
                return 0;  // 0% скидка для объемов менее 10,000
        }

        /// <summary>
        /// Рассчитывает сумму скидки в денежном выражении
        /// </summary>
        /// <param name="totalSales">Общий объем продаж</param>
        /// <returns>Сумма скидки</returns>
        public static decimal CalculateDiscountAmount(decimal totalSales)
        {
            decimal discountPercent = CalculateDiscountPercent(totalSales);
            return totalSales * discountPercent / 100;
        }

        /// <summary>
        /// Получает описание уровня скидки
        /// </summary>
        /// <param name="totalSales">Общий объем продаж</param>
        /// <returns>Описание уровня скидки</returns>
        public static string GetDiscountLevelDescription(decimal totalSales)
        {
            decimal discountPercent = CalculateDiscountPercent(totalSales);
            
            switch (discountPercent)
            {
                case 15:
                    return "VIP партнер (скидка 15%)";
                case 10:
                    return "Золотой партнер (скидка 10%)";
                case 5:
                    return "Серебряный партнер (скидка 5%)";
                default:
                    return "Стандартный партнер (скидка 0%)";
            }
        }

        /// <summary>
        /// Получает информацию о следующих уровнях скидки
        /// </summary>
        /// <param name="currentSales">Текущий объем продаж</param>
        /// <returns>Информация о следующих уровнях</returns>
        public static string GetNextLevelInfo(decimal currentSales)
        {
            if (currentSales < 10000)
            {
                decimal remaining = 10000 - currentSales;
                return $"До получения 5% скидки осталось продаж на сумму: {remaining:C2}";
            }
            else if (currentSales < 50000)
            {
                decimal remaining = 50000 - currentSales;
                return $"До получения 10% скидки осталось продаж на сумму: {remaining:C2}";
            }
            else if (currentSales < 300000)
            {
                decimal remaining = 300000 - currentSales;
                return $"До получения 15% скидки осталось продаж на сумму: {remaining:C2}";
            }
            else
            {
                return "Достигнут максимальный уровень скидки (15%)";
            }
        }

        /// <summary>
        /// Рассчитывает рекомендуемый объем закупок для достижения следующего уровня скидки
        /// </summary>
        /// <param name="currentSales">Текущий объем продаж</param>
        /// <param name="targetDiscount">Целевой процент скидки</param>
        /// <returns>Рекомендуемый объем дополнительных продаж</returns>
        public static decimal CalculateRecommendedSales(decimal currentSales, decimal targetDiscount)
        {
            decimal targetSales = GetTargetSalesForDiscount(targetDiscount);
            if (targetSales > currentSales)
            {
                return targetSales - currentSales;
            }
            return 0;
        }

        /// <summary>
        /// Получает минимальный объем продаж для указанного процента скидки
        /// </summary>
        /// <param name="discountPercent">Процент скидки</param>
        /// <returns>Минимальный объем продаж</returns>
        private static decimal GetTargetSalesForDiscount(decimal discountPercent)
        {
            switch (discountPercent)
            {
                case 5:
                    return 10000;
                case 10:
                    return 50000;
                case 15:
                    return 300000;
                default:
                    return 0;
            }
        }
    }
}
