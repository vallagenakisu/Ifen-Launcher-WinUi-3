FOR /F "tokens=5 delims= " %%P IN ('netstat -a -n -o ^| findstr :3000.*LISTENING') DO TaskKill.exe /PID %%P /F
FOR /F "tokens=5 delims= " %%P IN ('netstat -a -n -o ^| findstr :4000.*LISTENING') DO TaskKill.exe /PID %%P /F
net stop winnat
net start winnat