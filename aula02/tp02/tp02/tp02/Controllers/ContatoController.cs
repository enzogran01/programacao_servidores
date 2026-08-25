using DocumentValidator;
using Microsoft.AspNetCore.Mvc;


namespace tp02.Controllers
{
    public class ContatoController : Controller
    {
        private static List<ContatoModel> lista = new List<ContatoModel>();

        public ActionResult Index()
        {
            ContatoViewModel vm = new ContatoViewModel
            {
                ListaContatos = lista
            };
            try
            {
                if (System.IO.File.Exists("Dados.Txt"))
                {
                    lista = vm.ListaContatos = (List<ContatoModel>)Serializa.load("Dados.Txt");
                    string? maiorId = lista.Max(c => c.Id);
                    if (maiorId != null && maiorId != "")
                    {
                        try
                        {
                            ContatoModel.contador = int.Parse(maiorId) + 1;
                        }
                        catch (Exception)
                        {
                            throw;
                        }
                    }
                }
            }
            catch (Exception)
            {
                //
            }
            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(ContatoViewModel vm) // Atende o post do Form
        {
            try
            {
                DateTime dataAtual = DateTime.Now;
                DateTime cemAnos = dataAtual.AddYears(-100);
                bool isValid = CpfValidation.Validate(vm.NovoContato.CPF);


                // Validação de nome duplicado

                if (vm.NovoContato.Nome == "")
                {
                    ModelState.AddModelError("NovoContato.Nome", "Nome do contato não pode estar em branco.");
                }
                else if (vm.NovoContato.DataNascimento >= DateTime.Now || vm.NovoContato.DataNascimento <= cemAnos)
                {
                    ModelState.AddModelError("NovoContato.DataNascimento", "Data de nascimento fora dos padrões.");
                }
                else if (!isValid)
                {
                    ModelState.AddModelError("NovoContato.CPF", "CPF inválido.");
                }
                else if (vm.NovoContato.Celular.Length > 11 || vm.NovoContato.Celular.Length == 0)
                {
                    ModelState.AddModelError("NovoContato.Celular", "Celular fora dos padrões");
                }
                else
                {
                    ContatoModel procura = new ContatoModel("", vm.NovoContato.Nome, "", "", new DateTime(), "");

                    int indice = lista.BinarySearch(procura);

                    if (indice >= 0)
                    {
                        ModelState.AddModelError("NovoContato.Nome", $"Este nome, '{vm.NovoContato.Nome}' já está cadastrado.");
                    }
                    else
                    {
                        // Verifica se o email já existe na lista
                        bool emailExiste = lista.Any(c => c.Email.Equals(vm.NovoContato.Email, StringComparison.OrdinalIgnoreCase));

                        if (emailExiste)
                        {
                            ModelState.AddModelError("NovoContato.Email", $"Este email, '{vm.NovoContato.Email}' já está cadastrado.");
                        }
                        else
                        {
                            vm.NovoContato.Id = (ContatoModel.contador++).ToString("D4");
                            lista.Add(vm.NovoContato);
                            lista.Sort();
                            Serializa.save(lista, "Dados.txt");
                        }
                    }
                }

                // Atualiza a lista exibida
                vm.ListaContatos = lista;

                // Limpa o contato digitado apenas se não houve erro
                if (ModelState.IsValid)
                    vm.NovoContato = new ContatoModel();
            }
            catch (Exception)
            {
                //
            }

            return View(vm);
        }
    }



}
