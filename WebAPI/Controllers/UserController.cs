using System;
using System.Collections.Generic;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using DatabaseContext;
using DatabaseContext.Entities;
using Utils;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    public class UserController : ApiController
    {
        private readonly DBCon databaseContext;
        ResponseHandler responseHandler;

        public UserController()
        {
            databaseContext = new DBCon();
        }

        #region RegisterUser
        [HttpPost]
        [Route("User/Register")]
        public IHttpActionResult Register(User user)
        {
            if (user == null)
            {
                return BadRequest("Invalid Data");
            }
            else
            {
                var existingUser = databaseContext.Users.FirstOrDefault(x => x.UserName == user.UserName || x.Email == user.Email);
                if (existingUser != null)
                {
                    return BadRequest("User Already Exists");
                }
                else
                {
                    databaseContext.Users.Add(user);
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "Registered Successfully"
                    };
                    return Ok(responseHandler);
                }
            }
        }
        #endregion

        #region Login
        [HttpPost]
        [Route("User/Login")]
        public IHttpActionResult Login(Login login)
        {
            try
            {
                if (login.UserName == null || login.UserName == "" || login.Password == null || login.Password == "" )
                {
                    return BadRequest("Enter the Data Appropriately");
                }
                else
                {
                    var userIsRegistered = databaseContext.Users.FirstOrDefault(x => x.UserName == login.UserName && x.Password == login.Password);
                    
                    if (userIsRegistered == null)
                    {
                        responseHandler = new ResponseHandler
                        {
                            ResponseCode = (int)HttpStatusCode.BadRequest,
                            Message = "User Id or Password is wrong",
                            Data = null
                        };
                        return Json(responseHandler);
                    }
                    else
                    {
                        //int OTP = Utils.Utils.GetOTP(4);                      // While calling otp function we need to pass the length of OTP it means about which length we want to generate the OTP.

                        //string ToAddress = userIsRegistered.Email;
                        //string Subject = "OTP Verification";
                        //string Body = $"Kindly Enter this OTP To complete the Login Process: {OTP}";

                        //Utils.Utils.SendMail(Subject, Body, ToAddress);

                        responseHandler = new ResponseHandler
                        {
                            ResponseCode = (int)HttpStatusCode.OK,
                            Message = "Login Successful",
                            Data = userIsRegistered
                        };
                        return Ok(responseHandler);
                    }
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " +  ex.Message);
            }
        }
        #endregion

        #region GetUserDetails
        [HttpGet]
        [Route("User/GetUsers")]
        public IHttpActionResult GetUsers()
        {
            try
            {
                var users = databaseContext.Users.ToList();
                if (users.Count == 0)
                {
                    return BadRequest("Users are not Available");
                }
                else
                {
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "All users are Retrieved Successfully",
                        Data = users
                    };
                    var count = databaseContext.Users.Count();
                    return Ok(responseHandler);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " + ex.Message);
            }

        }
        #endregion

        #region GetUsersById 
        [HttpGet]
        [Route("User/GetUserById")]
        public IHttpActionResult GetUserById(int id)
        {
            try
            {
                var existingUser = databaseContext.Users.FirstOrDefault(x => x.Id == id);
                if (existingUser == null)
                {
                    return BadRequest("User does not exists");
                }
                else
                {
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "User Details are Retrieved",
                        Data = existingUser
                    };
                    return Ok(responseHandler);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " + ex.Message);
            }
        }
        #endregion

        #region UpdateUserProfile
        [HttpPut]
        [Route("User/UpdateUserProfile")]
        public IHttpActionResult UpdateUserProfile(int id, User user)
        {
            try
            {
                var userToBeUpdated = databaseContext.Users.FirstOrDefault(x => x.Id == id || x.UserName == user.UserName);
                if (userToBeUpdated == null)
                {
                    return BadRequest("User does not Exists");
                }
                else
                {
                    userToBeUpdated.Name = user.Name;
                    userToBeUpdated.Email = user.Email;
                    userToBeUpdated.UserName = user.UserName;
                    userToBeUpdated.Password = user.Password;
                    userToBeUpdated.Address = user.Address;
                    userToBeUpdated.PhoneNumber = user.PhoneNumber;
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "User Details Updated Successfully",
                        Data = userToBeUpdated
                    };
                    databaseContext.SaveChanges();
                    return Ok(responseHandler);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " + ex.Message);
            }
        }
        #endregion

        #region DeleteUserById
        [HttpDelete]
        [Route("User/DeleteUserById")]
        public IHttpActionResult DeleteUserById(int id)
        {
            try
            {
                var user = databaseContext.Users.FirstOrDefault(x => x.Id == id);
                if (user == null)
                {
                    return BadRequest("User does not Exists");
                }
                else
                {
                    databaseContext.Users.Remove(user);
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "User is deleted successfully",
                    };
                    return Ok(responseHandler);
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " + ex.Message);
            }
        }
        #endregion

        #region DeleteAllUsers
        [HttpDelete]
        [Route("User/DeleteAllUsers")]
        public IHttpActionResult DeleteAllUsers()
        {
            try
            {
                var users = databaseContext.Users.ToList();
                if (users.Count > 0)
                {
                    databaseContext.Users.RemoveRange(users);
                    databaseContext.SaveChanges();
                    responseHandler = new ResponseHandler
                    {
                        ResponseCode = (int)HttpStatusCode.OK,
                        Message = "All users are deleted Successfully"
                    };
                    return Ok(responseHandler);
                }
                else
                {
                    return BadRequest("Users are not present");
                }
            }
            catch (Exception ex)
            {
                return BadRequest("Exception Occurred: " + ex.Message);
            }

        }
        #endregion
    }
}
