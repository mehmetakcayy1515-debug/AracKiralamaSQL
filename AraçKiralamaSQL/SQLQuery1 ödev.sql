USE AracKiralama14DB;
GO

SELECT
    a.AracID,
    a.Plaka,
    mk.MarkaAdi,
    md.ModelAdi,
    md.VitesTipi,
    md.YakitTipi,
    a.ModelYili,
    a.GunlukUcret,
    a.Durum
FROM dbo.Araclar AS a
LEFT JOIN dbo.AracModelleri AS md ON md.ModelID = a.ModelID
LEFT JOIN dbo.AracMarkalari AS mk ON mk.MarkaID = md.MarkaID
ORDER BY a.GunlukUcret DESC, a.AracID;