namespace TriadaApp
{
    public class Triad : IComparable<Triad>
    {
        /// <summary>
        /// Три свойсва , чтение/запись
        /// </summary>
        public int First { get; set; }
        public int Second { get; set; } 
        public int Third { get; set; }

        public Triad() { }

        /// <summary>
        /// Перегруженный конструктор
        /// </summary>
        /// <param name="first"></param>
        /// <param name="second"></param>
        /// <param name="third"></param>
        public Triad(int first, int second, int third)
        {
            First = first;
            Second = second;
            Third = third;
        }
        public int CompareTo(Triad other)  //Метод сравнения
        {
            if (other == null) return 1;

            if (this.First > other.First) return 1;
            if (this.First == other.First && this.Second > other.Second && this.Third > other.Third)
                return 1;

            if (this.First == other.First && this.Second == other.Second && this.Third == other.Third)
                return 0;

            return -1;
        }

        public static bool operator >(Triad t1, Triad t2) => t1.CompareTo(t2) > 0; //Перегруженные операторы сравнения
        public static bool operator <(Triad t1, Triad t2) => t1.CompareTo(t2) < 0;

        public void SetParams(int first, int second, int third) //Метод установки значений
        {
            First = first;
            Second = second;
            Third = third;
        }

        

        public void SetParams() //Увелечения чисел на 10
        {
            First += 10;
            Second += 10;
            Third += 10;
        }

        public override string ToString()
        {
            return $"({First}, {Second}, {Third})";
        }
    }
    // Производный класс Date от Triad
    // ДОЧЕРНИЙ КЛАСС ДЛЯ ДАТ
    public class DateTriad : Triad // Дочерний класс 
    {
        public DateTriad() { }

        public DateTriad(int day, int month, int year) : base(day, month, year) { }//Конструктор с параметром 

        public DateTime ToDateTime()  //Метод который превращает триаду в DateTime
        {
            if (Third < 1 || Third >9999) return DateTime.MinValue;
            if (Second < 1 || Second > 12) return DateTime.MinValue;
            int daysInMonth = DateTime.DaysInMonth(Third, Second);
            if (First < 1 || First > daysInMonth) return DateTime.MinValue;
            return new DateTime(Third, Second,First);
        }

        public override string ToString()
        {
            return $"{First:D2}.{Second:D2}.{Third}"; //Вывод даты в виде строки
        }

        public int CompareTo(DateTriad other) //Сравнивает даты по порядку Используя CompareTo
        {
            if (other == null) return 1;
            DateTime d1 = this.ToDateTime();
            DateTime d2 = other.ToDateTime();
            return d1.CompareTo(d2);
        }

        public static bool operator >(DateTriad d1, DateTriad d2) => d1.CompareTo(d2) > 0; //Перегруженные операторы сравнения
        public static bool operator <(DateTriad d1, DateTriad d2) => d1.CompareTo(d2) < 0;
    }
}
 