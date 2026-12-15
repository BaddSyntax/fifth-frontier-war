call C:\python315\.aider-env\Scripts\activate.bat
set OLLAMA_API_BASE=http://192.168.0.158:11434
set OLLAMA_CONTEXT_LENGTH=8192

aider --model ollama/qwen2.5-coder:7b-8k ^
  --openai-api-base http://192.168.0.158:11434/v1 ^
  --openai-api-key not-needed ^
  --read rules\ ^
  --message "Using the complete extracted game rules and map data in the rules directory, create the C# Windows Forms project structure for Fifth Frontier War. First, build CanonicalMapDatabase.cs using the map text files, then MapRenderer.cs for vector hex rendering, CounterModel.cs for unit placement, MainForm.cs for the UI HUD, the movement/combat rules engine matching the text specs, and a faction-agnostic StrategicAI.cs supporting both Imperial and Zhodani play. Build and verify all files with dotnet build."