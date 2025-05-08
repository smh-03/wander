using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;
using System.Xml.Linq;
using AntDesign;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using Wander.Client.Classes;
using Wander.Shared.Models;
using static Wander.Client.Pages.MapPage;
using Microsoft.AspNetCore;
using Newtonsoft.Json;
using Microsoft.AspNetCore.Mvc;
using System.Text;
using static Azure.Core.HttpHeader;

public class QueryController
{
    private readonly ApplicationDbContext _context;

    public QueryController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Executes INSERT, UPDATE, DELETE queries (returns rows affected)
    public async Task<int> RunNonSelectQueryAsync(FormattableString query)
    {
        return await _context.Database.ExecuteSqlInterpolatedAsync(query);
    }

    // Executes SELECT queries and returns a list of results
    public async Task<List<User>> RunSelectUserByNameAsync(string name)
    {
        return await _context.Users.FromSqlInterpolated(
            $"SELECT * FROM Users AS u WHERE u.Username = {name}").ToListAsync();
    }

    // Executes SELECT queries and returns a list of results
    public async Task<List<User>> RunSelectUserByIDAsync(int userid)
    {
        return await _context.Users.FromSqlInterpolated(
            $"SELECT * FROM Users AS u WHERE u.UserID = {userid}").ToListAsync();
    }

    // Executes a SELECT query to get the UserPoint
    public async Task<List<UserPoint>> GetUserPointAsync()
    {
        return await _context.UserPoints.FromSqlInterpolated(
            $"SELECT p.UserID, p.PointID, ST_AsGeoJSON(ST_Transform(p.Waypoint, 4326)) as Waypoint, p.PointName FROM UserPoints as p;").ToListAsync();
    }   

    // Executes an INSERT query to add a new UserPoint
    public async Task<int> AddUserPointAsync(UserPoint newPoint)
    {
        return await _context.Database.ExecuteSqlInterpolatedAsync(
            $"INSERT INTO UserPoints (UserID, Waypoint, PointName) VALUES ({newPoint.UserID}, ST_SetSRID(ST_GeomFromGeoJSON({newPoint.Waypoint}), 4326), {newPoint.PointName})");
    }

    // Executes a SELECT query to get trail names
    public async Task<List<Trail>> GetTrailsAsync()
    {
        return await _context.Database.SqlQueryRaw<Trail>(
            $"SELECT TrailID, TrailName, TrailLength, ST_AsGeoJSON(ST_Transform(TrailHead, 4326)) as TrailHead FROM Trails ORDER BY TrailID").ToListAsync();
    }

    // Executes a SELECT query to get the trail segment
    public async Task<List<TrailSegment>> GetTrailSegmentAsync()
    {
        return await _context.TrailSegments.FromSqlInterpolated(
            $"SELECT p.TrailID, p.SegmentID, p.Distance, ST_AsGeoJSON(ST_Transform(p.SegmentPath,4326)) as SegmentPath FROM planet_osm_line as p;"
        ).ToListAsync();
    }

    // Executes a SELECT query to get the trail segment within the bounding box
    public async Task<List<TrailSegment>> GetTrailSegmentsBoundedAsync(
        double sw_lng, double sw_lat, double ne_lng, double ne_lat)
    {
        return await _context.TrailSegments.FromSqlInterpolated(@$"SELECT p.TrailID, p.SegmentID, p.Distance, 
            ST_AsGeoJSON(ST_Transform(p.SegmentPath, 4326)) AS SegmentPath
            FROM TrailSegments AS p
            WHERE trailid < 228716 AND ST_Transform(p.SegmentPath, 3857) &&
            ST_Transform(ST_MakeEnvelope({sw_lng}, {sw_lat}, {ne_lng}, {ne_lat}, 4326), 3857);"
            ).ToListAsync();
    }

