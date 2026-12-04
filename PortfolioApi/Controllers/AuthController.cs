using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PortfolioApi.DTOs;

namespace PortfolioApi.Controllers;

[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    // Standaardrol voor nieuwe gebruikers.
    private const string GuestRole = "Gast";

    // Identity-services.
    private readonly UserManager<IdentityUser> _userManager;
    private readonly SignInManager<IdentityUser> _signInManager;
    private readonly ILogger<AuthController> _logger;

    // Constructor voor dependency injection van Identity-services.
    public AuthController(
        UserManager<IdentityUser> userManager,
        SignInManager<IdentityUser> signInManager,
        ILogger<AuthController> logger)
    {
        _userManager = userManager;
        _signInManager = signInManager;
        _logger = logger;
    }

    //aanmaken van een nieuw gebruikersaccount.
    [HttpPost("register")]
    public async Task<IActionResult> Register(
        [FromBody] RegisterRequest request)
    {
        //email klaarzetten
        var email = request.Email.Trim();

      //IdentityUser object
        var user = new IdentityUser
        {
            UserName = email,
            Email = email
        };



        //gebruikersaccount opslaan
        var createResult = await _userManager.CreateAsync(
            user,request.Password);


        //Registratiefouten afhandelen
        if (!createResult.Succeeded)
        {
            foreach (var error in createResult.Errors)
            {
                ModelState.AddModelError(error.Code, error.Description);
            }

            return ValidationProblem(ModelState);
        }


        //De Gast rol
        var roleResult = await _userManager.AddToRoleAsync(
            user,GuestRole);


        //mislukte roltoekenning
        if (!roleResult.Succeeded)
        {
            _logger.LogError(
                "Gast-rol kon niet worden toegekend.");

            // Onvolledig gebruikersaccount verwijderen.
            var deleteResult = await _userManager.DeleteAsync(user);

            // Resultaat van de verwijderactie controleren.
            if (!deleteResult.Succeeded)
            {
                _logger.LogError(
                    "Onvolledig gebruikersaccount kon niet worden verwijderd. Gebruikers-ID: {UserId}",
                    user.Id);
            }

            return Problem(
                detail: "De gebruikersrol kon niet worden ingesteld.",
                statusCode: StatusCodes.Status500InternalServerError);
        }


        //geslaagde registratie
        return StatusCode(
            StatusCodes.Status201Created,
            new { message = "Registratie geslaagd." });
    }


    //Aanmelden 
    [HttpPost("login")]
    public async Task<IActionResult> Login(
        [FromBody] LoginRequest request)
    {
        //bestaande gebruiker zoeken
        var email = request.Email.Trim();//Het emailadres voorbereiden
        var user = await _userManager.FindByEmailAsync(email);


        //user controle
        if (user is null)
        {
            return InvalidLogin();
        }


        //wachtwoord controleren en aanmelden
        var signInResult = await _signInManager.PasswordSignInAsync(
            user,
            request.Password,
            isPersistent: false,
            lockoutOnFailure: true);



        //aanmeldresultaat controle
        if (!signInResult.Succeeded)
        {
            return InvalidLogin();
        }



        //Geslaagde login
        return Ok(new { message = "Login geslaagd." });
    }


    // Gebruiker afmelden.
    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();

        return NoContent();
    }

    // Actuele gebruiker en rollen ophalen.
    [Authorize]
    [HttpGet("me")]
    public async Task<ActionResult<AuthResponse>> Me()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user is null || string.IsNullOrWhiteSpace(user.Email))
        {
            return Unauthorized();
        }

        var roles = await _userManager.GetRolesAsync(user);

        return Ok(new AuthResponse(
            user.Email,
            roles.ToArray()));
    }

    private IActionResult InvalidLogin()
    {
        return Unauthorized(new
        {
            message = "E-mailadres of wachtwoord is onjuist."
        });
    }
}