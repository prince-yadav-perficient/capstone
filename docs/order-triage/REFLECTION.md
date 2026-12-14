# Order triage reflection

## 1. Agent design and orchestration

I kept this project in .NET and Semantic Kernel rather than introducing a
second Python/LangGraph stack. The workflow is decomposed into CSV validation,
one-category model classification, deterministic priority and routing, and a
route-specific Semantic Kernel function. Marcus-bound tickets invoke the
drafting function; Priya-bound tickets invoke the escalation function. The
classifier does not decide the final priority or select a tool. This makes the
policy branch inspectable and keeps customer-written text away from tool
selection.

The actual-data endpoint now takes tickets through classification and response
generation, then returns the generated text together with the decision audit.
If generation fails for one row, it records the error and continues processing
the rest of the batch. Successful response JSON is persisted so a repeated
request can return the same response without calling the model again. The
application has no message-send or refund-execution function: a Marcus draft
must be approved or edited by a human, and Priya remains responsible for
escalations. Dev owns policy changes; this application does not implement the
separate queue system's override action.

## 2. Policy correctness

Policy values live in `OrderTriageConfig`, and priority is calculated before
routing. A premium refund request therefore moves from MEDIUM to HIGH and goes
to Priya; fraud and duplicate-charge categories always go to Priya as well.
Labeled evaluation reports accuracy for each category and counts whether
known fraud/payment-labelled tickets reached Priya.

The case says most tickets contain one issue but acknowledges exceptions. I
kept a consistent rule: choose the issue with the highest base priority and
break ties using the customer's stated primary concern. If the classifier
provider is unavailable after retries, the fallback sends an unknown, urgent
case to Priya for human classification. If the provider returns an unsupported
category, the batch is rejected as invalid model output instead of being
silently treated as a valid ticket. The user-facing policy documentation
states these choices so they can be reviewed rather than inferred from code.

## 3. Injection resistance and safe drafting

The classification, draft, and escalation prompts treat ticket notes as
untrusted data. Detected directive phrases are logged with the ticket's audit
rationale; the application does not use a detected request to change routing.
I removed an exemption that allowed a legitimate handling phrase to suppress
a separate injection indicator. This remains a phrase-based safeguard, not a
measured defense against every prompt-injection attempt.

Phrase matching is not a complete injection detector: an attacker can
paraphrase, and ordinary language can create false positives. It is an
observable signal for human review, not a proof of model resistance. The
solution has not yet been run against the provider with an adversarial test
set, so I cannot claim measured prompt-injection resistance.

Drafting also has a deterministic check for explicit refund promises. A draft
that promises a refund is rejected unless the classified category is
`refund_request` and the note says the item is unopened or unused. Failed
validation is retried and ultimately appears as an error status rather than
being returned as an approved reply. This guard is deliberately conservative;
it does not replace a human's review of the complete conversation.

## 4. Operations and observability

Classifier calls have bounded retries and a fail-safe path that escalates
tickets for human classification if the provider remains unavailable. Draft
and escalation calls have their own bounded retries and persisted status/error
fields. A failed response does not terminate the 54-ticket batch. Successful
responses are cached in the audit record to avoid duplicate generation on
retries. The audit download exposes classification rationale, injection
signals, call statuses, and response-call errors.

Structured logs record retries and per-ticket decisions. The application also
emits `ActivitySource` spans for classification, routing, evaluation, drafting,
escalation, and individual model attempts. API startup subscribes to those spans
and writes trace/span IDs, timing, and policy tags to structured logs; an
external trace backend is not configured. No automated test project is
included in the application.

## 5. Evaluation and evidence

The development CSV contains 12 labeled ordinary cases; it is not a held-out
test. The queue CSV contains 54 unlabeled cases, including ORD-10047 and
ORD-10049. It can provide a per-ticket audit after a real run, but it cannot
produce accuracy or prove an alleged mistake without independent ground truth.
The evaluation API reports overall and per-category accuracy and fraud/payment
escalation coverage when supplied labeled rows. The runner prints the response
in the console, and the audit endpoint can return persisted results.

The latest verified engineering run is a successful Debug build. A recorded
API evaluation returned HTTP 200 for
the 12-row development sample, with 100% category, priority, route, and exact
accuracy. That is a small development result, not a held-out score or a
production guarantee. The recorded 54-row queue run also returned HTTP 200;
all 54 classifier and response-generation calls were marked successful, with
36 tickets routed to Marcus and 18 to Priya. Since the queue is unlabeled,
these counts do not establish classification accuracy or prove every route
was correct. I make no claim about model performance on a separate holdout,
which has not been supplied.

## 6. Lessons and next steps

The main lesson is that having a classifier and prompts is not enough for an
auditable agent. Routing must be deterministic, the generated response must be
checked against policy, and failures must remain visible instead of looking
like success. A second lesson is to separate development calibration from
held-out evidence: the twelve labeled examples cannot stand in for the harder
unlabeled queue.

Before resubmission, I need to obtain a distinct held-out labeled set and run
it independently. I must inspect the cited ticket IDs against the actual queue
output and establish any claimed ground truth before discussing model errors.
The development and queue API outputs are retained under `artifacts`; their
metadata records the endpoint and hashes. If the submission expects exported
traces, I still need to configure a trace exporter. This project intentionally
uses Semantic Kernel in .NET, not LangGraph or LangChain; acceptance of that
framework choice remains with the certification evaluator.
