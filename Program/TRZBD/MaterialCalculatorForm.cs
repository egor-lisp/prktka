using System;
using System.Drawing;
using System.Windows.Forms;

namespace TRZBD
{
    /// <summary>
    /// Форма для тестирования калькулятора материалов
    /// </summary>
    public partial class MaterialCalculatorForm : Form
    {
        public MaterialCalculatorForm()
        {
            InitializeComponent();
            LoadProductTypes();
            LoadMaterialTypes();
        }

        /// <summary>
        /// Загружает типы продукции в выпадающий список
        /// </summary>
        private void LoadProductTypes()
        {
            cboProductType.Items.Clear();
            for (int i = 1; i <= 5; i++)
            {
                string productName = MaterialCalculator.GetProductTypeName(i);
                if (productName != null)
                {
                    cboProductType.Items.Add($"{i} - {productName}");
                }
            }
            if (cboProductType.Items.Count > 0)
                cboProductType.SelectedIndex = 0;
        }

        /// <summary>
        /// Загружает типы материалов в выпадающий список
        /// </summary>
        private void LoadMaterialTypes()
        {
            cboMaterialType.Items.Clear();
            for (int i = 1; i <= 5; i++)
            {
                string materialName = MaterialCalculator.GetMaterialTypeName(i);
                if (materialName != null)
                {
                    cboMaterialType.Items.Add($"{i} - {materialName}");
                }
            }
            if (cboMaterialType.Items.Count > 0)
                cboMaterialType.SelectedIndex = 0;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Рассчитать"
        /// </summary>
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                // Получение параметров из формы
                int productTypeId = GetSelectedId(cboProductType.Text);
                int materialTypeId = GetSelectedId(cboMaterialType.Text);
                int productQuantity = (int)nudProductQuantity.Value;
                double parameter1 = (double)nudParameter1.Value;
                double parameter2 = (double)nudParameter2.Value;

                // Расчет количества материала
                int requiredMaterial = MaterialCalculator.CalculateMaterialQuantity(
                    productTypeId, materialTypeId, productQuantity, parameter1, parameter2);

                if (requiredMaterial == -1)
                {
                    MessageBox.Show("Ошибка в расчетах. Проверьте правильность введенных данных.", 
                        "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Отображение результата
                lblResult.Text = $"Необходимое количество материала: {requiredMaterial} единиц";
                lblResult.ForeColor = Color.FromArgb(103, 186, 128);
                lblResult.Visible = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при расчете: {ex.Message}", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Извлекает ID из строки формата "ID - Название"
        /// </summary>
        /// <param name="text">Строка с ID и названием</param>
        /// <returns>ID</returns>
        private int GetSelectedId(string text)
        {
            if (string.IsNullOrEmpty(text))
                return -1;

            string[] parts = text.Split('-');
            if (parts.Length > 0 && int.TryParse(parts[0].Trim(), out int id))
            {
                return id;
            }
            return -1;
        }

        /// <summary>
        /// Обработчик нажатия кнопки "Закрыть"
        /// </summary>
        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
