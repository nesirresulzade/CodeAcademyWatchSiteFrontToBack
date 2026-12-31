using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace WatchSite.Web.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BlogPosts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    ImageAlt = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Summary = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BlogPosts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Image = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Experts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Experts", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Faqs",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupNumber = table.Column<int>(type: "int", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Answer = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Faqs", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Guides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    GroupNumber = table.Column<int>(type: "int", nullable: false),
                    GroupTitle = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Title = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Body = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Guides", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Reviews",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Comment = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    Author = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reviews", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(254)", maxLength: 254, nullable: false),
                    CreatedUtc = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Subscriptions", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryId = table.Column<int>(type: "int", nullable: false),
                    Name = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Image = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    Featured = table.Column<bool>(type: "bit", nullable: false),
                    GalleryOrder = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.CheckConstraint("CK_Product_Price", "[Price] > 0");
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Slides",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Label = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Heading = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Accent = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Ending = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1500)", maxLength: 1500, nullable: false),
                    LinkText = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Slides", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Slides_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Scores",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Label = table.Column<string>(type: "nvarchar(160)", maxLength: 160, nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Scores", x => x.Id);
                    table.CheckConstraint("CK_Score_Value", "[Value] BETWEEN 0 AND 100");
                    table.ForeignKey(
                        name: "FK_Scores_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "BlogPosts",
                columns: new[] { "Id", "Image", "ImageAlt", "Summary", "Title" },
                values: new object[,]
                {
                    { 1, "watch-5.jpg", "Yaşıl siferblatlı mexaniki saat", "Yayda yığılan enerji dişli çarxlar vasitəsilə əqrəblərə ötürülür.", "Mexaniki saat necə işləyir?" },
                    { 2, "watch-2.jpg", "Dəri kəmərli klassik saat", "Dəri kəmər klassik görünüş, polad qolbaq isə gündəlik istifadə üçün rahat seçimdir.", "Kəmər materialını necə seçək?" },
                    { 3, "watch-1.jpg", "Göy siferblatlı diver saatı", "Saatı suya salmazdan əvvəl istehsalçının model üçün göstərdiyi istifadə qaydalarını oxuyun.", "Suya davamlılıq nə deməkdir?" }
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Image", "Name" },
                values: new object[,]
                {
                    { 1, "watch-2.jpg", "Klassik" },
                    { 2, "watch-5.jpg", "Mexaniki" },
                    { 3, "watch-3.jpg", "Xronoqraf" },
                    { 4, "watch-1.jpg", "Diver" },
                    { 5, "watch-6.jpg", "Gündəlik" },
                    { 6, "watch-7.jpg", "İdman" }
                });

            migrationBuilder.InsertData(
                table: "Experts",
                columns: new[] { "Id", "Name", "Specialty" },
                values: new object[,]
                {
                    { 1, "Aylin Rzayeva", "Kolleksiya üzrə məsləhətçi" },
                    { 2, "Murad Əliyev", "Mexanizm ustası" },
                    { 3, "Nigar Həsənova", "Saat və kəmər seçimi" },
                    { 4, "Elvin Quliyev", "Servis üzrə mütəxəssis" }
                });

            migrationBuilder.InsertData(
                table: "Faqs",
                columns: new[] { "Id", "Answer", "GroupNumber", "Question" },
                values: new object[,]
                {
                    { 1, "Bakı üzrə çatdırılma adətən 1–2 iş günü çəkir.", 0, "Çatdırılma neçə gün çəkir?" },
                    { 2, "Əvvəlcə mexanizm növünə, korpus ölçüsünə və kəmər materialına baxın.", 0, "Saatı necə seçə bilərəm?" },
                    { 3, "Kataloqdakı qiymətlər manatla göstərilir.", 0, "Qiymətlər hansı valyutadadır?" },
                    { 4, "Göstərici adətən korpusun arxa qapağında və modelin sənədlərində yazılır.", 1, "Suya davamlılıq göstəricisi harada yazılır?" },
                    { 5, "Çıxarıla bilən kəməri eyni enli uyğun kəmərlə əvəz etmək olar.", 1, "Kəməri dəyişdirmək olur?" },
                    { 6, "Polad qolbaqdan ölçüyə uyğun sayda halqa çıxarılır.", 1, "Qolbağı necə tənzimləyim?" },
                    { 7, "Mexaniki saatın enerjisi yaydan gəlir. Avtomatik modellərdə bilək hərəkəti yayı qurur.", 2, "Mexaniki saat batareya ilə işləyir?" },
                    { 8, "Kvars mexanizmi adətən batareyadan enerji alır.", 2, "Kvars saat nə ilə işləyir?" },
                    { 9, "Quru yerdə, güclü maqnit və birbaşa günəş işığından uzaqda saxlayın.", 2, "Saatı necə saxlayım?" },
                    { 10, "Yumşaq, azca nəm parça ilə silin və otaq temperaturunda qurudun.", 3, "Dəri kəməri necə təmizləyim?" },
                    { 11, "Korpusun açılması və contaların dəyişdirilməsi üçün saat ustasına müraciət edin.", 3, "Saatı evdə aça bilərəm?" },
                    { 12, "Servis və qulluq məlumatlarına Məlumat səhifəsindən baxa bilərsiniz.", 3, "Servis məlumatları haradadır?" }
                });

            migrationBuilder.InsertData(
                table: "Guides",
                columns: new[] { "Id", "Body", "GroupNumber", "GroupTitle", "Title" },
                values: new object[,]
                {
                    { 1, "Mexaniki modellər yayı əl ilə və ya bilək hərəkəti ilə qurur.", 0, "Mexanizmlər", "Mexaniki" },
                    { 2, "Kvars saatlarında zamanın ölçülməsini kristalın sabit titrəyişi təmin edir.", 0, "Mexanizmlər", "Kvars" },
                    { 3, "Xronoqraf saatın ayrıca saniyəölçən funksiyasıdır.", 0, "Mexanizmlər", "Xronoqraf" },
                    { 4, "Dəri kəməri quru saxlayın və yumşaq parça ilə silin.", 1, "Kəmərlər", "Dəri" },
                    { 5, "Polad qolbağı yumşaq parça ilə təmizləyin.", 1, "Kəmərlər", "Polad" },
                    { 6, "Kauçuk kəmər idman və aktiv istifadə üçün əlverişlidir.", 1, "Kəmərlər", "Kauçuk" },
                    { 7, "Bakı üzrə çatdırılma adətən 1–2 iş günü çəkir.", 2, "Alış məlumatları", "Çatdırılma" },
                    { 8, "Korpus diametrini və biləyinizin çevrəsini nəzərə alın.", 2, "Alış məlumatları", "Ölçü" },
                    { 9, "Saatı güclü maqnitdən və kəskin temperatur dəyişikliklərindən qoruyun.", 2, "Alış məlumatları", "Qulluq" },
                    { 10, "Kvars saat dayananda batareyanı ustada yoxladın.", 3, "Servis", "Batareya" },
                    { 11, "Saatın suya davamlılığını istehsalçının təlimatına əsasən qiymətləndirin.", 3, "Servis", "Su" },
                    { 12, "Mexanizmin baxım intervalı modeldən və istifadədən asılıdır.", 3, "Servis", "Servis" }
                });

            migrationBuilder.InsertData(
                table: "Reviews",
                columns: new[] { "Id", "Author", "Comment" },
                values: new object[,]
                {
                    { 1, "Leyla M.", "Linea 36 biləyimdə yüngül oturur. Dəri kəmərin rəngi də fotodakı kimidir." },
                    { 2, "Orxan A.", "Marina 01-in göy siferblatı gün işığında daha aydın görünür." }
                });

            migrationBuilder.InsertData(
                table: "Slides",
                columns: new[] { "Id", "Accent", "CategoryId", "Description", "Ending", "Heading", "Label", "LinkText" },
                values: new object[] { 1, "üslubu", null, "Gündəlik ritminizə uyğun saatı kəşf edin. Klassik modellərdən mexaniki kolleksiyalara qədər.", "var.", "Vaxtın öz", "MARINA KOLLEKSİYASI", "Kolleksiyaya bax" });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Featured", "GalleryOrder", "Image", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 4, true, 1, "watch-1.jpg", "Marina 01", 349m },
                    { 2, 1, false, 5, "watch-2.jpg", "Linea 36", 229m },
                    { 3, 3, true, 3, "watch-3.jpg", "Tempo Chrono", 420m },
                    { 4, 1, false, 0, "watch-4.jpg", "Aurum Classic", 285m },
                    { 5, 2, true, 2, "watch-5.jpg", "Verde Automatic", 499m },
                    { 6, 5, false, 0, "watch-6.jpg", "Terra Field", 249m },
                    { 7, 6, false, 6, "watch-7.jpg", "Vector Sport", 315m },
                    { 8, 1, true, 4, "watch-8.jpg", "Solis Gold", 379m }
                });

            migrationBuilder.InsertData(
                table: "Slides",
                columns: new[] { "Id", "Accent", "CategoryId", "Description", "Ending", "Heading", "Label", "LinkText" },
                values: new object[] { 2, "Linea", 1, "İncə korpus, açıq siferblat və təbii rəngli dəri kəmər.", "", "Klassik", "LINEA KOLLEKSİYASI", "Klassik saatlara bax" });

            migrationBuilder.InsertData(
                table: "Scores",
                columns: new[] { "Id", "Label", "ProductId", "Value" },
                values: new object[,]
                {
                    { 1, "Suya davamlılıq", 1, 85 },
                    { 2, "Oxunaqlılıq", 1, 95 },
                    { 3, "Kəmər rahatlığı", 1, 88 },
                    { 4, "Yüngüllük", 2, 96 },
                    { 5, "Oxunaqlılıq", 2, 90 },
                    { 6, "Kəmər rahatlığı", 2, 92 },
                    { 7, "Suya davamlılıq", 3, 75 },
                    { 8, "Oxunaqlılıq", 3, 87 },
                    { 9, "Kəmər rahatlığı", 3, 83 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Categories_Name",
                table: "Categories",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Scores_ProductId",
                table: "Scores",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Slides_CategoryId",
                table: "Slides",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Subscriptions_Email",
                table: "Subscriptions",
                column: "Email",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BlogPosts");

            migrationBuilder.DropTable(
                name: "Experts");

            migrationBuilder.DropTable(
                name: "Faqs");

            migrationBuilder.DropTable(
                name: "Guides");

            migrationBuilder.DropTable(
                name: "Reviews");

            migrationBuilder.DropTable(
                name: "Scores");

            migrationBuilder.DropTable(
                name: "Slides");

            migrationBuilder.DropTable(
                name: "Subscriptions");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
