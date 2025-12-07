namespace Supermercado.Models
{
    public class Usuario
    {
        private int id;
        private string nombre;
        private string perfil;
        private string user;
        private string pass;

        public Usuario(int id, string nombre, string perfil, string user, string pass)
        {
            this.id = id;
            this.nombre = nombre;
            this.perfil = perfil;
            this.user = user;
            this.pass = pass;
        }

        public Usuario()
        {
            this.id = 0;
            this.nombre = "";
            this.perfil = "";
            this.user = "";
            this.pass = pass;
        }

        public int Id { get => id; set => id = value; }
        public string Nombre { get => nombre; set => nombre = value; }
        public string Perfil { get => perfil; set => perfil = value; }
        public string User { get => user; set => user = value; }
        public string Pass { get => pass; set => pass = value; }
    }
}
