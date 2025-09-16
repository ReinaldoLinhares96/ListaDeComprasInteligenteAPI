using ListaDeComprasInteligente.Core.Shared;

namespace ListaDeComprasInteligente.Core.Entities
{
    public class Produto: Entity
    {
        public string Nome { get; private set; }
        public int QuantidadeIdealMes { get; private set; }
        public int QuantidadeEmEstoque { get; private set; }
        public Guid CategoriaId { get; private set; }
        public virtual Categoria Categoria { get; private set; }
        private Produto() { }
        public Produto(string nome, int quantidadeIdealMes, Guid categoriaId)
        {
            if (string.IsNullOrWhiteSpace(nome))
                throw new ArgumentException("O nome do produto não pode ser nulo ou vazio.", nameof(nome));
            if (quantidadeIdealMes < 0)
                throw new ArgumentOutOfRangeException(nameof(quantidadeIdealMes), "A quantidade ideal por mês não pode ser negativa.");
  
            Nome = nome;
            QuantidadeIdealMes = quantidadeIdealMes;
            CategoriaId = categoriaId;
        }

        public void Update(string novoNome, int novaQuantidadeIdealMes, Guid novaCategoriaId)
        {             
            if (string.IsNullOrWhiteSpace(novoNome))
                throw new ArgumentException("O nome do produto não pode ser nulo ou vazio.", nameof(novoNome));
            if (novaQuantidadeIdealMes < 0)
                throw new ArgumentOutOfRangeException(nameof(novaQuantidadeIdealMes), "A quantidade ideal por mês não pode ser negativa.");

            Nome = novoNome;
            QuantidadeIdealMes = novaQuantidadeIdealMes;
            CategoriaId = novaCategoriaId;
            UpdatedAt = DateTime.UtcNow;
        }

        public void UpdateStock(int novaQuantidadeEmEstoque)
        {
            if (novaQuantidadeEmEstoque < 0)
                throw new ArgumentOutOfRangeException(nameof(novaQuantidadeEmEstoque), "A quantidade em estoque não pode ser negativa.");
            QuantidadeEmEstoque = novaQuantidadeEmEstoque;
            UpdatedAt = DateTime.UtcNow;
        }

    }
}

/*
 Estudo do Código (Pontos Importantes):

    Propriedades de Navegação: A linha public virtual Categoria Categoria { get; private set; } é uma "Propriedade de Navegação".
    Ela não existirá como uma coluna no banco de dados, mas o Entity Framework a usará para carregar a Categoria completa 
    associada a este Produto, facilitando nossas consultas.

    Regras de Negócio: Assim como em Categoria, o construtor e os métodos Update contêm validações 
    (ex: quantidades não podem ser negativas), protegendo a integridade dos nossos dados desde o momento da criação.

    Intenção Clara: Métodos como UpdateStock e UpdateDetails são muito mais claros sobre o que estão fazendo do que
    se simplesmente tivéssemos setters públicos para cada propriedade.
*/
