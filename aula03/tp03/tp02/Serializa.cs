using MessagePack;
using System.Text;

namespace tp02
{
    public class Serializa
    {
        public static void save(List<ContatoModel> lista, string arquivo)
        {
            if (lista == null || lista.Count == 0) return;

            try
            {
                byte[] bytes = MessagePackSerializer.Serialize(lista);
                File.WriteAllBytes(arquivo, bytes);
            }
            catch
            {
                return;
            }
        }
        public static List<ContatoModel> load(string arquivo)
        {
            try
            {
                if (!File.Exists(arquivo)) { return new List<ContatoModel>(); }

                byte[] bytes = File.ReadAllBytes(arquivo);

                string texto = Encoding.UTF8.GetString(bytes);

                if (bytes.Length == 0) { return new List<ContatoModel>(); }

                List<ContatoModel> lista = MessagePackSerializer.Deserialize<List<ContatoModel>>(bytes);
                return lista;
            }
            catch
            {
                return new List<ContatoModel>(); ;
            }
        }

    }
}
