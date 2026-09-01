using DocumentValidator;
using Microsoft.AspNetCore.Mvc;


namespace tp02.Controllers
{
    public class ContatoController : Controller
    {
        private static List<ContatoModel> lista = new List<ContatoModel>();

        public ActionResult Ordena(string nome)
        {
            HttpContext.Session.SetString("ordena", nome); // Coloca na "sessão" "ordena" o texto recebido no ‘nome’
            Ordenar();
            return RedirectToAction("Index");
        }
        public void Ordenar()
        {
            String? nome = HttpContext.Session.GetString("ordena");
            if (nome == null)
            {
                return;
            }
            switch (nome)
            {
                case "nome": lista = lista.OrderBy(x => x.Nome).ToList(); break;
                case "email": lista = lista.OrderBy(x => x.Email).ToList(); break;
                case "id": lista = lista.OrderBy(x => x.Id).ToList(); break;
                case "data": lista = lista.OrderBy(x => x.DataNascimento).ToList(); break;
                case "cpf": lista = lista.OrderBy(x => x.CPF).ToList(); break;
            }
        }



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

            Ordenar();
            vm.ListaContatos = lista;

            return View(vm);
        }

        [HttpPost]
        public ActionResult Index(ContatoViewModel vm) // Atende o post do Form
        {
            try
            {
                if (!String.IsNullOrWhiteSpace(vm.NovoContato.IdBusca))
                {
                    ModelState.Clear();

                    vm.selecaoId = int.Parse("0" + vm.NovoContato.IdBusca).ToString("D4");
                    vm.ListaContatos = lista;
                    bool existe = lista.Any(x => x.Id == vm.selecaoId);
                    if (!existe)
                    {
                        TempData["ErrosModal"] = "Nenhum contato encontrado com este ID !";
                    }
                    vm.NovoContato.IdBusca = "";
                    return View(vm);
                }
                if (!String.IsNullOrWhiteSpace(vm.NovoContato.CpfBusca))
                {
                    ModelState.Clear();
                    vm.ListaContatos = lista;
                    bool isValidCpf = CpfValidation.Validate(vm.NovoContato.CpfBusca);
                    if (!isValidCpf)
                    {
                        TempData["ErrosModal"] = "CPF inválido para busca!";
                    }
                    else
                    {
                        var contatoEncontrado = lista.FirstOrDefault(c => c.CPF == vm.NovoContato.CpfBusca);
                        if (contatoEncontrado == null)
                        {
                            TempData["ErrosModal"] = "Nenhum contato encontrado com este CPF!";
                        }
                        else
                        {
                            vm.selecaoId = contatoEncontrado.Id;
                        }
                    }
                    vm.NovoContato.CpfBusca = "";
                    return View(vm);
                }
                if (!String.IsNullOrWhiteSpace(vm.NovoContato.CelularBusca))
                {
                    ModelState.Clear();
                    vm.ListaContatos = lista;
                    var contatoEncontrado = lista.FirstOrDefault(c => c.Celular == vm.NovoContato.CelularBusca);
                    if (contatoEncontrado == null)
                    {
                        TempData["ErrosModal"] = "Nenhum contato encontrado com este Celular!";
                    }
                    else
                    {
                        vm.selecaoId = contatoEncontrado.Id;
                    }
                    vm.NovoContato.CelularBusca = "";
                    return View(vm);
                }

                DateTime dataAtual = DateTime.Now;
                DateTime cemAnos = dataAtual.AddYears(-100);

                bool isValid = CpfValidation.Validate(vm.NovoContato.CPF ?? "");

                // Validação de nome duplicado

                if (string.IsNullOrWhiteSpace(vm.NovoContato.Nome))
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
                // 4. ALTERAÇÃO CIRÚRGICA: Adicionar verificação de null antes de olhar o .Length
                else if (vm.NovoContato.Celular == null || vm.NovoContato.Celular.Length > 11 || vm.NovoContato.Celular.Length == 0)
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
