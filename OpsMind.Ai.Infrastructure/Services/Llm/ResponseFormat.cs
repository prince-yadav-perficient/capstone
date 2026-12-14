using OpenAI.Chat;

namespace OpsMind.Ai.Infrastructure.Services.Llm
{
    public static class ResponseFormat
    {
        // ------------------------------------------------------------------
        // Leaf schemas (single visual block shapes)
        // ------------------------------------------------------------------

        private const string AppTextResultSchema = """
        {
          "type": "object",
          "description": "A prose block. Use ONLY for plain human-readable text: titles, subtitles, paragraphs, or a closing summary. NEVER place source code here — source code belongs in the 'codes' block. NEVER place bullet lists here — bullets belong in the 'points' block. Use plain sentences only: no line breaks, no tabs, no markdown, no bullets, no special characters. A prose block whose only filled field is a title (with subtitle, paragraph, and html all null) is INVALID.",
          "properties": {
            "title": {
              "type": ["string", "null"],
              "description": "Short heading of this prose block. Plain sentence text only, no line breaks, no markdown. Null if not needed."
            },
            "subTitle": {
              "type": ["string", "null"],
              "description": "Optional secondary heading under title. Plain sentence text only, no line breaks, no markdown. Null if not needed."
            },
            "paragraph": {
              "type": ["string", "null"],
              "description": "Body paragraph of plain prose. No line breaks, no tabs, no bullets, no markdown, no code, no special characters. If you need a line break, split into a separate record instead. Null only for a heading-only card that precedes a codes block."
            },
            "html": {
              "type": ["string", "null"],
              "description": "Reserved for user-requested embedded HTML. MUST be null for normal prose. NEVER put source code here — code goes in the 'codes' block."
            }
          },
          "required": ["title", "subTitle", "paragraph", "html"],
          "additionalProperties": false
        }
        """;

        private const string AppChatPointsSchema = """
        {
          "type": "object",
          "description": "A bulleted list block. Use ONLY for a list of short bullet items. Put each bullet as its own entry in 'points'; never use line breaks to separate items. Do not put code in points — code belongs in the 'codes' block.",
          "properties": {
            "header": {
              "type": ["string", "null"],
              "description": "Optional heading above the bullet list. Plain sentence text only, no line breaks, no markdown. Null if not needed."
            },
            "points": {
              "type": "array",
              "minItems": 1,
              "description": "One bullet per array entry. Each entry is plain text with no line breaks, no tabs, no markdown. Never merge multiple bullets into one string with line breaks.",
              "items": { "type": "string" }
            }
          },
          "required": ["header", "points"],
          "additionalProperties": false
        }
        """;

        // One code block may contain multiple files.
        private const string AppCodeResultSchema = """
        {
          "type": "object",
          "description": "A source-code block. Use ONLY to present source code. Whenever a content record announces, introduces, or mentions a code snippet (phrases like 'run the following command', 'here is an example', 'here is how'), the VERY NEXT record MUST have kind='codes' with this block populated and containing that code. Every codes block MUST contain at least one file entry.",
          "properties": {
            "files": {
              "type": "array",
              "minItems": 1,
              "description": "One or more source files to render. Each entry is one complete file or snippet. Do not leave this empty.",
              "items": {
                "type": "object",
                "description": "A single source file or snippet.",
                "properties": {
                  "technology": {
                    "type": ["string", "null"],
                    "description": "Programming language or framework, e.g. 'JavaScript', 'C#', 'Python', 'React', 'SQL', 'Bash'. Null if unknown."
                  },
                  "fileName": {
                    "type": ["string", "null"],
                    "description": "File name shown above the code block, e.g. 'App.jsx', 'Program.cs', 'terminal'. Null if not applicable."
                  },
                  "code": {
                    "type": ["string", "null"],
                    "description": "The raw source code exactly as it should be displayed. Preserve real line breaks and indentation inside this string using normal JSON string escaping. Do not wrap in markdown fences."
                  }
                },
                "required": ["technology", "fileName", "code"],
                "additionalProperties": false
              }
            }
          },
          "required": ["files"],
          "additionalProperties": false
        }
        """;

