using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace denn1_УП
{
    public partial class Form1 : Form
    {
        private List<string[]> questions = new List<string[]>();
        private int currentQuestionIndex = 0;
        private int correctAnswers = 0;
        private int totalQuestions = 0;
        private Random random = new Random(); // Создаем экземпляр Random для генерации случайных чисел

        public Form1()
        {
            InitializeComponent();
        }

        // Метод для загрузки вопросов из файла
        private string FindFile(string fileName, string directory)
        {
            try
            {
                // Ищем файл в текущем каталоге
                string[] files = Directory.GetFiles(directory, fileName);
                if (files.Length > 0)
                {
                    return files[0]; // Возвращаем первый найденный файл
                }

                // Ищем в подкаталогах
                string[] directories = Directory.GetDirectories(directory);
                foreach (string dir in directories)
                {
                    string foundFile = FindFile(fileName, dir);
                    if (foundFile != null)
                    {
                        return foundFile; // Если файл найден в подкаталоге, возвращаем его
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при поиске файла: {ex.Message}");
            }

            return null; // Если файл не найден
        }

        private void LoadQuestions(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageBox.Show($"Файл {filePath} не найден!");
                    return;
                }

                questions.Clear(); // Очищаем список вопросов

                // Чтение файла с использованием различных кодировок
                string[] lines = ReadAllLinesWithDifferentEncodings(filePath);

                foreach (var line in lines)
                {
                    var parts = line.Split(';');
                    if (parts.Length == 5)
                    {
                        questions.Add(parts);
                    }
                    else
                    {
                        MessageBox.Show($"Ошибка: строка не соответствует формату: {line}");
                    }
                }

                totalQuestions = questions.Count;
                MessageBox.Show($"Загружено вопросов: {totalQuestions}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке вопросов: {ex.Message}");
            }
        }

        // Метод для чтения строк с поддержкой различных кодировок
        private string[] ReadAllLinesWithDifferentEncodings(string filePath)
        {
            List<string> lines = new List<string>();

            // Попробуем прочитать файл с разными кодировками
            Encoding[] encodings = { Encoding.UTF8, Encoding.GetEncoding(1251), Encoding.Default }; // Добавьте другие кодировки по мере необходимости

            foreach (var encoding in encodings)
            {
                try
                {
                    using (var reader = new StreamReader(filePath, encoding))
                    {
                        while (!reader.EndOfStream)
                        {
                            lines.Add(reader.ReadLine());
                        }
                    }
                    // Если чтение прошло успешно, выходим из цикла
                    break;
                }
                catch (Exception)
                {
                    // Игнорируем исключения, если чтение не удалось, пробуем следующую кодировку
                }
            }

            return lines.ToArray();
        }

        // Метод для отображения текущего вопроса
        private void ShowQuestion()
        {
            if (currentQuestionIndex < questions.Count)
            {
                var question = questions[currentQuestionIndex];
                lblQuestion.Text = question[0]; // Вопрос

                // Генерация случайного порядка ответов
                var options = new List<string> { question[1], question[2], question[3] };
                options = options.OrderBy(x => random.Next()).ToList(); // Перемешиваем варианты ответов

                rbOption1.Text = options[0];
                rbOption2.Text = options[1];
                rbOption3.Text = options[2];

                // Сброс выбора
                rbOption1.Checked = false;
                rbOption2.Checked = false;
                rbOption3.Checked = false;
            }
            else
            {
                EndTest();
            }
        }

        // Обработка кнопки "Ответить"
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentQuestionIndex < questions.Count)
            {
                // Проверяем выбранный ответ
                string selectedAnswer = "";
                if (rbOption1.Checked) selectedAnswer = rbOption1.Text;
                else if (rbOption2.Checked) selectedAnswer = rbOption2.Text;
                else if (rbOption3.Checked) selectedAnswer = rbOption3.Text;

                // Проверяем правильность ответа
                if (selectedAnswer == questions[currentQuestionIndex][1])
                {
                    correctAnswers++;
                }

                // Переход к следующему вопросу
                currentQuestionIndex++;
                ShowQuestion();
            }
        }

        // Завершение теста
        private void EndTest()
        {
            double percentage = (double)correctAnswers / totalQuestions * 100;
            MessageBox.Show($"Тест завершён!\n" +
                            $"Всего вопросов: {totalQuestions}\n" +
                            $"Правильных ответов: {correctAnswers}\n" +
                            $"Процент правильных ответов: {percentage:F2}%");

            Application.Exit();
        }

        // Обработка кнопки "Прекратить тестирование"
        private void btnStop_Click(object sender, EventArgs e)
        {
            EndTest();
        }

        // Загрузка формы: загружаем вопросы из фиксированного файла
        private void Form1_Load(object sender, EventArgs e)
        {
            // Начинаем поиск файла с текущей директории
            string fileName = "TextFile1.txt";
            string startDirectory = Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName; // Переход вверх на один уровень

            string filePath = FindFile(fileName, startDirectory); // Ищем файл

            if (filePath != null)
            {
                LoadQuestions(filePath); // Загружаем вопросы из найденного файла

                if (questions.Count > 0)
                {
                    ShowQuestion(); // Показываем первый вопрос, если вопросы загружены
                }
                else
                {
                    MessageBox.Show("Вопросы не загружены. Пожалуйста, проверьте файл.");
                    Application.Exit();
                }
            }
            else
            {
                MessageBox.Show($"Файл {fileName} не найден в иерархии папок.");
                Application.Exit();
            }
        }
    }
}
