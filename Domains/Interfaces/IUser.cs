using Pioneersacademy.Domains.Dots.User;
using Pioneersacademy.Domains.Entities;

namespace Pioneersacademy.Domains.Interfaces;

public interface IUser
{
    void Add(AddUserRequest request);
    void Update(UpdateUserRequest request);
    void Delete(Guid id);
    UserInfo GetById(Guid id);
    List<UserInfo> GetAll(); 
    UserInfo Login(string emailAddress, string password);
}
