.PHONY: run warning clean

# Build output goes into artifacts/ inside this folder (ignored by git, and
# excluded from compilation in the csproj). Each target gets its own subfolder
# so a build with different defines never reuses another build's output.
ARTIFACTS ?= artifacts

# Run the sample.
run:
	@dotnet run --artifacts-path $(ARTIFACTS)/run

# Build with the ProductForbidden case removed from the switch, and show the
# exhaustiveness warning the compiler produces.
warning:
	@dotnet build --artifacts-path $(ARTIFACTS)/warning -p:DefineConstants=OMIT_FORBIDDEN_CASE 2>&1 | grep -o "warning CS8509.*" | sed -E 's/ \[[^]]*\]$$//' | sort -u

clean:
	rm -rf $(ARTIFACTS) bin obj
