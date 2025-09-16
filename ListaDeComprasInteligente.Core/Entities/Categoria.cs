using ListaDeComprasInteligente.Core.Shared;

namespace ListaDeComprasInteligente.Core.Entities
{
    public class Categoria: Entity
    {
        public string Descricao { get; private set; }

        private Categoria() { }
        public Categoria(string descricao)
        {
            if (string.IsNullOrWhiteSpace(descricao))
                throw new ArgumentException("A descrição da categoria não pode ser nula ou vazia.", nameof(descricao));

            Descricao = descricao;
        }

        public void Update(string novaDescricao)
        {
            if (string.IsNullOrWhiteSpace(novaDescricao))
                throw new ArgumentException("A nova descrição da categoria não pode ser nula ou vazia.", nameof(novaDescricao));

            Descricao = novaDescricao;
            UpdatedAt = DateTime.UtcNow;
        }

        public void Delete()
        {
            IsActive = false;
            IsRemoved = true;
            UpdatedAt = DateTime.UtcNow;
        }
    }
}

/*
 Estudo do Código (Pontos Importantes):

    public string Descricao { get; private set; }: A descrição pode ser lida por qualquer um (public get), 
    mas só pode ser alterada de dentro da própria classe Categoria (private set). Isso é a base do encapsulamento.

    Construtores: Temos dois. Um private vazio, que será usado pelo Entity Framework Core para construir o objeto 
    a partir do banco de dados, e um public que usamos no nosso código. O construtor público contém lógica de
    validação, garantindo que nenhuma categoria possa ser criada em um estado inválido (sem descrição).

    Métodos Update e Delete: Em vez de permitir que o código externo altere Descricao ou IsRemoved diretamente,
    nós criamos métodos que expressam a intenção de negócio. Isso torna nosso código mais legível e nos permite 
    centralizar a lógica, como a de sempre atualizar a data UpdatedAt quando uma alteração ocorre.
 */
