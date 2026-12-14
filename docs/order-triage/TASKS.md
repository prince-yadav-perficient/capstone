# Order triage tasks

## Implemented in the Semantic Kernel/.NET solution

- [x] Apply premium-adjusted priority before routing and route premium
      HIGH/URGENT tickets to Priya.
- [x] Keep policy outcomes in application code and treat notes as untrusted
      data across classification, drafting, and escalation prompts.
- [x] Record detected injection directives in classification and evaluation
      audit rationale; do not let a legitimate phrase hide a separate injection.
- [x] Retry drafting and escalation model calls, persist their independent
      status/error fields, and return an explicit 503 after final failure.
- [x] Expose customer drafting and escalation as callable Semantic Kernel
      plugin functions.
- [x] Return per-row evaluation rationale, injection markers, and model status.
- [x] Return per-category classification accuracy and fraud/payment escalation
      coverage on labeled data.
- [x] Add a JSON audit-download endpoint for persisted order results.
- [x] Run each actual-data row through draft or escalation generation and
      continue after per-row generation failure.
- [x] Remove the standalone test project and its VS Code run task from the
      application.
- [x] Reject generated refund promises unless the category and customer-note
      return-condition allow them.
- [x] Emit and log ActivitySource trace spans for workflow stages and retries.
- [x] Add an evaluation script that prints the API response in the console.

## Still required before claiming certification

- [x] Restore dependencies and build the solution successfully.
- [x] Run the 12-row development dataset: the recorded response contains 12
      rows and 100% category, priority, route, and exact accuracy. This is
      development evidence, not held-out validation.
- [ ] Obtain and run a separate held-out labeled dataset. Do not treat the
      development sample as held-out or fabricate missing labels/results.
- [x] Run the existing 54-row unlabeled `docs/orders_queue.csv`. The recorded
      run completed all rows with successful classifier and response statuses.
      Keep its audit as prediction evidence only; do not report accuracy.
- [ ] Confirm with the evaluator whether Semantic Kernel in .NET satisfies the
      framework-specific graph criterion. This project intentionally does not
      implement LangGraph.
- [ ] Update the submission deck, if used, so its claims match executed
      artifacts and measured results.
- [ ] Check the final archive for `.env` files and rotate any credentials that
      were actually exposed.
