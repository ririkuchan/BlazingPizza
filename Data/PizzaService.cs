namespace BlazingPizza;

public class PizzaService
{
    public Task<PizzaSpecial[]> GetSpecialsAsync()
    {
        return Task.FromResult(new[]
        {
            new PizzaSpecial { Id = 1, Name = "ベーシック・マルゲリータ", BasePrice = 1200m, Description = "伝統的なイタリアのピザ。トマトソース、モッツァレラ、そしてバジル。" },
            new PizzaSpecial { Id = 2, Name = "本格岩手サザエピザ", BasePrice = 1450m, Description = "新鮮なサザエと特製ガーリックバターのハーモニー。" },
            new PizzaSpecial { Id = 3, Name = "ちきん南蛮ピザ", BasePrice = 1380m, Description = "ジューシーなチキン南蛮とタルタルソースをたっぷりトッピング。" },
            new PizzaSpecial { Id = 4, Name = "贅沢4種のチーズピザ", BasePrice = 1500m, Description = "クワトロフォルマッジ。お好みでハチミツをかけてどうぞ。" }
        });
    }
}