        // ------------------------------------------------------------------
        // One segment = exactly ONE visual block.
        // Discriminated union via `kind`. This is the shape OpenAI strict
        // mode reliably enforces (anyOf at the record level gets flattened).
        // ------------------------------------------------------------------

        private static readonly string AppChatResultSchema = $$"""
        {
          "type": "object",
          "description": "One rendered block. 'kind' declares which block is active. Exactly the block matching 'kind' MUST be a non-null object; the other three block fields MUST be null. kind='content' -> content is an object, points/codes/summary are null. kind='points' -> points is an object, others null. kind='codes' -> codes is an object, others null. kind='summary' -> summary is an object, others null. NEVER emit a record whose only filled field is a title with subtitle, paragraph, and html all null. NEVER emit a placeholder record titled 'Code Snippet', 'Code Example', or 'Example Code' — that is a failure; emit a real codes record instead.",
          "properties": {
            "kind": {
              "type": "string",
              "enum": ["content", "points", "codes", "summary"],
              "description": "Which block this record carries. Use 'codes' for EVERY source-code snippet — never place code in content. Use 'content' for prose. Use 'points' for bullet lists. Use 'summary' for a short closing note."
            },
            "content": {
              "anyOf": [ {{AppTextResultSchema}}, { "type": "null" } ],
              "description": "Prose block. Non-null ONLY when kind='content'; otherwise MUST be null."
            },
            "points": {
              "anyOf": [ {{AppChatPointsSchema}}, { "type": "null" } ],
              "description": "Bulleted-list block. Non-null ONLY when kind='points'; otherwise MUST be null."
            },
            "codes": {
              "anyOf": [ {{AppCodeResultSchema}}, { "type": "null" } ],
              "description": "Source-code block. Non-null ONLY when kind='codes'; otherwise MUST be null. Whenever a preceding content record announces code, the very next record MUST have kind='codes' and this field populated with that code."
            },
            "summary": {
              "anyOf": [ {{AppTextResultSchema}}, { "type": "null" } ],
              "description": "Short closing prose note. Non-null ONLY when kind='summary'; otherwise MUST be null."
            }
          },
          "required": ["kind", "content", "points", "codes", "summary"],
          "additionalProperties": false
        }
        """;

        private static readonly string AiResponseSchema = $$"""
        {
          "type": "object",
          "description": "Top-level AI response. 'aiResponse' is an ordered array of blocks rendered top-to-bottom in the UI. Emit prose records for explanations. Whenever prose announces code (phrases like 'run the following command', 'here is an example', 'here is how'), the IMMEDIATELY FOLLOWING record MUST have kind='codes' with the actual code in codes.files[]. NEVER emit a placeholder record titled 'Code Snippet', 'Code Example', 'Example Code', or similar — that is a failure. Order records exactly as they appear on screen. Do not duplicate titles or content across records.",
          "properties": {
            "aiResponse": {
              "type": "array",
              "description": "Ordered list of rendered blocks. Each item is exactly one visual block whose 'kind' matches the populated field. Emit prose records for explanations, and a dedicated codes record immediately after any prose that introduces code.",
              "items": {{AppChatResultSchema}}
            }
          },
          "required": ["aiResponse"],
          "additionalProperties": false
        }
        """;

        public static ChatResponseFormat BuildStructuredResponseFormat()
        {
            return ChatResponseFormat.CreateJsonSchemaFormat(
                jsonSchemaFormatName: "AiResponse",
                jsonSchema: BinaryData.FromString(AiResponseSchema),
                jsonSchemaIsStrict: true,
                jsonSchemaFormatDescription: null);
        }
    }
}