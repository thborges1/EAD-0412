using EAD_0412;
Produto produto = new Produto();

bool escolha = true;

while (escolha)
{
    Console.WriteLine("Bem-Vindo\n1 - Cadastrar produto\n2 - Exibir produto\n3 - Exibir valor total em estoque\n4 - Sair ");
    string opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine("Insira o nome do Produto: ");
            produto.Nome = Console.ReadLine();

            Console.WriteLine("Insira o Preço do Produto: ");
            produto.Preco = double.Parse(Console.ReadLine());

            Console.WriteLine("Insira a Quantidade de Produtos: ");
            produto.Quantidade = int.Parse(Console.ReadLine());

            Console.WriteLine("Produto cadastrado com sucesso! :)");
            break;
        case "2":
            if (produto == null)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
            }
            else
            {
                Console.WriteLine("Dados do Produto");
                Console.WriteLine($"Nome: {produto.Nome}");
                Console.WriteLine($"Preço: R$ {produto.Preco}");
                Console.WriteLine($"Quantidade: {produto.Quantidade}");
            }
            break;
        case "3":
            if (produto == null)
            {
                Console.WriteLine("Nenhum produto cadastrado!");
            }
            else
            {
                Console.WriteLine($"Valor total em estoque: R$ {produto.ValorTotal()}");
            }
            break;
        case "4":
            Console.WriteLine("Saindo...");
            escolha = false;
            break;
        default:
            Console.WriteLine("Opção não está no Menu!");
            break;
    }
}