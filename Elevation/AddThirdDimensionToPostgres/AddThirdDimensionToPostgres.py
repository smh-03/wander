from email.mime import base
from gettext import find
from time import sleep
import psycopg2
import requests
import json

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

for trail in range(10) :
    cursor.execute("SELECT St_AsText(St_FlipCoordinates(St_Transform(segmentpath, 4326))) FROM public.trailsegments WHERE trailid=" + str(trail) + ";")
    segmentList = cursor.fetchall()
    
    for segment in range(0, len(segmentList)) :
        cursor.execute("SELECT elevationpath FROM public.elevations WHERE trailid=" + str(trail) + " AND segmentid=" + str(segment + 1) + ";")
        postgreselevationpath = cursor.fetchall()
        if(len(postgreselevationpath) == 1):
            elevationpath = postgreselevationpath[0][0]
            
            curatedString = segmentList[segment][0]

            for point in range(len(elevationpath)):
                findPoint = find_nth(curatedString, ",", point+1)
                pointAltitude = float(elevationpath[point])
                if(findPoint != -1):
                    curatedString = curatedString[:findPoint] + " " + str(pointAltitude) + curatedString[findPoint:]

            curatedString = curatedString[:len(curatedString) - 1]  + " " + str(float(elevationpath[len(elevationpath)-1])) + ")"
            print(curatedString)
            cursor.execute("UPDATE public.elevations SET trailsegments=ST_SetSRID('" + curatedString + "',4326) WHERE trailid=" + str(trail) + " AND segmentid=" + str(segment + 1) + ";")
            conn.commit()
        querycount += 1
        if(querycount % 10 == 0) :
            conn.commit()

        
        # cursor.execute("INSERT INTO public.elevations VALUES({},{},{});".format(trail,segment+1,"'" + elevationpath + "'"))
        
conn.close()
