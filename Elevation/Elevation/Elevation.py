from email.mime import base
from time import sleep
import psycopg2
import requests
import json

conn = psycopg2.connect(database="osm",
                        host="localhost",
                        user="postgres",
                        password="W4ND3r!",
                        port="5432")
baseurl = "https://www.elevation-api.eu/v1/elevation?pts="

cursor = conn.cursor()
cursor.execute("SELECT MAX(trailid) FROM public.trailsegments;")
maxTrail = cursor.fetchone()[0] + 1
querycount = 0

for trail in range(51) :
    cursor.execute("SELECT St_AsText(St_FlipCoordinates(St_Transform(segmentpath, 4326))) FROM public.trailsegments WHERE trailid=" + str(trail) + ";")
    segmentList = cursor.fetchall()
    print("Cycle: " + str(trail))
    
    for segment in range(0, len(segmentList)) :

        curatedString = segmentList[segment][0]
        curatedString = curatedString.replace("LINESTRING(","[")
        curatedString = curatedString.replace(")","]")
        curatedString = curatedString.replace(",","],[")
        curatedString = curatedString.replace(" ",",")
        curatedString = "[" + curatedString + "]"

        try:
            resp = requests.get(url=baseurl + curatedString)
            print(str(resp))
            resp.raise_for_status()
            elevationpath = json.dumps(resp.json())
            elevationpath = elevationpath.replace('"','')
            elevationpath = elevationpath.replace("elevations: [","")
            elevationpath = elevationpath.replace("]","")
            cursor.execute("INSERT INTO public.elevations VALUES({},{},{});".format(trail,segment+1,"'" + elevationpath + "'"))
            querycount += 1
            if(querycount % 10 == 0) :
                conn.commit()
            sleep(.12)
        except:
            print("error on: " + str(trail) +" "+ str(segment))

conn.close()