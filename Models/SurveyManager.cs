using System;
using System.Collections.Generic;
using System.Linq;
using Lab2_AverkievaVar10.Models;

namespace Lab2_AverkievaVar10.Logic
{
    public class SurveyManager
    {
        // Стек для хранения опрошенных
        private Stack<SurveyRecord> surveyStack;

        public SurveyManager()
        {
            surveyStack = new Stack<SurveyRecord>();
        }

        // Добавить нового опрошенного
        public void AddRecord(SurveyRecord record)
        {
            surveyStack.Push(record);
        }

        // Получить весь список опрошенных
        public List<SurveyRecord> GetAllRecords()
        {
            return surveyStack.ToList();
        }

        // Получить количество записей
        public int Count => surveyStack.Count;

        // Удалить последнего добавленного (извлечь из стека)
        public SurveyRecord PopRecord()
        {
            if (surveyStack.Count > 0)
                return surveyStack.Pop();
            return default;
        }

        // Посмотреть последнего без удаления
        public SurveyRecord PeekRecord()
        {
            if (surveyStack.Count > 0)
                return surveyStack.Peek();
            return default;
        }

        // Получить всех опрошенных с высшим образованием
        public List<SurveyRecord> GetRecordsWithHigherEducation()
        {
            return surveyStack
                .Where(r => r.Опрашиваемый.Образование == Education.Высшее ||
                           r.Опрашиваемый.Образование == Education.Ученая_степень)
                .ToList();
        }

        // Получить всех, кто ответил "Воздержался"
        public List<SurveyRecord> GetAbstainedRecords()
        {
            return surveyStack
                .Where(r => r.Ответ == Answer.Воздержался)
                .ToList();
        }

        // Очистить все записи
        public void Clear()
        {
            surveyStack.Clear();
        }

        // Заполнить тестовыми данными
        public void FillTestData()
        {
            var respondents = new[]
            {
                new Respondent("Иванов", "Иван", "Иванович", Gender.Мужской, 25, Education.Высшее),
                new Respondent("Петрова", "Мария", "Сергеевна", Gender.Женский, 30, Education.Среднее),
                new Respondent("Сидоров", "Петр", "Александрович", Gender.Мужской, 45, Education.Высшее),
                new Respondent("Козлова", "Анна", "Дмитриевна", Gender.Женский, 28, Education.СреднееСпециальное),
                new Respondent("Смирнов", "Алексей", "Викторович", Gender.Мужской, 35, Education.Ученая_степень)
            };

            string[] questions =
            {
                "Устраивает ли вас качество обслуживания?",
                "Будете ли вы рекомендовать наши услуги?",
                "Довольны ли вы ассортиментом?",
                "Планируете ли повторное обращение?",
                "Удобен ли график работы?"
            };

            Answer[] answers = { Answer.Да, Answer.Нет, Answer.Воздержался, Answer.Да, Answer.Воздержался };

            for (int i = 0; i < respondents.Length; i++)
            {
                AddRecord(new SurveyRecord(respondents[i], questions[i], answers[i]));
            }
        }
    }
}