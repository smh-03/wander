# Wander Build

## Description
Blazor Webapp dedicated to finding and creating wilderness trails.


## Live Server

### Accessing the server
1. Open **putty**
2. Set ```wander.janryser.org``` as host name, then click **Open**.
3. When prompted, enter username as ```wander```. Password is the standard project password.

### Creating a release version
1. In **Visual Studios**, right click the **Wander.Server** project, then **Publish**.
2. Click **New project**, then **Folder**,**Next**, and **Finish**.
3. Edit the **Target Runtime**.
4. Under the **Target Runtime** dropdown, select **linux-x64**.
5. Under the **File Publish Options** dropdown, check **Delete all existing files prior to publish**.
6. Click **Save**, then **Publish** in the upper right.

### Pushing to the Live Server
1. Access the **Live Server** (see above)
2. Run ```cd wander```, then ```rm -rf *```
3. From the Visual Studios publish folder, open **Command Line**.
	- By default, this is in \build\Wander.Server\bin\Release\net8.0\publish
4. In **Command Line**, run ```scp -r * wander@janryser.org:~/wander```
5. Once this completes, in **putty**, run ```chmod +x Wander.Server```, then ```sudo systemctl restart wander```
6. Check the website is live and running (you may need to clear the cache first) at wander.janryser.org


## Postgres
### Postgres installation
Postgres can be downloaded here: https://www.enterprisedb.com/downloads/postgres-postgresql-downloads
Make sure to install the PostGIS extension after finishing installation.

### OSM data
Get current osm data here: https://gitlab.cset.oit.edu/wander/tech-examples/-/tree/geojson/GeoJSONconverter?ref_type=heads

Get Oregon trails here: https://oregontech-my.sharepoint.com/:f:/g/personal/stephen_hunter_oit_edu/EjRLrvKMBPBEkUReloFqAe8BXvCKVD1boJFceL14_YWZ2A?e=itYzRJ

### Setting up a local OSM database
1. Download and install OSM2pgsql from here: https://osm2pgsql.org/doc/install/windows.html
	- Follow this guide to install it system wide here: https://learnosm.org/en/osm-data/osm2pgsql/
2. Download the style guide from here: https://learnosm.org/files/default.style
	- This is best placed in the same directory as your osm data.
3. Open **pgAdmin 4**.
4. Right click **PostgreSQL 17**, and then go **Create->Database**.
5. Name the database ```osm``` and then click **Save**.
6. In the query tool (next to Object Explorer in the upper left), separately run:
	- ```CREATE extension postgis;```
	- ```CREATE extension hstore;```
7. Open **Command Line** in the directory with your osm data and the style file.
8. Run ```osm2pgsql -c -d osm -U postgres -H localhost -W -S default.style map.osm```.

If you get stuck at any point follow this video: https://www.youtube.com/watch?v=NnJ4ZJa3k_Y

### Accessing the Live Server Postgres database
1. Open **pgAdmin 4**.
2. Right click on **Servers** (upper left), then **Register->Server**
3. Enter a name for the server (for example, Wander Remote Server).
4. Go to the **Connection** tab.
5. Enter ```janryser.org``` for **Host name**, and the default project password for **Password**.
6. Toggle **Save password?**, then click **Save**.
7. To update osm file: osm2pgsql -c -d osm -U postgres -H janryser.org -P 5432 -W -S default.style <osmfile>.osm


## GitLab Runner
1. Download the software from here: https://s3.dualstack.us-east-1.amazonaws.com/gitlab-runner-downloads/latest/binaries/gitlab-runner-windows-amd64.exe
2. Create a folder in your C drive, name it **GitLab-Runner**. (The path of this folder should be C:\GitLab-Runner)
3. Place your downloaded exe within this folder.
4. Rename the .exe to **gitlab-runner.exe**.
5. Go to the main page of the project GitLab.
6. Under **Settings->CI/CD**, then under **Runners**, click **New Project Runner**
7. Select **Run untagged jobs** and give the runner a brief description. (For example, Jan laptop)
8. Click **Create Runner**
9. Select **Windows** as your operating system
10. Copy the given code lower on the GitLab page.
11. Start Command Prompt with admin permissions.
12. Type ```cd C:\GitLab-Runner```
13. Paste the GitLab code
	- Hit enter
	- Give the runner a name (laptop)
	- Type in ```shell```
14. Run ```.\gitlab-runner.exe install``` and ```.\gitlab-runner.exe start```.
15. Open the **config.toml** file in your GitLab-Runner folder.
16. Change ```shell = "pwsh"``` to ```shell = powershell```.
17. Save the changes. The pipeline should run now.


## Roadmap
Planned features:
- An actual homepage
- User authentication
- Data for all of Oregon
- Successful data requests


## Authors and acknowledgment
In no particular order:
Jan Ryser,
Stephen Hunter,
Travis Osgood,
Matthew Eberhart,
Noe Valley

## License
The project currently runs entirely on open-source software under the MIT license.