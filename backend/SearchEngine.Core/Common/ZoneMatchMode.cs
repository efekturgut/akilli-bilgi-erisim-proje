namespace SearchEngine.Core.Common;

/// <summary>Bir ürün bölgesinin sorgu terimleriyle nasıl eşleştirileceğini belirler.</summary>
public enum ZoneMatchMode
{
    /// <summary>Sorgu terimlerinin tamamı bölgede varsa 1, aksi durumda 0.</summary>
    Boolean,

    /// <summary>Bölgede bulunan sorgu terimlerinin tüm sorgu terimlerine oranı.</summary>
    Proportional
}
