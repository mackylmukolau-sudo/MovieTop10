using Microsoft.EntityFrameworkCore;
using Movies.Models;

namespace Movies.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<FilmEntry> Movies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<FilmEntry>().HasData(
                new FilmEntry
                {
                    Id = 1,
                    Title = "The Shawshank Redemption",
                    Director = "Френк Дарабонт",
                    Genre = "Драма",
                    ReleaseYear = 1994,
                    PosterPath = "/images/shawshank.jpg",
                    Description = "Два ув'язнені зближуються протягом кількох років, знаходячи розраду і, зрештою, спокуту через акти загальної порядності."
                },
                new FilmEntry
                {
                    Id = 2,
                    Title = "The Godfather",
                    Director = "Френсіс Форд Коппола",
                    Genre = "Кримінальна драма",
                    ReleaseYear = 1972,
                    PosterPath = "/images/godfather.jpg",
                    Description = "Старіючий патріарх організованої злочинної династії передає контроль над своєю таємною імперією своєму неохочому синові."
                },
                new FilmEntry
                {
                    Id = 3,
                    Title = "The Dark Knight",
                    Director = "Крістофер Нолан",
                    Genre = "Екшн / Трилер",
                    ReleaseYear = 2008,
                    PosterPath = "/images/darkknight.jpg",
                    Description = "Коли загроза від Джокера охоплює Готем-Сіті, Бетмен вступає в один із найбільших психологічних та фізичних поєдинків."
                },
                new FilmEntry
                {
                    Id = 4,
                    Title = "Schindler's List",
                    Director = "Стівен Спілберг",
                    Genre = "Історична драма",
                    ReleaseYear = 1993,
                    PosterPath = "/images/schindler.jpg",
                    Description = "В окупованій нацистами Польщі підприємець Оскар Шиндлер рятує понад тисячу польських євреїв, використовуючи їх як робочу силу."
                },
                new FilmEntry
                {
                    Id = 5,
                    Title = "Pulp Fiction",
                    Director = "Квентін Тарантіно",
                    Genre = "Кримінальна драма",
                    ReleaseYear = 1994,
                    PosterPath = "/images/pulpfiction.jpg",
                    Description = "Переплетені долі двох кілерів мафії, боксера, дружини гангстера і двох дрібних злодіїв у Лос-Анджелесі."
                },
                new FilmEntry
                {
                    Id = 6,
                    Title = "Forrest Gump",
                    Director = "Роберт Земекіс",
                    Genre = "Драма / Комедія",
                    ReleaseYear = 1994,
                    PosterPath = "/images/forrest.jpg",
                    Description = "Президенти, пінг-понг і кохання — все через очі простодушного, але доброго хлопця з Алабами."
                },
                new FilmEntry
                {
                    Id = 7,
                    Title = "Inception",
                    Director = "Крістофер Нолан",
                    Genre = "Науково-фантастичний трилер",
                    ReleaseYear = 2010,
                    PosterPath = "/images/inception.jpg",
                    Description = "Злодій, який краде корпоративні секрети через технологію сновидінь, отримує зворотне завдання — впровадити ідею."
                },
                new FilmEntry
                {
                    Id = 8,
                    Title = "The Matrix",
                    Director = "Лана і Лілі Вачовськи",
                    Genre = "Науково-фантастичний екшн",
                    ReleaseYear = 1999,
                    PosterPath = "/images/matrix.jpg",
                    Description = "Комп'ютерний хакер дізнається від таємничих повстанців про реальну природу своєї реальності."
                },
                new FilmEntry
                {
                    Id = 9,
                    Title = "Goodfellas",
                    Director = "Мартін Скорсезе",
                    Genre = "Кримінальна драма",
                    ReleaseYear = 1990,
                    PosterPath = "/images/goodfellas.jpg",
                    Description = "Хенрі Хілл і його друзі з'являються на сцені організованої злочинності Нью-Йорка у 1955 році і піднімаються по злочинних рядах."
                },
                new FilmEntry
                {
                    Id = 10,
                    Title = "Interstellar",
                    Director = "Крістофер Нолан",
                    Genre = "Наукова фантастика",
                    ReleaseYear = 2014,
                    PosterPath = "/images/interstellar.jpg",
                    Description = "Команда дослідників подорожує крізь хробачу нору у космосі в пошуках нового дому для людства."
                }
            );
        }
    }
}
