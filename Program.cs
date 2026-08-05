using System;
using System.Linq;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;

// Класс Студента с привязкой к таблице PostgreSQL
[Table("students")]
public class Student
{
    [Column("id")]
    public int ID { get; set; }

    [Column("name")]
    public string Name { get; set; }

    [Column("average_grade")]
    public double AverageGrade { get; set; }
}

// Контекст подключения к БД
public class ApplicationContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        // ВНИМАНИЕ: Замените "ваш_пароль" на ваш реальный пароль от PostgreSQL!
        string connectionString = "Host=localhost;Port=5432;Database=students_db;Username=postgres;Password=devpass123";
        optionsBuilder.UseNpgsql(connectionString);
    }
}

static class Program
{
    static void Main()
    {
        Console.WriteLine("   СИСТЕМА УЧЕТА СТУДЕНТОВ АГТУ (База данных PostgreSQL)   ");

        // Запускаем бесконечный цикл меню
        while (true)
        {
            Console.WriteLine("\nВыберите действие:");
            Console.WriteLine("1 - Показать список студентов из БД");
            Console.WriteLine("2 - Добавить нового студента в БД");
            Console.WriteLine("3 - Удалить студента по ID");
            Console.WriteLine("4 - Найти студентов с оценкой выше указанной");
            Console.WriteLine("5 - Выход");

            string choice = Console.ReadLine();

            if (choice == "5")
            {
                Console.WriteLine("Программа завершена. До свидания!");
                break;
            }

            // Опция 1: Показать всех студентов
            if (choice == "1")
            {
                using (ApplicationContext db = new ApplicationContext())
                {
                    try
                    {
                        var students = db.Students.ToList();

                        if (students.Count == 0)
                        {
                            Console.WriteLine("В базе данных пока нет студентов.");
                        }
                        else
                        {
                            Console.WriteLine("\nСписок студентов в базе данных:");
                            foreach (var s in students)
                            {
                                Console.WriteLine($"- ID: {s.ID} | {s.Name} | Средний балл: {s.AverageGrade}");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Ошибка работы с БД: {ex.Message}");
                    }
                }
            }

            // Опция 2: Добавить нового студента
            if (choice == "2")
            {
                try
                {
                    Console.Write("Введите имя студента: ");
                    string inputName = Console.ReadLine();

                    Console.Write("Введите среднюю оценку студента: ");
                    double inputAverage = Convert.ToDouble(Console.ReadLine());

                    // Создаем объект студента. Обратите внимание: ID мы НЕ задаем, БД сделает его сама!
                    Student newStudent = new Student
                    {
                        Name = inputName,
                        AverageGrade = inputAverage
                    };

                    using (ApplicationContext db = new ApplicationContext())
                    {
                        // 1. Добавляем объект в набор
                        db.Students.Add(newStudent);

                        // 2. Обязательно вызываем SaveChanges(), чтобы EF Core отправил SQL-запрос INSERT в БД
                        db.SaveChanges();
                    }

                    Console.WriteLine("Студент успешно добавлен в базу данных PostgreSQL!");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка ввода! Оценка должна быть числом.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка сохранения в БД: {ex.Message}");
                }
            }

            // Опция 3: Удалить студента
            if (choice == "3")
            {
                try
                {
                    Console.Write("Введите ID студента для удаления: ");
                    int idToDelete = Convert.ToInt32(Console.ReadLine());

                    using (ApplicationContext db = new ApplicationContext())
                    {
                        // Ищем студента по первичному ключу ID в базе данных
                        Student studentFound = db.Students.Find(idToDelete);

                        if (studentFound != null)
                        {
                            // Удаляем его из набора и сохраняем изменения (отправит SQL-запрос DELETE)
                            db.Students.Remove(studentFound);
                            db.SaveChanges();

                            Console.WriteLine($"Студент {studentFound.Name} (ID: {idToDelete}) успешно удален из БД.");
                        }
                        else
                        {
                            Console.WriteLine("Студент с таким ID не найден в базе данных.");
                        }
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! ID должно быть целым числом.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка работы с БД: {ex.Message}");
                }
            }

            // Опция 4: Найти студентов по оценке (LINQ к базе данных!)
            if (choice == "4")
            {
                try
                {
                    Console.Write("Введите средний балл для поиска: ");
                    double averageLimit = Convert.ToDouble(Console.ReadLine());

                    using (ApplicationContext db = new ApplicationContext())
                    {
                        // Этот LINQ-запрос под капотом превратится в SQL-запрос с оператором WHERE
                        var foundStudents = db.Students.Where(s => s.AverageGrade > averageLimit).ToList();

                        if (foundStudents.Any())
                        {
                            Console.WriteLine($"\nСтуденты с баллом выше {averageLimit}:");
                            foreach (var s in foundStudents)
                            {
                                Console.WriteLine($"- ID: {s.ID} | {s.Name} | Оценка: {s.AverageGrade}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("Студентов с таким баллом не найдено.");
                        }
                    }
                }
                catch (FormatException)
                {
                    Console.WriteLine("Ошибка! Оценка должна быть числом.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка работы с БД: {ex.Message}");
                }
            }
        }
    }
}