using System.ComponentModel.DataAnnotations;

namespace aspnetWebApp.Models;

// Общая модель формы создания и редактирования: не принимает UserId от клиента.
public class ResumeInput
{
    public static readonly string[] EmploymentTypes = { "Стажировка", "Полная занятость", "Частичная занятость", "Удалённая работа", "Гибридный формат" };

    [Required(ErrorMessage = "Укажите имя и фамилию"), StringLength(100)]
    public string Name { get; set; } = "";
    [Required(ErrorMessage = "Укажите телефон"), Phone(ErrorMessage = "Некорректный телефон"), StringLength(40)]
    public string Phone { get; set; } = "";
    [Required(ErrorMessage = "Укажите email"), EmailAddress(ErrorMessage = "Некорректный email"), StringLength(150)]
    public string Email { get; set; } = "";
    [Required(ErrorMessage = "Выберите специальность"), StringLength(100)]
    public string Speciality { get; set; } = "";
    [Required(ErrorMessage = "Выберите курс"), StringLength(40)]
    public string Course { get; set; } = "";
    [Required(ErrorMessage = "Укажите дату рождения"), StringLength(30)]
    public string BirthDate { get; set; } = "";
    [StringLength(100, ErrorMessage = "Максимум 100 символов")]
    public string? DesiredPosition { get; set; }
    [StringLength(80, ErrorMessage = "Максимум 80 символов")]
    public string? City { get; set; }
    [StringLength(40)]
    public string? EmploymentType { get; set; }
    [StringLength(1000, ErrorMessage = "Максимум 1000 символов")]
    public string? Experience { get; set; }
    public string[] Technologies { get; set; } = Array.Empty<string>();

    public static ResumeInput FromStudent(Student s) => new()
    {
        Name = s.Name, Phone = s.Phone, Email = s.Email, Speciality = s.Speciality,
        Course = s.Course, BirthDate = s.BirthDate, DesiredPosition = s.DesiredPosition,
        City = s.City, EmploymentType = s.EmploymentType, Experience = s.Experience,
        Technologies = s.Technologies.ToArray()
    };

    public void ApplyTo(Student s)
    {
        s.Name = Name.Trim(); s.Phone = Phone.Trim(); s.Email = Email.Trim();
        s.Speciality = Speciality; s.Course = Course; s.BirthDate = BirthDate;
        s.DesiredPosition = DesiredPosition?.Trim(); s.City = City?.Trim();
        s.EmploymentType = EmploymentType; s.Experience = Experience?.Trim();
        s.Technologies = Technologies.Where(t => !string.IsNullOrWhiteSpace(t))
            .Select(t => t.Trim()).Distinct().ToArray();
    }
}
