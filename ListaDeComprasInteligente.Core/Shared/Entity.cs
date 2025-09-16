namespace ListaDeComprasInteligente.Core.Shared
{
    public abstract class Entity
    {
        public Guid Id { get; protected set; }
        public DateTime CreatedAt { get; protected set; }
        public DateTime UpdatedAt { get; protected set; }
        public bool IsActive { get; protected set; }
        public bool IsRemoved { get; protected set; }

        protected Entity()
        {
            Id = Guid.NewGuid();
            var now = DateTime.UtcNow;
            CreatedAt = now;
            UpdatedAt = now;
            IsActive = true;
            IsRemoved = false;
        }
    }
}