    // used for getting a bunch of names based on trailids
    public async Task<Dictionary<int, string?>> GetTrailNamesFromIds(List<int> trailIds)
    {
        try
        {
            string idList = string.Join(", ", trailIds);
            Console.WriteLine(idList);

            // Execute the raw SQL query and fetch all columns
            var result = await _context.Database.SqlQueryRaw<Trail>($@"
            SELECT TrailID, TrailName, TrailLength, ST_AsGeoJSON(ST_Transform(TrailHead, 4326)) as TrailHead
            FROM trails
            WHERE trailid IN (" + idList + ")").ToListAsync();

            // Manually build the dictionary
            var trailDictionary = new Dictionary<int, string?>();
            foreach (var trail in result)
            {
                trailDictionary[trail.TrailID] = trail.TrailName ?? "Unknown";
            }

            return trailDictionary;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database error in GetTrailNamesFromIds: {ex.Message}");

            // For debugging, let's examine the EF Core generated SQL if possible
            if (ex.InnerException != null)
            {
                Console.WriteLine($"Inner exception: {ex.InnerException.Message}");
            }

            throw; // Re-throw to let the controller handle it
        }
    }

    // Executes a SELECT query to get the trail segment that crosses a given segment
    public async Task<List<TrailSegment>> GetCrossingTrailSegmentsAsync(string wayId)
    {
        return await _context.TrailSegments.FromSqlInterpolated(
            $"SELECT p.TrailID, p.SegmentID, p.Distance, ST_AsGeoJSON(ST_Transform(p.SegmentPath, 4326)) AS SegmentPath FROM TrailSegments AS p WHERE ST_Crosses(ST_Transform(p.SegmentPath, 4326), ST_Transform((SELECT SegmentPath FROM TrailSegments WHERE SegmentID = {wayId}), 4326));"
        ).ToListAsync();
    }

    // Executes a SELECT query to get the trail segment that have the given id
    public async Task<List<TrailSegment>> GetPlotSegmentsAsync(int plotId)
    {
        return await _context.TrailSegments.FromSqlInterpolated(@$"SELECT p.TrailID, p.SegmentID, p.Distance, 
	    ST_AsGeoJSON(ST_Transform(p.SegmentPath, 4326)) AS SegmentPath
	    FROM TrailSegments AS p
	    WHERE trailid = {plotId};"
        ).ToListAsync();
    }

    //Executes an INSERT query to add a brand new trail
    public async Task<int> PostNewPlot(TrailRequest request)
    {
        // Insert trail
        await _context.Database.ExecuteSqlInterpolatedAsync($@"
        INSERT INTO Trails (TrailName, TrailLength, TrailHead) 
        VALUES ({request.trail.TrailName}, 0, ST_SetSRID(ST_GeomFromGeoJSON({request.trail.TrailHead}), 4326));");

        // Retrieve the TrailID
        var trail = await _context.Trails.FromSqlInterpolated(
            $"SELECT t.TrailID, t.TrailName, t.TrailLength, ST_AsGeoJSON(ST_Transform(t.TrailHead, 4326)) as TrailHead FROM Trails as t WHERE t.TrailName = {request.trail.TrailName}").ToListAsync();

        // Get the largest (newest) TrailID with this name
        int trailid = trail.Max(ts => ts.TrailID);

        if (trailid == 0)
        {
            throw new Exception("Failed to retrieve TrailID.");
        }

        // Insert into UserTrails
        await _context.Database.ExecuteSqlInterpolatedAsync($@"
        INSERT INTO UserTrails (UserID, TrailID) 
        VALUES ({request.userid}, {trailid});");


        for (int i = 0; i < request.way.Count; ++i)
        {
            string geojson = request.way[i].SegmentPath;

            await _context.Database.ExecuteSqlInterpolatedAsync($@"
            INSERT INTO TrailSegments (TrailID, Distance, SegmentPath)
            VALUES (
            {trailid}, 
            ST_Length(
        CASE 
            WHEN jsonb_typeof(({geojson}::jsonb)) = 'object' AND ({geojson}::jsonb) ? 'type' AND ({geojson}::jsonb)->>'type' = 'Feature' 
            THEN ST_SetSRID(ST_GeomFromGeoJSON(({geojson}::jsonb)->'geometry'), 4326)::geography
            ELSE ST_SetSRID(ST_GeomFromGeoJSON({geojson}), 4326)::geography
        END
            ),
        CASE 
            WHEN jsonb_typeof(({geojson}::jsonb)) = 'object' AND ({geojson}::jsonb) ? 'type' AND ({geojson}::jsonb)->>'type' = 'Feature' 
            THEN ST_SetSRID(ST_GeomFromGeoJSON(({geojson}::jsonb)->'geometry'), 4326)
            ELSE ST_SetSRID(ST_GeomFromGeoJSON({geojson}), 4326)
        END
            )
        ");
        }

        List<TrailSegment> newSegments = await _context.TrailSegments.FromSqlInterpolated(@$"
                        SELECT TrailID, SegmentID, Distance, ST_AsGeoJSON(ST_Transform(SegmentPath, 4326)) AS SegmentPath FROM TrailSegments WHERE TrailID = {trailid};").ToListAsync();

        var totallength = newSegments.Sum(ln => ln.Distance);

        return await _context.Database.ExecuteSqlInterpolatedAsync($"UPDATE Trails SET TrailLength = {totallength} WHERE TrailID = {trailid};");
    }

    public async Task<List<TrailDto>> GetUserTrails(int userid)
    {
        var usertrail = await _context.UserTrails.FromSqlInterpolated($"SELECT UserID, TrailID FROM UserTrails WHERE UserID = {userid};").ToListAsync();

        List<TrailDto> trails = new List<TrailDto>();

        for(int i = 0; i < usertrail.Count(); ++i)
        {
            var trail = await _context.Trails.FromSqlInterpolated($@"
                SELECT TrailID, TrailName, TrailLength, ST_AsGeoJSON(ST_Transform(TrailHead, 4326)) as TrailHead 
                FROM Trails WHERE TrailID = {usertrail[i].TrailID};").ToListAsync();

            trails.Add(new TrailDto
            {
                TrailID = trail[0].TrailID,
                TrailName = trail[0].TrailName,
                TrailLength = trail[0].TrailLength,
            });
        }

        return trails;
    }

    public async Task<string> GetTrailName(int userid, int trailid)
    {
        var name = await _context.Trails.FromSqlInterpolated($@"SELECT TrailName FROM Trails 
            WHERE TrailID = {trailid};").ToListAsync();

        return name[0].TrailName;
    }
    public async Task<int> RenameTrail(int trailid, string name)
    {
        return await _context.Database.ExecuteSqlInterpolatedAsync($@"UPDATE Trails
                SET TrailName = {name}
                WHERE TrailID = {trailid};");
    }

    public async Task<int> DeleteTrail(int trailid, int userid)
    {
        //Public trails end at 228715, so if it is greater than that we need to FULLY delete that data
        //from the database, since it was user created
        if (trailid > 228715)
        {
            await _context.Database.ExecuteSqlInterpolatedAsync($@"DELETE FROM TrailSegments
                WHERE TrailID = {trailid};");

            return await _context.Database.ExecuteSqlInterpolatedAsync($@"DELETE FROM Trails
                WHERE TrailID = {trailid};");
        }
        //If the trailid is lower than 228715 that means it is a public trail and we do not want to 
        //actually remove it, just remove it from the current users saved trails
        else
        {
            return await _context.Database.ExecuteSqlInterpolatedAsync($@"DELETE FROM UserTrails
                WHERE TrailID = {trailid} AND UserID = {userid};");
        }
    }

    public async Task<Trail> GetTrail(int trailid)
    {
        var trail = await _context.Trails.FromSqlInterpolated($@"SELECT TrailID, TrailName, TrailLength, 
            ST_AsGeoJSON(ST_Transform(TrailHead, 4326)) as TrailHead FROM Trails WHERE TrailID = {trailid}").ToListAsync();

        return trail[0];
    }

    public async Task EditTrail(int trailid, TrailRequest request)
    {
        await _context.Database.ExecuteSqlInterpolatedAsync($@"DELETE FROM TrailSegments
            WHERE TrailID = {trailid};");

        for (int i = 0; i < request.way.Count; ++i)
        {
            string geojson = request.way[i].SegmentPath;

            await _context.Database.ExecuteSqlInterpolatedAsync($@"
            INSERT INTO TrailSegments (TrailID, Distance, SegmentPath)
            VALUES (
            {trailid}, 
            ST_Length(
        CASE 
            WHEN jsonb_typeof(({geojson}::jsonb)) = 'object' AND ({geojson}::jsonb) ? 'type' AND ({geojson}::jsonb)->>'type' = 'Feature' 
            THEN ST_SetSRID(ST_GeomFromGeoJSON(({geojson}::jsonb)->'geometry'), 4326)::geography
            ELSE ST_SetSRID(ST_GeomFromGeoJSON({geojson}), 4326)::geography
        END
            ),
        CASE 
            WHEN jsonb_typeof(({geojson}::jsonb)) = 'object' AND ({geojson}::jsonb) ? 'type' AND ({geojson}::jsonb)->>'type' = 'Feature' 
            THEN ST_SetSRID(ST_GeomFromGeoJSON(({geojson}::jsonb)->'geometry'), 4326)
            ELSE ST_SetSRID(ST_GeomFromGeoJSON({geojson}), 4326)
        END
            )
        ");
        }
    }

    public async Task<List<Trail>> SearchTrailsAsync(
        string? name,
        double? minLen,
        double? maxLen,
        double? distanceKm,
        double? lat,
        double? lng)
    {
        name ??= "";
        minLen ??= 0;
        maxLen ??= 9999999;
        var likeName = $"%{name}%";
        if (distanceKm.HasValue && lat.HasValue && lng.HasValue)
        {
            var distanceMeters = distanceKm.Value * 1000;
            return await _context.Trails.FromSqlInterpolated($@"
        SELECT 
            trailid, 
            trailname,  
            traillength, 
            ST_AsGeoJSON(trailhead) AS trailhead
        FROM trails
        WHERE trailid < 228716
          AND trailname ILIKE {likeName}
          AND traillength >= {minLen}
          AND traillength <= {maxLen}
          AND ST_DWithin(
              geography(trailhead),
              geography(ST_SetSRID(ST_MakePoint({lng.Value}, {lat.Value}), 4326)),
              {distanceMeters}
          )").ToListAsync();
        }
        else
        {
            return await _context.Trails.FromSqlInterpolated($@"
            SELECT 
                trailid, 
                trailname,  
                traillength, 
                ST_AsGeoJSON(trailhead) AS trailhead
            FROM trails
            WHERE trailid < 228716
              AND trailname ILIKE {likeName}
              AND traillength >= {minLen}
              AND traillength <= {maxLen}").ToListAsync();
        }
    }

    public async Task<List<SessionToken>> ValidateSession(int user, string token)
    {
        return await _context.SessionTokens.FromSqlInterpolated($@"
        SELECT * 
        FROM sessiontokens
        WHERE userid = {user}
        AND token ILIKE {'%' + token + '%'}
        ").ToListAsync();
    }

    public async Task<List<SessionToken>> CheckTokenUnique(string token)
    {
        return await _context.SessionTokens.FromSqlInterpolated($@"
        SELECT * 
        FROM sessiontokens
        WHERE token ILIKE {'%' + token + '%'}
        ").ToListAsync();
    }


}