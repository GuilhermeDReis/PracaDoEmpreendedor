IF EXIST "%userprofile%\Desktop\PRACA\" (
	rd /s /q "%userprofile%\Desktop\PRACA\"
) 
md "%userprofile%\Desktop\PRACA\"

copy /Y "%CD%\release_tmp\bin\*.compiled" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\App_Web_*.dll" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\CodigoDeBarras.dll" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\FEESC.*.dll" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\PracaDoEmpreendedor.*.dll" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\PracaDoEmpreendedor.dll" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\PracaDoEmpreendedor.dll.config" "%userprofile%\Desktop\PRACA\"
copy /Y "%CD%\release_tmp\bin\App_global.asax.dll" "%userprofile%\Desktop\PRACA\"

timeout /t -1