using System.Text.Json.Serialization;
using MessagePack;

namespace tp02
{
    [MessagePackObject(AllowPrivate = true)]
    public class ContatoModel : IComparable<ContatoModel>
    {
        [Key(0)]
        public string Id { get; set; } = "";
        [Key(1)]
        public string Nome { get; set; } = "";
        [Key(2)]
        public string Email { get; set; } = "";
        [Key(3)]
        public string Celular { get; set; } = "";
        [Key(4)]
        public DateTime DataNascimento { get; set; } = new DateTime();
        [Key(5)]
        public string CPF { get; set; } = "";
        [IgnoreMember] // Para não confundir a serialização
        public string? IdBusca { get; set; } = "";
        [IgnoreMember]
        public string? CpfBusca { get; set; } = "";
        [IgnoreMember]
        public string? CelularBusca { get; set; } = "";


        public static int contador { get; set; } = 1;

        [SerializationConstructor]
        public ContatoModel(string id, string nome, string email, string celular, DateTime dataNascimento, string cpf)
        {
            Id = id;
            Nome = nome;
            Email = email;
            Celular = celular;
            DataNascimento = dataNascimento;
            CPF = cpf;
        }

        public ContatoModel()
        {
        }
        int IComparable<ContatoModel>.CompareTo(ContatoModel? other)
        {
            if (Id == null || other == null || other.Id == null) return 0;
            return Id.CompareTo(other.Id);
        }
    }
    public class ContatoViewModel
    {
        public ContatoModel NovoContato { get; set; } = new ContatoModel();
        public List<ContatoModel> ListaContatos { get; set; } = new List<ContatoModel>();
        public String selecaoId { get; set; } = "0000";
    }

}