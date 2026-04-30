using Fatbeans.MCP.Client.Infrastructure.Pipe;
using Newtonsoft.Json.Linq;

namespace Fatbeans.MCP.Client.Features.InterceptFeature
{
    internal sealed class InterceptServiceClient
    {
        private readonly PipeInvoker _pipeInvoker;

        internal InterceptServiceClient(PipeInvoker pipeInvoker)
        {
            _pipeInvoker = pipeInvoker;
        }

        internal TypedPipeResponse<InterceptRuleListResult> RuleList()
        {
            return _pipeInvoker.InvokeTyped<InterceptRuleListResult>(InterceptMethodNames.RuleList, null);
        }

        internal TypedPipeResponse<InterceptRuleResult> RuleCreate(string ruleName = null, string interceptExpression = null, string passExpression = null, bool? isEnable = null, string ruleId = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (!string.IsNullOrWhiteSpace(ruleName))
                parameters["ruleName"] = ruleName;
            if (!string.IsNullOrWhiteSpace(interceptExpression))
                parameters["interceptExpression"] = interceptExpression;
            if (passExpression != null)
                parameters["passExpression"] = passExpression;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;

            return _pipeInvoker.InvokeTyped<InterceptRuleResult>(InterceptMethodNames.RuleCreate, parameters);
        }

        internal TypedPipeResponse<InterceptRuleResult> RuleUpdate(string ruleId, string ruleName = null, string interceptExpression = null, string passExpression = null, bool? isEnable = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (!string.IsNullOrWhiteSpace(ruleName))
                parameters["ruleName"] = ruleName;
            if (interceptExpression != null)
                parameters["interceptExpression"] = interceptExpression;
            if (passExpression != null)
                parameters["passExpression"] = passExpression;
            if (isEnable.HasValue)
                parameters["isEnable"] = isEnable.Value;

            return _pipeInvoker.InvokeTyped<InterceptRuleResult>(InterceptMethodNames.RuleUpdate, parameters);
        }

        internal TypedPipeResponse<InterceptRuleActionResult> RuleDelete(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<InterceptRuleActionResult>(InterceptMethodNames.RuleDelete, parameters);
        }

        internal TypedPipeResponse<InterceptRuleActionResult> RuleEnable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<InterceptRuleActionResult>(InterceptMethodNames.RuleEnable, parameters);
        }

        internal TypedPipeResponse<InterceptRuleActionResult> RuleDisable(string ruleId = null, string[] ruleIds = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);

            return _pipeInvoker.InvokeTyped<InterceptRuleActionResult>(InterceptMethodNames.RuleDisable, parameters);
        }

        internal TypedPipeResponse<InterceptRuleActionResult> RuleClone(string ruleId = null, string[] ruleIds = null, string newRuleName = null)
        {
            JObject parameters = new JObject();
            if (!string.IsNullOrWhiteSpace(ruleId))
                parameters["ruleId"] = ruleId;
            if (ruleIds != null && ruleIds.Length > 0)
                parameters["ruleIds"] = JArray.FromObject(ruleIds);
            if (!string.IsNullOrWhiteSpace(newRuleName))
                parameters["newRuleName"] = newRuleName;

            return _pipeInvoker.InvokeTyped<InterceptRuleActionResult>(InterceptMethodNames.RuleClone, parameters);
        }
    }
}
