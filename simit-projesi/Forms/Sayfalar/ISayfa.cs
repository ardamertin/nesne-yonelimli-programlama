namespace SimitProjesi.Forms.Sayfalar
{
    internal interface ISayfa
    {
        string Baslik { get; }
        string Aciklama { get; }
        void Yenile();
    }
}
