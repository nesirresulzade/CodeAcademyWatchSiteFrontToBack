using Microsoft.EntityFrameworkCore;
using WatchSite.Web.Models;

namespace WatchSite.Web.Data;

internal static class InitialContent
{
    public static void Configure(ModelBuilder builder)
    {
        builder.Entity<Category>().HasData(
            new Category { Id = 1, Image = "watch-2.jpg", Name = "Klassik" },
            new Category { Id = 2, Image = "watch-5.jpg", Name = "Mexaniki" },
            new Category { Id = 3, Image = "watch-3.jpg", Name = "Xronoqraf" },
            new Category { Id = 4, Image = "watch-1.jpg", Name = "Diver" },
            new Category { Id = 5, Image = "watch-6.jpg", Name = "Gündəlik" },
            new Category { Id = 6, Image = "watch-7.jpg", Name = "İdman" });

        builder.Entity<Product>().HasData(
            new Product { Id = 1, CategoryId = 4, Name = "Marina 01", Image = "watch-1.jpg", Price = 349, Featured = true, GalleryOrder = 1 },
            new Product { Id = 2, CategoryId = 1, Name = "Linea 36", Image = "watch-2.jpg", Price = 229, Featured = false, GalleryOrder = 5 },
            new Product { Id = 3, CategoryId = 3, Name = "Tempo Chrono", Image = "watch-3.jpg", Price = 420, Featured = true, GalleryOrder = 3 },
            new Product { Id = 4, CategoryId = 1, Name = "Aurum Classic", Image = "watch-4.jpg", Price = 285, Featured = false, GalleryOrder = 0 },
            new Product { Id = 5, CategoryId = 2, Name = "Verde Automatic", Image = "watch-5.jpg", Price = 499, Featured = true, GalleryOrder = 2 },
            new Product { Id = 6, CategoryId = 5, Name = "Terra Field", Image = "watch-6.jpg", Price = 249, Featured = false, GalleryOrder = 0 },
            new Product { Id = 7, CategoryId = 6, Name = "Vector Sport", Image = "watch-7.jpg", Price = 315, Featured = false, GalleryOrder = 6 },
            new Product { Id = 8, CategoryId = 1, Name = "Solis Gold", Image = "watch-8.jpg", Price = 379, Featured = true, GalleryOrder = 4 });

        builder.Entity<Expert>().HasData(
            new Expert { Id = 1, Name = "Aylin Rzayeva", Specialty = "Kolleksiya üzrə məsləhətçi" },
            new Expert { Id = 2, Name = "Murad Əliyev", Specialty = "Mexanizm ustası" },
            new Expert { Id = 3, Name = "Nigar Həsənova", Specialty = "Saat və kəmər seçimi" },
            new Expert { Id = 4, Name = "Elvin Quliyev", Specialty = "Servis üzrə mütəxəssis" });

        builder.Entity<BlogPost>().HasData(
            new BlogPost { Id = 1, Image = "watch-5.jpg", ImageAlt = "Yaşıl siferblatlı mexaniki saat", Title = "Mexaniki saat necə işləyir?", Summary = "Yayda yığılan enerji dişli çarxlar vasitəsilə əqrəblərə ötürülür." },
            new BlogPost { Id = 2, Image = "watch-2.jpg", ImageAlt = "Dəri kəmərli klassik saat", Title = "Kəmər materialını necə seçək?", Summary = "Dəri kəmər klassik görünüş, polad qolbaq isə gündəlik istifadə üçün rahat seçimdir." },
            new BlogPost { Id = 3, Image = "watch-1.jpg", ImageAlt = "Göy siferblatlı diver saatı", Title = "Suya davamlılıq nə deməkdir?", Summary = "Saatı suya salmazdan əvvəl istehsalçının model üçün göstərdiyi istifadə qaydalarını oxuyun." });

        builder.Entity<Review>().HasData(
            new Review { Id = 1, Comment = "Linea 36 biləyimdə yüngül oturur. Dəri kəmərin rəngi də fotodakı kimidir.", Author = "Leyla M." },
            new Review { Id = 2, Comment = "Marina 01-in göy siferblatı gün işığında daha aydın görünür.", Author = "Orxan A." });

        builder.Entity<Faq>().HasData(
            new Faq { Id = 1, GroupNumber = 0, Question = "Çatdırılma neçə gün çəkir?", Answer = "Bakı üzrə çatdırılma adətən 1–2 iş günü çəkir." },
            new Faq { Id = 2, GroupNumber = 0, Question = "Saatı necə seçə bilərəm?", Answer = "Əvvəlcə mexanizm növünə, korpus ölçüsünə və kəmər materialına baxın." },
            new Faq { Id = 3, GroupNumber = 0, Question = "Qiymətlər hansı valyutadadır?", Answer = "Kataloqdakı qiymətlər manatla göstərilir." },
            new Faq { Id = 4, GroupNumber = 1, Question = "Suya davamlılıq göstəricisi harada yazılır?", Answer = "Göstərici adətən korpusun arxa qapağında və modelin sənədlərində yazılır." },
            new Faq { Id = 5, GroupNumber = 1, Question = "Kəməri dəyişdirmək olur?", Answer = "Çıxarıla bilən kəməri eyni enli uyğun kəmərlə əvəz etmək olar." },
            new Faq { Id = 6, GroupNumber = 1, Question = "Qolbağı necə tənzimləyim?", Answer = "Polad qolbaqdan ölçüyə uyğun sayda halqa çıxarılır." },
            new Faq { Id = 7, GroupNumber = 2, Question = "Mexaniki saat batareya ilə işləyir?", Answer = "Mexaniki saatın enerjisi yaydan gəlir. Avtomatik modellərdə bilək hərəkəti yayı qurur." },
            new Faq { Id = 8, GroupNumber = 2, Question = "Kvars saat nə ilə işləyir?", Answer = "Kvars mexanizmi adətən batareyadan enerji alır." },
            new Faq { Id = 9, GroupNumber = 2, Question = "Saatı necə saxlayım?", Answer = "Quru yerdə, güclü maqnit və birbaşa günəş işığından uzaqda saxlayın." },
            new Faq { Id = 10, GroupNumber = 3, Question = "Dəri kəməri necə təmizləyim?", Answer = "Yumşaq, azca nəm parça ilə silin və otaq temperaturunda qurudun." },
            new Faq { Id = 11, GroupNumber = 3, Question = "Saatı evdə aça bilərəm?", Answer = "Korpusun açılması və contaların dəyişdirilməsi üçün saat ustasına müraciət edin." },
            new Faq { Id = 12, GroupNumber = 3, Question = "Servis məlumatları haradadır?", Answer = "Servis və qulluq məlumatlarına Məlumat səhifəsindən baxa bilərsiniz." });

        builder.Entity<Score>().HasData(
            new Score { Id = 1, ProductId = 1, Label = "Suya davamlılıq", Value = 85 },
            new Score { Id = 2, ProductId = 1, Label = "Oxunaqlılıq", Value = 95 },
            new Score { Id = 3, ProductId = 1, Label = "Kəmər rahatlığı", Value = 88 },
            new Score { Id = 4, ProductId = 2, Label = "Yüngüllük", Value = 96 },
            new Score { Id = 5, ProductId = 2, Label = "Oxunaqlılıq", Value = 90 },
            new Score { Id = 6, ProductId = 2, Label = "Kəmər rahatlığı", Value = 92 },
            new Score { Id = 7, ProductId = 3, Label = "Suya davamlılıq", Value = 75 },
            new Score { Id = 8, ProductId = 3, Label = "Oxunaqlılıq", Value = 87 },
            new Score { Id = 9, ProductId = 3, Label = "Kəmər rahatlığı", Value = 83 });

        builder.Entity<Guide>().HasData(
            new Guide { Id = 1, GroupNumber = 0, GroupTitle = "Mexanizmlər", Title = "Mexaniki", Body = "Mexaniki modellər yayı əl ilə və ya bilək hərəkəti ilə qurur." },
            new Guide { Id = 2, GroupNumber = 0, GroupTitle = "Mexanizmlər", Title = "Kvars", Body = "Kvars saatlarında zamanın ölçülməsini kristalın sabit titrəyişi təmin edir." },
            new Guide { Id = 3, GroupNumber = 0, GroupTitle = "Mexanizmlər", Title = "Xronoqraf", Body = "Xronoqraf saatın ayrıca saniyəölçən funksiyasıdır." },
            new Guide { Id = 4, GroupNumber = 1, GroupTitle = "Kəmərlər", Title = "Dəri", Body = "Dəri kəməri quru saxlayın və yumşaq parça ilə silin." },
            new Guide { Id = 5, GroupNumber = 1, GroupTitle = "Kəmərlər", Title = "Polad", Body = "Polad qolbağı yumşaq parça ilə təmizləyin." },
            new Guide { Id = 6, GroupNumber = 1, GroupTitle = "Kəmərlər", Title = "Kauçuk", Body = "Kauçuk kəmər idman və aktiv istifadə üçün əlverişlidir." },
            new Guide { Id = 7, GroupNumber = 2, GroupTitle = "Alış məlumatları", Title = "Çatdırılma", Body = "Bakı üzrə çatdırılma adətən 1–2 iş günü çəkir." },
            new Guide { Id = 8, GroupNumber = 2, GroupTitle = "Alış məlumatları", Title = "Ölçü", Body = "Korpus diametrini və biləyinizin çevrəsini nəzərə alın." },
            new Guide { Id = 9, GroupNumber = 2, GroupTitle = "Alış məlumatları", Title = "Qulluq", Body = "Saatı güclü maqnitdən və kəskin temperatur dəyişikliklərindən qoruyun." },
            new Guide { Id = 10, GroupNumber = 3, GroupTitle = "Servis", Title = "Batareya", Body = "Kvars saat dayananda batareyanı ustada yoxladın." },
            new Guide { Id = 11, GroupNumber = 3, GroupTitle = "Servis", Title = "Su", Body = "Saatın suya davamlılığını istehsalçının təlimatına əsasən qiymətləndirin." },
            new Guide { Id = 12, GroupNumber = 3, GroupTitle = "Servis", Title = "Servis", Body = "Mexanizmin baxım intervalı modeldən və istifadədən asılıdır." });

        builder.Entity<Slide>().HasData(
            new Slide { Id = 1, Label = "MARINA KOLLEKSİYASI", Heading = "Vaxtın öz", Accent = "üslubu", Ending = "var.", Description = "Gündəlik ritminizə uyğun saatı kəşf edin. Klassik modellərdən mexaniki kolleksiyalara qədər.", LinkText = "Kolleksiyaya bax", CategoryId = null },
            new Slide { Id = 2, Label = "LINEA KOLLEKSİYASI", Heading = "Klassik", Accent = "Linea", Ending = "", Description = "İncə korpus, açıq siferblat və təbii rəngli dəri kəmər.", LinkText = "Klassik saatlara bax", CategoryId = 1 });
    }
}
