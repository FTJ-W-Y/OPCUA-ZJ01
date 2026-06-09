@echo off
setlocal

rem echo Building TestData
rem Opc.Ua.ModelCompiler.exe compile -version v104 -d2 ".\TestData\TestDataDesign.xml" -cg ".\TestData\TestDataDesign.csv" -o2 ".\TestData"
rem echo Success!

rem echo Building MemoryBuffer
rem Opc.Ua.ModelCompiler.exe compile -version v104 -d2 ".\MemoryBuffer\MemoryBufferDesign.xml" -cg ".\MemoryBuffer\MemoryBufferDesign.csv" -o2 ".\MemoryBuffer" 
rem echo Success!

echo Building BakingSystemDesign
Opc.Ua.ModelCompiler.exe compile -version v104 -d2 ".\Oven\OvenDesign.xml" -c ".\Oven\OvenDesign.csv" -o2 ".\Oven"
echo Success!
