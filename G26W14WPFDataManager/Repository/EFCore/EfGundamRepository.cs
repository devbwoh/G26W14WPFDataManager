namespace G26W14WPFDataManager;

public static class SampleGundams {
    public static Gundam[] All() => [
        new(0, "건담", "RX-78-2", "연방군",
            "https://i.namu.wiki/i/NzFCZc68t_mvk9d5I3ilsRH8gJVfXKz6VRukrMgp04m0AJlclh0PrdcCUUehr7Jvj5P91fnTZj_exq4yNKtehLOuEuHuMBaI-2VsCbeAxKHilVUuWiTQX6IxdCIPfcnnANkIzjIajyMSquQ7uDenUg.webp"),
        new(0, "자쿠 II", "MS-06", "지온군",
//            "https://i.namu.wiki/i/VhvBejnSTiO9Fck-yqwWxIo8v08muxAu4Re7YsC6L_gjUztQS6N9WAZj-JYWyUgGIxEWNx3ZIMV6PybbQKFLsASF8dMZnVDlv-U7tK2msPqNEygRxlueLoGEAqEtOICsfhJfgARozmDnLTL8Fi0Gzg.webp"),
            "https://github.com/devbwoh/G26W13WPFDataGrid/blob/master/G26W13WPFDataGrid/Images/MS-06.jpg?raw=true"),
        new(0, "건탱크", "RX-75-4", "연방군",
            "https://i.namu.wiki/i/4Igs5oN0oCR8xeMOaq_Je7A8edRIA86xLc5C4lK4XsGKEXYoFgwK9L6GB1XwVvKLa4aCdKbnKjtdVvYr8lGlYP_sgAmC6JBffpLEzalormtxpv-eI-0z11jG9nsVkbbPEOHTetJdK39Z8chv-PFWrg.webp"),
        new(0, "건캐논", "RX-77-2", "연방군",
            "https://i.namu.wiki/i/MkfA-dLbehxQbkrY5O5qtkB65Mi9lVjYfMCCm7A5VVH1osNvvSLR3nN41CYf2Qd2sYetnfHe5_O3Ju8QfBp64AC0Mo-CvWhDfPjqVVCAbEErXy233nhkOuL_lN7GEZlPjDsoN_upKmlEz30IAwP0Uw.webp"),
        new(0, "캠퍼", "MS-18E", "지온군",
            "https://i.namu.wiki/i/MSiik4a5rAAzVXGb0k3erL-_OHb-9DKVP11Xwe_Wa-KICOhVh-aaGnpeaZ_8AH8MzTkN7yQJZDEOGNcMUxZJxukQBU3UvTPEmfJlcu3tN-BoD4DJzdT6Zb9RHn1vAO43jqMrFmapWcfYgKgO7FE5UA.webp"),
        //new(0, "즈고크", "MSM-07", "지온군",
        //    "https://i.namu.wiki/i/QkNwERBcfIbeDOVe-JSoYDqiJeGkCEjlqpLxUI1svyur9SieGlh_upXOdljExcnizOjzIzGgZqqY3lk2opCmRuVjysOQu4Wiq2-lwsuwTx4SYn9T6rDoIE6RGtGbswc3Eu6hkQIgWXKpaO4TskCxIA.webp"),
        //new(0, "뉴건담", "RX-93", "연방군",
        //    "https://i.namu.wiki/i/Qp-2hHegAaSsqv5XYSG4h_Ah9XJ_sc3H4aQaP_2uOl2e9asEpp5u3CtmXvwBJjSMQW6C0tVI8mV8k6_xQEDLa_34xtn5ftVJVcpTDgLTzPDOwZ-AGZHhgYDK7O-SUnJ49d2s63kCFWnszkwWxgRikw.webp")
    ];
}

public class EfGundamRepository : IGundamRepository {
    public EfGundamRepository() {
        using GundamDb db = new();
        if (db.Database.EnsureCreated()) {
            db.Gundams.AddRange(SampleGundams.All());
            db.SaveChanges();
        }
    }

    public List<Gundam> GetAll() {
        using GundamDb db = new();
        return db.Gundams.OrderBy(g => g.Id).ToList();
    }

    public void Add(Gundam gundam) {
        using GundamDb db = new();
        db.Gundams.Add(gundam);
        db.SaveChanges();
    }

    public void Remove(int id) {
        using GundamDb db = new();
        Gundam? found = db.Gundams.Find(id);
        if (found is null) return;
        db.Gundams.Remove(found);
        db.SaveChanges();
    }
}
