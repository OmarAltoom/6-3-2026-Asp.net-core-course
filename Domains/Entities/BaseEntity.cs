namespace Domains.Entities;

public class BaseEntity<T>
{
    public T Id { get; set; }
    public DateTime CreatedDate { get; set; }
    public bool IsDeleted { get; set; }
     
}
