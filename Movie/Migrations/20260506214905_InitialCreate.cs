using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Movies.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Movies",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Director = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Genre = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    ReleaseYear = table.Column<int>(type: "int", nullable: false),
                    PosterPath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    Description = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Movies", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Movies",
                columns: new[] { "Id", "Description", "Director", "Genre", "PosterPath", "ReleaseYear", "Title" },
                values: new object[,]
                {
                    { 1, "Два ув'язнені зближуються протягом кількох років, знаходячи розраду і, зрештою, спокуту через акти загальної порядності.", "Френк Дарабонт", "Драма", "/images/shawshank.jpg", 1994, "The Shawshank Redemption" },
                    { 2, "Старіючий патріарх організованої злочинної династії передає контроль над своєю таємною імперією своєму неохочому синові.", "Френсіс Форд Коппола", "Кримінальна драма", "/images/godfather.jpg", 1972, "The Godfather" },
                    { 3, "Коли загроза від Джокера охоплює Готем-Сіті, Бетмен вступає в один із найбільших психологічних та фізичних поєдинків.", "Крістофер Нолан", "Екшн / Трилер", "/images/darkknight.jpg", 2008, "The Dark Knight" },
                    { 4, "В окупованій нацистами Польщі підприємець Оскар Шиндлер рятує понад тисячу польських євреїв, використовуючи їх як робочу силу.", "Стівен Спілберг", "Історична драма", "/images/schindler.jpg", 1993, "Schindler's List" },
                    { 5, "Переплетені долі двох кілерів мафії, боксера, дружини гангстера і двох дрібних злодіїв у Лос-Анджелесі.", "Квентін Тарантіно", "Кримінальна драма", "/images/pulpfiction.jpg", 1994, "Pulp Fiction" },
                    { 6, "Президенти, пінг-понг і кохання — все через очі простодушного, але доброго хлопця з Алабами.", "Роберт Земекіс", "Драма / Комедія", "/images/forrest.jpg", 1994, "Forrest Gump" },
                    { 7, "Злодій, який краде корпоративні секрети через технологію сновидінь, отримує зворотне завдання — впровадити ідею.", "Крістофер Нолан", "Науково-фантастичний трилер", "/images/inception.jpg", 2010, "Inception" },
                    { 8, "Комп'ютерний хакер дізнається від таємничих повстанців про реальну природу своєї реальності.", "Лана і Лілі Вачовськи", "Науково-фантастичний екшн", "/images/matrix.jpg", 1999, "The Matrix" },
                    { 9, "Хенрі Хілл і його друзі з'являються на сцені організованої злочинності Нью-Йорка у 1955 році і піднімаються по злочинних рядах.", "Мартін Скорсезе", "Кримінальна драма", "/images/goodfellas.jpg", 1990, "Goodfellas" },
                    { 10, "Команда дослідників подорожує крізь хробачу нору у космосі в пошуках нового дому для людства.", "Крістофер Нолан", "Наукова фантастика", "/images/interstellar.jpg", 2014, "Interstellar" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Movies");
        }
    }
}
