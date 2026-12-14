# Order triage: progress and next steps

I’m keeping this project in .NET with Semantic Kernel, rather than rewriting
it in LangGraph or LangChain.

## What’s in place

- Premium customers get the priority adjustment before the route is chosen, so
  HIGH and URGENT cases go to Priya.
- The audit records suspicious instructions in a customer note. A legitimate
  request to prioritize a ticket does not hide a separate injection attempt.
- Drafting and escalation use callable Semantic Kernel functions. Model calls
  have bounded retries, and failures are recorded with the ticket.
- The actual-data upload runs each queue row through classification, routing,
  and draft or escalation generation. A failed response for one ticket does
  not stop the rest of the batch.
- Labeled evaluation returns per-category accuracy and fraud/payment escalation
  coverage, along with a result for each ticket.
- The audit includes the rationale, injection indicators, model status, and
  trace information. The API can also export the saved audit as JSON.
- The upload script asks which action to run, then prompts for the CSV path and
  checks that its labels match the selected endpoint.

## Verified

The Debug solution build succeeds. The test project has been removed from the
application as requested.

## Still to do

1. Keep the recorded development and queue API outputs in `artifacts`.
   The latest development run scored all 12 examples correctly; this is not a
   held-out result. The latest queue run processed all 54 rows, but those rows
   are unlabeled, so I won’t report accuracy for them.
2. Get a separate labeled holdout set and evaluate it independently.
3. Ask the evaluator whether the .NET/Semantic Kernel workflow meets the
   framework-specific graph requirement. The project does not claim
   LangGraph compliance.
4. Update any presentation so its claims match the recorded results and
   clearly separate development evidence from held-out validation.
