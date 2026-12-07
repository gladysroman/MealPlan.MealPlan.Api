using MealPlan.MealPlan.Application.Meals;
using MealPlan.MealPlan.Domain.Entities;
using MealPlan.MealPlan.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace MealPlan.MealPlan.Repository;

public class MealRepository(MealPlanDbContext dbContext) : IMealRepository
{
    public Task<List<Meal>> GetAllAsync(CancellationToken cancellationToken) =>
        dbContext.Meals.AsNoTracking().ToListAsync(cancellationToken);

    public Task<Meal?> GetByMealIdAsync(string mealId, CancellationToken cancellationToken) =>
        dbContext.Meals.AsNoTracking()
            .FirstOrDefaultAsync(m => m.MealId == mealId, cancellationToken);

    public Task<Meal?> GetByMealIdAndUserIdAsync(string mealId, string userId, CancellationToken cancellationToken) =>
        dbContext.Meals.AsNoTracking()
            .FirstOrDefaultAsync(m => m.MealId == mealId && m.UserId == userId, cancellationToken);

    public Task<List<Meal>> GetByUserIdAsync(string userId, CancellationToken cancellationToken) =>
        dbContext.Meals.AsNoTracking()
            .Where(m => m.UserId == userId)
            .ToListAsync(cancellationToken);

    public Task<Meal> AddAsync(Meal meal, CancellationToken cancellationToken)
    {
        dbContext.Meals.Add(meal);
        return Task.FromResult(meal);
    }

    public Task<Meal> UpdateAsync(Meal meal, CancellationToken cancellationToken)
    {
        dbContext.Meals.Update(meal);
        return Task.FromResult(meal);
    }

    public async Task<bool> DeleteAsync(string mealId, CancellationToken cancellationToken)
    {
        var meal = await dbContext.Meals.FirstOrDefaultAsync(m => m.MealId == mealId, cancellationToken);
        if (meal is null)
        {
            return false;
        }

        dbContext.Meals.Remove(meal);
        return true;
    }
}
