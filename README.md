# Gbso.Finance
# Environment Development Rules
	TAB indentation
	UTF-8 encoding
# Entity Framwork Migration Command
	dotnet ef migrations  add  [MigrationName] --startup-project Gbso.Finance.Wal --project Gbso.Finance.Dal
	dotnet ef migrations  add  [MigrationName] -s Gbso.Finance.Wal -p Gbso.Finance.Dal