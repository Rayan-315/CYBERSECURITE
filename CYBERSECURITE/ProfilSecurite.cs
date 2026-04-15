namespace CYBERSECURITE
{
    public class ProfilSecurite
    {
        public string CompteVerrouillage { get; set; }
        public int DataVerrouillage { get; set; }

        public string DerniereConnexion { get; set; }
        public string id { get; set; }

        public string Mfactive { get; set; }

        public int NbTentativesEchouees { get; set; }

        public string NiveauAcces { get; set; }

        public ProfilSecurite(string id, string compteVerrouillage, int dataVerrouillage, string derniereConnexion, string mfactive, int nbTentativesEchouees, string niveauAcces)
        {
            this.id = id;
            this.CompteVerrouillage = compteVerrouillage;
            this.DataVerrouillage = dataVerrouillage;
            this.DerniereConnexion = derniereConnexion;
            this.Mfactive = mfactive;
            this.NbTentativesEchouees = nbTentativesEchouees;
            this.NiveauAcces = niveauAcces;
        }
        public override string ToString()
        {
            return $"ID: {id}, CompteVerrouillage: {CompteVerrouillage}, DataVerrouillage: {DataVerrouillage}, DerniereConnexion: {DerniereConnexion}, Mfactive: {Mfactive}, NbTentativesEchouees: {NbTentativesEchouees}, NiveauAcces: {NiveauAcces}";
        }   

    }
}
