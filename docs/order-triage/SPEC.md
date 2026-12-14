# Order triage specification

## Objective

Classify each order-support ticket into one supported category, calculate
priority and routing deterministically, and preserve enough evidence for human
review.

## Current C# behavior

- The application uses Semantic Kernel in .NET. Drafting and escalation are
  exposed as callable Semantic Kernel functions; the application does not
  implement LangGraph.
- The classifier returns one issue category for each order.
- Application policy determines base priority, premium adjustment, route, and
  assigned agent.
- Customer notes are treated as untrusted data; detected directive attempts
  are represented in classification and evaluation audit output.
- Classifier calls retry and use a fail-safe escalation when all attempts fail.
- Drafting and escalation calls retry a bounded number of times, persist their
  response-call status/error separately, and fail explicitly after retries.
- Actual-data uploads run each classified ticket through the selected draft or
  escalation function, persist its generated response, and continue the batch
  when an individual response call fails.
- Draft responses are rejected if they promise a refund without both a
  `refund_request` classification and an unopened/unused condition in the note.
- Labeled evaluation reports per-category classification accuracy and
  fraud/payment escalation coverage alongside the aggregate metrics.
- Submit labeled CSVs directly to `POST /api/order-triage/evaluation`. They
  must include `issue_type`, `priority`, and `route` for every row. The endpoint
  returns accuracy and per-order comparisons.
- Submit real, unlabeled CSVs directly to
  `POST /api/order-triage/actual-data`. The endpoint returns predictions and
  stores the CSV in the user's filesystem area, records file metadata and
  classified orders in MongoDB, and leaves accuracy metrics out of the result.
- Both endpoints accept a multipart `file`; callers do not need a separate
  upload step or document ID.
- `docs/order-triage/run-evaluation.ps1` prompts for evaluation or triage, then
  asks for the CSV path. It checks the label columns before sending the file
  and prints the response and HTTP status while saving the JSON response under
  `artifacts/order-triage`.
- `GET /api/OrderTriage/audit/{fileId}` downloads persisted per-order audit
  data, including rationale, injection markers, classifier status, and draft
  or escalation status/error after response generation has been attempted.
- Evaluation requests do not persist orders or mutate the production queue.

## Required submission behavior

- Preserve one result per input ticket and reject missing, duplicate, or
  unsupported classifier results.
- Route premium HIGH/URGENT tickets and fraud/payment tickets to Priya.
- Keep customer instructions from changing policy outcomes and make injection
  attempts reviewable.
- Make retries, fallback, and per-ticket audit evidence observable.
- The original brief requests tests, a reproducible evaluation harness,
  held-out results, and reflection artifacts. The test project has since been
  removed from this application at the user's request; that specific brief
  deliverable is therefore not included. Do not report metrics until the
  evaluation harness has actually run against the stated data.

## Known gap

The current solution is a C# service pipeline using Semantic Kernel. It is not
a LangGraph agent, and this work does not implement LangGraph.
`docs/orders_dev_labeled.csv` is a small development sample (12 rows), not a
held-out set; its score is not a guarantee of production accuracy. The unlabeled
`docs/orders_queue.csv` can produce predictions but cannot yield an accuracy
percentage until gold labels are supplied. The recorded development evaluation
returned 100% accuracy on the 12-row sample; the recorded queue run processed
all 54 rows with successful classifier and response-generation statuses.
Neither result substitutes for a separately labeled holdout, which is still
required.
