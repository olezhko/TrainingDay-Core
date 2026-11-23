namespace TrainingDay.Common.Models;

public enum ExerciseTags
{
    [Description("Без Инвентаря", "No inventory", "No inventory")] CanDoAtHome = 0,
    [Description("На Время", "By Time", "By Time")] ExerciseByTime = 1,

    [Description("Подходы/Вес", "Repetitions And Weight", "Repetitions And Weight")] ExerciseByRepsAndWeight = 3,
    [Description("Штанга", "Barbell", "Barbell")] BarbellExist,
    [Description("Гантеля", "Dumbbell", "Dumbbell")] DumbbellExist,
    [Description("Скамья", "Bench", "Bench")] BenchExist,
    [Description("Базовое", "Default", "Default")] DatabaseExercise,
    [Description("На Повторения", "Repetitions", "Wiederholungen")] ExerciseByReps,
    [Description("Растяжка", "Flexibility", "Flexibility")] Flexibility,
    [Description("Тренажер", "Machine", "Maschine")] MachineExist,
    [Description("Турник", "Pull-up bar", "Klimmzugstange")] PullUpBarExist,
    [Description("Эспандер", "Resistance band", "Widerstandsband")] ResistanceBandExist,
}

public enum MusclesEnum
{
    [Description("Шея", "Neck", "Neck")] Neck,
    [Description("Трапеции", "Trapezium", "Trapezmuskel")] Trapezium,
    [Description("Передняя дельта", "Front Delta", "Vorderer Delta")] ShouldersFront,
    [Description("Задняя дельта", "Back Delta", "Hinterer Delta")] ShouldersBack,
    [Description("Средняя дельта", "Middle Delta", "Seitlicher Delta")] ShouldersMiddle,
    [Description("Широчайшие", "Widest", "Latissimus")] WidestBack,
    [Description("Спина", "Back", "Rücken")] MiddleBack,
    [Description("Мышцы позвоночника", "Spinal", "Spinal")] ErectorSpinae,
    [Description("Грудь", "Chest", "Core")] Chest,
    [Description("Пресс", "Abdominal", "Bauch")] Abdominal,
    [Description("Трицепс", "Triceps", "Trizeps")] Triceps,
    [Description("Бицепс", "Biceps", "Bizeps")] Biceps,
    [Description("Предплечье", "Forearm", "Oberarme")] Forearm,
    [Description("Квадрицепс", "Quadriceps", "Quadriceps")] Quadriceps,
    [Description("Икры", "Calves", "Calves")] Caviar,
    [Description("Камболовидная", "Camboloid", "Camboloid")] ShinCamboloid,
    [Description("Передняя голень", "Anterior tibialis", "Anterior tibialis")] ShinAnteriorTibialis,
    [Description("Бедра", "Thighs", "Oberschenkel")] Thighs,
    [Description("Ягодицы", "Glute", "Gesäß")] Buttocks,
    [Description("Кардио", "Cardio", "Cardio")] Cardio,
    [Description("Поясница", "Lower Back", "Kreuz")] LowerBack,
}
