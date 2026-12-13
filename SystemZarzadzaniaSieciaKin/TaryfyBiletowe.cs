using System;

namespace SystemZarzadzaniaSieciaKin
{
    public abstract class TaryfaBiletowa
    {
        public abstract string Nazwa { get; }

        public abstract decimal PrzeliczCene(decimal cenaBazowa);

        public static TaryfaBiletowa Utworz(string nazwa)
        {
            return nazwa switch
            {
                "Ulgowa" => new TaryfaUlgowa(),
                "Rodzinna" => new TaryfaRodzinna(),
                _ => new TaryfaNormalna()
            };
        }
    }

    public class TaryfaNormalna : TaryfaBiletowa
    {
        public override string Nazwa => "Normalna";

        public override decimal PrzeliczCene(decimal cenaBazowa)
        {
            return Math.Round(cenaBazowa, 2);
        }
    }

    public class TaryfaUlgowa : TaryfaBiletowa
    {
        public override string Nazwa => "Ulgowa";

        public override decimal PrzeliczCene(decimal cenaBazowa)
        {
            return Math.Round(cenaBazowa * 0.70M, 2);
        }
    }

    public class TaryfaRodzinna : TaryfaBiletowa
    {
        public override string Nazwa => "Rodzinna";

        public override decimal PrzeliczCene(decimal cenaBazowa)
        {
            return Math.Round(cenaBazowa * 0.80M, 2);
        }
    }
}