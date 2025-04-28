from asyncio.windows_events import NULL
from email.mime import base
from gettext import find
from time import sleep
import psycopg2
import requests
import json

from shapely import wkb

conn = psycopg2.connect(database="osm",
                        host="localhost",
                        user="postgres",
                        password="W4ND3r!",
                        port="5432")

def find_nth(haystack: str, needle: str, n: int) -> int:
    start = haystack.find(needle)
    while start >= 0 and n > 1:
        start = haystack.find(needle, start+len(needle))
        n -= 1
    return start

cursor = conn.cursor()
cursor.execute("SELECT MAX(trailid) FROM public.trailsegments;")
maxTrail = cursor.fetchone()[0] + 1
querycount = 0

for trail in range(1, maxTrail) :
    cursor.execute("SELECT COUNT(segmentpath) FROM public.trailsegments WHERE trailid=" + str(trail) + ";")
    segmentCount = cursor.fetchall()
    print(segmentCount)
    
    for segment in range(1, segmentCount[0][0]+1) :
        cursor.execute("SELECT ST_Transform(segmentpath, 4326) FROM public.trailsegments WHERE trailid=" + str(trail) + " AND segmentid=" + str(segment) + ";")  # one geometry
        geom = wkb.loads(cursor.fetchone()[0], hex=True)
        coordarray = geom.coords[:]  # [(x1, y1), (x2, y2)]
        
        cursor.execute("SELECT elevationpath FROM public.elevations WHERE trailid=" + str(trail) + " AND segmentid=" + str(segment) + ";")

        try :
            segelevations = cursor.fetchone()[0]
            print(len(segelevations))
            print(len(coordarray))
            threed = []
            for point in range(0, len(segelevations)) :
                threed.append([coordarray[point][0], coordarray[point][1], float(segelevations[point])])
            cursor.execute("UPDATE public.elevations SET patharray=%s WHERE trailid=%s AND segmentid=%s;", (threed,trail,segment,))
        except :
            print(str(trail) + " " + str(segment) + " failed")
            for point in range(0, len(coordarray)) :
                threed.append([coordarray[point][0], coordarray[point][1], 700])
            cursor.execute("UPDATE public.elevations SET patharray=%s WHERE trailid=%s AND segmentid=%s;", (threed,trail,segment,))

        querycount += 1
        if(querycount % 10 == 0) :
            conn.commit()
        
conn.close()
