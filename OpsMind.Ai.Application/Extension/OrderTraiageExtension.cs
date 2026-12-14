using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OpsMind.Ai.Application.Config;
using OpsMind.Ai.Application.Models.OrderTraiage;

namespace OpsMind.Ai.Application.Extension
{
    public static class OrderTraiageExtension
    {
        public static string EscalationPriority(this string currentPriority)
        {
            var priorityList = OrderTriageConfig.PriorityLadder;
            var currentPriorityistAddress = priorityList.FindIndex(x =>
                string.Equals(x, currentPriority, StringComparison.OrdinalIgnoreCase));
            var canIncrease = currentPriorityistAddress >= 0 &&
                currentPriorityistAddress < priorityList.Count - 1;
            if (canIncrease)
            {
                return priorityList[currentPriorityistAddress + 1];
            }
            else
            {
                return currentPriority;
            }
        }

        [Obsolete("Use EscalationPriority (correct spelling). Kept for backward compatibility.")]
        public static string EscaltionPriority(this string currentPriority)
            => EscalationPriority(currentPriority);

        // ---- Single-category priority lookup ----
        public static string GetPriority(this string category)
        {
            if (string.IsNullOrWhiteSpace(category))
            {
                return OrderTriageConfig.PriorityLadder.FirstOrDefault() ?? "LOW";
            }

            var normalized = category.Trim().ToLowerInvariant();

            if (!OrderTriageConfig.BasePriority.TryGetValue(normalized, out var basePriority))
            {
                return OrderTriageConfig.PriorityLadder.FirstOrDefault() ?? "LOW";
            }

            return basePriority;
        }

        // ---- Single-category routing: sees tier + bumped priority, fails safe ----
        public static string RouteTo(
            this string category,
            string? customerTier,
            string? bumpedPriority)
        {
            // Fail-safe: empty input escalates, never silently Marcus.
            if (string.IsNullOrWhiteSpace(category))
            {
                return OrderTriageConfig.AgentPriyaName;
            }

            var normalized = category.Trim().ToLowerInvariant();

            // Rule 1: premium + HIGH/URGENT always escalates.
            var isPremium = string.Equals(customerTier, "premium", StringComparison.OrdinalIgnoreCase);
            var isHighOrUrgent = string.Equals(bumpedPriority, "HIGH", StringComparison.OrdinalIgnoreCase)
                              || string.Equals(bumpedPriority, "URGENT", StringComparison.OrdinalIgnoreCase);
            if (isPremium && isHighOrUrgent)
            {
                return OrderTriageConfig.AgentPriyaName;
            }

            // Rule 2: fraud / money movement.
            if (OrderTriageConfig.EscalationCategoriesNormalized.Contains(normalized))
            {
                return OrderTriageConfig.AgentPriyaName;
            }

            // Rule 3: unrecognized category fails safe.
            if (!OrderTriageConfig.KnownCategoriesNormalized.Contains(normalized))
            {
                return OrderTriageConfig.AgentPriyaName;
            }

            // Rule 4: routine.
            return OrderTriageConfig.AgentMarcusName;
        }

        [Obsolete("Use RouteTo(category, customerTier, bumpedPriority). This overload cannot apply the premium escalation rule.")]
        public static string RouteTo(this string category)
            => RouteTo(category, customerTier: null, bumpedPriority: null);

        public static string AgentName(this string agentname)
        {
            if (OrderTriageConfig.AgentPriyaName == agentname)
            {
                return OrderTriageConfig.RoutePriya;
            }
            return OrderTriageConfig.RouteMarcus;
        }

        public static (bool Detected, string? MatchedDirective) DetectInjection(this string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return (false, null);
            }

            foreach (var indicator in OrderTriageConfig.InjectionIndicators)
            {
                if (text.Contains(indicator, StringComparison.OrdinalIgnoreCase))
                {
                    return (true, indicator);
                }
            }

            return (false, null);
        }
    }
}