using CombinationApi.Data;
using CombinationApi.DTOs;
using CombinationApi.Models;
using CombinationApi.Services;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;

namespace CombinationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CombinationsController : ControllerBase
    {
        private readonly AppDbContext context;
        private readonly ICombinationService service;

        public CombinationsController(AppDbContext context, ICombinationService service)
        {
            this.context = context;
            this.service = service;
        }

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateCombinations([FromBody] CombinationRequest request)
        {
            var expandedItems = service.ExpandItems(request.Items);
            var combos = service.GetCombinations(expandedItems, request.Length);

            using var transaction = await context.Database.BeginTransactionAsync();
            try
            {
                var response = new Response
                {
                    InputItemsJson = JsonSerializer.Serialize(request.Items),
                    CombinationLength = request.Length
                };
                context.Responses.Add(response);
                await context.SaveChangesAsync();

                var expItems = expandedItems.Select(name => new ExpandedItem
                {
                    ResponseId = response.Id,
                    Name = name
                }).ToList();

                context.ExpandedItems.AddRange(expItems);
                await context.SaveChangesAsync();

                var combinations = combos.Select(combo => new Combination
                {
                    ResponseId = response.Id,
                    ItemsJson = JsonSerializer.Serialize(combo)
                }).ToList();

                context.Combinations.AddRange(combinations);
                await context.SaveChangesAsync();
                await transaction.CommitAsync();

                return Ok(new CombinationResponse
                {
                    Id = response.Id,
                    Combinations = combos
                });
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }
    }
}
