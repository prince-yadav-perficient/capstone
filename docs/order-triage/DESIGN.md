# Order triage design note

## Semantic Kernel workflow

The application is a .NET workflow built around Semantic Kernel, not a
LangGraph or LangChain implementation. Its stages are:

1. Validate and read the uploaded order rows.
2. Ask the configured classifier for exactly one issue category per order.
3. Apply priority and route in deterministic application code. Premium bump is
   applied before routing; fraud/payment and premium HIGH/URGENT tickets route
   to Priya.
4. Branch by the computed route. Marcus tickets invoke the
   `order_triage.draft_customer_reply` Semantic Kernel function; Priya tickets
   invoke `order_triage.prepare_escalation`.
5. Persist classification, rationale, injection markers, classifier status,
   response status, generated response, and failure reason. The actual-data
   endpoint continues across response-generation failures and returns an audit
   result for every row.

The split is deliberate: the model proposes a category and writes text, while
policy outcomes are not delegated to an LLM or customer-authored note. The
category table, priority ladder, escalation categories, and prompt/schema
definitions are centralized in `OrderTriageConfig`. Semantic Kernel functions
are registered as a named plugin and invoked by the application after routing;
customer text cannot select a function.

## Tool abstraction and human approval

Drafting and escalation are callable Semantic Kernel plugin functions with
separate system prompts and strict response schemas. A new category can be
added to the configured category/base-priority policy and classifier schema
without changing the branch topology. Adding a new route requires a new
application branch and corresponding function/schema, but does not require
rewriting classification.

There is no send-refund, issue-refund, or customer-message delivery function.
Marcus receives a draft that must be reviewed/edited before sending; Priya
receives an escalation summary and remains the decision-maker for her queue.
Dev owns written policy changes. Marcus and Priya may override an individual
routing decision only through the human queue process, with that override
logged there. This application does not currently implement that queue-side
override mechanism.

## Policy gaps and consistent choices

- The policy assumes one issue per ticket. When a note has several distinct
  complaints, classify the issue with the highest base priority; on a tie, use
  the customer's stated primary concern.
- Unknown or blank classifier categories fail safe to Priya for human review.
- Handling requests and prompt-injection indicators are recorded but do not
  change category, priority, or routing.
- The case policy allows a refund promise only for a `refund_request` whose
  note establishes the item is unopened or unused. The application rejects
  generated drafts that promise a refund without those conditions; a failed
  response remains visible as a failed draft call rather than being sent.
- The application returns draft/escalation text to a human. It never sends a
  response or executes a financial action.

## Evaluation and known limitations

`POST /api/order-triage/evaluation` reports overall metrics, per-category
classification accuracy, mandatory fraud/payment escalation coverage, and
per-ticket results for labeled data. `docs/orders_dev_labeled.csv` is the
12-row development sample, not a held-out test. `docs/orders_queue.csv`
contains 54 unlabeled orders and can produce an audit export, but not accuracy
or model error claims. Queue cases not covered by the dev sample require
independent human labels before they can be scored.

The configured provider is the OpenAI-compatible Portkey client selected by
application configuration. A recorded run of the 12-row development set
returned 100% category, priority, route, and exact accuracy; this is not a
held-out score. A recorded run processed all 54 queue rows and reported
successful classifier and response-generation statuses, but the queue has no
labels and therefore cannot establish accuracy. The runner saves input/output
hashes and timestamps. The final JSON audit can be downloaded by document ID.
Application `ActivitySource` spans are subscribed in API startup and logged
with trace/span IDs, timing, and policy tags; ticket note text and generated
reply content are not included in trace tags.
