using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml.Linq;
using Microsoft.EntityFrameworkCore;
using Wander.Shared.Models;

public class QueryService
{
    private readonly ApplicationDbContext _context;

    public QueryService(ApplicationDbContext context)
    {
        _context = context;
    }

    // Executes INSERT, UPDATE, DELETE queries (returns rows affected)
    public async Task<int> RunNonSelectQueryAsync(FormattableString query)
    {
        return await _context.Database.ExecuteSqlInterpolatedAsync(query);
    }

    // Executes SELECT queries and returns a list of results
    public async Task<List<T>> RunSelectQueryAsync<T>(FormattableString query) where T : class
    {
        return await _context.Set<T>().FromSqlInterpolated(query).ToListAsync();
    }
}