using Org.BouncyCastle.Asn1.Ocsp;
using System.Threading;

namespace Scratch_Catch.API.Controllers.Auth;
#pragma warning disable CS8604 // Possible null reference argument.

[Route("api/[controller]")]
[ApiController]
[EnableRateLimiting("fixed")]
public class AuthController (UserManager<User> userManager, RoleManager<Role> roleManager, IEmailPool EmaiPool, IEmailPanel EmaiPanel, ISender sender) : ControllerBase {

    [HttpPost, Route("loginStaff")]
    public async Task<IActionResult> LoginStaff ([FromBody] LoginRequest request) {
        if (IsValidEmail(request.Email)) {
            var (isValid, message) = DomainExists(request.Email);
            if (!isValid) {
                return BadRequest(new {
                    Message = message
                });
            } else {
                var user = await userManager.FindByEmailAsync(request.Email);
                if (user == null)
                    return NotFound(new {
                        Message = "User not found"
                    });
                if (!user.IsActive)
                    return BadRequest(new {
                        Message = "User not active"
                    });

                var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
                if (!passwordValid)
                    return Unauthorized(new { Message = "Invalid password" });

                Log.Logger.Information("User {username} Logged in", user.UserName);

                return Accepted(new {
                    Token = await CreateToken(user),
                });
            }
        } else {
            return BadRequest(new {
                Message = "Please enter the email in the correct format."
            });
        }
    }

    [HttpPost, Route("loginAdmin")]
    public async Task<IActionResult> LoginAdmin ([FromBody] LoginRequest request) {
        if (IsValidEmail(request.Email)) {
            var (isValid, message) = DomainExists(request.Email);
            if (!isValid) {
                return BadRequest(new {
                    Message = message
                });
            } else {
                var user = await userManager.FindByEmailAsync(request.Email);
                if (user == null)
                    return NotFound(new {
                        Message = "User not found"
                    });
                if (!user.IsActive)
                    return BadRequest(new {
                        Message = "User not active"
                    });
                if (user.IsAdmin) {

                    var passwordValid = await userManager.CheckPasswordAsync(user, request.Password);
                    if (!passwordValid)
                        return Unauthorized(new { Message = "Invalid password" });

                    Log.Logger.Information("Admin {username} Logged in", user.UserName);

                    return Accepted(new {
                        Token = await CreateToken(user),
                    });
                } else
                    return BadRequest(new {
                        Message = "You are Not Admin!!"
                    });
            }
        } else {
            return Unauthorized(new {
                Message = "This Email erly use"
            });
        }
    }

    [HttpPost, Route("Register")]
    public async Task<IActionResult> Register ([FromBody] RegisterRequest request) {
        if (IsValidEmail(request.Email)) {
            var (isValid, message) = DomainExists(request.Email);
            if (!isValid) {
                return BadRequest(new {
                    Message = message
                });
            } else {
                var previousCode = await EmaiPool.GetCode(request.Email);
                var previousDate = await EmaiPool.GetDate(request.Email);

                if (previousCode.HasValue && previousDate.HasValue) {
                    var remainingTime = (previousDate.Value - DateTime.Now.AddSeconds(-120)).TotalSeconds;
                    if (remainingTime > 0)
                        return Ok(new {
                            TimeLength = 120,
                            RemainingTime = (int)remainingTime
                        });
                }

                if (previousCode.HasValue)
                    await EmaiPool.RemoveCode(request.Email);
                if (previousDate.HasValue)
                    await EmaiPool.RemoveDate(request.Email);

                var user = await userManager.FindByEmailAsync(request.Email);
                if (user == null) {
                    user = new User {
                        UserName = request.Email,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        Email = request.Email,
                        EmailConfirmed = false,
                        IsActive = false,
                        IsAdmin = request.IsAdmin,
                    };

                    var res = await userManager.CreateAsync(user, request.Password);
                    if (!res.Succeeded)
                        return BadRequest(res.Errors.First().Description);
                    await sender.Send(new UpsertProfileCommand($"{request.FirstName} {request.LastName}", null, request.Email, request.IsAdmin));
                } else {
                    return BadRequest(new {
                        Message = "This Email erly use"
                    });
                }

                Random random = new();
                int code = random.Next(100000, 999999);

                if (!await EmaiPool.AddCode(request.Email, code)) {
                    await sender.Send(new RemoveProfileQuery(user.Email));
                    return BadRequest(new {
                        Message = "Please try again"
                    });
                }

                if (!await EmaiPool.AddDate(request.Email, DateTime.Now)) {
                    await sender.Send(new RemoveProfileQuery(user.Email));
                    return BadRequest(new {
                        Message = "Please try again"
                    });
                }

                string message_email = await EmaiPanel.SendEmail(request.Email, code);
                if (message_email == "Ok") {
                    return Ok(new {
                        TimeLength = 120,
                        RemainingTime = 120,
                        message_email,
                        Code = code
                    });
                } else {
                    await sender.Send(new RemoveProfileQuery(user.Email));
                    return BadRequest(new {
                        Message = message_email
                    });
                }
            }
        } else
            return BadRequest(new {
                Message = "Please enter the email in the correct format."
            });

    }

