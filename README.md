# Wander Build

## Description
Blazor Webapp dedicated to finding and creating wilderness trails.

## Postgres
### Postgres installation
### OSM data
### Setting up the OSM database

## GitLab Runner
1. Download the software from here: https://s3.dualstack.us-east-1.amazonaws.com/gitlab-runner-downloads/latest/binaries/gitlab-runner-windows-amd64.exe
2. Create a folder in your C drive, name it **GitLab-Runner**. (The path of this folder should be C:\GitLab-Runner)
3. Place your downloaded exe within this folder.
4. Rename the .exe to **gitlab-runner.exe**.
5. Go to the main page of the project GitLab.
6. Under Settings->CI/CD, then under Runners, click "New Project Runner"
7. Select **Run untagged jobs** and give the runner a brief description. (For example, Jan laptop)
8. Click **Create Runner**
9. Select Windows as your operating system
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
Jan Ryser
Stephen Hunter
Travis Osgood
Matthew Eberhart
Noe Valley

## License
The project currently runs entirely on open-source software under the MIT license.