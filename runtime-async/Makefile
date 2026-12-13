.PHONY: run run-off compare clean

# Build output goes into artifacts/ inside this folder (ignored by git, and
# excluded from compilation in the csproj). Each mode gets its own subfolder
# because `dotnet run` otherwise reuses the previous build and reports the
# wrong state-machine count.
ARTIFACTS ?= artifacts

# Run with runtime-async=on, as set in the csproj.
run:
	dotnet run --artifacts-path $(ARTIFACTS)/on

# Run with the feature turned off by overriding the Features property.
run-off:
	dotnet run --artifacts-path $(ARTIFACTS)/off -p:Features=

# Run both and compare the compiler-generated nested type counts.
compare:
	@echo "== runtime-async=on"
	@dotnet run --artifacts-path $(ARTIFACTS)/on
	@echo "== runtime-async=off"
	@dotnet run --artifacts-path $(ARTIFACTS)/off -p:Features=

clean:
	rm -rf $(ARTIFACTS) bin obj
