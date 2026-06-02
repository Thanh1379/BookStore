using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using BookStore.Models.Entities;
using BookStore.Service.Implementations;
using Microsoft.Extensions.Configuration;
using Moq;
using Xunit;

namespace BookStore.Tests
{
    public class TokenServiceTests
    {
        [Fact]
        public void CreateToken_ShouldReturnValidJwtToken_WithExpectedClaims()
        {
            // Arrange
            var mockConfig = new Mock<IConfiguration>();
            var mockSection = new Mock<IConfigurationSection>();
            
            // Setup mocked configuration values
            mockSection.Setup(s => s["Key"]).Returns("ThisIsAVerySecureSecretKeyForTestingPurposeOnly3102384032080885");
            mockSection.Setup(s => s["DurationInMinutes"]).Returns("60");
            
            mockConfig.Setup(c => c.GetSection("Jwt")).Returns(mockSection.Object);

            var tokenService = new TokenService(mockConfig.Object);

            var user = new User
            {
                Id = Guid.NewGuid().ToString(),
                Email = "test@example.com",
                Username = "testuser",
                UserRoles = new List<UserRole>
                {
                    new UserRole { Role = new Role { Name = "Admin" } },
                    new UserRole { Role = new Role { Name = "User" } }
                }
            };

            // Act
            var tokenString = tokenService.CreateToken(user);

            // Assert
            Assert.False(string.IsNullOrEmpty(tokenString));

            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(tokenString);

            // Assert the claims
            var subClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Sub) ?? jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.NameIdentifier);
            Assert.Equal(user.Id, subClaim?.Value);
            
            var emailClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == JwtRegisteredClaimNames.Email) ?? jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Email);
            Assert.Equal(user.Email, emailClaim?.Value);
            
            var nameClaim = jwtToken.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Name) ?? jwtToken.Claims.FirstOrDefault(c => c.Type == "unique_name");
            Assert.Equal(user.Username, nameClaim?.Value);
            
            // Assert the roles
            var roleClaims = jwtToken.Claims.Where(c => c.Type == ClaimTypes.Role || c.Type == "role").Select(c => c.Value).ToList();
            Assert.Contains("Admin", roleClaims);
            Assert.Contains("User", roleClaims);
            Assert.Equal(2, roleClaims.Count);

            // Assert expiration time is approximately 60 minutes from now
            var expirationTime = jwtToken.ValidTo;
            Assert.True((expirationTime - DateTime.UtcNow).TotalMinutes > 59);
            Assert.True((expirationTime - DateTime.UtcNow).TotalMinutes <= 60);
        }
    }
}
