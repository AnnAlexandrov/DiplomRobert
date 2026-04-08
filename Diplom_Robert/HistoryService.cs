using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Diplom_Robert
{
    public static class HistoryService
    {
        public static int CurrentUserId { get; set; }
        public static string CurrentUserName { get; set; }
        public static int CurrentUserJobId { get; set; } // <- добавить

        // ID должностей из вашей БД
        public const int JOB_DIRECTOR = 1;        // Директор
        public const int JOB_MANAGER = 2;         // Менеджер
        public const int JOB_TECH_SPECIALIST = 4; // Тех.Специалист
        public const int JOB_SYSADMIN = 5;        // Системный аналитик
        public const int JOB_ACCOUNTANT = 6;      // Бухгалтер

        // Права доступа
        public static bool CanAdd =>
            CurrentUserJobId == JOB_DIRECTOR ||
            CurrentUserJobId == JOB_SYSADMIN ||
            CurrentUserJobId == JOB_MANAGER;

        public static bool CanEdit =>
            CurrentUserJobId == JOB_DIRECTOR ||
            CurrentUserJobId == JOB_SYSADMIN ||
            CurrentUserJobId == JOB_TECH_SPECIALIST;

        public static bool CanDelete =>
            CurrentUserJobId == JOB_DIRECTOR ||
            CurrentUserJobId == JOB_SYSADMIN;

        // Логирование
        public static void Log(diplom_m2Entities context, int deviceId,
            string actionType, string oldValues = null, string newValues = null)
        {
            var record = new device_history
            {
                id_devise = deviceId,
                id_user = CurrentUserId,
                action_type = actionType,
                action_date = DateTime.Now,
                old_values = oldValues,
                new_values = newValues
            };
            context.device_history.Add(record);
            context.SaveChanges();
        }

        public static string FormatDeviceValues(devise d, diplom_m2Entities context)
        {
            var type = d.id_type_devise != null
                ? context.type_devise.Find(d.id_type_devise)?.name_type : null;
            var status = d.id_statys != null
                ? context.statys.Find(d.id_statys)?.name_statys : null;
            var location = d.id_location != null
                ? context.location_devise.Find(d.id_location)?.name_location : null;
            var user = d.id_responsible != null
                ? context.users.Find(d.id_responsible)?.username : null;

            return $"Инв.номер: {d.invent_number} | " +
                   $"Тип: {type ?? "—"} | " +
                   $"Серийный номер: {d.serial_number ?? "—"} | " +
                   $"Статус: {status ?? "—"} | " +
                   $"Местонахождение: {location ?? "—"} | " +
                   $"Ответственный: {user ?? "—"}";
        }
    }

}
