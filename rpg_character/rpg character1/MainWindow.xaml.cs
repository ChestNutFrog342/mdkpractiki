using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace CharacterCreator
{
    public partial class MainWindow : Window
    {
        private const int MaxPoints = 10;
        private int _currentPoints = 10;

        public MainWindow()
        {
            InitializeComponent();
            ApplyClassDiscounts();
            UpdatePointsUI();
        }

        // --- ЛОГИКА СМЕНЫ КЛАССА ---
        private void Class_Changed(object sender, RoutedEventArgs e)
        {
            if (!IsLoaded) return; // Ждем полной загрузки окна

            ResetSkillsOnly();     // Сбрасываем выбранные навыки
            ApplyClassDiscounts(); // Пересчитываем цены под новый класс
        }

        private void ApplyClassDiscounts()
        {
            // 1. Ставим БАЗОВЫЕ цены
            SetSkillCost(SmithingCheck, "Кузнечное дело", 3);
            SetSkillCost(AlchemyCheck, "Алхимия", 2);
            SetSkillCost(PotionCheck, "Зельеварение", 2);
            SetSkillCost(LockpickCheck, "Взлом замков", 4);
            SetSkillCost(StealthCheck, "Скрытность", 3);

            // 2. Применяем СКИДКИ в зависимости от выбранного класса
            if (WarriorRadio.IsChecked == true)
            {
                SetSkillCost(SmithingCheck, "Кузнечное дело", 1);
            }
            else if (MageRadio.IsChecked == true)
            {
                SetSkillCost(AlchemyCheck, "Алхимия", 1);
                SetSkillCost(PotionCheck, "Зельеварение", 1);
            }
            else if (RogueRadio.IsChecked == true)
            {
                SetSkillCost(StealthCheck, "Скрытность", 1);
                SetSkillCost(LockpickCheck, "Взлом замков", 2); // Скидка вору с 4 до 2
            }
            else if (ArcherRadio.IsChecked == true)
            {
                SetSkillCost(StealthCheck, "Скрытность", 1);
                SetSkillCost(PotionCheck, "Зельеварение", 1); // Лучнику зелья для ядов
            }
        }

        private void SetSkillCost(CheckBox checkbox, string name, int newCost)
        {
            if (checkbox == null) return;

            checkbox.Tag = newCost.ToString();
            checkbox.Content = $"{name} ({newCost})";

            // Подсвечиваем скидочные навыки зеленым цветом
            checkbox.Foreground = newCost < 3 && newCost == 1 || (name == "Взлом замков" && newCost == 2)
                ? new SolidColorBrush(Color.FromRgb(100, 255, 100))
                : new SolidColorBrush(Color.FromRgb(204, 204, 204));
        }

        // БЕЗОПАСНЫЙ СБРОС НАВЫКОВ
        private void ResetSkillsOnly()
        {
            // Временно отключаем обработчики, чтобы не срабатывал Unchecked и не прибавлял очки бесконечно
            SmithingCheck.Checked -= Skill_Checked; SmithingCheck.Unchecked -= Skill_Unchecked;
            AlchemyCheck.Checked -= Skill_Checked; AlchemyCheck.Unchecked -= Skill_Unchecked;
            PotionCheck.Checked -= Skill_Checked; PotionCheck.Unchecked -= Skill_Unchecked;
            LockpickCheck.Checked -= Skill_Checked; LockpickCheck.Unchecked -= Skill_Unchecked;
            StealthCheck.Checked -= Skill_Checked; StealthCheck.Unchecked -= Skill_Unchecked;

            // Снимаем галочки
            SmithingCheck.IsChecked = false;
            AlchemyCheck.IsChecked = false;
            PotionCheck.IsChecked = false;
            LockpickCheck.IsChecked = false;
            StealthCheck.IsChecked = false;

            // Сбрасываем очки и обновляем UI
            _currentPoints = MaxPoints;
            UpdatePointsUI();

            // Возвращаем обработчики на место
            SmithingCheck.Checked += Skill_Checked; SmithingCheck.Unchecked += Skill_Unchecked;
            AlchemyCheck.Checked += Skill_Checked; AlchemyCheck.Unchecked += Skill_Unchecked;
            PotionCheck.Checked += Skill_Checked; PotionCheck.Unchecked += Skill_Unchecked;
            LockpickCheck.Checked += Skill_Checked; LockpickCheck.Unchecked += Skill_Unchecked;
            StealthCheck.Checked += Skill_Checked; StealthCheck.Unchecked += Skill_Unchecked;
        }

        // --- ЛОГИКА ОЧКОВ ---
        private void Skill_Checked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && int.TryParse(checkBox.Tag?.ToString(), out int cost))
            {
                if (_currentPoints >= cost)
                {
                    _currentPoints -= cost;
                }
                else
                {
                    MessageBox.Show($"Недостаточно очков для навыка \"{checkBox.Content}\"!",
                                    "Лимит превышен", MessageBoxButton.OK, MessageBoxImage.Warning);

                    // Безопасный откат галочки без срабатывания Unchecked
                    checkBox.Unchecked -= Skill_Unchecked;
                    checkBox.IsChecked = false;
                    checkBox.Unchecked += Skill_Unchecked;
                }
                UpdatePointsUI();
            }
        }

        private void Skill_Unchecked(object sender, RoutedEventArgs e)
        {
            if (sender is CheckBox checkBox && int.TryParse(checkBox.Tag?.ToString(), out int cost))
            {
                _currentPoints += cost;
                UpdatePointsUI();
            }
        }

        private void UpdatePointsUI()
        {
            if (PointsDisplay != null)
            {
                PointsDisplay.Text = $"Очки: {_currentPoints}/{MaxPoints}";
                PointsDisplay.Foreground = _currentPoints == 0
                    ? Brushes.Gray
                    : new SolidColorBrush(Color.FromRgb(255, 215, 0));
            }
        }

        // --- КНОПКИ УПРАВЛЕНИЯ ---
        private void CreateButton_Click(object sender, RoutedEventArgs e)
        {
            string name = NameTextBox.Text.Trim();
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("Пожалуйста, введите имя героя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string characterClass = GetSelectedClass();
            List<string> skills = GetSelectedSkills();

            string result = $"ИМЯ:\n{name.ToUpper()}\n\nКЛАСС:\n{characterClass}\n\nНАВЫКИ:\n";

            if (skills.Count > 0)
                foreach (string skill in skills) result += $"✅ {skill}\n";
            else
                result += "— Нет навыков —\n";

            result += $"\n(Осталось очков: {_currentPoints})\n\nСТАТУС:\nГотов к приключениям!";

            ResultTextBlock.Text = result;
            ResultTextBlock.Foreground = Brushes.White;
        }

        private void ResetButton_Click(object sender, RoutedEventArgs e)
        {
            NameTextBox.Text = string.Empty;
            WarriorRadio.IsChecked = true; // Вызовет Class_Changed и всё сбросит

            ResultTextBlock.Text = "Персонаж еще не создан...";
            ResultTextBlock.Foreground = new SolidColorBrush(Color.FromRgb(204, 204, 204));
        }

        private void RandomButton_Click(object sender, RoutedEventArgs e)
        {
            Random random = new Random();
            string[] names = { "ярослав", "владимир", "рыжик", "рома", "марк", "влад", "вазген", "алик", "артур", "аня" };
            NameTextBox.Text = names[random.Next(names.Length)];

            // Рандомим класс (вызовет Class_Changed и сброс навыков автоматически)
            RadioButton[] classRadios = { WarriorRadio, MageRadio, ArcherRadio, RogueRadio };
            classRadios[random.Next(classRadios.Length)].IsChecked = true;

            // Обновляем UI-поток, чтобы Tag у CheckBox успели обновиться
            System.Windows.Threading.Dispatcher.CurrentDispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.Render);

            // Рандомим навыки на остаток очков
            CheckBox[] skillChecks = { SmithingCheck, AlchemyCheck, PotionCheck, LockpickCheck, StealthCheck };
            var shuffledSkills = skillChecks.OrderBy(x => random.Next()).ToArray();

            foreach (var check in shuffledSkills)
            {
                int cost = int.Parse(check.Tag.ToString());
                if (random.Next(0, 2) == 1 && _currentPoints >= cost)
                {
                    check.IsChecked = true;
                }
            }

            CreateButton_Click(sender, e);
        }

        // --- ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ ---
        private string GetSelectedClass()
        {
            if (WarriorRadio.IsChecked == true) return "Воин ⚔️";
            if (MageRadio.IsChecked == true) return "Маг 🔮";
            if (ArcherRadio.IsChecked == true) return "Лучник 🏹";
            if (RogueRadio.IsChecked == true) return "Вор 🗡";
            return "Не выбран";
        }

        private List<string> GetSelectedSkills()
        {
            List<string> skills = new List<string>();
            if (SmithingCheck.IsChecked == true) skills.Add(SmithingCheck.Content.ToString());
            if (AlchemyCheck.IsChecked == true) skills.Add(AlchemyCheck.Content.ToString());
            if (PotionCheck.IsChecked == true) skills.Add(PotionCheck.Content.ToString());
            if (LockpickCheck.IsChecked == true) skills.Add(LockpickCheck.Content.ToString());
            if (StealthCheck.IsChecked == true) skills.Add(StealthCheck.Content.ToString());
            return skills;
        }
    }
}