    [HttpPost, Route("RegisterBySp")]
    public async Task<IActionResult> RegisterBySp ([FromBody] RegisterRequest request) {
        string basePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "uploads", "Reports");
        if (IsValidEmail(request.Email)) {
            var (isValid, message) = DomainExists(request.Email);
            if (!isValid) {
                return BadRequest(new {
                    Message = message
                });
            } else {

                var user = await userManager.FindByEmailAsync(request.Email);
                if (user == null) {
                    user = new User {
                        UserName = request.Email,
                        FirstName = request.FirstName,
                        LastName = request.LastName,
                        Email = request.Email,
                        EmailConfirmed = true,
                        IsActive = true,
                        IsAdmin = request.IsAdmin,
                    };

                    var res = await userManager.CreateAsync(user, request.Password);
                    if (!res.Succeeded)
                        return BadRequest(res.Errors.First().Description);
                    await sender.Send(new UpsertProfileCommand($"{request.FirstName} {request.LastName}", null, request.Email, request.IsAdmin));
                } else {
                    return BadRequest(new {
                        Message = "This Email early use"
                    });
                }
                return Ok(new { M = "ok" });
            }
        } else
            return BadRequest(new {
                Message = "Please enter the email in the correct format."
            });

    }

    [HttpPost, Route("ValidateCode")]
    public async Task<IActionResult> ValidateCode ([FromBody] ValidateCodeRequest request, CancellationToken cancellationToken) {
        if (IsValidEmail(request.Email)) {
            var (isValid, message) = DomainExists(request.Email);
            if (!isValid) {
                return BadRequest(new {
                    Message = message
                });
            } else {
                var code = await EmaiPool.GetCode(request.Email);
                var date = await EmaiPool.GetDate(request.Email);
                if (code != request.Code)
                    return BadRequest(new {
                        Message = "Code is incorrect"
                    });
                if (date.HasValue && date.Value.AddMinutes(2) < DateTime.Now)
                    return BadRequest(new {
                        Message = "Code has expired"
                    });

                var user = await userManager.FindByEmailAsync(request.Email);
                if (user != null) {
                    user.EmailConfirmed = true;
                    user.IsActive = true;
                    var res = await userManager.UpdateAsync(user);
                    if (!res.Succeeded)
                        return BadRequest(res.Errors.First().Description);
                }
                await EmaiPool.RemoveCode(request.Email);
                await EmaiPool.RemoveDate(request.Email);
                return Ok(new {
                    Token = await CreateToken(user)
                });
            }
        } else
            return BadRequest(new {
                Message = "Please enter the email in the correct format."
            });
    }

    [HttpPut, Route("ForgotPassword")]
    public async Task<IActionResult> ForgotPassword ([FromBody] LoginRequest request, CancellationToken cancellationToken) {
        if (!(IsValidEmail(request.Email))) {
            return BadRequest(new {
                Message = "Please enter the email in the correct format."
            });
        }

        var previousCode = await EmaiPool.GetCode(request.Email);
        var previousDate = await EmaiPool.GetDate(request.Email);

        if (previousCode.HasValue && previousDate.HasValue) {
            var remainingTime = (previousDate.Value - DateTime.Now.AddSeconds(-120)).TotalSeconds;
            if (remainingTime > 0)
                return Ok(new {
                    TimeLength = 120,
                    RemainingTime = (int)remainingTime
                });
        }

        if (previousCode.HasValue)
            await EmaiPool.RemoveCode(request.Email);
        if (previousDate.HasValue)
            await EmaiPool.RemoveDate(request.Email);

        var user = await userManager.FindByEmailAsync(request.Email);
        if (user != null) {
            user.EmailConfirmed = false;
            user.IsActive = false;
        }

        var token = await userManager.GeneratePasswordResetTokenAsync(user);
        var passwordResult = await userManager.ResetPasswordAsync(user, token, request.Password);
        if (!passwordResult.Succeeded)
            return BadRequest(passwordResult.Errors.First().Description);

        var res = await userManager.UpdateAsync(user);

        if (!res.Succeeded)
            return BadRequest(res.Errors.First().Description);

        await sender.Send(new UpsertProfileCommand($"{user.FirstName} {user.LastName}", null, user.Email, user.IsAdmin));


        Random random = new();
        int code = random.Next(10000, 99999);

        if (!await EmaiPool.AddCode(request.Email, code)) {
            await sender.Send(new RemoveProfileQuery(user.Email));
            return BadRequest(new {
                Message = "Please try again"
            });
        }

        if (!await EmaiPool.AddDate(request.Email, DateTime.Now)) {
            await sender.Send(new RemoveProfileQuery(user.Email));
            return BadRequest(new {
                Message = "Please try again"
            });
        }

        string message_email = await EmaiPanel.SendEmail(request.Email, code);
        if (message_email == "Ok") {
            return Ok(new {
                TimeLength = 120,
                RemainingTime = 120,
                message_email,
                Code = code
            });
        } else {
            await sender.Send(new RemoveProfileQuery(user.Email));
            return BadRequest(new {
                Message = message_email
            });
        }
    }

    [HttpGet, Route("me"), Authorize]
    public async Task<IActionResult> Me (CancellationToken cancellationToken) {
        var username = HttpContext.User.Identity?.Name;
        if (!await ValidateUser(username)) {
            return Unauthorized();
        }
        var user = await userManager.FindByIdAsync(username);

        var query2 = new GetProfileByIdQuery(user.Email);
        var prof = await sender.Send(query2, cancellationToken);
        if (prof.IsFailure)
            return BadRequest(prof.Error);
        var cldata = new {

            prof.Value.FullName,
            prof.Value.Email,
            prof.Value.IsAdmin,
            prof.Value.Subscription,
            prof.Value.StartSubDate,
            EndSubDate = prof.Value.EndSubDate.ToString("yyyy-MM-dd"),
            prof.Value.Id,
            prof.Value.CreatedAt,
            prof.Value.UpdatedAt
        };
        return Ok(cldata);
    }

    [HttpPost, Route("AddSubscription")]
    public async Task<IActionResult> AddSubscription ([FromBody] SubscriptionRequest request, CancellationToken cancellationToken) {

        var command = new UpdateProfileCommand(request.Email, request.Subtime);

        var res = await sender.Send(command, cancellationToken);
        if (res.IsFailure)
            return BadRequest(res);
        return Ok(res);
    }

    private async Task<string> CreateToken (User user) {
        var signingCredential = GetSigningCredential();
        var claims = await GetClaims(user);
        var tokenOptions = GenerateTokenOptions(signingCredential, claims);

        return new JwtSecurityTokenHandler().WriteToken(tokenOptions);
    }

    private static JwtSecurityToken GenerateTokenOptions (SigningCredentials signingCredential, List<Claim> claims) {
        var expireTime = DateTime.Now.AddDays(Convert.ToDouble(JwtConfigs.JwtExpire));

        var token = new JwtSecurityToken(
            issuer: JwtConfigs.JwtIssuer,
            claims: claims,
            expires: expireTime,
            signingCredentials: signingCredential
        );

        return token;
    }

    private async Task<List<Claim>> GetClaims (User user) {
        var claims = new List<Claim>()
        {
                new(ClaimTypes.Name, user.Id.ToString())
            };

        if (user.IsAdmin)
            claims.Add(new Claim(ClaimTypes.Role, "Admin"));

        var permissionClaims = await CreatePermissionClaims(user);
        foreach (var claim in permissionClaims) {
            claims.Add(new Claim(claim, ""));
        }

        return claims;
    }

    private async Task<IList<string>> CreatePermissionClaims (User user) {
        var roleNames = await userManager.GetRolesAsync(user);
        var permissionClaims = new List<string>();

        foreach (var roleName in roleNames) {
            var rolePermissionClaims = await GetRolePermissions(roleName);

            foreach (var (name, policies) in rolePermissionClaims) {
                permissionClaims.AddRange(policies.Select(policy => Role.MakePolicy(name, policy)).ToList());
            }
        }

        return permissionClaims;
    }

    private static SigningCredentials GetSigningCredential () {
        var key = JwtConfigs.JwtKey;
        var secret = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));

        return new SigningCredentials(secret, SecurityAlgorithms.HmacSha256);
    }

    private async Task<Dictionary<PermissionNames, List<Policies>>> GetRolePermissions (string roleName) {
        var role = await roleManager.FindByNameAsync(roleName);
        var claims = await roleManager.GetClaimsAsync(role);
        var a = claims
            .GroupBy(
                c => EnumExtensions.Parse<PermissionNames>(c.Type.Split(Role.PermissionClaimSeparator)[0]),
                c => EnumExtensions.Parse<Policies>(c.Type.Split(Role.PermissionClaimSeparator)[1])
            )
            .ToDictionary(c => c.Key, c => c.ToList())!;
        return a;
    }
    private async Task<bool> ValidateUser (string username) {
        var user = await userManager.FindByIdAsync(username);
        return user != null;
    }
    private static bool IsValidEmail (string email) {
        string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
        return Regex.IsMatch(email, pattern);
    }
    private static (bool isTrue, string message) DomainExists (string email) {
        try {
            string domain = email.Split('@')[1];
            IPHostEntry host = Dns.GetHostEntry(domain);
            return (host.AddressList.Length > 0, "Domain is valid.");
        }
        catch (SocketException ex) {
            return (false, "DNS lookup failed: " + ex.Message);
        }
        catch (Exception ex) {
            return (false, "Unexpected error: " + ex.Message);
        }
    }
}
#pragma warning restore CS8604 // Possible null reference argument.