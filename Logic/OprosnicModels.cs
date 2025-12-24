using System;

namespace Lab2_AverkievaVar10.Models
{
    // Перечисление для пола
    public enum Gender
    {
        Мужской,
        Женский
    }

    // Перечисление для образования
    public enum Education
    {
        Среднее,
        СреднееСпециальное,
        Высшее,
        Ученая_степень
    }

    // Перечисление для ответа
    public enum Answer
    {
        Да,
        Нет,
        Воздержался
    }

    // Структура для опрашиваемого
    public struct Respondent
    {
        public string Фамилия { get; set; }
        public string Имя { get; set; }
        public string Отчество { get; set; }
        public Gender Пол { get; set; }
        public int Возраст { get; set; }
        public Education Образование { get; set; }

        public Respondent(string фамилия, string имя, string отчество,
                         Gender пол, int возраст, Education образование)
        {
            Фамилия = фамилия;
            Имя = имя;
            Отчество = отчество;
            Пол = пол;
            Возраст = возраст;
            Образование = образование;
        }

        public string ПолноеИмя => $"{Фамилия} {Имя} {Отчество}";

        public override string ToString()
        {
            return $"{ПолноеИмя}, {Пол}, {Возраст} лет, {Образование}";
        }
    }

    // Класс для записи опроса
    public class SurveyRecord
    {
        public Respondent Опрашиваемый { get; set; }
        public string ТекстВопроса { get; set; }
        public Answer Ответ { get; set; }

        public SurveyRecord(Respondent опрашиваемый, string текстВопроса, Answer ответ)
        {
            Опрашиваемый = опрашиваемый;
            ТекстВопроса = текстВопроса;
            Ответ = ответ;
        }

        public override string ToString()
        {
            return $"{Опрашиваемый.ПолноеИмя} | Вопрос: {ТекстВопроса} | Ответ: {Ответ}";
        }
    }
}