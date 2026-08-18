namespace tp01.Models
{
    public class ContatoModel
    {
        public long Id { get; set; }
        public string Nome { get; set; }
        public string Celular { get; set; }
        public string Email { get; set; }

        private static long contador = 0;

        public ContatoModel(String Nome, String Celular, String Email)
        {
            this.Nome = Nome;
            this.Celular = Celular;
            this.Email = Email;
            Id = contador++;
        }
    }
    public class ListaContatosModel
    {
        public List<ContatoModel> Lista = new List<ContatoModel>
        {
            new ContatoModel("Maria", "13 99157-8476", "maria@yahoo.com"),
            new ContatoModel("Carlos", "11 92368-2917", "carlos@yahoo.com"),
            new ContatoModel("João", "10 98468-9378", "joao@yahoo.com"),
            new ContatoModel("Davi", "9 99293-0979", "davi@yahoo.com"),
            new ContatoModel("Leonardo", "11 22394-9868", "leo@yahoo.com"),
            new ContatoModel("Pedro", "9 99238-9238", "pepe@yahoo.com")
        };
    }
}
