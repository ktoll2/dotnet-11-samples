.PHONY: run run-unreachable demo clean

# Build output goes into artifacts/ inside this folder (ignored by git, and
# excluded from compilation in the csproj).
ARTIFACTS ?= artifacts
PORT ?= 5197

# Start the app on http://localhost:$(PORT) and leave it running. Use
# requests.http or curl against it. Stop it with Ctrl+C.
run:
	dotnet run --artifacts-path $(ARTIFACTS)/run --urls http://localhost:$(PORT)

# Start the app with an unreachable directory. Startup validation fails and the
# app exits with an OptionsValidationException.
run-unreachable:
	Directory__Endpoint=https://unreachable.example.com dotnet run --artifacts-path $(ARTIFACTS)/run --urls http://localhost:$(PORT)

# Build, start the app, post registrations with curl, then show startup
# validation failing, and stop.
demo:
	@mkdir -p $(ARTIFACTS)
	@ARTIFACTS=$(ARTIFACTS) PORT=$(PORT) bash demo.sh

clean:
	rm -rf $(ARTIFACTS) bin obj
