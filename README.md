# GridMapper
<!-- Programmig tool for grid-base videogame map structure creation -->
## Description
This is programming tool for grid-based map creation for videogames. It allows create and edit grid-based map list up to 256 maps.
## Features
- Create, edit and delete maps.
- Edit any map every cell walls by bits.
- Create and edit map objects for any map any cell.
- Delete map objects and change map object types.
## Technologies
- C#
- Avalonia UI
## Installation
### For developers
1. Clone repository  
```bash
git clone https://github.com/yamokopatel/GridMapper 
```
- Install Avalonia templates  
```bash 
dotnet new install Avalonia.Templates 
```
2. Change directory  
```bash 
cd GridMapper 
```
3. Build application  
```bash 
dotnet build 
```
### For users
1. Select github release
2. Download release
## Run
### For developers
```bash 
dotnet run 
```
### For users
- Run your downloaded application
## Project Structure
GridMapper/  
├───Assets/  
├───Models/  
│   ├───EventArgs/  
│   └───MapObjects/  
├───ViewModels/  
│   ├───Components/  
│   └───Tabs/  
├───Views/  
│   ├───Components/  
│   └───Tabs/  
├───.gitignore  
├───App.axaml  
│   └───App.axaml.cs  
├───app.manifest  
├───GridMapper.csproj  
├───GridMapper.sln  
├───Program.cs  
└───ViewLocator.cs  
## Author
Deniss "Yamokopatel" Cvetkovs
## License
__*Will write later*__