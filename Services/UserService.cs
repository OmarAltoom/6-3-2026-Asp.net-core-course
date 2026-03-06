using Mapster;
using Pioneersacademy.Domains.Dots.User;
using Pioneersacademy.Domains.Entities;
using Pioneersacademy.Domains.Enums;
using Pioneersacademy.Domains.Interfaces;

namespace Pioneersacademy.Services;

public class UserService : IUser
{
    private readonly List<UserInfo> _users;

    public UserService()
    {
        if (_users == null)
        {
            _users = new List<UserInfo>();
        }
    }


    /// <summary>
    /// This method adds a new user to the system
    /// </summary>
    /// <param name="request">The request parameter - AddUserRequest</param>
    public void Add(AddUserRequest request)
    {
        try
        {

            var isEmailExist = _users.Any(q => q.EmailAddress == request.EmailAddress && !q.IsDeleted); 
            if (!isEmailExist)
            {
                var result = request.Adapt<UserInfo>();

                result.Id = Guid.NewGuid();
                result.Password = Pioneersacademy.Infrastractures.EncryptionHandler.Hash(request.Password);
                result.UserType = UserTypeEnum.User;
                _users.Add(result); 
            } 
        }
        catch (Exception)
        {
            throw;
        }
    }

    /// <summary>
    /// This method to Delete user
    /// </summary>
    /// <param name="id">set Guid Id</param>
    public void Delete(Guid id)
    {
        try
        {
            var user = GetById(id);
            if (user != null)
            {
                user.IsDeleted = true;
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    /// <summary>
    /// This method to get all users
    /// </summary>
    /// <returns>return all users list</returns>
    public List<UserInfo> GetAll()
    {
        try
        {
            var users = _users.Where(q => !q.IsDeleted)
                    .OrderByDescending(q => q.CreatedDate)
                    .ToList();
            return users;
        }
        catch (Exception)
        {

            throw;
        }
    }

    /// <summary>
    /// To get user info object by id
    /// </summary>
    /// <param name="id">set Guid Id</param>
    /// <returns>return user info object otherwise return null</returns>
    public UserInfo GetById(Guid id)
    {
        try
        {
            var user = _users.Find(q => q.Id == id);
            if (user != null)
            {
                return user;
            }
            throw new Exception("User not found.");
        }
        catch (Exception)
        {

            throw;
        }
    }

    /// <summary>
    /// Authenticates a user with the specified email address and password, returning user information upon successful
    /// login.
    /// </summary>
    /// <param name="emailAddress">The email address of the user attempting to log in. This must be a valid email format.</param>
    /// <param name="password">The password associated with the specified email address. This must not be null or empty.</param>
    /// <returns>Returns a UserInfo object containing the details of the authenticated user. Returns null if authentication
    /// fails.</returns>
    public UserInfo Login(string emailAddress, string password)
    {
        try
        {
            var userInfo = _users.Where(q => q.EmailAddress == emailAddress && !q.IsDeleted)
                .FirstOrDefault();

            if (userInfo != null)
            {
                var isValidPassword = Infrastractures.EncryptionHandler
                    .Verify(password, userInfo.Password);

                if (isValidPassword)
                {
                    return userInfo;
                }
                else
                {
                    throw new Exception("Invalid password.");
                }
            }
            else
            {
                throw new Exception("User not found.");
            }
        }
        catch (Exception)
        {
            throw;
        }
    }

    /// <summary>
    /// This method to update user info by id, if the user not found it will throw exception
    /// </summary>
    /// <param name="newData">set user object data</param>
    public void Update(UpdateUserRequest newData)
    {
        try
        {
            var oldData = GetById(newData.Id);
            if (oldData != null)
            {
                oldData.FullName = newData.FullName;
                oldData.PhoneNumber = newData.PhoneNumber;
                oldData.Address = newData.Address;
                oldData.EmailAddress = newData.EmailAddress;
            }
            else
            {
                throw new Exception("User not found.");
            }
        }
        catch (Exception)
        { 
            throw;
        }
    }
}
