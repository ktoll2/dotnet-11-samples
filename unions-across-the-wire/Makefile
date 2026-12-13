.PHONY: run demo clean

# Build output goes into artifacts/ inside this folder (ignored by git, and
# excluded from compilation in the csproj).
ARTIFACTS ?= artifacts
PORT ?= 5199

# Start the app on http://localhost:$(PORT) and leave it running. Use
# requests.http or curl against it. Stop it with Ctrl+C.
run:
	dotnet run --artifacts-path $(ARTIFACTS)/run --urls http://localhost:$(PORT)

# Build, start the app, call every endpoint with curl, print the results and
# stop the app.
demo:
	@mkdir -p $(ARTIFACTS)
	@ARTIFACTS=$(ARTIFACTS) PORT=$(PORT) bash demo.sh

clean:
	rm -rf $(ARTIFACTS) bin obj
