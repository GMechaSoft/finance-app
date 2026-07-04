# Finance
# Environment Development Rules
	TAB indentation
	UTF-8 encoding
# Entity Framwork Migration Command
	dotnet ef migrations  add  [MigrationName] --startup-project Finance.Wal --project Finance.Dal
	dotnet ef migrations  add  [MigrationName] -s Finance.Wal -p Finance.Dal