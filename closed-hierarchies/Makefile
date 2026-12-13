.PHONY: run warning error clean

# Build output goes into artifacts/ inside this folder (ignored by git). Each
# target gets its own subfolder so builds with different settings never reuse
# another build's output.
ARTIFACTS ?= artifacts

# Run the sample.
run:
	@dotnet run --project App --artifacts-path $(ARTIFACTS)/run

# Build with the RequiresReview arm compiled out of the switch, and show the
# exhaustiveness warning the compiler produces.
warning:
	@dotnet build App --artifacts-path $(ARTIFACTS)/warning -p:DefineConstants=OMIT_REVIEW_CASE 2>&1 | grep -o "warning CS8509.*" | sed -E 's/ \[[^]]*\]$$//' | sort -u

# Build with Chargeback.cs included. It derives from the closed class from
# another assembly, so the compiler reports an error.
error:
	@dotnet build App --artifacts-path $(ARTIFACTS)/error -p:ShowDerivationError=true 2>&1 | grep -o "error CS9382.*" | sed -E 's/ \[[^]]*\]$$//' | sort -u

clean:
	rm -rf $(ARTIFACTS) App/bin App/obj Payments/bin Payments/obj
