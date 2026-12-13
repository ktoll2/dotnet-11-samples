.PHONY: run warnings clean

# Build output goes into artifacts/ inside this folder (ignored by git, and
# excluded from compilation in the csproj).
ARTIFACTS ?= artifacts

# Run the sample.
run:
	@dotnet run --artifacts-path $(ARTIFACTS)/run

# Rebuild and show the compiler warnings for the unchecked callers.
warnings:
	@dotnet build --no-incremental --artifacts-path $(ARTIFACTS)/warnings 2>&1 | grep -o "Program.cs([0-9,]*): warning CS[0-9]*.*" | sed -E 's/ \[[^]]*\]$$//' | sort -u

clean:
	rm -rf $(ARTIFACTS) bin obj
